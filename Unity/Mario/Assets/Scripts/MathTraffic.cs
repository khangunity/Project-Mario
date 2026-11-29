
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

    private bool hasAnswered = false;

    public void Initialize(
        MathQuestionData question,
        ScoreManager manager)
    {
        currentQuestion = question;
        scoreManager = manager;

        hasAnswered = false;

        if (questionText != null)
            questionText.text = question.question;

        if (leftAnswerText != null)
            leftAnswerText.text = "A: " + question.leftAnswer;

        if (rightAnswerText != null)
            rightAnswerText.text = "B: " + question.rightAnswer;

        if (shaderController != null)
            shaderController.SetWaiting();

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

        // Cập nhật màu đèn và Trigger
        if (shaderController != null)
        {
            shaderController.SetAnswered(
                currentQuestion.correctIndex
            );
        }

        // Gửi kết quả về hệ thống tính điểm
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
    }
}
