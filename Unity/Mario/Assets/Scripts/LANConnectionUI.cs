
using UnityEngine;
using UnityEngine.UI;
using TMPro;

using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

using System;
using System.Collections;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

public class LANConnectionUI : MonoBehaviour
{
    [Header("Network")]
    public NetworkManager networkManager;
    public ushort defaultPort = 7777;

    [Header("UI - Input")]
    public TMP_InputField ipInput;
    public TMP_InputField portInput;

    [Header("UI - Buttons")]
    public Button hostButton;
    public Button connectButton;
    public Button disconnectButton;

    [Header("UI - Text")]
    public TMP_Text localIPText;
    public TMP_Text statusText;

    [Header("Connection Settings")]
    public float connectionTimeout = 10f;
    public float shutdownTimeout = 8f;

    private UnityTransport transport;

    private bool clientConnectPending = false;
    private bool isShuttingDown = false;

    private Coroutine connectionCoroutine;
    private Coroutine shutdownCoroutine;

    // =========================================
    // START
    // =========================================

    private void Start()
    {
        if (networkManager == null)
        {
            networkManager = NetworkManager.Singleton;
        }

        if (networkManager == null)
        {
            SetStatus("Không tìm thấy NetworkManager!");
            return;
        }

        transport = networkManager.GetComponent<UnityTransport>();

        if (transport == null)
        {
            SetStatus("Không tìm thấy UnityTransport!");
            return;
        }

        // Đăng ký Button
        if (hostButton != null)
            hostButton.onClick.AddListener(StartAsHost);

        if (connectButton != null)
            connectButton.onClick.AddListener(ConnectToHost);

        if (disconnectButton != null)
            disconnectButton.onClick.AddListener(Disconnect);

        // Đăng ký Network Callback
        networkManager.OnClientConnectedCallback += OnClientConnected;
        networkManager.OnClientDisconnectCallback += OnClientDisconnected;
        networkManager.OnTransportFailure += OnTransportFailure;

        // Hiển thị IP
        ShowLocalIP();

        // Port mặc định
        if (portInput != null &&
            string.IsNullOrWhiteSpace(portInput.text))
        {
            portInput.text = defaultPort.ToString();
        }

        RefreshButtons();

        SetStatus("Sẵn sàng kết nối LAN.");
    }

    // =========================================
    // HOST
    // =========================================

    public void StartAsHost()
    {
        if (!CanStartNetwork())
            return;

        if (!TryGetPort(out ushort port))
            return;

        string rawPort = portInput != null
            ? portInput.text.Trim()
            : defaultPort.ToString();

        Debug.Log("========== START HOST ==========");

        Debug.Log("[LAN HOST] Port Input: " + rawPort);
        Debug.Log("[LAN HOST] Port thực tế: " + port);
        Debug.Log("[LAN HOST] Local IP: " + GetLocalIPv4());

        // Host lắng nghe trên tất cả card mạng
        transport.SetConnectionData(
            "127.0.0.1",
            port,
            "0.0.0.0"
        );

        bool success = networkManager.StartHost();

        if (success)
        {
            Debug.Log("[LAN HOST] START SUCCESS!");

            SetStatus(
                "HOST ĐANG HOẠT ĐỘNG!\n" +
                "IP: " + GetLocalIPv4() +
                "\nPort: " + port +
                "\nĐang chờ Client..."
            );
        }
        else
        {
            Debug.LogError("[LAN HOST] START FAILED!");

            SetStatus(
                "KHÔNG THỂ TẠO HOST!\n" +
                "Kiểm tra Port hoặc NetworkManager."
            );
        }

        RefreshButtons();
    }

    // =========================================
    // CLIENT
    // =========================================

    
    public void ConnectToHost()
    {
        Debug.Log("========== CLIENT BUTTON CLICKED ==========");

        // In trạng thái NetworkManager ngay khi nhấn nút
        if (networkManager != null)
        {
            Debug.Log(
                "[NETWORK DEBUG] IsListening: " + networkManager.IsListening +
                " | IsHost: " + networkManager.IsHost +
                " | IsClient: " + networkManager.IsClient
            );
        }

        // Đọc IP trước khi kiểm tra kết nối
        string hostIP = ipInput != null
            ? ipInput.text.Trim()
            : "";

        // Đọc Port nhập vào
        string rawPort = portInput != null
            ? portInput.text.Trim()
            : defaultPort.ToString();

        // In giá trị nhập vào ngay lập tức
        Debug.Log("[LAN CLIENT] IP Input: " + hostIP);
        Debug.Log("[LAN CLIENT] Port Input: " + rawPort);

        // Kiểm tra NetworkManager
        if (!CanStartNetwork())
        {
            Debug.LogWarning(
                "[LAN CLIENT] Bị chặn bởi CanStartNetwork!"
            );
            return;
        }

        // Kiểm tra Port
        if (!TryGetPort(out ushort port))
            return;

        Debug.Log("[LAN CLIENT] Port thực tế: " + port);

        // Kiểm tra IP
        if (!IPAddress.TryParse(hostIP, out IPAddress address) ||
            address.AddressFamily != AddressFamily.InterNetwork)
        {
            SetStatus("Địa chỉ IPv4 không hợp lệ!");

            Debug.LogError(
                "[LAN CLIENT] IP không hợp lệ: " + hostIP
            );

            return;
        }

        // Cấu hình địa chỉ Host
        transport.SetConnectionData(hostIP, port);

        Debug.Log(
            "[LAN CLIENT] Đang kết nối tới: " +
            hostIP + ":" + port
        );

        // Bắt đầu Client
        bool success = networkManager.StartClient();

        if (success)
        {
            clientConnectPending = true;

            SetStatus(
                "ĐANG KẾT NỐI...\n" +
                "IP: " + hostIP +
                "\nPort: " + port
            );

            connectionCoroutine =
                StartCoroutine(ConnectionTimeoutRoutine());

            Debug.Log(
                "[LAN CLIENT] Connection request started!"
            );
        }
        else
        {
            Debug.LogError(
                "[LAN CLIENT] StartClient FAILED!"
            );

            SetStatus("Không thể khởi động Client!");
        }

        RefreshButtons();
    }


    // =========================================
    // CONNECTION TIMEOUT
    // =========================================

    private IEnumerator ConnectionTimeoutRoutine()
    {
        float elapsed = 0f;

        while (elapsed < connectionTimeout)
        {
            if (!clientConnectPending)
                yield break;

            if (networkManager == null)
                yield break;

            if (networkManager.IsConnectedClient)
            {
                clientConnectPending = false;
                connectionCoroutine = null;
                yield break;
            }

            if (!networkManager.IsListening)
            {
                clientConnectPending = false;
                connectionCoroutine = null;

                SetStatus(
                    "KẾT NỐI THẤT BẠI!\n" +
                    "Kiểm tra IP và Port."
                );

                RefreshButtons();
                yield break;
            }

            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        if (clientConnectPending &&
            networkManager != null &&
            !networkManager.IsConnectedClient)
        {
            Debug.LogWarning(
                "[LAN CLIENT] CONNECTION TIMEOUT!"
            );

            clientConnectPending = false;

            connectionCoroutine = null;

            BeginShutdown(
                "HẾT THỜI GIAN KẾT NỐI!\n" +
                "Kiểm tra IP, Port và Firewall."
            );
        }
    }

    // =========================================
    // DISCONNECT
    // =========================================

    public void Disconnect()
    {
        Debug.Log("[LAN] DISCONNECT BUTTON CLICKED");

        if (isShuttingDown)
        {
            Debug.LogWarning(
                "[LAN] Đang Shutdown, vui lòng chờ!"
            );

            return;
        }

        clientConnectPending = false;

        StopConnectionCoroutine();

        BeginShutdown(
            "ĐANG NGẮT KẾT NỐI..."
        );
    }

    private void BeginShutdown(string message)
    {
        if (isShuttingDown)
            return;

        isShuttingDown = true;

        SetStatus(message);

        RefreshButtons();

        if (networkManager == null)
        {
            isShuttingDown = false;

            SetStatus("Không tìm thấy NetworkManager!");

            RefreshButtons();
            return;
        }

        Debug.Log(
            "[LAN] Shutdown bắt đầu | IsListening: " +
            networkManager.IsListening
        );

        // Chỉ Shutdown khi NetworkManager còn hoạt động
        if (networkManager.IsListening)
        {
            networkManager.Shutdown();
        }

        // Chờ hoàn tất Shutdown
        shutdownCoroutine =
            StartCoroutine(WaitForShutdown());
    }

    private IEnumerator WaitForShutdown()
    {
        float elapsed = 0f;

        // Chờ NetworkManager dừng
        while (networkManager != null &&
               networkManager.IsListening &&
               elapsed < shutdownTimeout)
        {
            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        // Chờ thêm một frame
        yield return null;

        // Chờ thêm một khoảng rất ngắn để ổn định
        yield return new WaitForSecondsRealtime(0.2f);

        shutdownCoroutine = null;
        isShuttingDown = false;

        if (networkManager != null &&
            !networkManager.IsListening)
        {
            Debug.Log("[LAN] SHUTDOWN COMPLETED!");

            SetStatus(
                "ĐÃ NGẮT KẾT NỐI!\n" +
                "Bạn có thể Host hoặc Client lại."
            );
        }
        else
        {
            Debug.LogError(
                "[LAN] SHUTDOWN FAILED! NetworkManager vẫn Listening."
            );

            SetStatus(
                "KHÔNG THỂ NGẮT KẾT NỐI!\n" +
                "Kiểm tra NetworkManager."
            );
        }

        RefreshButtons();
    }

    // =========================================
    // NETWORK CALLBACKS
    // =========================================

    private void OnClientConnected(ulong clientID)
    {
        if (networkManager == null || isShuttingDown)
            return;

        // HOST
        if (networkManager.IsServer)
        {
            if (clientID == networkManager.LocalClientId)
            {
                SetStatus(
                    "HOST ĐANG HOẠT ĐỘNG!\n" +
                    "Players: " +
                    networkManager.ConnectedClientsIds.Count +
                    "/2"
                );
            }
            else
            {
                SetStatus(
                    "CLIENT ĐÃ THAM GIA!\n" +
                    "Players: " +
                    networkManager.ConnectedClientsIds.Count +
                    "/2"
                );

                Debug.Log(
                    "[LAN HOST] CLIENT JOINED: " + clientID
                );
            }
        }
        // CLIENT
        else if (networkManager.IsClient &&
                 clientID == networkManager.LocalClientId)
        {
            clientConnectPending = false;

            StopConnectionCoroutine();

            SetStatus(
                "KẾT NỐI HOST THÀNH CÔNG!"
            );

            Debug.Log(
                "[LAN CLIENT] CONNECTED SUCCESSFULLY!"
            );
        }

        RefreshButtons();
    }

    private void OnClientDisconnected(ulong clientID)
    {
        if (networkManager == null)
            return;

        if (isShuttingDown)
            return;

        // CLIENT bị mất kết nối
        if (!networkManager.IsServer &&
            clientID == networkManager.LocalClientId)
        {
            clientConnectPending = false;

            StopConnectionCoroutine();

            string reason = networkManager.DisconnectReason;

            Debug.LogWarning(
                "[LAN CLIENT] DISCONNECTED. Reason: " + reason
            );

            BeginShutdown(
                "KẾT NỐI THẤT BẠI HOẶC ĐÃ MẤT!\n" +
                reason
            );
        }
        // HOST có Client rời phòng
        else if (networkManager.IsServer &&
                 clientID != networkManager.LocalClientId)
        {
            SetStatus(
                "MỘT CLIENT ĐÃ RỜI PHÒNG!\n" +
                "Players: " +
                networkManager.ConnectedClientsIds.Count +
                "/2"
            );

            Debug.LogWarning(
                "[LAN HOST] CLIENT LEFT: " + clientID
            );
        }

        RefreshButtons();
    }

    private void OnTransportFailure()
    {
        Debug.LogError("[LAN] TRANSPORT FAILURE!");

        if (!isShuttingDown)
        {
            clientConnectPending = false;

            StopConnectionCoroutine();

            BeginShutdown(
                "LỖI KẾT NỐI MẠNG!\n" +
                "Kiểm tra IP, Port và mạng LAN."
            );
        }
    }

    // =========================================
    // LOCAL IP
    // =========================================

    private void ShowLocalIP()
    {
        if (localIPText != null)
        {
            localIPText.text =
                "IP máy này: " + GetLocalIPv4();
        }
    }

    private string GetLocalIPv4()
    {
        try
        {
            NetworkInterface[] interfaces =
                NetworkInterface.GetAllNetworkInterfaces();

            foreach (NetworkInterface adapter in interfaces)
            {
                if (adapter.OperationalStatus !=
                    OperationalStatus.Up)
                    continue;

                if (adapter.NetworkInterfaceType !=
                        NetworkInterfaceType.Wireless80211 &&
                    adapter.NetworkInterfaceType !=
                        NetworkInterfaceType.Ethernet)
                    continue;

                foreach (UnicastIPAddressInformation info
                    in adapter.GetIPProperties().UnicastAddresses)
                {
                    IPAddress ip = info.Address;

                    if (ip.AddressFamily ==
                        AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(ip) &&
                        !ip.ToString().StartsWith("169.254."))
                    {
                        return ip.ToString();
                    }
                }
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                "[LAN] IP ERROR: " + exception.Message
            );
        }

        return "Không tìm thấy IPv4";
    }

    // =========================================
    // PORT VALIDATION
    // =========================================

    private bool TryGetPort(out ushort port)
    {
        string value = defaultPort.ToString();

        if (portInput != null &&
            !string.IsNullOrWhiteSpace(portInput.text))
        {
            value = portInput.text.Trim();
        }

        if (!ushort.TryParse(value, out port) ||
            port == 0)
        {
            SetStatus("PORT KHÔNG HỢP LỆ!");

            Debug.LogError(
                "[LAN] INVALID PORT: " + value
            );

            return false;
        }

        return true;
    }

    // =========================================
    // VALIDATION
    // =========================================

    private bool CanStartNetwork()
    {
        if (networkManager == null || transport == null)
        {
            SetStatus(
                "Thiếu NetworkManager hoặc UnityTransport!"
            );

            return false;
        }

        if (isShuttingDown)
        {
            SetStatus(
                "ĐANG NGẮT KẾT NỐI!\n" +
                "Vui lòng chờ."
            );

            return false;
        }

        Debug.Log(
        "[NETWORK DEBUG] " +
        "IsListening: " + networkManager.IsListening +
        " | IsHost: " + networkManager.IsHost +
        " | IsServer: " + networkManager.IsServer +
        " | IsClient: " + networkManager.IsClient +
        " | LocalClientID: " + networkManager.LocalClientId +
        " | Players: " + networkManager.ConnectedClientsIds.Count
        );

        if (networkManager.IsListening)
        {
            Debug.LogWarning(
                "[LAN] NetworkManager đang Listening!"
            );

            SetStatus(
                "NETWORKMANAGER ĐANG HOẠT ĐỘNG!\n" +
                "Hãy Disconnect trước."
            );

            return false;
        }

        return true;
    }

    // =========================================
    // BUTTON STATES
    // =========================================

    private void RefreshButtons()
    {
        bool listening =
            networkManager != null &&
            networkManager.IsListening;

        bool busy = listening || isShuttingDown;

        if (hostButton != null)
            hostButton.interactable = !busy;

        if (connectButton != null)
            connectButton.interactable = !busy;

        if (disconnectButton != null)
            disconnectButton.interactable = busy &&
                !isShuttingDown;
    }

    // =========================================
    // CONNECTION COROUTINE
    // =========================================

    private void StopConnectionCoroutine()
    {
        if (connectionCoroutine != null)
        {
            StopCoroutine(connectionCoroutine);
            connectionCoroutine = null;
        }
    }

    // =========================================
    // STATUS
    // =========================================

    private void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }

        Debug.Log("[LAN] " + message);
    }

    // =========================================
    // CLEANUP
    // =========================================

    private void OnDestroy()
    {
        StopConnectionCoroutine();

        if (shutdownCoroutine != null)
        {
            StopCoroutine(shutdownCoroutine);
            shutdownCoroutine = null;
        }

        if (hostButton != null)
            hostButton.onClick.RemoveListener(StartAsHost);

        if (connectButton != null)
            connectButton.onClick.RemoveListener(ConnectToHost);

        if (disconnectButton != null)
            disconnectButton.onClick.RemoveListener(Disconnect);

        if (networkManager != null)
        {
            networkManager.OnClientConnectedCallback -= OnClientConnected;
            networkManager.OnClientDisconnectCallback -= OnClientDisconnected;
            networkManager.OnTransportFailure -= OnTransportFailure;
        }
    }
}
