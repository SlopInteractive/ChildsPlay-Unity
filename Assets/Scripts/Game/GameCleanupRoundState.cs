using PurrNet;
using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameCleanupRoundState : PredictedStateNode<GameCleanupRoundState.State>
{
    public override void Enter()
    {
        Debug.Log("GameCleanupRoundState Start");
        
        // Reload the scene to reset the game state
        NetworkManager.main.sceneModule.LoadSceneAsync(SceneManager.GetActiveScene().name);
        machine.Next();
    }
    
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}
