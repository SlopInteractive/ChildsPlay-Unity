using System;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public class ItemSpawner : PredictedIdentity<ItemSpawner.ItemSpawnerState>
{
    public struct ItemSpawnerState : IPredictedData<ItemSpawnerState>
    {
        public void Dispose() { }
    }
    
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private ItemPoolEntry[] _itemPool;

    public void SpawnItems()
    {
        // if (!isServer) return;
        
        for(int i = 0; i < _itemPool.Length; i++)
        {
            if (_itemPool[i].ItemPrefab == null)
            {
                Debug.LogError($"ItemSpawner: ItemPrefab is null for item pool entry at index {i}. Please assign a valid prefab.");
            }
            
            Debug.Log($"ItemSpawner: Spawning item '{_itemPool[i].ItemPrefab.name}' at spawn point '{_spawnPoint.position}'");

            predictionManager.hierarchy.Create(_itemPool[i].ItemPrefab, _spawnPoint.position, _spawnPoint.rotation);
        }
    }
}
