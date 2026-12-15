
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

using Unity.Netcode;
using Unity.Netcode.Components;

public class AttackController : NetworkBehaviour
{
    [Header("Attack Animation")]
    public NetworkAnimator networkAnimator;
    public string attackTrigger = "Attack";

    [Header("Attack VFX")]
    public VisualEffect attackVFX;
    public string attackVFXEvent = "Slash";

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
        // Tìm NetworkAnimator
        if (networkAnimator == null)
        {
            networkAnimator = GetComponent<NetworkAnimator>();
        }

        // Tìm StunController
        stunController = GetComponent<StunController>();

        Debug.Log(
            "AttackController Spawned | Owner: " + OwnerClientId
        );
    }

    void Update()
    {
        // Chỉ người sở hữu Mario mới được điều khiển
        if (!IsSpawned || !IsOwner)
            return;

        if (Keyboard.current == null)
            return;

        // Không cho Attack khi đang bị Stun
        if (stunController != null &&
            stunController.IsStunned)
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

        if (networkAnimator == null)
            return;

        // Kiểm tra Stun
        if (stunController != null &&
            stunController.IsStunned)
            return;

        // Kiểm tra cooldown
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        // Chạy animation Attack và đồng bộ
        networkAnimator.SetTrigger(attackTrigger);

        // Yêu cầu Server phát VFX trên tất cả Client
        RequestAttackVFXServerRpc();

        // Bắt đầu kiểm tra va chạm
        StartCoroutine(CheckHitWindow());
    }

    // =====================================
    // ATTACK VFX
    // =====================================

    [ServerRpc]
    private void RequestAttackVFXServerRpc(
        ServerRpcParams rpcParams = default)
    {
        // Kiểm tra người gửi có phải chủ sở hữu Mario không
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        // Gửi VFX đến tất cả Client
        PlayAttackVFXClientRpc();
    }

    [ClientRpc]
    private void PlayAttackVFXClientRpc()
    {
        if (attackVFX == null)
        {
            Debug.LogWarning(
                "Chưa gán Attack VFX trên Client!"
            );

            return;
        }

        // Phát VFX Graph
        attackVFX.SendEvent(attackVFXEvent);
    }

    // =====================================
    // HIT DETECTION
    // =====================================

    IEnumerator CheckHitWindow()
    {
        // Đợi animation đến thời điểm ra đòn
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

                // Không có NetworkObject
                if (target == null)
                    continue;

                // Không tự đánh mình
                if (target == NetworkObject)
                    continue;

                if (!target.IsSpawned)
                    continue;

                // Mỗi đối thủ chỉ bị tính trúng một lần
                if (!alreadyHit.Add(target.NetworkObjectId))
                    continue;

                // Gửi mục tiêu cho Server xác nhận
                ReportHitServerRpc(
                    new NetworkObjectReference(target)
                );
            }

            yield return new WaitForFixedUpdate();

            elapsed += Time.fixedDeltaTime;
        }
    }

    // =====================================
    // SERVER CONFIRM HIT
    // =====================================

    [ServerRpc]
    private void ReportHitServerRpc(
        NetworkObjectReference targetReference,
        ServerRpcParams rpcParams = default)
    {
        if (!IsServer)
            return;

        // Kiểm tra người gửi
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        // Lấy NetworkObject của mục tiêu
        if (!targetReference.TryGet(out NetworkObject target))
            return;

        if (target == NetworkObject || !target.IsSpawned)
            return;

        // Server kiểm tra khoảng cách
        float distance = Vector3.Distance(
            transform.position,
            target.transform.position
        );

        if (distance > maxServerHitDistance)
            return;

        // Tìm StunController của mục tiêu
        StunController targetStun =
            target.GetComponent<StunController>();

        if (targetStun == null)
        {
            targetStun =
                target.GetComponentInChildren<StunController>();
        }

        if (targetStun == null)
            return;

        // Server xác nhận bị trúng đòn
        targetStun.ApplyStunFromServer();
    }

    // =====================================
    // DEBUG ATTACK RANGE
    // =====================================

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

        Gizmos.DrawWireSphere(
            center,
            attackRadius
        );
    }
}
