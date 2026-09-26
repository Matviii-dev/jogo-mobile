using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

/// <summary>
/// Responsible for moving the player automatically
/// and receiving input (touch, mouse, keyboard).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerBehaviour : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Input Actions (opcional: abordagem Pointer)")]
    [Tooltip("Input Action: PlayerInputActions/PointerPress")]
    public InputActionReference pointerPress;

    [Tooltip("Input Action: PlayerInputActions/PointerPosition")]
    public InputActionReference pointerPosition;

    [Header("Movement")]
    [Tooltip("How fast the ball moves left/right")]
    public float dodgeSpeed = 5;

    [Tooltip("How fast the ball moves forwards automatically")]
    [Range(0, 10)]
    public float rollSpeed = 5;

    private float horizontalSpeed;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        TouchSimulation.Enable();    // Editor: mouse/caneta -> toque simulado

        if (pointerPress != null) pointerPress.action.Enable();
        if (pointerPosition != null) pointerPosition.action.Enable();
    }

    void OnDisable()
    {
        if (pointerPress != null) pointerPress.action.Disable();
        if (pointerPosition != null) pointerPosition.action.Disable();

        TouchSimulation.Disable();
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        // LEITURA do input sempre no Update (Enhanced Touch é polling)
        horizontalSpeed = 0f;

        // 1) Toque real (mobile) — ou simulado no Editor via TouchSimulation
        if (Touch.activeTouches.Count > 0)
        {
            horizontalSpeed = GetHorizontalMovementFromScreenPosition(
                Touch.activeTouches[0].screenPosition);
        }
        // 2) Abordagem PointerPress/PointerPosition (se as ações estiverem atribuídas)
        else if (pointerPress != null && pointerPress.action.IsPressed())
        {
            Vector2 pos = pointerPosition.action.ReadValue<Vector2>();
            horizontalSpeed = GetHorizontalMovementFromScreenPosition(pos);
        }
        // 3) Mouse direto no Editor
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            horizontalSpeed = GetHorizontalMovementFromScreenPosition(
                Mouse.current.position.ReadValue());
        }
        // 4) Teclado como alternativa didática/debug
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontalSpeed = -dodgeSpeed;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontalSpeed = dodgeSpeed;
        }
    }

    /// <summary>
    /// FixedUpdate is a prime place to put physics
    /// calculations happening over a period of time.
    /// </summary>
    void FixedUpdate()
    {
        // FÍSICA sempre no FixedUpdate
        rb.AddForce(horizontalSpeed, 0, rollSpeed);
    }

    /// <summary>
    /// Converts a screen-space position (pixels) into a lateral speed,
    /// using viewport space: x < 0.5 = left, x >= 0.5 = right.
    /// </summary>
    float GetHorizontalMovementFromScreenPosition(Vector2 screenPosition)
    {
        Vector3 viewPos = Camera.main.ScreenToViewportPoint(screenPosition);

        if (viewPos.x < 0.5f)
        {
            return -dodgeSpeed;
        }
        return dodgeSpeed;
    }
}