
using UnityEngine;

public class MountainsFollowPlayerZ : MonoBehaviour
{
    [Header("Mountain Objects")]
    public Transform[] mountains;

    [Header("Follow Settings")]
    public float zMultiplier = 1f;

    private Vector3[] initialPositions;

    private Transform player;
    private float initialPlayerZ;

    private bool initialized = false;

    private void Start()
    {
        // Nếu chưa gán danh sách, tự lấy các object con trực tiếp
        if (mountains == null || mountains.Length == 0)
        {
            mountains = new Transform[transform.childCount];

            for (int i = 0; i < transform.childCount; i++)
            {
                mountains[i] = transform.GetChild(i);
            }
        }

        // Lưu vị trí ban đầu của từng ngọn núi
        initialPositions = new Vector3[mountains.Length];

        for (int i = 0; i < mountains.Length; i++)
        {
            if (mountains[i] != null)
            {
                initialPositions[i] = mountains[i].position;
            }
        }

        Debug.Log("Da tim thay " + mountains.Length + " Mountain.");
    }

    private void LateUpdate()
    {
        // Tìm Mario của Client hiện tại
        if (player == null)
        {
            FindLocalPlayer();
            return;
        }

        if (!initialized)
            return;

        // Tính quãng đường Mario đã di chuyển trên trục Z
        float zOffset =
            (player.position.z - initialPlayerZ) * zMultiplier;

        // Cập nhật tất cả Mountain
        for (int i = 0; i < mountains.Length; i++)
        {
            if (mountains[i] == null)
                continue;

            Vector3 newPosition = initialPositions[i];

            newPosition.z += zOffset;

            mountains[i].position = newPosition;
        }
    }

    private void FindLocalPlayer()
    {
        Move[] players = FindObjectsByType<Move>(
            FindObjectsSortMode.None
        );

        foreach (Move p in players)
        {
            if (p != null && p.IsSpawned && p.IsOwner)
            {
                player = p.transform;

                // Lưu vị trí ban đầu của Mario
                initialPlayerZ = player.position.z;

                initialized = true;

                Debug.Log(
                    "Mountain Manager theo Player ID: " +
                    p.OwnerClientId
                );

                return;
            }
        }
    }
}
