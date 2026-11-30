
using UnityEngine;

public class SunFollowPlayerZ : MonoBehaviour
{
    private Transform player;

    private Vector3 initialSunPosition;
    private float initialPlayerZ;

    private bool initialized = false;

    private void Start()
    {
        // Lưu vị trí ban đầu của mặt trời
        initialSunPosition = transform.position;
    }

    private void LateUpdate()
    {
        if (player == null)
        {
            FindLocalPlayer();
            return;
        }

        if (!initialized)
            return;

        // Tính quãng đường Mario đã di chuyển theo trục Z
        float playerZOffset = player.position.z - initialPlayerZ;

        // Giữ nguyên vị trí ban đầu, chỉ cộng thêm độ lệch Z
        transform.position = new Vector3(
            initialSunPosition.x,
            initialSunPosition.y,
            initialSunPosition.z + playerZOffset
        );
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

                // Lưu vị trí Z ban đầu của Mario
                initialPlayerZ = player.position.z;

                initialized = true;

                Debug.Log("Da ket noi Sun voi Mario!");

                return;
            }
        }
    }
}
