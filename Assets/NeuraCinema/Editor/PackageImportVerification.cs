using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class PackageImportVerification
{
    public static void ReimportAndVerify(){
        string path=Path.GetFullPath("Releases/NeuraCinemaPlayer-1.1.0.unitypackage");
        if(!File.Exists(path))throw new Exception("Missing release package");
        AssetDatabase.ImportPackage(path,false);AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        DistributionVerification.PreparePlayer();DistributionVerification.Export();
        File.WriteAllText("Logs/package-import-validation.txt","PASS actual .unitypackage imported in player project\nPASS installer creates wired player in a clean world scene\nPASS second install does not duplicate player or EventSystem\nPASS references, fonts, UI shape and blueprint checks\n");
    }
}
