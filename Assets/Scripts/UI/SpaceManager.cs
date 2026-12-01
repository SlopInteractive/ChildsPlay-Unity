using System.Collections.Generic;
using UnityEngine;

public class SpaceManager : MonoBehaviour
{
    private int _playerCount = 0;

    [SerializeField] GameObject _vacantPlayerPrefab;
    List<GameObject> _vacantPlayers = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            _vacantPlayers.Add(Instantiate(_vacantPlayerPrefab, FindAnyObjectByType<Canvas>().transform));
            _vacantPlayers[i].transform.position = new Vector3(960 + i * 480, 1080, 1);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void IncrementPlayerCount()
    {
        _playerCount++;
        if (_vacantPlayers.Count > 0)
        {
            Destroy(_vacantPlayers[0]);
            _vacantPlayers.RemoveAt(0);
        }
    }
    public int GetPlayerCount()
    {
        return _playerCount;
    }
}
