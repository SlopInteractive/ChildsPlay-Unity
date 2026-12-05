using System;
using System.Collections;
using PurrNet.Lobby;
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

            if (player == predictionManager.localPlayer && GameLobbyManager.Instance != null)
            {
                var lobbyPlayer = GameLobbyManager.Instance.CurrentLobby?.localPlayer;
                if (TryGetClothingSelection(lobbyPlayer, out var hair, out var eyes, out var shirt, out var shoes))
                {
                    if (x.TryGetComponent(predictionManager, out PlayerAppearanceNetBehavior appearance))
                        appearance.SetAppearance(hair, eyes, shirt, shoes);
                    else
                        Debug.LogError("Spawned player prefab is missing PlayerAppearanceNetBehavior.");
                }
            }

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

    private static bool TryGetClothingSelection(
        IPlayer player,
        out int hair,
        out int eyes,
        out int shirt,
        out int shoes)
    {
        hair = eyes = shirt =         shoes = 0;
        var metadata = player?.userData;
        if (metadata == null ||
            !metadata.TryGetData(PlayerSpriteManager.ClothingSelectionKey, out var clothingSelection))
        {
            Debug.LogWarning("Lobby player has no saved clothing selection; using the default player appearance.");
            return false;
        }

        var parsed = PlayerSpriteManager.TryParseClothingSelection(
            clothingSelection, out hair, out eyes, out shirt, out shoes);
        if (!parsed)
            Debug.LogWarning($"Lobby player '{player.id}' has invalid clothing selection metadata; using the default appearance.");

        return parsed;
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}
