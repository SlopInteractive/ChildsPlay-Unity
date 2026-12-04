using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class UIPreGameScreenManager : MonoBehaviour
{
    [SerializeField] private Canvas _parentCanvas;
    [SerializeField] private GameObject _vacantPlayerPrefab;
    [SerializeField] private GameObject _uiPreGameScreenPlayerPrefab;
    
    public List<GameObject> PlayerUIObjects;
    public int ActivePlayerCount = 0;

    public int ReadyPlayerCount = 0;

    public bool IsOnline = false;
    
    private void Start()
    {
        GamePlayerInputManager.Instance.InputJoined += index =>
        {
            var playerUI = Instantiate(_uiPreGameScreenPlayerPrefab, _parentCanvas.transform);
            playerUI.transform.SetParent(_parentCanvas.transform);
            
            var playerUIComponent = playerUI.GetComponent<UIPreGameScreenPlayer>();
            playerUIComponent.RegisterPlayerInput(GamePlayerInputManager.Instance.GetPlayerInput(index));
            
            playerUIComponent.OnReadyChanged += (player, isReady) =>
            {
                Debug.Log($"Player {index} ready state changed to: {isReady}");
                
                ReadyPlayerCount += isReady ? 1 : -1;
                if (ActivePlayerCount >= 2 && ReadyPlayerCount == ActivePlayerCount)
                {
                    Debug.Log("All players are ready! Starting the game...");
                    // Trigger the game start logic here
                }
            };
            
            AddPlayerUI(playerUIComponent);
        };
        
        InitializeUI(4);
        
        // if GameLobbyManager exists its online
        IsOnline = GameLobbyManager.Instance != null;
        GamePlayerInputManager.Instance.ChangeInputMode(!IsOnline);
    }
    
    public void InitializeUI(int maxCount)
    {
        PlayerUIObjects = new List<GameObject>();
        for (var i = 0; i < maxCount; i++)
        {
            var obj = Instantiate(_vacantPlayerPrefab, _parentCanvas.transform);
            obj.transform.position = new Vector3(i * 480, 540, 1);
            PlayerUIObjects.Add(obj);
        }
    }

    public void AddPlayerUI(UIPreGameScreenPlayer playerUI)
    {
        Destroy(PlayerUIObjects[ActivePlayerCount]);
        
        PlayerUIObjects[ActivePlayerCount] = playerUI.gameObject;
        playerUI.transform.SetParent(_parentCanvas.transform);
        playerUI.transform.position = new Vector3(ActivePlayerCount * 480, 540, 1);
        ActivePlayerCount++;
    }
    
    public void RemovePlayerAtIndex(int index)
    {
        PlayerUIObjects.RemoveAt(index);
        ActivePlayerCount--;
        
        // reposition remaining player UI objects
        for (var i = 0; i < PlayerUIObjects.Count; i++)
        {
            PlayerUIObjects[i].transform.position = new Vector3(i * 480, 540, 1);
        }
        
        // add a vacant player prefab to the end of the list
        var obj = Instantiate(_vacantPlayerPrefab, _parentCanvas.transform);
        obj.transform.position = new Vector3(ActivePlayerCount * 480, 540, 1);
        PlayerUIObjects.Add(obj);
    }
}