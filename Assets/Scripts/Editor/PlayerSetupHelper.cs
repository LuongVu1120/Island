using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;

/// <summary>
/// Helper script to automatically setup Player GameObject with all required components
/// </summary>
public class PlayerSetupHelper : EditorWindow
{
    [MenuItem("Game/Setup Player")]
    public static void SetupPlayer()
    {
        // Check if Player already exists
        GameObject existingPlayer = GameObject.Find("Player");
        if (existingPlayer != null)
        {
            if (EditorUtility.DisplayDialog("Player Exists", 
                "Player GameObject already exists. Do you want to replace it?", 
                "Yes", "No"))
            {
                DestroyImmediate(existingPlayer);
            }
            else
            {
                return;
            }
        }

        // Create Player GameObject
        GameObject player = new GameObject("Player");
        
        // Add Transform (automatically added)
        player.transform.position = new Vector3(0, 2, 0); // Start above ground

        // Add Rigidbody2D (Isometric: không cần gravity)
        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // Isometric không cần gravity
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.bodyType = RigidbodyType2D.Dynamic;

        // Add Collider2D (CapsuleCollider2D)
        CapsuleCollider2D collider = player.AddComponent<CapsuleCollider2D>();
        collider.size = new Vector2(0.5f, 2f);
        collider.offset = new Vector2(0, 1f);

        // Add PlayerInput
        PlayerInput playerInput = player.AddComponent<PlayerInput>();
        
        // Try to find InputSystem_Actions asset
        InputActionAsset inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
            "Assets/InputSystem_Actions.inputactions");
        
        if (inputActions != null)
        {
            playerInput.actions = inputActions;
            playerInput.defaultActionMap = "Player";
            playerInput.defaultControlScheme = "Keyboard&Mouse";
            // Behavior được set tự động dựa trên cách script sử dụng Input Actions
            // Không cần set trực tiếp trong code
        }
        else
        {
            Debug.LogWarning("Could not find InputSystem_Actions.inputactions. Please assign it manually in PlayerInput component.");
        }

        // Create GroundCheck child object first (before adding PlayerController)
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform);
        groundCheck.transform.localPosition = new Vector3(0, -0.5f, 0);

        // Create Ground layer if it doesn't exist
        CreateLayerIfNotExists("Ground");
        int groundLayerIndex = LayerMask.NameToLayer("Ground");
        LayerMask groundLayerMask = groundLayerIndex != -1 ? (1 << groundLayerIndex) : 0;

        // Add PlayerController
        PlayerController controller = player.AddComponent<PlayerController>();

        // Set groundCheck and groundLayer using SerializedObject (works with SerializeField)
        SerializedObject serializedController = new SerializedObject(controller);
        serializedController.FindProperty("groundCheck").objectReferenceValue = groundCheck.transform;
        serializedController.FindProperty("groundLayer").intValue = groundLayerMask.value;
        serializedController.ApplyModifiedProperties();

        // Add Player tag
        if (!player.CompareTag("Player"))
        {
            // Try to set tag
            try
            {
                player.tag = "Player";
            }
            catch
            {
                Debug.LogWarning("Player tag not found. Please create 'Player' tag in Tags & Layers.");
            }
        }

        // Create a simple ground plane for testing
        CreateTestGround();

        // Setup Isometric Camera
        SetupIsometricCamera(player.transform);

        // Select the created Player
        Selection.activeGameObject = player;
        EditorGUIUtility.PingObject(player);

        Debug.Log("Player setup complete! Isometric camera has been configured.");
    }

    private static void SetupIsometricCamera(Transform playerTarget)
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            // Tạo camera mới nếu chưa có
            GameObject cameraObj = new GameObject("Main Camera");
            mainCam = cameraObj.AddComponent<Camera>();
            cameraObj.tag = "MainCamera";
        }

        // Add IsometricCameraController
        IsometricCameraController isoCam = mainCam.GetComponent<IsometricCameraController>();
        if (isoCam == null)
        {
            isoCam = mainCam.gameObject.AddComponent<IsometricCameraController>();
        }

        // Setup camera settings
        mainCam.orthographic = true;
        mainCam.orthographicSize = 5f;
        mainCam.transform.position = playerTarget.position + new Vector3(0, 10, -10);
        mainCam.transform.rotation = Quaternion.Euler(30, 45, 0);

        // Set target
        SerializedObject serializedCam = new SerializedObject(isoCam);
        serializedCam.FindProperty("target").objectReferenceValue = playerTarget;
        serializedCam.FindProperty("offset").vector3Value = new Vector3(0, 10, -10);
        serializedCam.FindProperty("rotationX").floatValue = 30f;
        serializedCam.FindProperty("rotationY").floatValue = 45f;
        serializedCam.ApplyModifiedProperties();

        Debug.Log("Isometric camera setup complete!");
    }

    private static void CreateLayerIfNotExists(string layerName)
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");

        // Check if layer already exists
        for (int i = 8; i < 32; i++)
        {
            SerializedProperty layerSP = layers.GetArrayElementAtIndex(i);
            if (layerSP.stringValue == layerName)
            {
                return; // Layer already exists
            }
        }

        // Find empty layer slot
        for (int i = 8; i < 32; i++)
        {
            SerializedProperty layerSP = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(layerSP.stringValue))
            {
                layerSP.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                Debug.Log($"Created layer: {layerName}");
                return;
            }
        }

        Debug.LogWarning($"Could not create layer {layerName}. All layer slots are full.");
    }

    private static void CreateTestGround()
    {
        // Check if ground already exists
        if (GameObject.Find("Ground") != null)
        {
            return;
        }

        // Create Ground GameObject
        GameObject ground = new GameObject("Ground");
        ground.transform.position = Vector3.zero;
        ground.layer = LayerMask.NameToLayer("Ground");

        // Add SpriteRenderer with a simple colored sprite
        SpriteRenderer sr = ground.AddComponent<SpriteRenderer>();
        
        // Create a simple white texture for the ground
        Texture2D texture = new Texture2D(100, 10);
        Color[] colors = new Color[100 * 10];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.green; // Green ground
        }
        texture.SetPixels(colors);
        texture.Apply();

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 100, 10), new Vector2(0.5f, 0.5f), 1f);
        sr.sprite = sprite;
        sr.sortingOrder = -1; // Behind player

        // Add BoxCollider2D
        BoxCollider2D collider = ground.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(100, 10);

        Debug.Log("Test Ground created. You can replace it with your own ground later.");
    }
}
