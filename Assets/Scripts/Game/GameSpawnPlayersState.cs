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

        var players = predictionManager.players.currentState.players;
        var inputManager = GamePlayerInputManager.Instance;
        var isLocalMultiplayer = GameLobbyManager.Instance == null;
        var spawnCount = isLocalMultiplayer && inputManager != null
            ? Mathf.Max(players.Count, inputManager.PlayerInputCount)
            : players.Count;

        for (var i = 0; i < spawnCount; i++)
        {
            var player = isLocalMultiplayer ? players[0] : players[i];
            var spawnPoint = _spawnPoints[i % _spawnPoints.Length];

            var x = predictionManager.hierarchy.Create(_playerPrefab, spawnPoint.position, spawnPoint.rotation, player);
            
            if (x.TryGetComponent(predictionManager, out Transform transform))
            {
                arenaEssentials.TargetGroup.AddMember(transform, 0.5f, 1f);
            }

            if (!x.TryGetComponent(predictionManager, out PlayerMovement playerMovement)) continue;

            if (inputManager == null)
            {
                if (player == predictionManager.localPlayer)
                {
                    Debug.LogError("Cannot assign player input because GamePlayerInputManager is missing.");
                }
                continue;
            }

            var inputIndex = i;
            if (player == predictionManager.localPlayer && inputIndex >= inputManager.PlayerInputCount)
            {
                inputIndex = 0;
            }
            
            if (inputIndex < inputManager.PlayerInputCount)
            {
                playerMovement.SetPlayerInput(inputManager.GetPlayerInput(inputIndex));
            }
            else if (player == predictionManager.localPlayer)
            {
                Debug.LogError($"Cannot assign input to local player {player}: no player input is available.");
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
