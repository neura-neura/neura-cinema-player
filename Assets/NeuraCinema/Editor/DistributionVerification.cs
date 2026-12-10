using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UdonSharp;
using UdonSharpEditor;
using VRC.SDK3.Components;
using TMPro;

public static class DistributionVerification
{
    public static void PreparePlayer(){
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var world=new GameObject("VRCWorld",typeof(VRCSceneDescriptor),typeof(VRC.Core.PipelineManager));
        var spawn=new GameObject("SpawnPoint");spawn.transform.position=new Vector3(0,.1f,0);world.GetComponent<VRCSceneDescriptor>().spawns=new[]{spawn.transform};
        var camera=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));camera.tag="MainCamera";camera.transform.position=new Vector3(0,1.7f,0);
        var light=new GameObject("Directional Light",typeof(Light));light.GetComponent<Light>().type=LightType.Directional;light.transform.rotation=Quaternion.Euler(50,-30,0);
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Demo Floor";floor.transform.position=new Vector3(0,-.1f,5);floor.transform.localScale=new Vector3(20,.2f,20);
        NeuraCinemaInstaller.AddPlayer();NeuraCinemaInstaller.AddPlayer();NeuraCinemaInstaller.Validate();
        Directory.CreateDirectory("Assets/NeuraCinema/Demo");
        PlayerSettings.companyName="Neura";PlayerSettings.productName="Neura Cinema Player";
        EditorSceneManager.SaveScene(scene,"Assets/NeuraCinema/Demo/PlayerDemo.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/NeuraCinema/Demo/PlayerDemo.unity",true)};
        UdonSharpProgramAsset.CompileAllCsPrograms(true);AssetDatabase.SaveAssets();
        Validate();
    }
    public static void FinalizeWorld(){
        EditorSceneManager.OpenScene("Assets/NeuraCinema/NeuraCinemaWorld.unity");
        UdonSharpProgramAsset.CompileAllCsPrograms(true);Validate();
        EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
        Export();
    }
    public static void Export(){
        var roots=new[]{"Assets/NeuraCinema/Prefabs/NeuraCinemaPlayer.prefab","Assets/NeuraCinema/Scripts","Assets/NeuraCinema/Fonts","Assets/NeuraCinema/Editor/NeuraCinemaInstaller.cs","Assets/USharpVideo/LICENSE.txt","Assets/NeuraCinema/LICENSE.txt","Assets/NeuraCinema/THIRD_PARTY_NOTICES.md","Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt"};
        var files=roots.SelectMany(x=>AssetDatabase.IsValidFolder(x)?AssetDatabase.FindAssets("",new[]{x}).Select(AssetDatabase.GUIDToAssetPath):new[]{x});
        var deps=AssetDatabase.GetDependencies(files.ToArray(),true).Where(x=>x.StartsWith("Assets/")).Distinct().ToArray();
        Directory.CreateDirectory("Releases");File.WriteAllLines("Logs/player-assets.txt",deps);
        AssetDatabase.ExportPackage(deps,"Releases/NeuraCinemaPlayer-1.1.0.unitypackage",ExportPackageOptions.Default);
        if(File.Exists("Assets/NeuraCinema/NeuraCinemaWorld.unity"))AssetDatabase.ExportPackage(deps.Concat(new[]{"Assets/NeuraCinema/NeuraCinemaWorld.unity"}).ToArray(),"Releases/NeuraCinemaWorld-1.1.0.unitypackage",ExportPackageOptions.IncludeDependencies);
    }
    public static void Validate(){
        Directory.CreateDirectory("Logs");NeuraCinemaInstaller.Validate();
        var controllers=UnityEngine.Object.FindObjectsOfType<CinemaSubtitles>(true);if(controllers.Length!=1)throw new Exception("Multiple player controllers");
        var c=controllers[0];if(c.subtitleUrl.Get()!="")throw new Exception("A private subtitle URL was retained");
        foreach(var pipeline in UnityEngine.Object.FindObjectsOfType<VRC.Core.PipelineManager>(true))if(!string.IsNullOrWhiteSpace(pipeline.blueprintId))throw new Exception("Upload identity retained");
        var root=PrefabUtility.LoadPrefabContents(NeuraCinemaInstaller.PrefabPath);
        foreach(var component in root.GetComponentsInChildren<Component>(true)){
            if(component==null)throw new Exception("Missing script in prefab");var so=new SerializedObject(component);var it=so.GetIterator();
            while(it.Next(true))if(it.propertyType==SerializedPropertyType.ObjectReference&&it.objectReferenceValue!=null){
                var v=it.objectReferenceValue;var go=v as GameObject;if(v is Component)go=((Component)v).gameObject;
                if(go!=null&&!EditorUtility.IsPersistent(go)&&go!=root&&!go.transform.IsChildOf(root.transform))throw new Exception("External prefab reference "+component.name+"."+it.propertyPath);
            }
        }
        if(root.GetComponentInChildren<VRCSceneDescriptor>(true)!=null)throw new Exception("Descriptor bundled in player prefab");
        PrefabUtility.UnloadPrefabContents(root);
        if(UnityEngine.Object.FindObjectsOfType<EventSystem>(true).Length!=1)throw new Exception("Expected exactly one EventSystem");
        foreach(var text in c.worldFontVariants.Concat(c.fullscreenFontVariants)){
            uint[] missing;if(!text.font.HasCharacters("¡Qué película! Español. English. 你好，世界。日本語の字幕。",out missing,true,true))throw new Exception("Missing bilingual glyphs");
        }
        // Transforms must not break self-contained prefab references when placed in another world.
        var playerRoot=c.transform.root;var old=playerRoot.position;playerRoot.position+=new Vector3(3,1,2);playerRoot.localScale=Vector3.one*.8f;
        if(!c.player.transform.IsChildOf(playerRoot)||!c.worldText.transform.IsChildOf(playerRoot))throw new Exception("Player is not portable");
        playerRoot.position=old;playerRoot.localScale=Vector3.one;
        File.WriteAllText("Logs/distribution-validation.txt","PASS one player and EventSystem\nPASS no external prefab scene references or missing scripts\nPASS no user world blueprint or private subtitle URL\nPASS JP/SC/TC sample glyph coverage\nPASS move/scale keeps video and subtitle references inside root\nPASS descriptor remains outside reusable prefab\n");
    }
}
