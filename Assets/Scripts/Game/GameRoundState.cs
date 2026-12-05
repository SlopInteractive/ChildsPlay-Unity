using System;
using PurrNet;
using PurrNet.Pooling;
using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;
using Object = System.Object;

public class GameRoundState : PredictedStateNode<GameRoundState.State>
{
    public static PlayerID? LastRoundWinner { get; private set; }
    
    public override void Enter()
    {
        Debug.Log("GameRoundState Start");

        if (predictionManager.isServer)
            LastRoundWinner = null;
        
        var scoreboard = FindAnyObjectByType<UIScoreboard>(); 
        if (scoreboard != null && scoreboard.PulledDown)
            scoreboard.PullUp();
        
        currentState.Players = DisposableList<PlayerID>.Create(predictionManager.players.currentState.players);
    }

    private void Awake()
    {
        PlayerMovement.OnPlayerDeath += OnPlayerDeath;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        PlayerMovement.OnPlayerDeath -= OnPlayerDeath;
    }

    private void OnPlayerDeath(PlayerID? owner)
    {
        if(machine.currentStateNode is not GameRoundState state || state != this) return;
        
        if (!owner.HasValue) return;
        
        currentState.Players.Remove(owner.Value);
        
        if (currentState.Players.Count <= 1) {
            if (predictionManager.isServer)
                LastRoundWinner = currentState.Players.Count == 1 ? currentState.Players[0] : null;
            machine.Next();
        }
    }

    public struct State : IPredictedData<State>
    {
        public DisposableList<PlayerID> Players;
        
        public void Dispose()
        {
            Players.Dispose();
        }
    }
}