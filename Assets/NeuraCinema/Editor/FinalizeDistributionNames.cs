using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class FinalizeDistributionNames
{
    public static void Run(){
        var root=PrefabUtility.LoadPrefabContents(NeuraCinemaInstaller.PrefabPath);
        var names=new Dictionary<string,string>{{"Cargar pista","Load subtitles"},{"Después +0.25 s","Later +0.25 s"},{"Antes -0.25 s","Earlier -0.25 s"},{"Desfase cero","Reset offset"},{"Activar / ocultar","Toggle subtitles"},{"Solo ocultar para mí","Hide for me"},{"Reintentar","Retry"},{"Vista cine · F11","Cinema view · F11"}};
        foreach(var tr in root.GetComponentsInChildren<Transform>(true))if(names.ContainsKey(tr.name))tr.name=names[tr.name];
        PrefabUtility.SaveAsPrefabAsset(root,NeuraCinemaInstaller.PrefabPath);PrefabUtility.UnloadPrefabContents(root);
        if(File.Exists("Assets/NeuraCinema/NeuraCinemaWorld.unity")){
            EditorSceneManager.OpenScene("Assets/NeuraCinema/NeuraCinemaWorld.unity");
            AssetDatabase.DeleteAsset("Assets/USharpVideo/Examples/VideoPlayerExampleScene.unity");
            DistributionVerification.FinalizeWorld();
        }else{DistributionVerification.PreparePlayer();DistributionVerification.Export();}
        AssetDatabase.SaveAssets();
    }
}
