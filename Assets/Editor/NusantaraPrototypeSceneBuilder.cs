#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class NusantaraPrototypeSceneBuilder
{
    [MenuItem("NusantaraFPS/Build First Prototype Scene")]
    public static void BuildFirstScene()
    {
        const string folder = "Assets/Scenes";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject world = new GameObject("Prototype Village World");
        world.AddComponent<PrototypeVillageBuilder>();
        new GameObject("Match Manager").AddComponent<TeamDeathmatchManager>();
        new GameObject("Enemy Spawner").AddComponent<PrototypeEnemySpawner>();

        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.1f, -25f);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.35f;
        PlayerMobileController movement = player.AddComponent<PlayerMobileController>();
        player.AddComponent<PlayerHealth>();
        player.AddComponent<TeamIdentity>();
        PlayerWeapon weapon = player.AddComponent<PlayerWeapon>();
        MobileHUDBuilder hud = player.AddComponent<MobileHUDBuilder>();

        GameObject cameraObject = new GameObject("Player Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 0.55f, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        SerializedObject movementData = new SerializedObject(movement);
        movementData.FindProperty("cameraPivot").objectReferenceValue = cameraObject.transform;
        movementData.ApplyModifiedProperties();

        SerializedObject weaponData = new SerializedObject(weapon);
        weaponData.FindProperty("aimCamera").objectReferenceValue = camera;
        weaponData.ApplyModifiedProperties();

        SerializedObject hudData = new SerializedObject(hud);
        hudData.FindProperty("player").objectReferenceValue = movement;
        hudData.FindProperty("weapon").objectReferenceValue = weapon;
        hudData.ApplyModifiedProperties();

        GameObject lightObject = new GameObject("Sun");
        Light sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        GameObject target = GameObject.CreatePrimitive(PrimitiveType.Cube);
        target.name = "Practice Target";
        target.transform.position = new Vector3(0f, 1f, 12f);
        target.AddComponent<TargetHealth>();

        string path = folder + "/Prototype_DesaNusantara.unity";
        EditorSceneManager.SaveScene(scene, path);
        // Preserve existing scenes in Build Settings; only append this prototype if absent.
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool alreadyListed = false;
        foreach (EditorBuildSettingsScene buildScene in buildScenes)
        {
            if (buildScene != null && buildScene.path == path)
            {
                alreadyListed = true;
                break;
            }
        }

        if (!alreadyListed)
        {
            buildScenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
        }
        AssetDatabase.SaveAssets();
        Debug.Log("NusantaraFPS prototype scene created: " + path);
        EditorUtility.DisplayDialog("NusantaraFPS", "Scene prototipe berhasil dibuat. Buka Assets/Scenes/Prototype_DesaNusantara.unity. HUD sentuh dibuat otomatis; skor TDM dan bot latihan sudah dipasang; seluruh gameplay tetap perlu diuji.", "OK");
    }
}
#endif
