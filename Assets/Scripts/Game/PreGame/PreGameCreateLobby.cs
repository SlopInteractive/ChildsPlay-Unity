using System;
using JetBrains.Annotations;
using UnityEngine;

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
    
    [CanBeNull] private GameLobbyManager _lobbyManager;
    
    private UISlider ModeSlider => IsOnline ? _onlineModeSlider : _offlineModeSlider;
    private UISlider RoundCountSlider => IsOnline ? _onlineRoundCountSlider : _offlineRoundCountSlider;
    
    private bool IsOnline => _lobbyManager != null;
    
    private void Start()
    {
        // Try to find a lobby manager in the scene
        _lobbyManager = FindAnyObjectByType<GameLobbyManager>();

        DisplayOptions();
    }
    
    public void OnCreateLobbyButtonClicked()
    {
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
        SceneTransition.Instance.LoadScene("Pre-GameScreen");
    }

    private void CreateOnlineLobby()
    {
        var meta = ConstructMeta();
        
        if (GameSettingsHolder.Instance == null)
        {
            var holder = new GameObject("GameSettingsHolder");
            holder.AddComponent<GameSettingsHolder>();
        }
        
        // _lobbyManager.CreateLobby("gu gu ga ga")
        GameSettingsHolder.Instance.CurrentGameSettings = meta;
        SceneTransition.Instance.LoadScene("Pre-GameScreen");
        // _lobbyManager.CreateLobby("goo goo ga ga", 4, PurrNet.Lobby.LobbyVisibility.Public);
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
