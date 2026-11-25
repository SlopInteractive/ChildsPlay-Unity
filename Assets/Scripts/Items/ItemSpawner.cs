using PurrNet;
using UnityEngine;

public class ItemSpawner : NetworkBehaviour
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private ItemPoolEntry[] _itemPool;
}
