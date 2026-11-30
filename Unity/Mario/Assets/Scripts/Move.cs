
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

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

    private Rigidbody rb;
    private Vector3 movement;

    public override void OnNetworkSpawn()
    {
        rb = GetComponent<Rigidbody>();

        // Chỉ Mario của chủ sở hữu mới điều khiển Rigidbody
        rb.isKinematic = !IsOwner;

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (IsOwner)
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        Running = false;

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

        // Chỉ cập nhật Animation của Mario mình sở hữu
        Running = movement.sqrMagnitude > 0.001f;

        if (animator != null)
        {
            animator.SetBool("Running", Running);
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
