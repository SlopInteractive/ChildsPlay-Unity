using PurrNet;
using PurrNet.Modules;
using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameCleanupRoundState : PredictedStateNode<GameCleanupRoundState.State>
{
    public override void Enter()
    {
        Debug.Log("GameCleanupRoundState Start");
        
        // Find OrchestratorRoundState and call EndRound() on it
        var orchestratorRoundState = FindAnyObjectByType<OrchestratorRoundState>();
        if (orchestratorRoundState != null) 
        {
            orchestratorRoundState.EndRound();
        }
        else
        {
            Debug.LogWarning("OrchestratorRoundState not found in the scene.");
        }
    }
    
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}
