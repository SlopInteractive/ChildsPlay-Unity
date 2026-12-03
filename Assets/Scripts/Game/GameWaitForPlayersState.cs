using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;

public class GameWaitForPlayersState : PredictedStateNode<GameWaitForPlayersState.State>
{
    [SerializeField] private int _requiredPlayers = 2;
    
    protected override void StateSimulate(ref State state, float delta)
    {
        if (predictionManager.players.currentState.players.Count >= _requiredPlayers)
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
