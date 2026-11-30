
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MathTrafficSpawner : MonoBehaviour
{
    [Header("Traffic Prefab")]
    public MathTraffic trafficPrefab;

    [Header("Spawn Settings")]
    public Transform spawnPoint;

    public int amountToSpawn = 30;
    public float spacing = 25f;

    [Header("Parent")]
    public Transform spawnedParent;

    [Header("Score Manager")]
    public ScoreManager scoreManager;

    [Header("Next Traffic")]
    public float nextSpawnDelay = 1.5f;

    private List<MathQuestionData> questions;

    private int nextQuestionIndex = 0;
    private bool gameStarted = false;
    private bool waitingForNext = false;

    private void Start()
    {
        SpawnTraffic();
    }

    public void SpawnTraffic()
    {
        if (gameStarted)
            return;

        if (trafficPrefab == null || spawnPoint == null)
        {
            Debug.LogError(
                "Chua gan Traffic Prefab hoac SpawnPoint!"
            );
            return;
        }

        if (amountToSpawn <= 0)
        {
            Debug.LogError("So luong Traffic khong hop le!");
            return;
        }

        // Tìm ScoreManager
        if (scoreManager == null)
        {
            scoreManager =
                FindFirstObjectByType<ScoreManager>();
        }

        if (scoreManager == null)
        {
            Debug.LogError("Khong tim thay ScoreManager!");
            return;
        }

        // Lấy danh sách câu hỏi
        questions =
            MathQuestionBank.GetShuffledQuestions(amountToSpawn);

        if (questions.Count == 0)
        {
            Debug.LogError("Khong co cau hoi!");
            return;
        }

        // Khởi tạo điểm số
        scoreManager.StartGame(questions.Count);

        nextQuestionIndex = 0;
        gameStarted = true;

        // Chỉ spawn Traffic đầu tiên
        SpawnNextTraffic();
    }

    // Tạo Traffic tiếp theo
    private void SpawnNextTraffic()
    {
        if (nextQuestionIndex >= questions.Count)
        {
            Debug.Log("DA HOAN THANH TAT CA CAU HOI!");

            return;
        }

        // Tính vị trí spawn theo trục Z
        Vector3 direction = spawnPoint.forward.normalized;

        Vector3 spawnPosition =
            spawnPoint.position +
            direction * spacing * nextQuestionIndex;

        // Tạo Traffic
        MathTraffic traffic = Instantiate(
            trafficPrefab,
            spawnPosition,
            spawnPoint.rotation,
            spawnedParent
        );

        // Gán câu hỏi và quản lý điểm
        traffic.Initialize(
            questions[nextQuestionIndex],
            scoreManager,
            this
        );

        Debug.Log(
            "SPAWN TRAFFIC " + (nextQuestionIndex + 1) +
            "/" + questions.Count
        );

        nextQuestionIndex++;
    }

    // Được gọi khi người chơi đã trả lời
    public void OnTrafficAnswered(MathTraffic answeredTraffic)
    {
        if (waitingForNext)
            return;

        waitingForNext = true;

        StartCoroutine(SpawnNextAfterDelay(answeredTraffic));
    }

    private IEnumerator SpawnNextAfterDelay(
        MathTraffic answeredTraffic)
    {
        // Chờ người chơi nhìn thấy kết quả đèn
        yield return new WaitForSeconds(nextSpawnDelay);

        // Xóa Traffic cũ
        if (answeredTraffic != null)
        {
            Destroy(answeredTraffic.gameObject);
        }

        waitingForNext = false;

        // Sinh Traffic tiếp theo
        SpawnNextTraffic();
    }
}
