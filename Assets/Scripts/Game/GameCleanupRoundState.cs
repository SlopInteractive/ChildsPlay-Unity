using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;

public class GameCleanupRoundState : PredictedStateNode<GameCleanupRoundState.State>
{
    public override void Enter()
    {
        Debug.Log("GameCleanupRoundState Start");
        predictionManager.hierarchy.Cleanup(); 
        machine.Next();
    }
    
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}
