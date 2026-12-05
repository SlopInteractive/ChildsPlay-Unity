using PurrNet.Lobby;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILobbyEntry : MonoBehaviour
{
    public string LobbyName;
    public string LobbyCode;
    public string LobbyId;

    [SerializeField]
    private TextMeshProUGUI _nameLabel;

    [SerializeField]
    private TextMeshProUGUI _codeLabel;

    [SerializeField]
    private Button _button;

    void Start()
    {
        _button.onClick.AddListener(OnJoin);
    }

    public void SetLobby(LobbyInfo lobby)
    {
        LobbyName = lobby.name;
        LobbyCode = lobby.code;
        LobbyId = lobby.id;

        _nameLabel.text = LobbyName;
        _codeLabel.text = LobbyCode;
        _button.interactable = lobby.joinable &&
                               (lobby.maxPlayers <= 0 || lobby.playerCount < lobby.maxPlayers);
    }

    public async void OnJoin()
    {
        if (!_button.interactable || string.IsNullOrEmpty(LobbyId))
            return;

        var lobbyManager = GameLobbyManager.Instance;
        if (lobbyManager == null)
        {
            Debug.LogError("Cannot join lobby because GameLobbyManager is not available.", this);
            return;
        }

        _button.interactable = false;
        if (!await lobbyManager.JoinLobby(LobbyId))
        {
            Debug.LogWarning($"Could not join lobby {LobbyName} ({LobbyId}).", this);
            _button.interactable = true;
            return;
        }

        SceneTransition.Instance.TransitionToScene("Pre-GameScreen");
    }
}
