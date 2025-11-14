using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player controller for 2D Isometric games - Handles 4-directional movement and interaction
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private bool enableJump = false; // Isometric thường không cần jump
    [SerializeField] private float jumpForce = 7f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Survival")]
    [SerializeField] private SurvivalStats stats = new SurvivalStats();

    [Header("Interaction")]
    [SerializeField] private float interactionRange = 1.5f;
    [SerializeField] private LayerMask interactionLayer;

    [Header("Input Actions")]
    [SerializeField] private string actionMapName = "Player";
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string sprintActionName = "Sprint";
    [SerializeField] private string jumpActionName = "Jump";
    [SerializeField] private string interactActionName = "Interact";

    // Components
    private Rigidbody2D rb;
    private PlayerInput playerInput;

    // Input actions
    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction jumpAction;
    private InputAction interactAction;

    // State
    private bool isGrounded;
    private Vector2 moveInput;

    public SurvivalStats Stats => stats;
    public bool IsMoving { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();

        // Isometric: không cần gravity nếu không có jump
        if (!enableJump)
        {
            rb.gravityScale = 0f;
        }
        else
        {
            rb.gravityScale = 2f;
        }
        
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        if (playerInput == null)
        {
            Debug.LogError("PlayerInput component not found. Please add PlayerInput to the Player.");
            enabled = false;
            return;
        }

        if (!string.IsNullOrEmpty(actionMapName))
        {
            playerInput.SwitchCurrentActionMap(actionMapName);
        }

        moveAction = playerInput.actions?[moveActionName];
        sprintAction = playerInput.actions?[sprintActionName];
        jumpAction = playerInput.actions?[jumpActionName];
        interactAction = playerInput.actions?[interactActionName];
    }

    private void OnEnable()
    {
        EnableInputActions(true);
    }

    private void Start()
    {
        stats.OnHealthLow += HandleHealthLow;
        stats.OnHungerLow += HandleHungerLow;
        stats.OnThirstLow += HandleThirstLow;
    }

    private void OnDisable()
    {
        EnableInputActions(false);
    }

    private void Update()
    {
        ReadInput();
        HandleInteraction();
        UpdateSurvivalStats();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void ReadInput()
    {
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }
        else
        {
            moveInput = Vector2.zero;
        }
    }

    /// <summary>
    /// Handle 4-directional movement for isometric view using Rigidbody2D
    /// </summary>
    private void HandleMovement()
    {
        if (enableJump)
        {
            CheckGrounded();
        }

        // Isometric: di chuyển 4 hướng (X và Y)
        Vector2 moveDirection = moveInput.normalized;
        float currentSpeed = moveSpeed * stats.GetStatModifier();

        bool isSprinting = sprintAction != null && sprintAction.IsPressed();
        if (isSprinting && stats.Fatigue > 20f)
        {
            currentSpeed *= sprintMultiplier;
            stats.Rest(-0.1f * Time.fixedDeltaTime);
        }

        // Di chuyển theo hướng input (4 hướng)
        rb.linearVelocity = moveDirection * currentSpeed;
        IsMoving = moveDirection.magnitude > 0.05f;

        // Xoay sprite theo hướng di chuyển (tùy chọn)
        if (IsMoving)
        {
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        // Jump (nếu được bật)
        if (enableJump && jumpAction != null && jumpAction.WasPressedThisFrame() && isGrounded && stats.Fatigue > 10f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            stats.Rest(-0.5f);
        }
    }

    private void HandleInteraction()
    {
        if (interactAction != null && interactAction.WasPressedThisFrame())
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        Vector2 origin = transform.position;
        // Isometric: tương tác theo hướng di chuyển hoặc hướng nhìn
        Vector2 direction = IsMoving ? moveInput.normalized : Vector2.right;

        // Kiểm tra tất cả các object trong phạm vi interaction
        Collider2D[] colliders = Physics2D.OverlapCircleAll(origin, interactionRange, interactionLayer);
        
        // Tìm object gần nhất
        IInteractable nearestInteractable = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D col in colliders)
        {
            IInteractable interactable = col.GetComponent<IInteractable>();
            if (interactable != null)
            {
                float distance = Vector2.Distance(origin, col.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestInteractable = interactable;
                }
            }
        }

        if (nearestInteractable != null)
        {
            nearestInteractable.Interact(this);
        }
    }

    private void UpdateSurvivalStats()
    {
        stats.Update(Time.deltaTime);
    }

    private void CheckGrounded()
    {
        if (groundCheck == null)
        {
            groundCheck = transform;
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void HandleHealthLow()
    {
        Debug.LogWarning("Player health is low!");
    }

    private void HandleHungerLow()
    {
        Debug.LogWarning("Player is hungry!");
    }

    private void HandleThirstLow()
    {
        Debug.LogWarning("Player is thirsty!");
    }

    private void OnDestroy()
    {
        stats.OnHealthLow -= HandleHealthLow;
        stats.OnHungerLow -= HandleHungerLow;
        stats.OnThirstLow -= HandleThirstLow;
    }

    private void EnableInputActions(bool enable)
    {
        if (moveAction != null)
        {
            if (enable) moveAction.Enable();
            else moveAction.Disable();
        }

        if (sprintAction != null)
        {
            if (enable) sprintAction.Enable();
            else sprintAction.Disable();
        }

        if (jumpAction != null)
        {
            if (enable) jumpAction.Enable();
            else jumpAction.Disable();
        }

        if (interactAction != null)
        {
            if (enable) interactAction.Enable();
            else interactAction.Disable();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

        Gizmos.color = Color.cyan;
        Vector3 direction = Vector2.right * (transform.localScale.x >= 0 ? 1 : -1);
        Gizmos.DrawLine(transform.position, transform.position + direction * interactionRange);
    }
}

/// <summary>
/// Interface for interactable objects
/// </summary>
public interface IInteractable
{
    void Interact(PlayerController player);
}
