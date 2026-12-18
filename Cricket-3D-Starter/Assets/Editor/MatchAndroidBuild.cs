using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using MatchDay;

public static class MatchAndroidBuild
{
    [MenuItem("Tools/Cricket 3D/Build Match Day APK")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUtility.DisplayDialog("Select Android first",
                "Install Android Build Support in Unity Hub, then switch to Android in File > Build Profiles.","OK");
            return;
        }
        var scene = EditorSceneManager.GetActiveScene();
        var match = Object.FindFirstObjectByType<MatchController>();
        if (!match || match.gameObject.scene != scene || scene.path == "")
        {
            EditorUtility.DisplayDialog("Open Match Day","Create or open a saved MatchDay scene first.","OK");
            return;
        }
        if (scene.isDirty && !EditorSceneManager.SaveScene(scene)) return;
        var path = EditorUtility.SaveFilePanel("Save development APK",Directory.GetParent(Application.dataPath).FullName,
            "Cricket3D-Practice","apk");
        if(string.IsNullOrEmpty(path)) return;
        bool wasBundle = EditorUserBuildSettings.buildAppBundle;
        bool wasExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        try
        {
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new [] { scene.path },locationPathName = path,
                target = BuildTarget.Android, options = BuildOptions.Development });
            if (report.summary.result == BuildResult.Succeeded && File.Exists(path))
                Debug.Log("Development APK: "+path+" ("+new FileInfo(path).Length+" bytes)");
            else Debug.LogError("Match Day build: "+report.summary.result);
        }
        finally
        {
            EditorUserBuildSettings.exportAsGoogleAndroidProject = wasExport;
            EditorUserBuildSettings.buildAppBundle = wasBundle;
        }
    }
}
