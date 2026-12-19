using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CaravanSceneAuthoring
{
    public const string ScenePath = "Assets/_TheCaravan/Scenes/DayOne.unity";

    [MenuItem("The Caravan/Validate campaign")]
    public static void ValidateMenu() => Debug.Log(ValidateCampaign());

    public static string ValidateCampaign()
    {
        var scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded) throw new InvalidOperationException("Open the DayOne scene before checking its artwork.");
        var game = scene.GetRootGameObjects().Select(x => x.GetComponent<CaravanGame>()).FirstOrDefault(x => x);
        if (!game) throw new InvalidOperationException("DayOne is missing its CaravanGame component.");
        var items = new SerializedObject(game).FindProperty("artwork");
        var names = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < items.arraySize; i++)
        {
            var texture = items.GetArrayElementAtIndex(i).FindPropertyRelative("texture").objectReferenceValue;
            if (!texture) throw new InvalidDataException("Missing artwork at scene slot " + i);
            if (!names.Add(texture.name)) throw new InvalidDataException("Duplicate artwork key " + texture.name);
        }
        var campaign = CaravanContent.Load(names.Contains);
        return $"Campaign valid. {names.Count} art bindings, {campaign.Registry.Characters.Count} characters, " +
            $"{campaign.Registry.Profiles.Count} profiles, {campaign.RegularOrders.Count} regular orders, " +
            $"{campaign.FirstDay.customers.Length} scheduled opening day visits.";
    }

    [MenuItem("The Caravan/Create or refresh Day One scene")]
    public static void BuildScene()
    {
        var scene = SceneManager.GetSceneByPath(ScenePath);
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i).isDirty)
                throw new InvalidOperationException("Save open scene edits before rebuilding Day One.");
        }
        if (!scene.IsValid())
        {
            scene = File.Exists(ScenePath) ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }
        SceneManager.SetActiveScene(scene);
        var game = scene.GetRootGameObjects().Select(x => x.GetComponent<CaravanGame>()).FirstOrDefault(x => x);
        if (!game)
        {
            var camera = new GameObject("Stage camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.095f,.065f,.125f);
            camera.orthographic = true;
            camera.transform.position = new Vector3(0,0,-10);
            game = new GameObject("The Caravan", typeof(CaravanGame)).GetComponent<CaravanGame>();
        }
        var serialized = new SerializedObject(game);
        var items = serialized.FindProperty("artwork");
        var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_TheCaravan/Art" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => AssetImporter.GetAtPath(path) is TextureImporter)
            .OrderBy(path => path, StringComparer.Ordinal).ToArray();
        items.arraySize = paths.Length;
        for (int i = 0; i < paths.Length; i++)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(paths[i]);
            var slices = AssetDatabase.LoadAllAssetsAtPath(paths[i]).OfType<Sprite>().ToArray();
            Rect bounds = new Rect(0,0,1,1);
            if (slices.Length > 0)
                bounds = Rect.MinMaxRect(slices.Min(s=>s.rect.xMin)/texture.width,slices.Min(s=>s.rect.yMin)/texture.height,
                    slices.Max(s=>s.rect.xMax)/texture.width,slices.Max(s=>s.rect.yMax)/texture.height);
            var item = items.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("texture").objectReferenceValue = texture;
            item.FindPropertyRelative("visible").rectValue = bounds;
        }
        serialized.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        var others = EditorBuildSettings.scenes.Where(s => s.path != ScenePath)
            .Select(s => new EditorBuildSettingsScene(s.path, s.path != "Assets/Scenes/SampleScene.unity" && s.enabled));
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath,true) }.Concat(others).ToArray();
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }
}
