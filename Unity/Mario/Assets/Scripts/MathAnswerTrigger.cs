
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

        // Tìm script Move trên Player hoặc các object con
        Move player = other.GetComponentInParent<Move>();

        if (player == null)
        {
            player = other.transform.root.GetComponentInChildren<Move>();
        }

        // Không phải người chơi thì bỏ qua
        if (player == null)
            return;

        traffic.SelectAnswer(answerIndex);
    }
}
