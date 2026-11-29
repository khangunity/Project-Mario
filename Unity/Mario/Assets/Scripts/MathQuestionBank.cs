
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MathQuestionData
{
    public string question;
    public string leftAnswer;
    public string rightAnswer;
    public int correctIndex;

    public MathQuestionData(
        string question,
        string leftAnswer,
        string rightAnswer,
        int correctIndex)
    {
        this.question = question;
        this.leftAnswer = leftAnswer;
        this.rightAnswer = rightAnswer;
        this.correctIndex = correctIndex;
    }
}

public static class MathQuestionBank
{
    public static List<MathQuestionData> GetShuffledQuestions(int amount)
    {
        List<MathQuestionData> questions = new List<MathQuestionData>
        {
            new MathQuestionData("12 + 8 = ?", "20", "18", 0),
            new MathQuestionData("7 x 6 = ?", "48", "42", 1),
            new MathQuestionData("45 / 5 = ?", "8", "9", 1),
            new MathQuestionData("30 - 14 = ?", "16", "14", 0),
            new MathQuestionData("9 x 9 = ?", "72", "81", 1),
            new MathQuestionData("64 / 8 = ?", "6", "8", 1),
            new MathQuestionData("15 + 27 = ?", "40", "42", 1),
            new MathQuestionData("50 - 23 = ?", "27", "25", 0),
            new MathQuestionData("12 x 4 = ?", "48", "44", 0),
            new MathQuestionData("81 / 9 = ?", "8", "9", 1),
            new MathQuestionData("100 - 37 = ?", "63", "67", 0),
            new MathQuestionData("18 + 19 = ?", "37", "38", 0),
            new MathQuestionData("7 x 8 = ?", "54", "56", 1),
            new MathQuestionData("96 / 12 = ?", "8", "6", 0),
            new MathQuestionData("25 + 35 = ?", "60", "55", 0),

            new MathQuestionData("14 x 6 = ?", "84", "82", 0),
            new MathQuestionData("72 / 8 = ?", "8", "9", 1),
            new MathQuestionData("56 - 29 = ?", "26", "27", 1),
            new MathQuestionData("13 + 28 = ?", "41", "42", 0),
            new MathQuestionData("11 x 7 = ?", "77", "72", 0),
            new MathQuestionData("90 / 10 = ?", "8", "9", 1),
            new MathQuestionData("125 - 48 = ?", "77", "78", 0),
            new MathQuestionData("36 + 49 = ?", "85", "86", 0),
            new MathQuestionData("8 x 12 = ?", "84", "96", 1),
            new MathQuestionData("144 / 12 = ?", "12", "14", 0),
            new MathQuestionData("63 - 17 = ?", "45", "46", 1),
            new MathQuestionData("24 + 38 = ?", "61", "62", 1),
            new MathQuestionData("15 x 6 = ?", "90", "95", 0),
            new MathQuestionData("121 / 11 = ?", "10", "11", 1),
            new MathQuestionData("200 - 75 = ?", "125", "120", 0)
        };

        // Xáo trộn thứ tự câu hỏi
        for (int i = questions.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            MathQuestionData temp = questions[i];
            questions[i] = questions[randomIndex];
            questions[randomIndex] = temp;
        }

        // Lấy số lượng câu hỏi cần thiết
        List<MathQuestionData> result =
            new List<MathQuestionData>();

        int count = Mathf.Min(amount, questions.Count);

        for (int i = 0; i < count; i++)
        {
            result.Add(questions[i]);
        }

        return result;
    }
}
