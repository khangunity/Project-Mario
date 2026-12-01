
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;
using Unity.Netcode.Components;

public class AttackController : NetworkBehaviour
{
    [Header("Attack Animation")]
    public NetworkAnimator networkAnimator;
    public string attackTrigger = "Attack";

    [Header("Attack Hit Detection")]
    public Transform attackPoint;
    public float attackRadius = 0.65f;

    public float hitDelay = 0.2f;
    public float hitWindow = 0.15f;

    public float maxServerHitDistance = 2.5f;

    public LayerMask hittableLayers = ~0;

    [Header("Attack Settings")]
    public float attackCooldown = 0.5f;

    private float nextAttackTime;

    private StunController stunController;

    public override void OnNetworkSpawn()
    {
        if (networkAnimator == null)
        {
            networkAnimator = GetComponent<NetworkAnimator>();
        }

        stunController = GetComponent<StunController>();

        if (networkAnimator == null)
        {
            Debug.LogError("Không tìm thấy NetworkAnimator!");
        }
    }

    void Update()
    {
        if (!IsSpawned || !IsOwner)
            return;

        if (Keyboard.current == null)
            return;

        // Nhấn J để Attack
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            Attack();
        }
    }

    public void Attack()
    {
        if (!IsSpawned || !IsOwner)
            return;

        // Không cho đánh khi đang bị Stun
        if (stunController != null &&
            stunController.IsStunned)
            return;

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        // Chạy animation Attack và đồng bộ qua NetworkAnimator
        if (networkAnimator != null)
        {
            networkAnimator.SetTrigger(attackTrigger);
        }

        // Bắt đầu kiểm tra vùng đánh
        StartCoroutine(CheckHitWindow());
    }

    IEnumerator CheckHitWindow()
    {
        // Đợi đến thời điểm nắm đấm bắt đầu chạm đối thủ
        yield return new WaitForSeconds(hitDelay);

        HashSet<ulong> alreadyHit = new HashSet<ulong>();

        float elapsed = 0f;

        while (elapsed < hitWindow)
        {
            Vector3 center;

            if (attackPoint != null)
            {
                center = attackPoint.position;
            }
            else
            {
                center = transform.position
                    + transform.forward * 0.9f
                    + Vector3.up * 0.8f;
            }

            Collider[] hits = Physics.OverlapSphere(
                center,
                attackRadius,
                hittableLayers,
                QueryTriggerInteraction.Collide
            );

            foreach (Collider hit in hits)
            {
                NetworkObject target =
                    hit.GetComponentInParent<NetworkObject>();

                // Bỏ qua collider không thuộc NetworkObject
                if (target == null)
                    continue;

                // Không tự đánh chính mình
                if (target == NetworkObject)
                    continue;

                if (!target.IsSpawned)
                    continue;

                // Một đối thủ chỉ bị tính trúng một lần mỗi đòn
                if (alreadyHit.Add(target.NetworkObjectId))
                {
                    ReportHitRpc(
                        new NetworkObjectReference(target)
                    );
                }
            }

            yield return new WaitForFixedUpdate();

            elapsed += Time.fixedDeltaTime;
        }
    }

    // Gửi thông tin mục tiêu đến Server
    [Rpc(SendTo.Server,
        InvokePermission = RpcInvokePermission.Owner)]
    private void ReportHitRpc(
        NetworkObjectReference targetReference,
        RpcParams rpcParams = default)
    {
        if (!IsServer)
            return;

        // Kiểm tra người gửi có đúng chủ sở hữu nhân vật không
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        if (!targetReference.TryGet(out NetworkObject target))
            return;

        if (target == NetworkObject || !target.IsSpawned)
            return;

        // Server xác nhận khoảng cách giữa hai nhân vật
        float distance = Vector3.Distance(
            transform.position,
            target.transform.position
        );

        if (distance > maxServerHitDistance)
            return;

        // Tìm StunController của người bị đánh
        StunController targetStun =
            target.GetComponent<StunController>();

        if (targetStun == null)
            return;

        // Xác nhận bị trúng đòn
        targetStun.ApplyStunFromServer();
    }

    // Hiển thị vùng đánh trong Scene để dễ chỉnh
    void OnDrawGizmosSelected()
    {
        Vector3 center;

        if (attackPoint != null)
        {
            center = attackPoint.position;
        }
        else
        {
            center = transform.position
                + transform.forward * 0.9f
                + Vector3.up * 0.8f;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, attackRadius);
    }
}
