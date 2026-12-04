using System.Collections.Generic;
using UnityEngine;

public class SpaceManager : MonoBehaviour
{
    private int _playerCount = 0;

    [SerializeField] GameObject _vacantPlayerPrefab;
    
    // private List<GameObject> _vacantPlayers = new List<GameObject>();
    
    void Start()
    {
        // for (int i = 0; i < 4; i++)
        // {
        //     _vacantPlayers.Add(Instantiate(_vacantPlayerPrefab, FindAnyObjectByType<Canvas>().transform));
        // }
        
    }
    
    public void IncrementPlayerCount()
    {
        // _playerCount++;
        // if (_vacantPlayers.Count > 0)
        // {
        //     Destroy(_vacantPlayers[0]);
        //     _vacantPlayers.RemoveAt(0);
        // }
    }
    
    public void RemovePlayer(int playerIndex)
    {
        // if (playerIndex >= 0 && playerIndex < _vacantPlayers.Count)
        // {
        //     Destroy(_vacantPlayers[playerIndex]);
        // }
    }

    public int GetPlayerCount()
    {
        return _playerCount;
    }
}
