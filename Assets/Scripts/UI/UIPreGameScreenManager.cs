using System;
using System.Collections.Generic;
using PurrNet.Lobby;
using TMPro;
using UnityEngine;

public class UIPreGameScreenManager : MonoBehaviour
{
    private const string PlayerDisplayNameKey = "PLAYER_DISPLAY_NAME";

    [SerializeField] private Canvas _parentCanvas;
    [SerializeField] private GameObject _vacantPlayerPrefab;
    [SerializeField] private GameObject _vacantPlayerMultiplayerPrefab;
    [SerializeField] private GameObject _uiPreGameScreenPlayerPrefab;
    [SerializeField] private TextMeshProUGUI _uiLobbyCodeLabel;
    
    public List<GameObject> PlayerUIObjects;
    public int ActivePlayerCount = 0;

    public int ReadyPlayerCount = 0;

    public bool IsOnline = false;
    private bool _isStartingGame;
    private GameLobbyManager _lobbyManager;
    private readonly Dictionary<IPlayer, Action> _playerUpdateHandlers = new Dictionary<IPlayer, Action>();
    
    private void Start()
    {
        GamePlayerInputManager.Instance.InputJoined += HandleInputJoined;

        // if GameLobbyManager exists its online
        _lobbyManager = GameLobbyManager.Instance;
        IsOnline = _lobbyManager != null;
        if (IsOnline)
        {
            _lobbyManager.OnLobbyJoined += HandleLobbyJoined;
            _lobbyManager.OnLobbyUpdated += TryStartGame;
            _lobbyManager.OnPlayerJoined += HandleLobbyPlayerChanged;
            _lobbyManager.OnPlayerLeft += HandleLobbyPlayerChanged;
        }

        InitializeUI(4);
        if (IsOnline)
            RefreshLobbyPlayers();

        GamePlayerInputManager.Instance.ChangeInputMode(!IsOnline);
    }

    private void OnDestroy()
    {
        if (GamePlayerInputManager.Instance != null)
            GamePlayerInputManager.Instance.InputJoined -= HandleInputJoined;

        if (_lobbyManager != null)
        {
            _lobbyManager.OnLobbyJoined -= HandleLobbyJoined;
            _lobbyManager.OnLobbyUpdated -= TryStartGame;
            _lobbyManager.OnPlayerJoined -= HandleLobbyPlayerChanged;
            _lobbyManager.OnPlayerLeft -= HandleLobbyPlayerChanged;
        }

        UnsubscribeFromPlayerUpdates();
    }

    private void HandleInputJoined(int index)
    {
        Debug.Log($"Input joined: {index}");
        var playerUI = Instantiate(_uiPreGameScreenPlayerPrefab, _parentCanvas.transform);
        var playerUIComponent = playerUI.GetComponent<UIPreGameScreenPlayer>();
        playerUIComponent.RegisterPlayerInput(GamePlayerInputManager.Instance.GetPlayerInput(index));
        playerUIComponent.OnReadyChanged += HandleReadyChanged;
        AddPlayerUI(playerUIComponent);
        if (IsOnline)
            RefreshLobbyPlayers();
    }

    private void HandleLobbyPlayerChanged(IPlayer player)
    {
        Debug.Log($"Lobby player changed: {player.id}, isReady: {player.isReady}");
        RefreshLobbyPlayers();
    }

    private void HandleLobbyJoined(ILobby lobby)
    {
        Debug.Log($"Joined lobby: code: {lobby.joinCode}, players: {lobby.players.Count}");
        RefreshLobbyPlayers();
    }

    private void RefreshLobbyPlayers()
    {
        var lobby = _lobbyManager != null ? _lobbyManager.CurrentLobby : null;
        var localPlayerId = lobby?.localPlayer?.id;
        var remotePlayers = new List<IPlayer>();

        if (lobby != null)
        {
            foreach (var player in lobby.players)
            {
                if (player.id != localPlayerId)
                    remotePlayers.Add(player);
            }
        }

        var firstRemoteSlot = Mathf.Min(ActivePlayerCount, PlayerUIObjects.Count);
        UnsubscribeFromPlayerUpdates();
        for (var i = firstRemoteSlot; i < PlayerUIObjects.Count; i++)
        {
            Destroy(PlayerUIObjects[i]);
            var playerIndex = i - firstRemoteSlot;
            var hasPlayer = playerIndex < remotePlayers.Count;
            var display = Instantiate(_vacantPlayerMultiplayerPrefab, _parentCanvas.transform);
            display.transform.position = new Vector3(i * 480, 540, 1);
            PlayerUIObjects[i] = display;

            if (hasPlayer)
                SubscribeToPlayerUpdates(remotePlayers[playerIndex], display);
        }
    }

    private void SubscribeToPlayerUpdates(IPlayer player, GameObject display)
    {
        Action updateDisplay = () =>
        {
            if (display != null && player != null)
                SetOnlinePlayerDisplay(display, player);
        };

        player.onPlayerUpdated += updateDisplay;
        player.onPlayerMetadataUpdated += updateDisplay;
        _playerUpdateHandlers[player] = updateDisplay;
        updateDisplay();
    }

    private void UnsubscribeFromPlayerUpdates()
    {
        foreach (var playerUpdate in _playerUpdateHandlers)
        {
            playerUpdate.Key.onPlayerUpdated -= playerUpdate.Value;
            playerUpdate.Key.onPlayerMetadataUpdated -= playerUpdate.Value;
        }

        _playerUpdateHandlers.Clear();
    }

    private static void SetOnlinePlayerDisplay(GameObject display, IPlayer player)
    {
        var nameLabel = display.transform.Find("NameLabel")?.GetComponent<TMP_Text>();
        var playerName = player.userData != null &&
                         player.userData.TryGetData(PlayerDisplayNameKey, out var customName) ? customName : null;
        nameLabel.text = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName;
        var readyLabel = display.transform.Find("ReadyLabel")?.GetComponent<TMP_Text>();
        if (readyLabel != null)
        {
            readyLabel.text = player.isReady ? "Ready" : "Not ready";
            readyLabel.color = player.isReady ? Color.green : Color.red;
        }
    }

    private void HandleReadyChanged(UIPreGameScreenPlayer player, bool isReady)
    {
        ReadyPlayerCount += isReady ? 1 : -1;

        if (IsOnline)
        {
            var localPlayer = _lobbyManager.CurrentLobby?.localPlayer;
            if (localPlayer?.userData != null)
            {
                localPlayer.userData.SetData(PlayerDisplayNameKey, player.PlayerName);
                localPlayer.SetReady(isReady);
            }
        }

        TryStartGame();
    }

    private void TryStartGame()
    {
        if (_isStartingGame)
            return;

        if (IsOnline)
        {
            var lobby = _lobbyManager?.CurrentLobby;
            if (lobby == null || lobby.players.Count < 2)
                return;

            foreach (var lobbyPlayer in lobby.players)
            {
                if (!lobbyPlayer.isReady)
                    return;
            }
        }
        else if (ActivePlayerCount < 2 || ReadyPlayerCount != ActivePlayerCount)
        {
            return;
        }

        if (!TryGetSelectedMap(out var sceneName))
            return;

        if (SceneTransition.Instance == null)
        {
            Debug.LogError("Cannot start the game because SceneTransition is missing.");
            return;
        }

        if (GameSettingsHolder.Instance != null)
        {
            var lobby = IsOnline ? GameLobbyManager.Instance.CurrentLobby : null;
            GameSettingsHolder.Instance.ExpectedPlayers = lobby != null ? lobby.players.Count : ActivePlayerCount;
        }

        _isStartingGame = true;
        if (IsOnline && GameLobbyManager.Instance.IsHost)
            GameLobbyManager.Instance.SetLobbyJoinable(false);

        Debug.Log("All players are ready. Starting the game...");
        SceneTransition.Instance.TransitionToScene(sceneName);
    }

    private bool TryGetSelectedMap(out string sceneName)
    {
        sceneName = null;
        var selectedMaps = GameSettingsHolder.Instance != null
            ? GameSettingsHolder.Instance.CurrentGameSettings.MapBools
            : null;

        if (IsOnline)
        {
            var lobby = GameLobbyManager.Instance?.CurrentLobby;
            if (lobby != null && lobby.lobbyData != null &&
                lobby.lobbyData.TryGetData("mapBools", out var mapSelection) &&
                !string.IsNullOrEmpty(mapSelection))
            {
                selectedMaps = new bool[mapSelection.Length];
                for (var i = 0; i < mapSelection.Length; i++)
                    selectedMaps[i] = mapSelection[i] == '1';
            }
        }

        if (selectedMaps == null || selectedMaps.Length == 0)
        {
            Debug.LogError("Cannot start the game because no map selection is available.");
            return false;
        }

        for (var i = 0; i < selectedMaps.Length; i++)
        {
            if (!selectedMaps[i])
                continue;

            sceneName = i == 8 ? "MapFootball" : $"Map{i + 1:00}";
            return true;
        }

        Debug.LogError("Cannot start the game because no map is selected.");
        return false;
    }

    public void InitializeUI(int maxCount)
    {
        PlayerUIObjects = new List<GameObject>();
        for (var i = 0; i < maxCount; i++)
        {
            var obj = Instantiate(IsOnline ? _vacantPlayerMultiplayerPrefab : _vacantPlayerPrefab, _parentCanvas.transform);
            obj.transform.position = new Vector3(i * 480, 540, 1);
            PlayerUIObjects.Add(obj);
        }

        if (IsOnline)
        {
            _uiLobbyCodeLabel.text = $"ID: {GameLobbyManager.Instance.CurrentLobby.joinCode}";
        }
        else
        {
            _uiLobbyCodeLabel.text = "";
        }
    }

    public void AddPlayerUI(UIPreGameScreenPlayer playerUI)
    {
        Destroy(PlayerUIObjects[ActivePlayerCount]);
        
        PlayerUIObjects[ActivePlayerCount] = playerUI.gameObject;
        playerUI.transform.SetParent(_parentCanvas.transform);
        playerUI.transform.position = new Vector3(ActivePlayerCount * 480, 540, 1);
        ActivePlayerCount++;
    }
    
    public void RemovePlayerAtIndex(int index)
    {
        PlayerUIObjects.RemoveAt(index);
        ActivePlayerCount--;
        
        // reposition remaining player UI objects
        for (var i = 0; i < PlayerUIObjects.Count; i++)
        {
            PlayerUIObjects[i].transform.position = new Vector3(i * 480, 540, 1);
        }
        
        // add a vacant player prefab to the end of the list
        var obj = Instantiate(IsOnline ? _vacantPlayerMultiplayerPrefab : _vacantPlayerPrefab, _parentCanvas.transform);
        obj.transform.position = new Vector3(ActivePlayerCount * 480, 540, 1);
        PlayerUIObjects.Add(obj);
    }
}