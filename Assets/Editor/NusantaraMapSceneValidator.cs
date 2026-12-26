#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only validation for the 18 map scenes listed by MapCatalog.
/// This tool reports missing assets; it does not create or modify scenes.
/// </summary>
public static class NusantaraMapSceneValidator
{
    [MenuItem("NusantaraFPS/Validate Map Scenes")]
    public static void ValidateMapScenes()
    {
        string[] catalogGuids = AssetDatabase.FindAssets("t:MapCatalog");
        MapCatalog catalog;
        if (catalogGuids.Length == 0)
        {
            // MapCatalog.cs supplies a default catalog when no serialized asset exists.
            catalog = ScriptableObject.CreateInstance<MapCatalog>();
            Debug.LogWarning("NusantaraFPS: asset MapCatalog belum dibuat. Validator memakai katalog bawaan dari MapCatalog.cs.");
        }
        else
        {
            if (catalogGuids.Length > 1)
                Debug.LogWarning("NusantaraFPS: ditemukan lebih dari satu asset MapCatalog; validator memakai asset pertama.");

            string catalogPath = AssetDatabase.GUIDToAssetPath(catalogGuids[0]);
            catalog = AssetDatabase.LoadAssetAtPath<MapCatalog>(catalogPath);
        }
        if (catalog == null || catalog.maps == null || catalog.maps.Length == 0)
        {
            ReportFailure("MapCatalog gagal dimuat atau daftar maps kosong.");
            return;
        }

        HashSet<string> ids = new HashSet<string>();
        HashSet<string> enabledBuildScenes = new HashSet<string>();
        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (buildScene != null && buildScene.enabled)
                enabledBuildScenes.Add(buildScene.path);
        }

        int validCount = 0;
        int missingSceneCount = 0;
        int missingBuildSettingCount = 0;
        int invalidEntryCount = 0;

        foreach (MapEntry entry in catalog.maps)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.id))
            {
                invalidEntryCount++;
                Debug.LogError("NusantaraFPS Map Validator: entri null atau ID kosong.");
                continue;
            }

            if (!ids.Add(entry.id))
            {
                invalidEntryCount++;
                Debug.LogError("NusantaraFPS Map Validator: ID duplikat: " + entry.id);
                continue;
            }

            string scenePath = "Assets/Scenes/Map_" + entry.id + ".unity";
            bool sceneExists = File.Exists(scenePath);
            bool inBuildSettings = enabledBuildScenes.Contains(scenePath);

            if (!sceneExists)
            {
                missingSceneCount++;
                Debug.LogWarning("NusantaraFPS Map Validator: scene belum ada: " + scenePath);
            }
            if (!inBuildSettings)
            {
                missingBuildSettingCount++;
                Debug.LogWarning("NusantaraFPS Map Validator: scene belum aktif di Build Settings: " + scenePath);
            }

            if (sceneExists && inBuildSettings)
                validCount++;
        }

        const int expectedCatalogCount = 18;
        if (catalog.maps.Length != expectedCatalogCount)
            Debug.LogWarning("NusantaraFPS Map Validator: jumlah entri katalog " + catalog.maps.Length +
                ", sedangkan target desain adalah " + expectedCatalogCount + ".");

        string summary =
            "Katalog diperiksa: " + catalog.maps.Length + " (target desain: " + expectedCatalogCount + ")\n" +
            "Scene lengkap dan aktif di Build Settings: " + validCount + "\n" +
            "Scene belum ada: " + missingSceneCount + "\n" +
            "Belum aktif di Build Settings: " + missingBuildSettingCount + "\n" +
            "Entri/ID tidak valid atau duplikat: " + invalidEntryCount + "\n\n" +
            "Lihat Console untuk rincian. Validator hanya membaca; tidak membuat atau mengubah scene.";

        Debug.Log("NusantaraFPS Map Validator\n" + summary);
        EditorUtility.DisplayDialog("NusantaraFPS — Map Validation", summary, "OK");
    }

    private static void ReportFailure(string message)
    {
        Debug.LogError("NusantaraFPS Map Validator: " + message);
        EditorUtility.DisplayDialog("NusantaraFPS — Map Validation", message, "OK");
    }
}
#endif
