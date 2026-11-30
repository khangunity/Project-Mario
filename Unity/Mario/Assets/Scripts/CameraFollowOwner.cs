
using UnityEngine;

public class CameraFollowOwner : MonoBehaviour
{
    [Header("Camera Target")]
    public Vector3 offset = new Vector3(0f, 6f, -8f);
    public Vector3 lookOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Camera Smooth")]
    public float positionSmooth = 0.12f;
    public float rotationSpeed = 8f;

    private Transform target;
    private Vector3 velocity;

    private void LateUpdate()
    {
        // Tìm Mario thuộc quyền sở hữu của Client hiện tại
        if (target == null)
        {
            FindLocalPlayer();
        }

        if (target == null)
            return;

        // Vị trí camera mong muốn
        Vector3 targetPosition = target.position + offset;

        // Di chuyển camera mượt mà
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            positionSmooth
        );

        // Camera nhìn về phía Mario
        Vector3 lookPosition = target.position + lookOffset;

        Quaternion targetRotation = Quaternion.LookRotation(
            lookPosition - transform.position
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void FindLocalPlayer()
    {
        Move[] players = FindObjectsByType<Move>(
            FindObjectsSortMode.None
        );

        foreach (Move player in players)
        {
            if (player != null &&
                player.IsSpawned &&
                player.IsOwner)
            {
                target = player.transform;

                Debug.Log(
                    "Camera dang theo Mario cua Client: " +
                    player.OwnerClientId
                );

                return;
            }
        }
    }
}
