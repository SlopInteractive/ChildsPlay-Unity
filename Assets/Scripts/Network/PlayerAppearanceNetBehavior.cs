using PurrNet;
using UnityEngine;

public class PlayerAppearanceNetBehavior : NetworkBehaviour
{
    [SerializeField] private PlayerSpriteManager _playerSprite;

    public void SetAppearanceFromServer(int hair, int eyes, int shirt, int shoes)
    {
        if (!isServer)
        {
            Debug.LogWarning("Only the server can set a player's appearance.", this);
            return;
        }

        SetAppearanceObserversRpc(hair, eyes, shirt, shoes);
    }

    public void BroadcastRoundWinner(string lobbyPlayerId)
    {
        if (!isServer || string.IsNullOrWhiteSpace(lobbyPlayerId))
            return;

        RoundWinnerObserversRpc(lobbyPlayerId);
    }

    [ObserversRpc(runLocally: true, bufferLast: true)]
    private void SetAppearanceObserversRpc(int hair, int eyes, int shirt, int shoes)
    {
        _playerSprite.SetClothingSelection(hair, eyes, shirt, shoes);
    }

    [ObserversRpc(runLocally: true)]
    private void RoundWinnerObserversRpc(string lobbyPlayerId)
    {
        var scoreboard = FindAnyObjectByType<UIScoreboard>();
        if (!scoreboard)
        {
            Debug.LogError("Cannot award the round because UIScoreboard is missing.", this);
            return;
        }

        var lobby = GameLobbyManager.Instance != null ? GameLobbyManager.Instance.CurrentLobby : null;
        if (lobby == null)
        {
            Debug.LogError("Cannot award the round because the lobby is unavailable.", this);
            return;
        }

        scoreboard.SetPlayersFromLobby(lobby);
        scoreboard.AwardWinByPlayerId(lobbyPlayerId);
        scoreboard.SaveFinalStandings();
    }
}
