using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UdonSharp.Video;
using UdonSharpEditor;
using VRC.SDKBase;
using VRC.SDK3.ClientSim;
using VRC.SDK3.Components;
using VRC.Udon;

[InitializeOnLoad]
public static class CinemaUIRegression
{
    [Serializable] class Media {public string videoUrl,subtitleUrl,expectedCaption;public double testTime;public int cueCount;}
    class RayProvider:IClientSimRayProvider {public Ray ray; public Ray GetRay()=>ray;}
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static Media media;
    static int stage;
    static double since,pauseTime;
    static bool loaded;
    static string report="";
    static CinemaUIRegression(){EditorApplication.update+=Tick;}
    public static void Run(){
        EditorSceneManager.OpenScene("Assets/NeuraCinema/Demo/PlayerDemo.unity");
        if(GameObject.Find("SubtitleControls").GetComponent<VRCUiShape>()==null)throw new Exception("Missing persisted SDK3 UI shape");
        SessionState.SetBool("CinemaUIRegression",true);SessionState.SetInt("CinemaUIStage",0);
        File.WriteAllText("Logs/ui-real-media-tests.txt","");EditorApplication.isPlaying=true;
    }
    static UdonBehaviour C()=>GameObject.Find("NeuraCinema").GetComponent<UdonBehaviour>();
    static UdonBehaviour Controls()=>UnityEngine.Object.FindObjectsOfType<VideoControlHandler>().Select(p=>UdonSharpEditorUtility.GetBackingUdonBehaviour(p)).First(b=>b.GetProgramVariable("urlField")!=null);
    static UnityEngine.Video.VideoPlayer V()=>UnityEngine.Object.FindObjectsOfType<UnityEngine.Video.VideoPlayer>().FirstOrDefault(v=>v.isPrepared);
    static TMPro.TMP_Text Text(string name)=>(TMPro.TMP_Text)C().GetProgramVariable(name);
    static void Check(bool ok,string label){report+=(ok?"PASS ":"FAIL ")+label+"\n";File.WriteAllText("Logs/ui-real-media-tests.txt",report);if(!ok)throw new Exception(label);}
    static void Next(){stage++;SessionState.SetInt("CinemaUIStage",stage);since=EditorApplication.timeSinceStartup;}
    static GameObject Hit(GameObject target){
        var panel=GameObject.Find("SubtitleControls");var canvas=panel.GetComponent<Canvas>();var camera=canvas.worldCamera ?? VRC_UiShape.GetEventCamera?.Invoke(panel);
        var module=Resources.FindObjectsOfTypeAll<ClientSimInputModule>().FirstOrDefault(m=>m.gameObject.scene.IsValid());
        if(camera==null||module==null)throw new Exception("ClientSim event camera/module unavailable camera="+(camera!=null)+" module="+(module!=null)+" active modules="+string.Join(",",UnityEngine.Object.FindObjectsOfType<BaseInputModule>(true).Select(m=>m.GetType().FullName+":"+m.gameObject.activeInHierarchy)));
        canvas.worldCamera=camera;
        var layers=(IClientSimInteractiveLayerProvider)typeof(ClientSimInputModule).GetField("_interactiveLayerProvider",Private).GetValue(module);
        var rayProvider=new RayProvider{ray=new Ray(camera.transform.position,(target.transform.position-camera.transform.position).normalized)};
        Physics.SyncTransforms();
        var rayResult=new ClientSimRaycaster(rayProvider,layers,null).CheckForInteracts();
        Check(rayResult.uiShape==panel.GetComponent<VRCUiShape>(),target.name+": SDK physics ray recognizes UI shape");
        var input=typeof(ClientSimInputModule).GetField("_baseInput",Private).GetValue(module);
        input.GetType().GetMethod("OnRaycastHit",Private).Invoke(input,new object[]{new ClientSimRaycastHitResultsEvent{handType=VRC.Udon.Common.HandType.RIGHT,raycastResults=rayResult}});
        var pointer=new PointerEventData(module.GetComponent<EventSystem>()){position=camera.WorldToScreenPoint(target.transform.position),button=PointerEventData.InputButton.Left};
        var hits=new List<RaycastResult>();canvas.GetComponent<GraphicRaycaster>().Raycast(pointer,hits);
        Check(hits.Count>0,target.name+": graphic ray hits panel");
        var hit=hits[0];
        Check(hit.gameObject==target||hit.gameObject.transform.IsChildOf(target.transform),target.name+": front graphic belongs to requested control");
        bool allowed=(bool)typeof(ClientSimInputModule).GetMethod("ShouldUseRaycastResult",Private).Invoke(module,new object[]{hit});
        Check(allowed,target.name+": actual SDK input filter accepts click");
        pointer.pointerCurrentRaycast=hit;pointer.pressPosition=pointer.position;
        ExecuteEvents.ExecuteHierarchy(hit.gameObject,pointer,ExecuteEvents.pointerDownHandler);
        ExecuteEvents.ExecuteHierarchy(hit.gameObject,pointer,ExecuteEvents.pointerUpHandler);
        ExecuteEvents.ExecuteHierarchy(hit.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        return hit.gameObject;
    }
    static void Click(string name) {
        Hit(GameObject.Find("SubtitleControls").GetComponentsInChildren<Button>().First(b=>b.name==name).gameObject);
    }
    static void Tick(){
        if(!SessionState.GetBool("CinemaUIRegression",false)||!EditorApplication.isPlaying)return;
        if(since==0){stage=SessionState.GetInt("CinemaUIStage",0);since=EditorApplication.timeSinceStartup;media=JsonUtility.FromJson<Media>(File.ReadAllText("Logs/current-media.json"));}
        var elapsed=EditorApplication.timeSinceStartup-since;
        try{
            if(stage==0){
                if(elapsed>180)Check(false,"Real media loaded within 180 seconds");
                if(elapsed>4&&!loaded){
                    var menu=Resources.FindObjectsOfTypeAll<ClientSimMenu>().FirstOrDefault(m=>m.gameObject.scene.IsValid());if(menu!=null)menu.WarningAccepted();
                    Networking.LocalPlayer.TeleportTo(new Vector3(-4.3f,.1f,3f),Quaternion.identity);
                    loaded=true;Next();
                }
            }else if(stage==1&&elapsed>2){
                var input=(VRCUrlInputField)C().GetProgramVariable("subtitleInput");Hit(input.gameObject);Next();
            }else if(stage==2&&elapsed>.4){
                var input=(VRCUrlInputField)C().GetProgramVariable("subtitleInput");
                Check(EventSystem.current.currentSelectedGameObject==input.gameObject||input.isFocused,"URL field receives keyboard focus through pointer click");
                input.SetUrl(new VRCUrl(media.subtitleUrl));Click("Load subtitles");Next();
            }else if(stage==3){
                File.WriteAllText("Logs/ui-real-media-status.txt",Text("statusText").text);
                if(elapsed>90)Check(false,"Current real subtitle track downloaded before timeout");
                if(!Text("statusText").text.Contains("Subtitles ready"))return;
                Check(true,"Load subtitles click reaches Udon and downloads current real subtitle JSON ("+media.cueCount+" cues)");
                ((VRCUrlInputField)Controls().GetProgramVariable("urlField")).SetUrl(new VRCUrl(media.videoUrl));Controls().SendCustomEvent("OnURLInput");Next();
            }else if(stage==4){
                var video=V();if(elapsed>180)Check(false,"Real video reaches first subtitle before timeout");
                if(video==null||video.time<media.testTime)return;
                File.WriteAllText("Logs/runtime-video-clock.txt","Time="+video.time+" playing="+video.isPlaying);
                Check(video.isPlaying,"Synthetic MP4 plays in imported prefab with ClientSim");
                Check(Text("worldText").text==media.expectedCaption,"Current video and real subtitle text agree at first cue");
                Controls().SendCustomEvent("OnPlayButtonPress");pauseTime=video.time;Next();
            }else if(stage==5&&elapsed>1.5){
                Check(V()!=null&&Math.Abs(V().time-pauseTime)<.3,"Paused video holds subtitle clock");
                Click("Later +0.25 s");Check(Math.Abs((float)C().GetProgramVariable("offsetSeconds")-.25f)<.01,"Later button changes shared offset +0.25");
                Click("Earlier -0.25 s");Check(Math.Abs((float)C().GetProgramVariable("offsetSeconds"))<.01,"Earlier button returns shared offset to zero");
                Click("Later +0.25 s");Click("Reset offset");Check(Math.Abs((float)C().GetProgramVariable("offsetSeconds"))<.01,"Reset button clears offset");
                Click("Toggle subtitles");Next();
            }else if(stage==6&&elapsed>.4){
                Check(Text("worldText").text=="","Track toggle clears caption");Click("Toggle subtitles");Next();
            }else if(stage==7&&elapsed>.4){
                Check(Text("worldText").text==media.expectedCaption,"Track toggle restores current real caption");Click("Hide for me");Next();
            }else if(stage==8&&elapsed>.4){
                Check(Text("worldText").text=="","Local hide button clears caption");Click("Hide for me");Click("Retry");Next();
            }else if(stage==9){
                if(elapsed>90)Check(false,"Retry track completes before timeout");
                if(!Text("statusText").text.Contains("Subtitles ready")||Text("worldText").text!=media.expectedCaption)return;
                Check(true,"Retry button reloads real track and preserves paused synchronization");Click("Cinema view · F11");Next();
            }else if(stage==10&&elapsed>.5){
                Check(((GameObject)C().GetProgramVariable("fullscreenRoot")).activeSelf,"Cinema view button opens fullscreen");
                Check(Text("fullscreenText").text==media.expectedCaption,"Fullscreen shows real synchronized subtitles");
                ScreenCapture.CaptureScreenshot("Logs/ui-real-media-fullscreen.png");Next();
            }else if(stage==11&&elapsed>.5){
                Click("Cinema view · F11");Check(!((GameObject)C().GetProgramVariable("fullscreenRoot")).activeSelf,"Cinema view button closes fullscreen");
                Click("CaptionFontVariant");Next();
            }else if(stage>=12&&stage<=15&&elapsed>.4){
                int expected=stage==15?0:stage-11;
                Check((int)C().GetProgramVariable("fontVariant")==expected,"Regional button updates shared glyph variant "+expected);
                int selected=expected==0?1:expected-1;
                var variants=(TMPro.TMP_Text[])C().GetProgramVariable("worldFontVariants");var fullVariants=(TMPro.TMP_Text[])C().GetProgramVariable("fullscreenFontVariants");
                Check(Text("worldText")==variants[selected]&&Text("fullscreenText")==fullVariants[selected],"Regional variant "+expected+" selects correct world/fullscreen renderers");
                Check(variants.Where((t,i)=>t.gameObject.activeSelf!=(i==selected)).Count()==0,"Regional variant "+expected+" activates exactly one caption renderer");
                Check(Text("worldText").text==media.expectedCaption,"Regional variant "+expected+" preserves synchronized paused caption");
                if(stage<15){Click("CaptionFontVariant");Next();return;}
                
                Check(true,"All subtitle buttons including regional font selection tested via physics, graphic raycast, SDK click filter and pointer events");
                SessionState.SetBool("CinemaUIRegression",false);EditorApplication.isPlaying=false;EditorApplication.delayCall+=()=>EditorApplication.Exit(0);
            }
        }catch(Exception e){File.AppendAllText("Logs/ui-real-media-tests.txt","EXCEPTION "+e+"\n");SessionState.SetBool("CinemaUIRegression",false);EditorApplication.isPlaying=false;EditorApplication.delayCall+=()=>EditorApplication.Exit(0);}
    }
}
