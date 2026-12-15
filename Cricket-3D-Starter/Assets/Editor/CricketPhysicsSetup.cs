using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using CricketSim;

public static class CricketPhysicsSetup
{
    [MenuItem("Tools/Cricket 3D/Build Physics Test")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var prototype = Object.FindFirstObjectByType<CricketPrototypeTest>();
        if (!prototype || !prototype.ball)
        {
            EditorUtility.DisplayDialog("Missing prototype", "First open the generated CricketPrototype scene.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.GetActiveScene();
        var newPath = AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/CricketPhysicsTest.unity");

        var config = ScriptableObject.CreateInstance<CricketPhysicsConfig>();
        var configPath = AssetDatabase.GenerateUniqueAssetPath("Assets/CricketPhysicsConfig.asset");
        AssetDatabase.CreateAsset(config, configPath);

        var ball = prototype.ball.gameObject;
        var physics = ball.GetComponent<CricketBallPhysics>();
        if (!physics) physics = ball.AddComponent<CricketBallPhysics>();
        physics.config = config;
        if (!ball.GetComponent<BallAerodynamics>()) ball.AddComponent<BallAerodynamics>();
        if (!ball.GetComponent<BallSpinPhysics>()) ball.AddComponent<BallSpinPhysics>();
        var tester = prototype.gameObject.GetComponent<PhysicsTestController>();
        if (!tester) tester = prototype.gameObject.AddComponent<PhysicsTestController>();
        tester.ball = physics;
        Object.DestroyImmediate(prototype);

        var ground = GameObject.Find("Prototype playing surface collider");
        if (ground)
        {
            var surface = ground.GetComponent<PitchSurfacePhysics>();
            if (!surface) surface = ground.AddComponent<PitchSurfacePhysics>();
            surface.config = config;
        }
        var bat = GameObject.Find("Cricket_Bat");
        if (bat)
        {
            var impact = bat.GetComponent<BatImpactPhysics>();
            if (!impact) impact = bat.AddComponent<BatImpactPhysics>();
            impact.config = config;
        }
        var allBails = Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None)
            .Where(body => body.name == "Cricket_Bail").ToArray();
        foreach (var collider in Object.FindObjectsByType<CapsuleCollider>(FindObjectsSortMode.None))
        {
            if (collider.name != "Cricket_Stump") continue;
            var wicket = collider.GetComponent<WicketPhysics>();
            if (!wicket) wicket = collider.gameObject.AddComponent<WicketPhysics>();
            wicket.bails = allBails.Where(body => Mathf.Abs(body.position.z - collider.transform.position.z) < .2f).ToArray();
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, newPath);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Physics test created", newPath + "\nPress Play to test pace or spin.", "OK");
    }
}