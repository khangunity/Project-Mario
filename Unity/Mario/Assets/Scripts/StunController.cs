
using System.Collections;
using UnityEngine;

using Unity.Netcode;
using Unity.Netcode.Components;

public class StunController : NetworkBehaviour
{
    [Header("Stun Animation")]
    public NetworkAnimator networkAnimator;

    public string stunTrigger = "Stun";

    [Header("Stun Settings")]
    public float stunDuration = 0.9f;

    private bool isStunned;

    private Coroutine stunCoroutine;

    public bool IsStunned => isStunned;

    public override void OnNetworkSpawn()
    {
        if (networkAnimator == null)
        {
            networkAnimator = GetComponent<NetworkAnimator>();
        }

        isStunned = false;
    }

    // Chỉ Server được áp dụng Stun
    public void ApplyStunFromServer()
    {
        if (!IsServer)
            return;

        // Server kích hoạt animation Stun
        if (networkAnimator != null)
        {
            networkAnimator.SetTrigger(stunTrigger);
        }
        else
        {
            Debug.LogWarning(
                "Không tìm thấy NetworkAnimator!"
            );
        }

        // Đồng bộ trạng thái Stun đến tất cả Client
        SetStunnedClientRpc();
    }

    [ClientRpc]
    private void SetStunnedClientRpc()
    {
        isStunned = true;

        // Gia hạn thời gian nếu bị Stun thêm lần nữa
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
        }

        stunCoroutine = StartCoroutine(EndStun());
    }

    private IEnumerator EndStun()
    {
        yield return new WaitForSeconds(stunDuration);

        isStunned = false;

        stunCoroutine = null;
    }
}
