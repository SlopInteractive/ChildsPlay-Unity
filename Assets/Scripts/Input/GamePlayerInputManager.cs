using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class GamePlayerInputManager : MonoBehaviour
{
    [SerializeField] private PlayerInputManager _unityInputManager;
    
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

    public void ChangeInputMode(bool multiplayer)
    {
        if (!multiplayer)
        {
            // remove all but the first player input
            for(int i = _playerInputs.Count - 1; i > 0; i--)
            {
                Destroy(_playerInputs[i].gameObject);
                _playerInputs.RemoveAt(i);
            }
        }
        
        if (multiplayer)
        {
            _unityInputManager.EnableJoining();
        }
        else
        {
            _unityInputManager.DisableJoining();
            
            // Ensure the first player input is enabled
            if (_playerInputs.Count == 0)
            {
                // Create a new player input for single-player mode
                var playerInput = _unityInputManager.JoinPlayer(0);
            }
        }
    }
    
    public void OnPlayerJoined(PlayerInput playerInput)
    {
        RegisterPlayerInput(playerInput.gameObject.GetComponent<HandledPlayerInput>());
    }
    
    public void RegisterPlayerInput(HandledPlayerInput playerInput)
    {
        playerInput.gameObject.transform.SetParent(transform);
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