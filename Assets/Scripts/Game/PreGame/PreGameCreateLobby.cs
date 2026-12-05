using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using JetBrains.Annotations;
using PurrNet.Lobby;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PreGameCreateLobby : MonoBehaviour
{
    
    [Header("Online")]
    [SerializeField] private GameObject _selectionsOnline;
    [SerializeField] private UISlider _onlineModeSlider;
    [SerializeField] private UISlider _onlineRoundCountSlider;
    
    [Header("Offline")]
    [SerializeField] private GameObject _selectionsOffline;
    [SerializeField] private UISlider _offlineModeSlider;
    [SerializeField] private UISlider _offlineRoundCountSlider;
    
    [Header("Common")]
    [SerializeField] private UIGameSettingsSelection _itemSelection;
    [SerializeField] private UIGameSettingsSelection _mapSelection;
    [SerializeField] private Button _createLobbyButton;
    [SerializeField] private TextMeshProUGUI _createLobbyButtonText;
    
    [CanBeNull] private GameLobbyManager _lobbyManager;
    
    private UISlider ModeSlider => IsOnline ? _onlineModeSlider : _offlineModeSlider;
    private UISlider RoundCountSlider => IsOnline ? _onlineRoundCountSlider : _offlineRoundCountSlider;
    
    private bool IsOnline => _lobbyManager != null;
    
    private void Start()
    {
        // Try to find a lobby manager in the scene
        _lobbyManager = FindAnyObjectByType<GameLobbyManager>();

        if (IsOnline)
        {
            _lobbyManager!.OnError += error =>
            {
                Debug.LogError($"Lobby Error: {error}");
            };   
        }
        
        DisplayOptions();
    }
    
    public void OnCreateLobbyButtonClicked()
    {
        _createLobbyButton.interactable = false;
        _createLobbyButtonText.text = "Creating...";

        if  (IsOnline) 
        {
            CreateOnlineLobby();
        }
        else
        {
            CreateOfflineLobby();
        }
    }

    private void CreateOfflineLobby()
    {
        var meta = ConstructMeta();
        
        if (GameSettingsHolder.Instance == null)
        {
            var holder = new GameObject("GameSettingsHolder");
            holder.AddComponent<GameSettingsHolder>();
        }
        
        GameSettingsHolder.Instance.CurrentGameSettings = meta;
        SceneTransition.Instance.TransitionToScene("Pre-GameScreen");
    }

    private void CreateOnlineLobby()
    {
        var meta = ConstructMeta();

        if (GameSettingsHolder.Instance == null)
        {
            Debug.LogError("GameSettingsHolder instance is null. This shouldnt happen unless testing...");
            
            var holder = new GameObject("GameSettingsHolder");
            holder.AddComponent<GameSettingsHolder>();
        }

        _ = CreateAndJoinOnlineLobby(meta);
    }

    private async Task CreateAndJoinOnlineLobby(GameMetadata meta)
    {
        var lobbyName = GameSettingsHolder.Instance.LobbyName;
        var maxPlayers = 4;
        
        // Create the lobby
        var lobbyCreated = await _lobbyManager.CreateLobby(lobbyName, maxPlayers, LobbyVisibility.Public, meta.ToDictionary());
        if (!lobbyCreated)
        {
            _createLobbyButton.interactable = true;
            _createLobbyButtonText.text = "Failed to create";
            return;
        }

        _lobbyManager.SetLobbyJoinable(true);
        Debug.Log("Successfully created and joined the lobby.");
        // Load the pre-game screen
        SceneTransition.Instance.TransitionToScene("Pre-GameScreen");
    }

    private GameMetadata ConstructMeta()
    {
        var meta = new GameMetadata
        {
            Mode = (GameMetadata.GameMode)GameMetadata.ModeFromString(ModeSlider.GetCurrentValue()),
            ItemBools = _itemSelection.buttonBools,
            MapBools = _mapSelection.buttonBools,
            RoundCount = int.Parse(RoundCountSlider.GetCurrentValue())
        };
        
        return meta;
    }

    private void DisplayOptions()
    {
        if (IsOnline)
        {
            _selectionsOffline.SetActive(false);
            _selectionsOnline.SetActive(true);
        }
        else
        {
            _selectionsOffline.SetActive(true);
            _selectionsOnline.SetActive(false);
        }
    }
}
