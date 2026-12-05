
using System;
using System.Linq;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public class ItemSpawner : PredictedIdentity<ItemSpawner.State>
{
    public struct State : IPredictedData<State>
    {
        public float SpawnTimer;

        public void Dispose() { }
    }

    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private ItemPoolEntry[] _itemPool;
    [SerializeField] private float _spawnInterval = 3f;

    protected override void Simulate(ref State state, float delta)
    {
        state.SpawnTimer += delta;

        if (state.SpawnTimer < _spawnInterval)
            return;

        state.SpawnTimer -= _spawnInterval;

        SpawnItems();
    }

    public void SpawnItems()
    {
        if (_itemPool == null || _itemPool.Length == 0)
            return;

        if (_spawnPoints == null || _spawnPoints.Length == 0)
            return;

        int itemIdx = GetRandomItemIdx();

        if (itemIdx < 0)
            return;

        int spawnPointIdx = GetRandomSpawnPointIdx();

        SpawnItem(itemIdx, spawnPointIdx);
    }

    public int GetRandomItemIdx()
    {
        int totalWeight = _itemPool.Sum(x => x.ChanceWeight);

        if (totalWeight <= 0)
            return -1;

        int roll = predictionManager.random.Next(0, totalWeight);

        for (int i = 0; i < _itemPool.Length; i++)
        {
            roll -= _itemPool[i].ChanceWeight;

            if (roll < 0)
                return i;
        }

        return -1;
    }

    public int GetRandomSpawnPointIdx()
    {
        return predictionManager.random.Next(0, _spawnPoints.Length);
    }

    public void SpawnItem(int itemIdx, int transformIdx)
    {
        var spawnTransform = _spawnPoints[transformIdx];

        predictionManager.hierarchy.Create(
            _itemPool[itemIdx].ItemPrefab,
            spawnTransform.position,
            spawnTransform.rotation
        );
    }
}
