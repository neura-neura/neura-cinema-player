using UdonSharp;
using UdonSharp.Video;
using UnityEngine;
using TMPro;
using VRC.SDKBase;
using VRC.SDK3.Components;
using VRC.SDK3.StringLoading;
using VRC.SDK3.Data;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class CinemaSubtitles : UdonSharpBehaviour
{
    public USharpVideoPlayer player;
    public VRCUrlInputField subtitleInput;
    public TMP_Text worldText;
    public TMP_Text fullscreenText;
    public TMP_Text statusText;
    public TMP_Text fontVariantLabel;
    public TMP_Text[] worldFontVariants;
    public TMP_Text[] fullscreenFontVariants;
    [UdonSynced] public int fontVariant;
    private int appliedFontVariant = -1;
    private bool trackHasKana;
    public GameObject worldBackdrop;
    public GameObject fullscreenBackdrop;
    public GameObject fullscreenRoot;
    public UnityEngine.UI.RawImage fullscreenVideo;
    public UnityEngine.UI.AspectRatioFitter aspect;
    [UdonSynced] public VRCUrl subtitleUrl = VRCUrl.Empty;
    [UdonSynced] public float offsetSeconds;
    [UdonSynced] public bool subtitlesEnabled = true;
    private string loadedUrl = "";
    private string requestedUrl = "";
    private bool inFlight;
    private string failedUrl = "";
    private DataList cues;
    private double[] maxEnd;
    private float nextTick;
    private float nextDownload;
    private bool cinema;
    private bool localHidden;
    private string loadStatus = "No subtitle track";
    private void Start() { fullscreenRoot.SetActive(false); worldBackdrop.SetActive(false);fullscreenBackdrop.SetActive(false); }
    private bool Control()
    {
        if (!player.CanControlVideoPlayer()) { loadStatus = "Controls locked by the administrator"; return false; }
        Networking.SetOwner(Networking.LocalPlayer, gameObject);
        return Networking.IsOwner(gameObject);
    }
    public void LoadTrack()
    {
        if (!Control()) return;
        subtitleUrl = subtitleInput.GetUrl(); offsetSeconds = 0; subtitlesEnabled = true;
        failedUrl="";
        if(subtitleUrl.Get()!=loadedUrl) { cues=null; loadStatus="Waiting for subtitle download…"; }
        RequestSerialization(); RefreshTrack();
    }
    public void ToggleTrack() { if (!Control()) return; subtitlesEnabled = !subtitlesEnabled; RequestSerialization(); }
    public void Earlier() { if (!Control()) return; offsetSeconds = Mathf.Max(-120, offsetSeconds - 0.25f); RequestSerialization(); }
    public void Later() { if (!Control()) return; offsetSeconds = Mathf.Min(120, offsetSeconds + 0.25f); RequestSerialization(); }
    public void ResetOffset() { if (!Control()) return; offsetSeconds = 0; RequestSerialization(); }
    public void CycleFontVariant() { if (!Control()) return; fontVariant=(fontVariant+1)%4; RequestSerialization(); }
    private void UpdateCaptionFont(string line)
    {
        if(!trackHasKana && line!=null) for(int i=0;i<line.Length;i++) { int ch=line[i]; if((ch>=0x3041&&ch<=0x3096)||(ch>=0x30A1&&ch<=0x30FA)||(ch>=0xFF66&&ch<=0xFF9D)) {trackHasKana=true;break;} }
        int selected=fontVariant==0?(trackHasKana?1:2):fontVariant;
        if(appliedFontVariant!=selected) {
            for(int i=0;i<3;i++) {worldFontVariants[i].gameObject.SetActive(i==selected-1);fullscreenFontVariants[i].gameObject.SetActive(i==selected-1);}
            worldText=worldFontVariants[selected-1];fullscreenText=fullscreenFontVariants[selected-1];appliedFontVariant=selected;
        }
        if(fontVariantLabel!=null) fontVariantLabel.text="Glyphs: "+(fontVariant==0?"Auto":(fontVariant==1?"Japanese":(fontVariant==2?"Chinese (Simplified)":"Chinese (Traditional)")))+" · change";
    }
    public void LocalHide() { localHidden = !localHidden; }
    public void RetryTrack() { loadedUrl = ""; failedUrl=""; nextDownload = 0; RefreshTrack(); }
    public override void OnDeserialization() { RefreshTrack(); }
    private void RefreshTrack()
    {
        string url = subtitleUrl.Get();
        if (url != loadedUrl) { cues = null; worldText.text = ""; fullscreenText.text = ""; worldBackdrop.SetActive(false);fullscreenBackdrop.SetActive(false);loadStatus="Waiting for subtitle download…"; }
        if (string.IsNullOrEmpty(url)) { loadedUrl = ""; loadStatus = "No subtitle track"; return; }
        if (url == loadedUrl || inFlight || url==failedUrl || Time.time < nextDownload) return;
        requestedUrl = url; inFlight=true; nextDownload = Time.time + 6;
        loadStatus = "Loading subtitles…";
        VRCStringDownloader.LoadUrl(subtitleUrl, (IUdonEventReceiver)this);
    }
    public override void OnStringLoadSuccess(IVRCStringDownload result)
    {
        if(result.Url.Get()!=requestedUrl) return; inFlight=false;
        if (result.Url.Get() != subtitleUrl.Get()) return;
        DataToken root;
        if (!VRCJson.TryDeserializeFromJson(result.Result, out root) || root.TokenType != TokenType.DataDictionary) { loadStatus="Invalid JSON"; return; }
        DataToken list;
        if (!root.DataDictionary.TryGetValue("cues", TokenType.DataList, out list) || list.DataList.Count > 20000) { loadStatus="Invalid subtitle track"; return; }
        DataList incoming=list.DataList;
        double last=-1;
        for(int i=0;i<incoming.Count;i++) {
            if(incoming[i].TokenType!=TokenType.DataList) { loadStatus="Invalid subtitle cue";return; }
            DataList c=incoming[i].DataList;
            if(c.Count!=3 || !c[0].IsNumber || !c[1].IsNumber || c[2].TokenType!=TokenType.String) { loadStatus="Invalid subtitle cue";return; }
            if(c[0].Double<last || c[1].Double<=c[0].Double) { loadStatus="Invalid cue timing";return; }
            last=c[0].Double;
        }
        maxEnd=new double[incoming.Count]; double end=0;
        for(int i=0;i<incoming.Count;i++) { end=System.Math.Max(end,incoming[i].DataList[1].Double); maxEnd[i]=end; }
        trackHasKana=false; cues = incoming; loadedUrl = result.Url.Get(); loadStatus="Subtitles ready";
    }
    public override void OnStringLoadError(IVRCStringDownload result)
    { if(result.Url.Get()==requestedUrl) inFlight=false; failedUrl=result.Url.Get(); if (result.Url.Get()==subtitleUrl.Get()) loadStatus="Subtitle error: "+result.ErrorCode+" · enable Untrusted URLs / Retry"; }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11)) ToggleFullscreen();
        if (cinema && Input.GetKeyDown(KeyCode.Escape)) { cinema=false; fullscreenRoot.SetActive(false); }
        if (Time.time<nextTick) return; nextTick=Time.time+0.05f;
        if (loadedUrl!=subtitleUrl.Get() && !inFlight && Time.time>=nextDownload) RefreshTrack();
        string line="";
        if (!player.IsInStreamMode() && subtitlesEnabled && !localHidden && cues!=null) {
            float t=player.GetVideoManager().GetTime()-offsetSeconds;
            // Upper bound then backwards scan includes overlapping dialogue at the same timestamp.
            int lo=0,hi=cues.Count;
            while(lo<hi) { int mid=(lo+hi)/2; if(cues[mid].DataList[0].Double<=t) lo=mid+1; else hi=mid; }
            for(int i=lo-1;i>=0;i--) { if(maxEnd[i]<=t) break; DataList c=cues[i].DataList; if(c[1].Double>t) line=c[2].String+(line==""?"":"\n"+line); }
        }
        UpdateCaptionFont(line);
        if(worldText.text!=line) { worldText.text=line; fullscreenText.text=line;worldBackdrop.SetActive(line!="");fullscreenBackdrop.SetActive(line!=""); }
        statusText.text=(player.IsInStreamMode() ? "LIVE · timed subtitle files paused; broadcast subtitles in the stream" : loadStatus+" · offset "+offsetSeconds.ToString("F2")+" s")+" · "+(player.IsLocked()?"Admin only":"Everyone can control");
        if(cinema) {
            Texture tex=player.GetVideoManager().GetVideoTexture(); fullscreenVideo.texture=tex;
            if(tex!=null && tex.height>0) aspect.aspectRatio=(float)tex.width/tex.height;
            fullscreenVideo.uvRect=player.IsUsingAVProPlayer()?new Rect(0,1,1,-1):new Rect(0,0,1,1);
        }
    }
    public void ToggleFullscreen()
    {
        if(Networking.LocalPlayer!=null && Networking.LocalPlayer.IsUserInVR()) { loadStatus="F11 is available in desktop mode";return; }
        cinema=!cinema; fullscreenRoot.SetActive(cinema);
    }
}
