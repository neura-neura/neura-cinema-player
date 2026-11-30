using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using VRC.SDK3.Components;

public static class NeuraCinemaInstaller
{
    public const string PrefabPath="Assets/NeuraCinema/Prefabs/NeuraCinemaPlayer.prefab";
    [MenuItem("Tools/Neura Cinema/Add Player to Current Scene")]
    public static GameObject AddPlayer(){
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode before installing the player.");
        var existing=UnityEngine.Object.FindObjectOfType<CinemaSubtitles>(true);
        if(existing!=null){Selection.activeGameObject=existing.transform.root.gameObject;return Selection.activeGameObject;}
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if(prefab==null)throw new InvalidOperationException("Import NeuraCinemaPlayer.unitypackage first.");
        var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);Undo.RegisterCreatedObjectUndo(root,"Add Neura Cinema Player");
        EnsureEventSystem();Selection.activeGameObject=root;EditorGUIUtility.PingObject(root);EditorSceneManager.MarkSceneDirty(root.scene);
        return root;
    }
    static void EnsureEventSystem(){
        if(UnityEngine.Object.FindObjectOfType<EventSystem>(true)!=null)return;
        var system=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));Undo.RegisterCreatedObjectUndo(system,"Add UI event system");
    }
    [MenuItem("Tools/Neura Cinema/Validate Player Setup")]
    public static void Validate(){
        var controllers=UnityEngine.Object.FindObjectsOfType<CinemaSubtitles>(true);
        if(controllers.Length!=1)throw new InvalidOperationException("Use exactly one active Neura Cinema Player per scene (F11 and shared controls).");
        var c=controllers[0];
        UdonSharpEditor.UdonSharpEditorUtility.CopyUdonToProxy(c);
        if(c.player==null||c.subtitleInput==null||c.worldText==null||c.fullscreenText==null||c.statusText==null||c.fullscreenRoot==null)throw new InvalidOperationException("Player references are incomplete: player="+(c.player!=null)+" input="+(c.subtitleInput!=null)+" world="+(c.worldText!=null)+" full="+(c.fullscreenText!=null)+" status="+(c.statusText!=null)+" root="+(c.fullscreenRoot!=null));
        var panel=c.subtitleInput.GetComponentInParent<Canvas>();
        if(panel==null||panel.GetComponent<VRCUiShape>()==null||panel.GetComponent<Collider>()==null||panel.GetComponent<UnityEngine.UI.GraphicRaycaster>()==null)throw new InvalidOperationException("Subtitle UI needs VRCUiShape, collider and GraphicRaycaster on its Canvas.");
        if(UnityEngine.Object.FindObjectOfType<EventSystem>(true)==null)throw new InvalidOperationException("Add an EventSystem. Tools > Neura Cinema > Add Player does this automatically.");
        if(c.worldFontVariants==null||c.worldFontVariants.Length!=3||c.fullscreenFontVariants==null||c.fullscreenFontVariants.Length!=3)throw new InvalidOperationException("Regional subtitle font variants are missing.");
        foreach(var t in c.worldFontVariants.Concat(c.fullscreenFontVariants))if(t==null||t.font==null||t.font.fallbackFontAssetTable.Count==0)throw new InvalidOperationException("CJK fonts are incomplete.");
        if(UnityEngine.Object.FindObjectOfType<VRCSceneDescriptor>()==null)throw new InvalidOperationException("Your world needs a VRChat Scene Descriptor before upload. The player intentionally does not add or replace one.");
        Debug.Log("Neura Cinema: player references, subtitle interaction, EventSystem, CJK fonts and world descriptor are valid.");
    }
}
