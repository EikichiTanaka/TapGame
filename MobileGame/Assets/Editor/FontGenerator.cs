using UnityEngine;
using UnityEditor;
using TMPro;

[InitializeOnLoad]
public class FontGenerator
{
    private static string ttfPath = "Assets/Fonts/RocknRollOne-Regular.ttf";
    private static string assetPath = "Assets/Fonts/RocknRollOne-Regular SDF.asset";

    static FontGenerator()
    {
        EditorApplication.delayCall += Generate;
    }

    static void Generate()
    {
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null) return;

        Font font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (font == null) return;

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(font);
        if (fontAsset != null)
        {
            fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            AssetDatabase.CreateAsset(fontAsset, assetPath);

            if (fontAsset.material != null)
            {
                fontAsset.material.name = font.name + " Atlas Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }

            if (fontAsset.atlasTexture != null)
            {
                fontAsset.atlasTexture.name = font.name + " Atlas";
                AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Generated TMP_FontAsset for RocknRoll One!");
        }
    }

    [MenuItem("Tools/Apply RocknRoll Font to Project")]
    public static void ApplyToProject()
    {
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (fontAsset == null)
        {
            Debug.LogError("Font asset not found! Please wait for it to generate.");
            return;
        }

        int count = 0;

        // プレハブへの適用
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        foreach(string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            TextMeshProUGUI[] texts = prefab.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach(var t in texts)
            {
                t.font = fontAsset;
                EditorUtility.SetDirty(prefab);
                count++;
            }
        }

        // すべてのシーンへの適用
        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene");
        UnityEngine.SceneManagement.Scene currentActiveScene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        string currentScenePath = currentActiveScene.path;
        if (currentActiveScene.isDirty) UnityEditor.SceneManagement.EditorSceneManager.SaveScene(currentActiveScene);

        foreach(string guid in sceneGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            UnityEngine.SceneManagement.Scene openedScene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path);
            TextMeshProUGUI[] texts = Object.FindObjectsOfType<TextMeshProUGUI>(true);
            bool modified = false;
            foreach(var t in texts)
            {
                t.font = fontAsset;
                EditorUtility.SetDirty(t);
                modified = true;
                count++;
            }
            if (modified) UnityEditor.SceneManagement.EditorSceneManager.SaveScene(openedScene);
        }

        // 元のシーンに戻す
        if (!string.IsNullOrEmpty(currentScenePath))
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(currentScenePath);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Applied RocknRoll One font to {count} TextMeshPro objects across all scenes and prefabs.");
    }
}
