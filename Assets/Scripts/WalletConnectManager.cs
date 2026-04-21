using System;
using System.Threading.Tasks;
using Reown.AppKit.Unity;
using UnityEngine;
using UnityEngine.UIElements;

public class WalletConnectManager : MonoBehaviour
{
    [Header("Reown AppKit")]
    [SerializeField] private string projectId = "YOUR_PROJECT_ID";

    [Header("UI")]
    [SerializeField] private UIDocument uiDocument;

    [Header("Gotchi")]
    [SerializeField] private GotchiViewer gotchiViewer;

    private Button _connectButton;
    private Label _addressLabel;
    private Label _statusLabel;

    private void Start()
    {
        BindUI();
        _ = InitAppKit();
    }

    private void BindUI()
    {
        var root = uiDocument.rootVisualElement;
        _connectButton = root.Q<Button>("connect-btn");
        _addressLabel  = root.Q<Label>("address-label");
        _statusLabel   = root.Q<Label>("status-label");
        _connectButton.clicked += OnConnectClicked;
    }

    private async Task InitAppKit()
    {
        UpdateStatus("Initializing...");

        var config = new AppKitConfig(
            projectId,
            new Metadata(
                "Aavegotchi",
                "Aavegotchi game built with Unity",
                "https://aavegotchi.com",
                "https://aavegotchi.com/favicon.ico"
            )
        )
        {
            supportedChains = new[] { ChainConstants.Chains.Base }
        };

        try
        {
            await AppKit.InitializeAsync(config);
            AppKit.AccountConnected    += OnAccountConnected;
            AppKit.AccountDisconnected += OnAccountDisconnected;

            if (AppKit.IsAccountConnected)
                _ = HandleConnected(AppKit.Account.Address);
            else
                UpdateStatus("Ready — tap Connect Wallet");
        }
        catch (Exception e)
        {
            UpdateStatus($"Init error: {e.Message}");
            Debug.LogError($"[WalletConnect] {e}");
        }
    }

    private void OnConnectClicked()
    {
        if (AppKit.IsAccountConnected)
            _ = AppKit.ConnectorController.DisconnectAsync();
        else
            AppKit.OpenModal();
    }

    private void OnAccountConnected(object sender, Connector.AccountConnectedEventArgs e)
    {
        _ = HandleConnected(AppKit.Account.Address);
    }

    private void OnAccountDisconnected(object sender, Connector.AccountDisconnectedEventArgs e)
    {
        _addressLabel.text  = string.Empty;
        _connectButton.text = "Connect Wallet";
        UpdateStatus("Disconnected");
        gotchiViewer?.Hide();
    }

    private async Task HandleConnected(string address)
    {
        ShowConnectedUI(address);
        await FetchAndDisplayGotchis(address);
    }

    private async Task FetchAndDisplayGotchis(string address)
    {
        gotchiViewer?.ShowLoading();
        UpdateStatus("Loading your Aavegotchis...");

        var tcs = new TaskCompletionSource<bool>();
        StartCoroutine(SubgraphService.FetchGotchis(
            address,
            gotchis =>
            {
                gotchiViewer?.LoadGotchis(gotchis);
                UpdateStatus(gotchis.Count > 0
                    ? $"{gotchis.Count} Aavegotchi{(gotchis.Count == 1 ? "" : "s")} found"
                    : "No Aavegotchis found on this wallet");
                tcs.SetResult(true);
            },
            error =>
            {
                UpdateStatus($"Fetch error: {error}");
                Debug.LogError($"[Subgraph] {error}");
                gotchiViewer?.Hide();
                tcs.SetResult(false);
            }
        ));

        await tcs.Task;
    }

    private void ShowConnectedUI(string address)
    {
        _addressLabel.text  = $"{address[..6]}...{address[^4..]}";
        _connectButton.text = "Disconnect";
        UpdateStatus("Connected to Base");
    }

    private void UpdateStatus(string msg)
    {
        if (_statusLabel != null)
            _statusLabel.text = msg;
    }

    private void OnDestroy()
    {
        if (AppKit.IsInitialized)
        {
            AppKit.AccountConnected    -= OnAccountConnected;
            AppKit.AccountDisconnected -= OnAccountDisconnected;
        }
    }
}
