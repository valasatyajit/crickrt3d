// Optional Unity Editor helper for the three separately imported stadium GLBs.
// Place this file in an Assets/.../Editor folder. No runtime script is added.
// The helper has not been run in a Unity Editor in this delivery environment.
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class CricketStadiumAssembler : EditorWindow
{
    [SerializeField] private GameObject lod0;
    [SerializeField] private GameObject lod1;
    [SerializeField] private GameObject lod2;

    [MenuItem("Tools/Cricket Stadium/Assemble 12 Sections")]
    private static void Open()
    {
        GetWindow<CricketStadiumAssembler>("Cricket Stadium");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Imported GLB prefab assets", EditorStyles.boldLabel);
        lod0 = (GameObject)EditorGUILayout.ObjectField("LOD0", lod0, typeof(GameObject), false);
        lod1 = (GameObject)EditorGUILayout.ObjectField("LOD1", lod1, typeof(GameObject), false);
        lod2 = (GameObject)EditorGUILayout.ObjectField("LOD2", lod2, typeof(GameObject), false);
        EditorGUILayout.HelpBox(
            "Creates a new 12-section bowl at the world origin. " +
            "It leaves existing scene objects and the separate field unchanged. " +
            "LOD switches are initial suggestions; tune and test on your target devices.",
            MessageType.Info);
        using (new EditorGUI.DisabledScope(lod0 == null || lod1 == null || lod2 == null || EditorApplication.isPlayingOrWillChangePlaymode))
        {
            if (GUILayout.Button("Create stadium and LOD groups")) Assemble();
        }
    }

    private void Assemble()
    {
        GameObject[] assets = { lod0, lod1, lod2 };
        if (lod0 == lod1 || lod0 == lod2 || lod1 == lod2)
        {
            EditorUtility.DisplayDialog("Choose distinct models", "Assign the LOD0, LOD1 and LOD2 imported assets in order.", "OK");
            return;
        }
        foreach (GameObject asset in assets)
        {
            if (!EditorUtility.IsPersistent(asset) || asset.GetComponentsInChildren<Renderer>(true).Length == 0)
            {
                EditorUtility.DisplayDialog("Invalid imported asset", "Choose imported GLB prefab assets containing mesh renderers, not scene instances.", "OK");
                return;
            }
        }

        GameObject bowl = null;
        try
        {
            bowl = new GameObject("Cricket_Stadium_12_Sections");
            Undo.RegisterCreatedObjectUndo(bowl, "Create cricket stadium");
            float[] screenHeights = { 0.55f, 0.16f, 0.01f };
            for (int i = 0; i < 12; ++i)
            {
                GameObject section = new GameObject("Section_" + i.ToString("00"));
                section.transform.SetParent(bowl.transform, false);
                section.transform.localPosition = Vector3.zero;
                section.transform.localRotation = Quaternion.Euler(0f, 30f * i, 0f);
                section.transform.localScale = Vector3.one;

                LOD[] levels = new LOD[3];
                for (int level = 0; level < assets.Length; ++level)
                {
                    GameObject instance = PrefabUtility.InstantiatePrefab(assets[level], section.transform) as GameObject;
                    if (instance == null)
                        throw new InvalidOperationException("Unity could not instantiate " + assets[level].name + " as a prefab.");
                    instance.name = "LOD" + level + "_" + assets[level].name;
                    // Preserve any transform stored by the chosen GLB importer.
                    instance.transform.localPosition = assets[level].transform.localPosition;
                    instance.transform.localRotation = assets[level].transform.localRotation;
                    instance.transform.localScale = assets[level].transform.localScale;
                    Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
                    if (renderers.Length == 0)
                        throw new InvalidOperationException("No renderers found in " + assets[level].name);
                    levels[level] = new LOD(screenHeights[level], renderers);
                }
                LODGroup group = section.AddComponent<LODGroup>();
                group.fadeMode = LODFadeMode.None;
                group.SetLODs(levels);
                group.RecalculateBounds();
            }
            EditorSceneManager.MarkSceneDirty(bowl.scene);
            Selection.activeGameObject = bowl;
            Debug.Log("Created 12 centered stadium sections. Align the separate field to the same origin and profile LODs on target hardware.");
        }
        catch (Exception ex)
        {
            if (bowl != null) DestroyImmediate(bowl);
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("Stadium assembly stopped", ex.Message, "OK");
        }
    }
}
