using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UdonSharp;
using UdonSharpEditor;
using TMPro;
public static class CinemaTopazPackaging
{
    public static void Export(){
        var root=PrefabUtility.LoadPrefabContents(NeuraCinemaInstaller.PrefabPath);
        var text=root.transform.Find("SubtitleControls/Instructions").GetComponent<TMP_Text>();
        text.text="Video URL: MP4, HLS or Topaz Chat RTSPT. Streams select AVPro automatically.\nLive: Reload reconnects; timed subtitle files need a seekable video.";
        foreach(var component in root.GetComponentsInChildren<UdonSharpBehaviour>(true))UdonSharpEditorUtility.CopyUdonToProxy(component);
        PrefabUtility.SaveAsPrefabAsset(root,NeuraCinemaInstaller.PrefabPath);PrefabUtility.UnloadPrefabContents(root);
        string scene=File.Exists("Assets/NeuraCinema/NeuraCinemaWorld.unity")?"Assets/NeuraCinema/NeuraCinemaWorld.unity":"Assets/NeuraCinema/Demo/PlayerDemo.unity";
        EditorSceneManager.OpenScene(scene);UdonSharpProgramAsset.CompileAllCsPrograms(true);
        DistributionVerification.Validate();EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();DistributionVerification.Export();
    }
}
