using System.Threading.Tasks;
using PurrNet.Lobby;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyScreenController : MonoBehaviour
{
    [SerializeField] private TMP_InputField _lobbyCodeInput;
    [SerializeField] private Button _joinByCodeButton;
    [SerializeField] private Button _createLobbyButton;

    private void OnEnable()
    {
        if (_joinByCodeButton != null)
            _joinByCodeButton.onClick.AddListener(JoinByCode);
        if (_createLobbyButton != null)
            _createLobbyButton.onClick.AddListener(OpenGameSettings);
    }

    private void OnDisable()
    {
        if (_joinByCodeButton != null)
            _joinByCodeButton.onClick.RemoveListener(JoinByCode);
        if (_createLobbyButton != null)
            _createLobbyButton.onClick.RemoveListener(OpenGameSettings);
    }

    private void JoinByCode()
    {
        var lobbyCode = _lobbyCodeInput != null ? _lobbyCodeInput.text.Trim() : string.Empty;
        if (string.IsNullOrEmpty(lobbyCode))
        {
            Debug.LogWarning("Enter a lobby code before joining.", this);
            return;
        }

        _ = JoinByCodeAsync(lobbyCode);
    }

    private async Task JoinByCodeAsync(string lobbyCode)
    {
        var lobbyManager = GameLobbyManager.Instance;
        if (lobbyManager == null)
        {
            Debug.LogError("Cannot join by code because GameLobbyManager is unavailable.", this);
            return;
        }

        if (_joinByCodeButton != null)
            _joinByCodeButton.interactable = false;

        try
        {
            if (!await lobbyManager.JoinLobbyViaCode(lobbyCode))
                return;

            if (SceneTransition.Instance == null)
            {
                Debug.LogError("Joined the lobby, but SceneTransition is unavailable.", this);
                return;
            }

            SceneTransition.Instance.TransitionToScene("Pre-GameScreen");
        }
        finally
        {
            if (_joinByCodeButton != null)
                _joinByCodeButton.interactable = true;
        }
    }

    private void OpenGameSettings()
    {
        if (SceneTransition.Instance == null)
        {
            Debug.LogError("Cannot open GameSettings because SceneTransition is unavailable.", this);
            return;
        }

        SceneTransition.Instance.TransitionToScene("GameSettings");
    }
}
