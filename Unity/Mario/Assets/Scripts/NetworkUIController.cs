
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkUIController : MonoBehaviour
{
    [Header("Network")]
    public NetworkManager networkManager;

    [Header("UI Buttons")]
    public Button hostButton;
    public Button clientButton;
    public Button disconnectButton;

    [Header("Status Text")]
    public TMP_Text statusText;

    [Header("Connection Settings")]
    public string clientAddress = "127.0.0.1";
    public ushort port = 7777;

    private UnityTransport transport;

    private void Awake()
    {
        // Tự tìm NetworkManager nếu chưa gán
        if (networkManager == null)
            networkManager = NetworkManager.Singleton;

        if (networkManager != null)
            transport = networkManager.GetComponent<UnityTransport>();

        // Tự đăng ký sự kiện cho các nút
        if (hostButton != null)
            hostButton.onClick.AddListener(StartHost);

        if (clientButton != null)
            clientButton.onClick.AddListener(StartClient);

        if (disconnectButton != null)
            disconnectButton.onClick.AddListener(Disconnect);
    }

    private void Start()
    {
        if (networkManager == null)
        {
            SetStatus("Không tìm thấy NetworkManager!");
            return;
        }

        networkManager.OnClientConnectedCallback += OnClientConnected;
        networkManager.OnClientDisconnectCallback += OnClientDisconnected;

        SetStatus("Chưa kết nối");
        UpdateButtons();
    }

    private void OnDestroy()
    {
        if (networkManager != null)
        {
            networkManager.OnClientConnectedCallback -= OnClientConnected;
            networkManager.OnClientDisconnectCallback -= OnClientDisconnected;
        }

        if (hostButton != null)
            hostButton.onClick.RemoveListener(StartHost);

        if (clientButton != null)
            clientButton.onClick.RemoveListener(StartClient);

        if (disconnectButton != null)
            disconnectButton.onClick.RemoveListener(Disconnect);
    }

    // HOST
    public void StartHost()
    {
        if (networkManager == null || transport == null)
        {
            SetStatus("Thiếu NetworkManager hoặc UnityTransport!");
            return;
        }

        if (networkManager.IsListening)
            return;

        transport.SetConnectionData(
            "127.0.0.1",
            port,
            "0.0.0.0"
        );

        SetStatus("Đang khởi động Host...");

        bool success = networkManager.StartHost();

        if (success)
            SetStatus("HOST ĐANG CHẠY - CHỜ CLIENT");
        else
            SetStatus("Không thể khởi động Host!");

        UpdateButtons();
    }

    // CLIENT
    public void StartClient()
    {
        if (networkManager == null || transport == null)
        {
            SetStatus("Thiếu NetworkManager hoặc UnityTransport!");
            return;
        }

        if (networkManager.IsListening)
            return;

        transport.SetConnectionData(
            clientAddress,
            port
        );

        SetStatus("Đang kết nối Host...");

        bool success = networkManager.StartClient();

        if (!success)
            SetStatus("Kết nối thất bại!");

        UpdateButtons();
    }

    // Khi người chơi kết nối thành công
    private void OnClientConnected(ulong clientId)
    {
        if (networkManager.IsServer)
        {
            int count = networkManager.ConnectedClientsIds.Count;

            SetStatus("HOST - PLAYERS: " + count + "/2");
        }
        else
        {
            SetStatus("CLIENT ĐÃ KẾT NỐI HOST!");
        }

        UpdateButtons();
    }

    // Khi người chơi ngắt kết nối
    private void OnClientDisconnected(ulong clientId)
    {
        if (networkManager == null)
            return;

        if (networkManager.IsServer)
        {
            SetStatus(
                "HOST - PLAYERS: " +
                networkManager.ConnectedClientsIds.Count + "/2"
            );
        }
        else
        {
            SetStatus("Đã ngắt kết nối!");
        }

        UpdateButtons();
    }

    // NGẮT KẾT NỐI
    public void Disconnect()
    {
        if (networkManager != null && networkManager.IsListening)
        {
            networkManager.Shutdown();

            SetStatus("Đã ngắt kết nối!");
        }

        UpdateButtons();
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;

        Debug.Log("[NETWORK] " + message);
    }

    private void UpdateButtons()
    {
        if (networkManager == null)
            return;

        bool connected = networkManager.IsListening;

        if (hostButton != null)
            hostButton.interactable = !connected;

        if (clientButton != null)
            clientButton.interactable = !connected;

        if (disconnectButton != null)
            disconnectButton.interactable = connected;
    }
}
