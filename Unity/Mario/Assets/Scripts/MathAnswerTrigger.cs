
using UnityEngine;

public class MathAnswerTrigger : MonoBehaviour
{
    private MathTraffic traffic;
    private int answerIndex;

    public void Configure(MathTraffic owner, int index)
    {
        traffic = owner;
        answerIndex = index;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (traffic == null)
            return;

        // Tìm Move của Mario đi vào Trigger
        Move player = other.GetComponentInParent<Move>();

        if (player == null)
            return;

        // Phải là Network Player đã được Spawn
        if (!player.IsSpawned)
            return;

        // Chỉ tính điểm cho Mario thuộc Client hiện tại
        if (!player.IsOwner)
            return;

        // Xác nhận đáp án
        traffic.SelectAnswer(answerIndex);

        Debug.Log(
            "Client " + player.OwnerClientId +
            " da chon dap an: " + answerIndex
        );
    }
}
