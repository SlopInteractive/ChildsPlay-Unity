using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class GamePlayerInputManager : MonoBehaviour
{
    public static GamePlayerInputManager Instance;
    private List<HandledPlayerInput> _playerInputs = new List<HandledPlayerInput>();
    public int PlayerInputCount => _playerInputs.Count;
    
    public event Action<int> InputJoined;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    public void OnPlayerJoined(PlayerInput playerInput)
    {
        RegisterPlayerInput(playerInput.gameObject.GetComponent<HandledPlayerInput>());
    }
    
    public void RegisterPlayerInput(HandledPlayerInput playerInput)
    {
        _playerInputs.Add(playerInput);
        InputJoined?.Invoke(_playerInputs.Count - 1);
    }
    
    public HandledPlayerInput GetPlayerInput(int index)
    {
        if (index < 0 || index >= _playerInputs.Count)
        {
            Debug.LogError($"Invalid player input index: {index}");
            return null;
        }
        
        return _playerInputs[index];
    }
}