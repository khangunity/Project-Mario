
using System.Collections;
using UnityEngine;
using Unity.Netcode;

public class StunController : NetworkBehaviour
{
    [Header("Stun Animation")]
    public Animator animator;
    public string stunTrigger = "Stun";

    [Header("Stun Settings")]
    public float stunDuration = 0.9f;

    private bool isStunned;
    private Coroutine stunCoroutine;

    public bool IsStunned => isStunned;

    public override void OnNetworkSpawn()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>(true);
        }
    }

    // Chỉ Server được gọi hàm này
    public void ApplyStunFromServer()
    {
        if (!IsServer)
            return;

        PlayStunRpc();
    }

    // Server gửi sự kiện đến tất cả client
    [Rpc(SendTo.Everyone,
        InvokePermission = RpcInvokePermission.Server)]
    private void PlayStunRpc()
    {
        bool firstHit = !isStunned;

        isStunned = true;

        // Chỉ kích hoạt animation ở lần trúng đầu tiên
        if (firstHit && animator != null)
        {
            animator.ResetTrigger(stunTrigger);
            animator.SetTrigger(stunTrigger);
        }

        // Nếu bị trúng tiếp, gia hạn thời gian Stun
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
