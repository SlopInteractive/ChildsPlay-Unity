using System;
using System.Linq;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public class ItemSpawner : PredictedIdentity<ItemSpawner.State>
{
    public struct State : IPredictedData<State>
    {
        public bool Spawned;
        
        public void Dispose() { }
    }
    
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private ItemPoolEntry[] _itemPool;

    protected override void Simulate(ref State state, float delta)
    {
        if (state.Spawned) return;
        
        SpawnItems();
        state.Spawned = true;
    }

    public void SpawnItems()
    {
        SpawnItem(GetRandomItemIdx(), GetRandomSpawnPointIdx());
    }

    public int GetRandomItemIdx()
    {
        var totalItemPoolOdds = _itemPool.Sum((x) => x.ChanceWeight);
        var x = predictionManager.random.Next(0, totalItemPoolOdds+1);

        int idx = 0;
        while(x - _itemPool[idx].ChanceWeight > 0)
        {
            x -= _itemPool[idx++].ChanceWeight;
        }

        return idx;
    }

    public int GetRandomSpawnPointIdx()
    {
        return predictionManager.random.Next(0, _spawnPoints.Length);
    }

    public void SpawnItem(int itemIdx, int transformIdx)
    {
        var transform = _spawnPoints[transformIdx];
        predictionManager.hierarchy.Create(_itemPool[itemIdx].ItemPrefab, transform.position, transform.rotation);
    }
}
