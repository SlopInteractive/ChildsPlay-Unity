using System;
using System.Collections;
using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;

public class GameSpawnPlayersState : PredictedStateNode<GameSpawnPlayersState.State>
{
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    
    [SerializeField] ItemSpawner _itemSpawner;
    
    public override void Enter()
    {
        var arenaEssentials = FindAnyObjectByType<ArenaEssentials>();
        _spawnPoints = arenaEssentials.SpawnPoints;
        _itemSpawner = arenaEssentials.ItemSpawner;
        
        for(var i = 0; i < predictionManager.players.currentState.players.Count; i++)
        {
            var player = predictionManager.players.currentState.players[i];
            var spawnPoint = _spawnPoints[i % _spawnPoints.Length];

            var x = predictionManager.hierarchy.Create(_playerPrefab, spawnPoint.position, spawnPoint.rotation, player);
            
            // get transform
            if (x.TryGetComponent(predictionManager, out Transform transform))
            {
                arenaEssentials.TargetGroup.AddMember(transform, 0.5f, 1f);
            }
        }
    
        // _itemSpawner.SpawnItems();
        machine.Next();
    }
    

    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}
