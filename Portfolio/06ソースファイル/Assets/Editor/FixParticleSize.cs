using UnityEditor;
using UnityEngine;

public class FixParticleSize
{
    [MenuItem("Tools/Fix Particle Size")]
    public static void Fix()
    {
        string path = "Assets/Prefabs/TapEffectPrefab.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab != null)
        {
            ParticleSystem ps = prefab.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startSize = new ParticleSystem.MinMaxCurve(3f, 8f);
                EditorUtility.SetDirty(prefab);
                AssetDatabase.SaveAssets();
                Debug.Log("Particle size fixed successfully.");
            }
        }
        else
        {
            Debug.LogError("TapEffectPrefab not found.");
        }
    }
}
