using UnityEngine;

/// <summary>
/// Camera controller for Isometric 2D view
/// Follows player with smooth movement and isometric angle
/// </summary>
public class IsometricCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target; // Player transform

    [Header("Camera Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0, 10, -10);
    [SerializeField] private float smoothSpeed = 0.125f;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = true;

    [Header("Isometric Angle")]
    [SerializeField] private float rotationX = 30f; // Góc nghiêng camera
    [SerializeField] private float rotationY = 45f; // Góc xoay camera (isometric)

    [Header("Bounds (Optional)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds = new Vector2(-50, -50);
    [SerializeField] private Vector2 maxBounds = new Vector2(50, 50);

    private Camera cam;
    private Vector3 velocity = Vector3.zero;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }

        // Setup camera cho isometric
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0);
        }
    }

    private void Start()
    {
        // Tự động tìm Player nếu chưa gán
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Tính toán vị trí mục tiêu
        Vector3 desiredPosition = target.position + offset;

        // Áp dụng bounds nếu được bật
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBounds.x, maxBounds.x);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBounds.y, maxBounds.y);
        }

        // Chỉ follow theo trục được chọn
        Vector3 currentPosition = transform.position;
        if (!followX) desiredPosition.x = currentPosition.x;
        if (!followY) desiredPosition.y = currentPosition.y;

        // Smooth follow
        Vector3 smoothedPosition = Vector3.SmoothDamp(
            currentPosition, 
            desiredPosition, 
            ref velocity, 
            smoothSpeed
        );

        transform.position = smoothedPosition;
    }

    /// <summary>
    /// Set target to follow
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    /// <summary>
    /// Set camera bounds
    /// </summary>
    public void SetBounds(Vector2 min, Vector2 max)
    {
        minBounds = min;
        maxBounds = max;
        useBounds = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (useBounds)
        {
            Gizmos.color = Color.yellow;
            Vector3 center = new Vector3(
                (minBounds.x + maxBounds.x) / 2,
                (minBounds.y + maxBounds.y) / 2,
                transform.position.z
            );
            Vector3 size = new Vector3(
                maxBounds.x - minBounds.x,
                maxBounds.y - minBounds.y,
                0
            );
            Gizmos.DrawWireCube(center, size);
        }
    }
}

