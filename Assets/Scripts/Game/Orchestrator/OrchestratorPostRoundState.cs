using System.Collections;
using PurrNet;
using PurrNet.Lobby;
using PurrNet.StateMachine;
using UnityEngine;

public class OrchestratorPostRoundState : StateNode
{
    [SerializeField] UIScoreboard _uiScoreboard;
    [SerializeField] private float _waitTime = 5f;
    
    public override void Enter()
    {
        if (!_uiScoreboard)
            _uiScoreboard = FindAnyObjectByType<UIScoreboard>();

        if (!_uiScoreboard)
        {
            Debug.LogError("Post-round state cannot update the scoreboard because UIScoreboard is missing.");
            return;
        }

        var lobby = GameLobbyManager.Instance != null ? GameLobbyManager.Instance.CurrentLobby : null;
        if (lobby != null)
            _uiScoreboard.SetPlayersFromLobby(lobby);

        _uiScoreboard.ConfigureRoundCount();
        _uiScoreboard.GenerateScoreboard();
        _uiScoreboard.PullDown();

        if (networkManager.isServer)
            AwardRoundWinner(lobby);

        if (!networkManager.isServer) return;
        networkManager.StartCoroutine(WaitAndTransition(_waitTime));
    }

    private void AwardRoundWinner(ILobby lobby)
    {
        var winner = GameRoundState.LastRoundWinner;
        if (!winner.HasValue)
        {
            Debug.LogWarning("No round winner was recorded; no score was awarded.");
            return;
        }

        if (lobby == null)
        {
            Debug.LogWarning("Cannot award the round because there is no active lobby.");
            return;
        }

        string lobbyPlayerId;
        if (winner.Value == networkManager.localPlayer)
        {
            lobbyPlayerId = lobby.localPlayer?.id;
        }
        else if (networkManager.authenticator is LobbyAuthenticator authenticator &&
                 networkManager.playerModule.TryGetConnection(winner.Value, out var connection) &&
                 authenticator.TryGetPlayerID(connection, out var playerId))
        {
            lobbyPlayerId = playerId;
        }
        else
        {
            lobbyPlayerId = null;
        }

        if (string.IsNullOrEmpty(lobbyPlayerId))
        {
            Debug.LogError($"Could not map round winner '{winner.Value}' to a lobby player.");
            return;
        }

        foreach (var appearance in FindObjectsByType<PlayerAppearanceNetBehavior>(FindObjectsSortMode.None))
        {
            if (appearance.owner != winner.Value)
                continue;

            appearance.BroadcastRoundWinner(lobbyPlayerId);
            return;
        }

        Debug.LogError($"Could not find the spawned player object for round winner '{winner.Value}'.");
    }
    
    private IEnumerator WaitAndTransition(float f)
    {
        yield return new WaitForSeconds(f);

        if (_uiScoreboard.MatchFinished)
        {
            networkManager.sceneModule.LoadSceneAsync("MatchEndDEADLINE");
            yield break;
        }

        machine.Next();
    }
}