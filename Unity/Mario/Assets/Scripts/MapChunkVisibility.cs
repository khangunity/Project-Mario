
using UnityEngine;

public class MapChunkVisibility : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Visibility Settings")]
    public float showDistance = 80f;
    public float hideDistance = 100f;

    [Header("Performance")]
    public float checkInterval = 0.25f;

    private Renderer[] renderers;
    private bool[] originalStates;

    private Bounds mapBounds;
    private bool isVisible = true;
    private float nextCheckTime;

    private void Awake()
    {
        // Lấy tất cả Renderer trong khu vực map
        renderers = GetComponentsInChildren<Renderer>(true);

        originalStates = new bool[renderers.Length];

        bool hasBounds = false;

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];

            if (r == null)
                continue;

            originalStates[i] = r.enabled;

            // Tính vùng bao quanh toàn bộ map
            if (!hasBounds)
            {
                mapBounds = r.bounds;
                hasBounds = true;
            }
            else
            {
                mapBounds.Encapsulate(r.bounds);
            }
        }
    }

    private void Start()
    {
        // Tự tìm Mario nếu chưa gán
        if (player == null)
        {
            Move move = FindFirstObjectByType<Move>();

            if (move != null)
                player = move.transform;
        }

        if (player == null)
        {
            Debug.LogError(
                "Chua gan Player cho " + gameObject.name
            );

            enabled = false;
            return;
        }

        CheckVisibility();
    }

    private void Update()
    {
        if (Time.time < nextCheckTime)
            return;

        nextCheckTime = Time.time + checkInterval;

        CheckVisibility();
    }

    private void CheckVisibility()
    {
        // Tính khoảng cách từ Mario đến khu vực map
        Vector3 closestPoint =
            mapBounds.ClosestPoint(player.position);

        float distance =
            Vector3.Distance(player.position, closestPoint);

        // Gần thì hiện
        if (!isVisible && distance <= showDistance)
        {
            SetVisible(true);
        }

        // Xa thì ẩn
        else if (isVisible && distance >= hideDistance)
        {
            SetVisible(false);
        }
    }

    private void SetVisible(bool visible)
    {
        isVisible = visible;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].enabled =
                    visible && originalStates[i];
            }
        }
    }
}
