using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
using MatchDay;

public static class MatchBuilder
{
    [MenuItem("Tools/Cricket 3D/Create Match Day")]
    public static void Create()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var game = new GameObject("Match Day").AddComponent<MatchController>();
        var paths = AssetDatabase.GetAllAssetPaths();
        GameObject Import(string name)
        {
            var path = paths.FirstOrDefault(p => p.StartsWith("Assets/") &&
                Path.GetFileName(p).Equals(name + ".glb", System.StringComparison.OrdinalIgnoreCase));
            return path == null ? null : AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
        game.stand = Import("Cricket_Stadium_Section_LOD1");
        game.batAsset = Import("Cricket_Bat");
        game.ballAsset = Import("Cricket_Ball_Red");
        var camera = new GameObject("Broadcast").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0,3,15);
        camera.transform.LookAt(Vector3.zero);
        camera.gameObject.AddComponent<AudioListener>();
        game.view = camera;
        var light = new GameObject("Late afternoon").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(43,-35,0);
        light.intensity = 1.15f;
        light.shadows = LightShadows.Soft;
        light.color = new Color(1,.94f,.84f);
        RenderSettings.ambientLight = new Color(.6f,.68f,.76f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();
        var path = AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/MatchDay.unity");
        if (!EditorSceneManager.SaveScene(scene,path)) throw new IOException(path);
        Debug.Log("Saved " + path + ". Press Play. Include this scene first in an Android test build.");
    }

    [MenuItem("Tools/Cricket 3D/Test Match Scoring")]
    public static void Test()
    {
        var s = new Score { limit = 6 };
        void Require(bool condition,string name)
        {
            if (!condition) throw new System.Exception("Score test failed: " + name);
        }
        s.Add(0,true,true,"Bowled");
        s.Add(0,true,false,"");
        Require(s.balls == 0 && s.extras == 2 && s.free,"illegal balls");
        s.Add(1,false,false,"Caught");
        Require(!s.free && s.wickets == 0 && s.striker == 2,"free hit");
        for (int i=0;i<5;i++) s.Add(0,false,false,"");
        Require(s.first == 3 && s.innings == 2 && s.balls == 0,"change innings");
        s.Add(4,false,false,"");
        s.Add(6,false,false,"");
        Require(s.finished && s.runs == 4,"chase and terminal state");
        s = new Score { limit = 30 };
        for (int i=0;i<10;i++) s.Add(0,false,false,"Bowled");
        Require(s.firstWickets == 10 && s.innings == 2,"all out");
        Debug.Log("Match Day scoring tests passed.");
    }
}
