
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("Score Settings")]
    public int pointsPerCorrect = 10;

    [Header("UI")]
    public TMP_Text scoreboardText;

    private int score = 0;
    private int correctAnswers = 0;
    private int wrongAnswers = 0;
    private int answeredQuestions = 0;
    private int totalQuestions = 0;

    private void Awake()
    {
        UpdateUI();
    }

    // Bắt đầu trận đấu và reset điểm
    public void StartGame(int total)
    {
        score = 0;
        correctAnswers = 0;
        wrongAnswers = 0;
        answeredQuestions = 0;

        totalQuestions = total;

        UpdateUI();
    }

    // Nhận kết quả trả lời từ MathTraffic
    public void RegisterAnswer(bool isCorrect)
    {
        if (answeredQuestions >= totalQuestions)
            return;

        answeredQuestions++;

        if (isCorrect)
        {
            correctAnswers++;
            score += pointsPerCorrect;
        }
        else
        {
            wrongAnswers++;
        }

        UpdateUI();

        if (answeredQuestions >= totalQuestions)
        {
            Debug.Log("DA HOAN THANH 30 CAU HOI!");
            Debug.Log("TONG DIEM: " + score);
        }
    }

    // Cập nhật giao diện điểm số
    private void UpdateUI()
    {
        if (scoreboardText == null)
            return;

        int maxScore = totalQuestions * pointsPerCorrect;

        scoreboardText.text = score + "/" + maxScore;
    }
}
