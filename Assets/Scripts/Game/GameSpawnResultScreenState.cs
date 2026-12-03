using System.Collections;
using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;

public class GameSpawnResultScreenState : PredictedStateNode<GameCleanupRoundState.State>
{
    [SerializeField] private float _waitTime = 5f;
    [SerializeField] private UIScoreboard _uiScoreboard;
    
    public override void Enter()
    {
        Debug.Log("GameSpawnResultScreenState Start");
        
        _uiScoreboard.GenerateScoreboard();
        _uiScoreboard.PullDown();
        
        // Wait for a few seconds before transitioning to the next state
        predictionManager.StartCoroutine(WaitAndTransition(_waitTime));
    }

    private IEnumerator WaitAndTransition(float f)
    {
        yield return new WaitForSeconds(f);
        machine.Next();
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}