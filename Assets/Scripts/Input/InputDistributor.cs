using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputDistributor : MonoBehaviour
{
    [SerializeField] private UIPreGameScreenManager _spaceManager;
    
    public void PlayerJoined()
    {
        // FindAnyObjectByType<SpaceManager>().IncrementPlayerCount();
        
    }
}
