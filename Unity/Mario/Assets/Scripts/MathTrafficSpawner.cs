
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

    private void Start()
    {
        SpawnTraffic();
    }

    public void SpawnTraffic()
    {
        if (trafficPrefab == null || spawnPoint == null)
        {
            Debug.LogError("Chua gan Traffic Prefab hoac SpawnPoint!");
            return;
        }

        if (amountToSpawn <= 0)
        {
            Debug.LogError("So luong Traffic khong hop le!");
            return;
        }

        // Tìm ScoreManager nếu chưa gán
        if (scoreManager == null)
        {
            scoreManager = FindFirstObjectByType<ScoreManager>();
        }

        if (scoreManager == null)
        {
            Debug.LogError("Khong tim thay ScoreManager!");
            return;
        }

        // Reset điểm và thiết lập tổng số câu hỏi
        scoreManager.StartGame(amountToSpawn);

        // Lấy danh sách câu hỏi
        List<MathQuestionData> questions =
            MathQuestionBank.GetShuffledQuestions(amountToSpawn);

        Vector3 direction = spawnPoint.forward.normalized;

        for (int i = 0; i < amountToSpawn; i++)
        {
            Vector3 spawnPosition =
                spawnPoint.position + direction * spacing * i;

            MathTraffic traffic = Instantiate(
                trafficPrefab,
                spawnPosition,
                spawnPoint.rotation,
                spawnedParent
            );

            // Gán câu hỏi và ScoreManager
            traffic.Initialize(
                questions[i],
                scoreManager
            );
        }

        Debug.Log("Da spawn " + amountToSpawn + " Traffic!");
    }
}
