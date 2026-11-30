
using UnityEngine;
using TMPro;

public class MathTraffic : MonoBehaviour
{
    [Header("Question Text")]
    public TMP_Text questionText;

    [Header("Answer Text")]
    public TMP_Text leftAnswerText;
    public TMP_Text rightAnswerText;

    [Header("Shader Controller")]
    public MathTrafficShaderController shaderController;

    [Header("Trigger")]
    public MathAnswerTrigger leftTrigger;
    public MathAnswerTrigger rightTrigger;

    private MathQuestionData currentQuestion;
    private ScoreManager scoreManager;
    private MathTrafficSpawner trafficSpawner;

    private bool hasAnswered = false;

    public void Initialize(
        MathQuestionData question,
        ScoreManager manager,
        MathTrafficSpawner spawner)
    {
        currentQuestion = question;
        scoreManager = manager;
        trafficSpawner = spawner;

        hasAnswered = false;

        // Hiển thị câu hỏi
        if (questionText != null)
            questionText.text = question.question;

        // Hiển thị đáp án
        if (leftAnswerText != null)
            leftAnswerText.text = "A: " + question.leftAnswer;

        if (rightAnswerText != null)
            rightAnswerText.text = "B: " + question.rightAnswer;

        // Đặt đèn và Trigger về màu vàng
        if (shaderController != null)
            shaderController.SetWaiting();

        // Gán hai Trigger
        if (leftTrigger != null)
            leftTrigger.Configure(this, 0);

        if (rightTrigger != null)
            rightTrigger.Configure(this, 1);
    }

    public void SelectAnswer(int answerIndex)
    {
        if (hasAnswered || currentQuestion == null)
            return;

        hasAnswered = true;

        bool isCorrect =
            answerIndex == currentQuestion.correctIndex;

        // Cập nhật màu đèn
        if (shaderController != null)
        {
            shaderController.SetAnswered(
                currentQuestion.correctIndex
            );
        }

        // Tính điểm
        if (scoreManager != null)
        {
            scoreManager.RegisterAnswer(isCorrect);
        }

        if (isCorrect)
        {
            Debug.Log("MARIO TRA LOI DUNG! +10 DIEM");
        }
        else
        {
            Debug.Log("MARIO TRA LOI SAI!");
        }

        // Báo cho Spawner tạo Traffic tiếp theo
        if (trafficSpawner != null)
        {
            trafficSpawner.OnTrafficAnswered(this);
        }
    }
}
