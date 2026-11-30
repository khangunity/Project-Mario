
using UnityEngine;

public class MapChunkVisibility : MonoBehaviour
{
    [Header("Player Detection")]
    public float playerSearchInterval = 0.5f;

    [Header("Visibility Settings")]
    public float showDistance = 80f;
    public float hideDistance = 100f;

    [Header("Performance")]
    public float checkInterval = 0.25f;

    private Move localPlayer;

    private Renderer[] renderers;
    private bool[] originalStates;

    private Bounds mapBounds;

    private bool hasBounds = false;
    private bool isVisible = true;

    private float nextPlayerSearch;
    private float nextVisibilityCheck;

    private void Awake()
    {
        CacheMapRenderers();
    }

    private void Start()
    {
        // Tìm Player ngay khi bắt đầu
        FindLocalPlayer();
    }

    private void Update()
    {
        // Kiểm tra Player còn tồn tại và thuộc quyền sở hữu không
        if (!IsLocalPlayerValid())
        {
            localPlayer = null;

            // Tự tìm lại khi Player join hoặc spawn
            if (Time.unscaledTime >= nextPlayerSearch)
            {
                nextPlayerSearch =
                    Time.unscaledTime + playerSearchInterval;

                FindLocalPlayer();
            }

            return;
        }

        // Kiểm tra khoảng cách Map theo chu kỳ
        if (Time.unscaledTime >= nextVisibilityCheck)
        {
            nextVisibilityCheck =
                Time.unscaledTime + checkInterval;

            CheckVisibility();
        }
    }

    // Thu thập Renderer và vị trí ban đầu của Map
    private void CacheMapRenderers()
    {
        renderers = GetComponentsInChildren<Renderer>(true);

        originalStates = new bool[renderers.Length];

        hasBounds = false;

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];

            if (r == null)
                continue;

            originalStates[i] = r.enabled;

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

        if (!hasBounds)
        {
            Debug.LogWarning(
                "Map khong co Renderer: " + gameObject.name
            );
        }
    }

    // Tự tìm Mario của Client hiện tại
    private void FindLocalPlayer()
    {
        Move[] players = FindObjectsByType<Move>(
            FindObjectsSortMode.None
        );

        foreach (Move player in players)
        {
            if (player == null)
                continue;

            // Chỉ lấy Player đã Network Spawn
            if (!player.IsSpawned)
                continue;

            // Chỉ lấy Mario của Client hiện tại
            if (!player.IsOwner)
                continue;

            localPlayer = player;

            Debug.Log(
                "Map " + gameObject.name +
                " dang theo Player ID: " +
                player.OwnerClientId
            );

            CheckVisibility();

            return;
        }
    }

    // Kiểm tra Player có còn hợp lệ không
    private bool IsLocalPlayerValid()
    {
        return localPlayer != null &&
               localPlayer.IsSpawned &&
               localPlayer.IsOwner &&
               localPlayer.gameObject.activeInHierarchy;
    }

    // Kiểm tra khoảng cách
    private void CheckVisibility()
    {
        if (localPlayer == null || !hasBounds)
            return;

        Vector3 closestPoint =
            mapBounds.ClosestPoint(localPlayer.transform.position);

        float distance = Vector3.Distance(
            localPlayer.transform.position,
            closestPoint
        );

        // Đến gần thì hiện Map
        if (!isVisible && distance <= showDistance)
        {
            SetVisible(true);
        }

        // Đi xa thì ẩn Map
        else if (isVisible && distance >= hideDistance)
        {
            SetVisible(false);
        }
    }

    // Bật hoặc tắt Renderer
    private void SetVisible(bool visible)
    {
        isVisible = visible;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null)
                continue;

            renderers[i].enabled =
                visible && originalStates[i];
        }
    }

    private void OnValidate()
    {
        if (hideDistance <= showDistance)
        {
            hideDistance = showDistance + 1f;
        }

        playerSearchInterval =
            Mathf.Max(0.1f, playerSearchInterval);

        checkInterval =
            Mathf.Max(0.1f, checkInterval);
    }
}
