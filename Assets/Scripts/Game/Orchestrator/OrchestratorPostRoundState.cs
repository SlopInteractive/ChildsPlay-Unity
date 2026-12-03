using System.Collections;
using PurrNet.StateMachine;
using UnityEngine;

public class OrchestratorPostRoundState : StateNode
{
    [SerializeField] UIScoreboard _uiScoreboard;
    [SerializeField] private float _waitTime = 5f;
    
    public override void Enter()
    {
        _uiScoreboard.GenerateScoreboard();
        _uiScoreboard.PullDown();

        if (!networkManager.isServer) return;
        networkManager.StartCoroutine(WaitAndTransition(_waitTime));
    }
    
    private IEnumerator WaitAndTransition(float f)
    {
        yield return new WaitForSeconds(f);
        machine.Next();
    }
}