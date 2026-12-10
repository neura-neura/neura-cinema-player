using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UdonSharp;
using UdonSharp.Video;
using UdonSharpEditor;
using VRC.SDKBase;
using VRC.SDK3.Components;
using VRC.Udon;

[InitializeOnLoad]
public static class CinemaTopazTests
{
    static string report="";static int stage;static double since;static bool running;
    static CinemaTopazTests(){EditorApplication.update+=Tick;}
    static void Check(bool pass,string message){report+=(pass?"PASS ":"FAIL ")+message+"\n";File.WriteAllText("Logs/topaz-tests.txt",report);if(!pass)throw new Exception(message);}
    public static void Prepare(){
        Directory.CreateDirectory("Logs");report="";
        string path=File.Exists("Assets/NeuraCinema/NeuraCinemaWorld.unity")?"Assets/NeuraCinema/NeuraCinemaWorld.unity":"Assets/NeuraCinema/Demo/PlayerDemo.unity";EditorSceneManager.OpenScene(path);
        UdonSharpProgramAsset.CompileAllCsPrograms(true);
        var p=UnityEngine.Object.FindObjectOfType<USharpVideoPlayer>();
        foreach(string scheme in new[]{"rtsp","rtspt","rtspu","RTSPT"}){
            Check(p.IsNativeStreamURL(scheme+"://topaz.chat/live/EXAMPLE"),scheme+" routes as native RTSP");
            Check(p.IsTopazPlaybackURL(scheme+"://topaz.chat/live/EXAMPLE"),scheme+" recognizes Topaz playback host");
        }
        foreach(string url in new[]{"https://example.com/video.mp4","https://example.com/live.m3u8","rtmp://topaz.chat/live/EXAMPLE","https://topaz.chat/live/EXAMPLE",""})Check(!p.IsNativeStreamURL(url),"Non-RTSP URL is not automatically forced to AVPro");
        foreach(string url in new[]{"rtspt://topaz.chat.evil.example/live/EXAMPLE","rtspt://topaz.chat@evil.example/live/EXAMPLE","rtspt://evil.example/live/EXAMPLE","rtspt://topaz.chat/live/"})Check(!p.IsTopazPlaybackURL(url),"Lookalike/empty Topaz URL is not labeled as Topaz");
        Check(typeof(USharpVideoPlayer).GetField("currentPlayerMode",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).GetCustomAttributes(typeof(UdonSharp.UdonSyncedAttribute),true).Length>0,"Playback backend is synchronized");
        Check(typeof(USharpVideoPlayer).GetField("_automaticallySelectedStream",BindingFlags.NonPublic|BindingFlags.Instance).GetCustomAttributes(typeof(UdonSharp.UdonSyncedAttribute),true).Length>0,"Automatic stream selection survives controller ownership transfer");
        Check(UnityEngine.Object.FindObjectsOfType<VRC.SDK3.Video.Components.AVPro.VRCAVProVideoPlayer>(true).Length==1,"Prefab already contains one native AVPro decoder");
        var prefab=PrefabUtility.LoadPrefabContents(NeuraCinemaInstaller.PrefabPath);var player=prefab.GetComponentInChildren<USharpVideoPlayer>(true);
        foreach(var component in prefab.GetComponentsInChildren<UdonSharpBehaviour>(true))UdonSharpEditorUtility.CopyUdonToProxy(component);
        PrefabUtility.SaveAsPrefabAsset(prefab,NeuraCinemaInstaller.PrefabPath);PrefabUtility.UnloadPrefabContents(prefab);
        EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();File.WriteAllText("Logs/topaz-prepare-result.txt","PASS native stream classifier, synchronized state, AVPro component and UdonSharp compilation\n");
    }
    public static void Run(){
        string path=File.Exists("Assets/NeuraCinema/NeuraCinemaWorld.unity")?"Assets/NeuraCinema/NeuraCinemaWorld.unity":"Assets/NeuraCinema/Demo/PlayerDemo.unity";EditorSceneManager.OpenScene(path);
        report=string.Join("\n",File.ReadAllLines("Logs/topaz-tests.txt").Take(20))+"\n";stage=0;since=EditorApplication.timeSinceStartup;running=true;File.WriteAllText("Logs/topaz-tests.txt",report);SessionState.SetBool("CinemaTopazRunning",true);
        EditorApplication.isPlaying=true;
    }
    static UdonBehaviour Player()=>UdonSharpEditorUtility.GetBackingUdonBehaviour(UnityEngine.Object.FindObjectOfType<USharpVideoPlayer>());
    static UdonBehaviour Controls()=>UnityEngine.Object.FindObjectsOfType<VideoControlHandler>().Select(UdonSharpEditorUtility.GetBackingUdonBehaviour).First(b=>b.GetProgramVariable("urlField")!=null);
    static void Enter(string url){var c=Controls();((VRCUrlInputField)c.GetProgramVariable("urlField")).SetUrl(new VRCUrl(url));c.SendCustomEvent("OnURLInput");}
    static void Next(){stage++;since=EditorApplication.timeSinceStartup;}
    static void Tick(){
        if(!EditorApplication.isPlaying||!SessionState.GetBool("CinemaTopazRunning",false))return;
        if(!running){running=true;stage=0;since=EditorApplication.timeSinceStartup;report=File.ReadAllText("Logs/topaz-tests.txt");}
        double elapsed=EditorApplication.timeSinceStartup-since;
        try{
            if(stage==0&&elapsed>5){
                var menu=Resources.FindObjectsOfTypeAll<VRC.SDK3.ClientSim.ClientSimMenu>().FirstOrDefault(m=>m.gameObject.scene.IsValid());if(menu!=null)menu.WarningAccepted();
                Enter("rtspt://127.0.0.1:18554/live/SYNTHETIC_OFFLINE_TEST");Next();
            }else if(stage==1&&elapsed>.4){
                var p=Player();Check((int)p.GetProgramVariable("currentPlayerMode")==1,"URL input automatically selects AVPro without pressing Stream");
                Check(!(bool)p.GetProgramVariable("_videoSync"),"RTSP live mode is set before decoder readiness");
                Check(((VRCUrl)p.GetProgramVariable("_syncedURL")).Get()=="rtspt://127.0.0.1:18554/live/SYNTHETIC_OFFLINE_TEST","Exact playback URL/protocol preserved");
                Check((bool)p.GetProgramVariable("_automaticallySelectedStream"),"Automatic backend selection recorded in synced Udon state");
                var c=GameObject.Find("NeuraCinema").GetComponent<UdonBehaviour>();
                Check(((TMPro.TMP_Text)c.GetProgramVariable("worldText")).text=="","No stale file caption during live stream");
                Check(((TMPro.TMP_Text)c.GetProgramVariable("statusText")).text.Contains("LIVE"),"Live subtitle clock limitation visible in panel");
                var mgr=(UdonBehaviour)p.GetProgramVariable("_videoPlayerManager");Check(mgr.GetProgramVariable("_currentPlayer") is VRC.SDK3.Video.Components.AVPro.VRCAVProVideoPlayer,"Native AVPro component receives URL");
                // Decoder output is unavailable on macOS; assert routing, not successful RTSP playback.
                var before=(VRCUrl)p.GetProgramVariable("_syncedURL");Enter("rtmp://topaz.chat/live/SYNTHETIC_PUBLISH_ENDPOINT");
                Check(((VRCUrl)p.GetProgramVariable("_syncedURL")).Get()==before.Get(),"OBS RTMP endpoint is rejected without replacing current media");
                Enter("http://127.0.0.1:8880/long-video.mp4");Next();
            }else if(stage==2&&elapsed>.4){
                var p=Player();Check((int)p.GetProgramVariable("currentPlayerMode")==0,"Next file URL returns automatically to Unity Video");
                Check((bool)p.GetProgramVariable("_videoSync"),"File time synchronization restored");
                Check(!(bool)p.GetProgramVariable("_automaticallySelectedStream"),"Automatic stream state cleared after returning to file");
                var c=GameObject.Find("NeuraCinema").GetComponent<UdonBehaviour>();Check(!((TMPro.TMP_Text)c.GetProgramVariable("statusText")).text.Contains("LIVE"),"File subtitle status restored");
                p.SendCustomEvent("SetToAVProPlayer");Enter("https://example.invalid/manually-selected-avpro.mp4");Next();
            }else if(stage==3&&elapsed>.4){
                Check((int)Player().GetProgramVariable("currentPlayerMode")==1,"Explicit manual AVPro choice remains available for non-RTSP sources");
                Check(true,"ClientSim validates URL dispatch and Udon state only; live Topaz playback requires Windows VRChat");running=false;SessionState.SetBool("CinemaTopazRunning",false);EditorApplication.isPlaying=false;EditorApplication.delayCall+=()=>EditorApplication.Exit(0);
            }
        }catch(Exception e){File.AppendAllText("Logs/topaz-tests.txt","EXCEPTION "+e+"\n");running=false;SessionState.SetBool("CinemaTopazRunning",false);EditorApplication.isPlaying=false;EditorApplication.delayCall+=()=>EditorApplication.Exit(1);}
    }
}
