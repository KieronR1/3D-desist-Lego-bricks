// Group 1 project setup tools (Editor only).
//
// AI-generated: written by Claude (Anthropic) on 7 Dec 2026 to help Group 1
// combine CW1 assets into one testable Unity project. It is a setup utility,
// not part of any member's assessed tutorial work. Referenced in Kieron's
// individual report and AI transcripts.
//
// This file lives in its own assembly (Group1.EditorTools.asmdef) on purpose:
// it still compiles before the Input System package is installed, even while
// FirstPersonController.cs shows errors.
//
// Menu: Group 1 > 1. Install Input System
//       Group 1 > 2. Build Test Level

using System;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Group1ProjectSetup
{
    const string SamModels = "Assets/Group1_Sam_Zahidi/Models/";
    const string JoshFigure = "Assets/Group1_Josh_Regua/LegoFigure/Untitled Model.dae";
    const string ScenePath = "Assets/Scenes/Group1_TestLevel.unity";

    static AddRequest addRequest;

    // ---------- Step 1: Input System ----------

    [MenuItem("Group 1/1. Install Input System")]
    static void InstallInputSystem()
    {
        addRequest = Client.Add("com.unity.inputsystem");
        EditorApplication.update += WaitForInstall;
        Debug.Log("[Group1] Installing Input System package...");
    }

    static void WaitForInstall()
    {
        if (!addRequest.IsCompleted) return;
        EditorApplication.update -= WaitForInstall;

        if (addRequest.Status == StatusCode.Success)
            Debug.Log("[Group1] Input System installed. If Unity asks to enable the new input backends, click Yes and let it restart.");
        else
            Debug.LogError("[Group1] Input System install failed: " + addRequest.Error.message);
    }

    // ---------- Step 2: Test level ----------

    [MenuItem("Group 1/2. Build Test Level")]
    static void BuildTestLevel()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // The default scene has a camera; the player brings its own.
        foreach (Camera cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            UnityEngine.Object.DestroyImmediate(cam.gameObject);

        BuildRoom();
        BuildPlayer();
        PlaceProps();
        PlaceJoshFigure();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuild(ScenePath);
        Debug.Log("[Group1] Test level saved to " + ScenePath + ". Press Play: WASD move, Shift sprint, Space jump, Esc frees the mouse.");
    }

    static void BuildRoom()
    {
        GameObject room = new GameObject("Room");

        MakeBlock("Floor", room.transform, new Vector3(0, -0.5f, 0), new Vector3(40, 1, 40));
        MakeBlock("Wall_North", room.transform, new Vector3(0, 3, 20), new Vector3(40, 6, 1));
        MakeBlock("Wall_South", room.transform, new Vector3(0, 3, -20), new Vector3(40, 6, 1));
        MakeBlock("Wall_East", room.transform, new Vector3(20, 3, 0), new Vector3(1, 6, 40));
        MakeBlock("Wall_West", room.transform, new Vector3(-20, 3, 0), new Vector3(1, 6, 40));
    }

    static void MakeBlock(string name, Transform parent, Vector3 position, Vector3 scale)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.SetParent(parent);
        block.transform.position = position;
        block.transform.localScale = scale;
        block.isStatic = true;
    }

    static void BuildPlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0, 1, -12);

        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.4f;
        controller.center = Vector3.zero;

        GameObject camObject = new GameObject("PlayerCamera");
        camObject.tag = "MainCamera";
        camObject.transform.SetParent(player.transform);
        camObject.transform.localPosition = new Vector3(0, 0.6f, 0);
        camObject.AddComponent<Camera>();
        camObject.AddComponent<AudioListener>();

        // Added by name so this tool compiles even if the controller script has errors.
        Type controllerType = FindType("FirstPersonController");
        if (controllerType != null)
            player.AddComponent(controllerType);
        else
            Debug.LogWarning("[Group1] FirstPersonController not found. Run 'Group 1 > 1. Install Input System' first, then build the level again.");
    }

    static void PlaceProps()
    {
        // file, size of its largest side in metres, has physics
        var props = new (string file, float size, bool physics)[]
        {
            ("WeightedCube.fbx", 1.0f, true),
            ("LaserCube.fbx", 1.0f, true),
            ("ButtonPlate.fbx", 1.5f, false),
            ("SmallButton.fbx", 1.0f, false),
            ("CubeDispenser.fbx", 3.0f, false),
            ("LaserReceiver.fbx", 1.5f, false),
            ("PoweredDoor.fbx", 3.0f, false),
            ("CactusCharacter.fbx", 1.8f, false),
        };

        GameObject parent = new GameObject("Props (Sam)");
        float x = -14f;

        foreach (var prop in props)
        {
            GameObject instance = Spawn(SamModels + prop.file, parent.transform, new Vector3(x, 0, 0), prop.size);
            if (instance != null && prop.physics)
            {
                Rigidbody body = instance.AddComponent<Rigidbody>();
                body.mass = 10f;
            }
            x += 4f;
        }
    }

    static void PlaceJoshFigure()
    {
        GameObject parent = new GameObject("Lego Figures (Josh)");
        Spawn(JoshFigure, parent.transform, new Vector3(0, 0, 6), 1.2f);
    }

    // Instantiates a model, scales its largest side to targetSize, stands it on the floor
    // and fits one BoxCollider around it.
    static GameObject Spawn(string assetPath, Transform parent, Vector3 position, float targetSize)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (asset == null)
        {
            Debug.LogWarning("[Group1] Could not load " + assetPath);
            return null;
        }

        // An unrotated wrapper holds the model, so the collider lines up even if
        // the imported model has a rotation on it (common with Blender exports).
        GameObject wrapper = new GameObject(asset.name);
        wrapper.transform.SetParent(parent);
        wrapper.transform.position = position;

        GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(asset, wrapper.transform);
        model.transform.localPosition = Vector3.zero;

        float largest = 0f;
        if (TryGetBounds(wrapper, out Bounds bounds))
            largest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        if (largest <= 0.0001f)
            return wrapper;

        float scale = targetSize / largest;
        wrapper.transform.localScale = Vector3.one * scale;

        TryGetBounds(wrapper, out bounds);
        model.transform.position += new Vector3(position.x - bounds.center.x, -bounds.min.y, position.z - bounds.center.z);

        TryGetBounds(wrapper, out bounds);
        BoxCollider box = wrapper.AddComponent<BoxCollider>();
        box.center = wrapper.transform.InverseTransformPoint(bounds.center);
        box.size = bounds.size / scale;

        return wrapper;
    }

    static bool TryGetBounds(GameObject go, out Bounds bounds)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        bounds = new Bounds(go.transform.position, Vector3.zero);
        if (renderers.Length == 0) return false;

        bounds = renderers[0].bounds;
        foreach (Renderer r in renderers.Skip(1))
            bounds.Encapsulate(r.bounds);
        return true;
    }

    static Type FindType(string typeName)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .Select(a => a.GetType(typeName))
            .FirstOrDefault(t => t != null);
    }

    static void AddSceneToBuild(string path)
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        if (scenes.Any(s => s.path == path)) return;
        scenes.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
