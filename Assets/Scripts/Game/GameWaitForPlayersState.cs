using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;

public class GameWaitForPlayersState : PredictedStateNode<GameWaitForPlayersState.State>
{
    [SerializeField] private int _requiredPlayers = 2;

    protected override void StateSimulate(ref State state, float delta)
    {
        var requiredPlayers = _requiredPlayers;
        if (GameLobbyManager.Instance == null)
        {
            // Local co-op inputs share one predicted network player.
            requiredPlayers = 1;
        }
        else if (GameSettingsHolder.Instance != null && GameSettingsHolder.Instance.ExpectedPlayers > 0)
        {
            requiredPlayers = GameSettingsHolder.Instance.ExpectedPlayers;
        }

        if (predictionManager.players.currentState.players.Count >= requiredPlayers)
        {
            machine.Next();
        }
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}
