
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;
using UnityEngine.VFX;

[RequireComponent(typeof(Rigidbody))]
public class Move : NetworkBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("Camera")]
    public Transform cameraTransform;

    [Header("Animation")]
    public Animator animator;
    public bool Running;

    [Header("VFX Smoke")]
    public VisualEffect smokeVFX;

    private Rigidbody rb;
    private Vector3 movement;

    // Lưu trạng thái chạy trước đó để tránh gửi Event liên tục
    private bool previousRunning = false;

    private StunController stunController;

    public override void OnNetworkSpawn()
    {
        stunController = GetComponent<StunController>();

        rb = GetComponent<Rigidbody>();

        // Chỉ Mario của chủ sở hữu mới điều khiển Rigidbody
        rb.isKinematic = !IsOwner;

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        // Tự tìm VFX nếu chưa được gán trong Inspector
        if (smokeVFX == null)
        {
            smokeVFX = GetComponentInChildren<VisualEffect>();
        }

        if (IsOwner)
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            // Ban đầu không sinh khói
            if (smokeVFX != null)
            {
                smokeVFX.SendEvent("StopSmoke");
            }
        }

        // Nếu đang bị Stun thì không cho di chuyển
        if (stunController != null && stunController.IsStunned)
        {
            movement = Vector3.zero;
            Running = false;

            if (animator != null)
            {
                animator.SetBool("Running", false);
            }

            return;
        }

        Running = false;
        previousRunning = false;
        movement = Vector3.zero;

        Debug.Log(
            "Mario Spawned | Owner ID: " + OwnerClientId +
            " | IsOwner: " + IsOwner
        );
    }

    void Update()
    {
        // Không cho người chơi điều khiển Mario của người khác
        if (!IsSpawned || !IsOwner)
            return;

        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed)
                input.y += 1;

            if (Keyboard.current.sKey.isPressed ||
                Keyboard.current.downArrowKey.isPressed)
                input.y -= 1;

            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
                input.x -= 1;

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
                input.x += 1;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        if (cameraTransform != null)
        {
            Vector3 forward = Vector3.ProjectOnPlane(
                cameraTransform.forward, Vector3.up
            ).normalized;

            Vector3 right = Vector3.ProjectOnPlane(
                cameraTransform.right, Vector3.up
            ).normalized;

            movement =
                (forward * input.y + right * input.x).normalized;
        }
        else
        {
            movement =
                new Vector3(input.x, 0, input.y).normalized;
        }

        // Cập nhật trạng thái chạy
        Running = movement.sqrMagnitude > 0.001f;

        // Cập nhật Animation
        if (animator != null)
        {
            animator.SetBool("Running", Running);
        }

        // Điều khiển VFX Smoke khi trạng thái chạy thay đổi
        if (Running != previousRunning)
        {
            if (smokeVFX != null)
            {
                if (Running)
                {
                    // Bắt đầu chạy: bắt đầu sinh khói
                    smokeVFX.SendEvent("StartSmoke");
                }
                else
                {
                    // Dừng chạy: ngừng sinh khói
                    smokeVFX.SendEvent("StopSmoke");
                }
            }

            previousRunning = Running;
        }
    }

    void FixedUpdate()
    {
        if (!IsSpawned || !IsOwner || rb == null)
            return;

        rb.MovePosition(
            rb.position +
            movement * moveSpeed * Time.fixedDeltaTime
        );

        if (movement.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(movement);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }
    }
}
