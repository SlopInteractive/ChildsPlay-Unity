using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputDistributor : MonoBehaviour
{


// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void PlayerJoined()
    {
        Debug.Log("PlayerJoined");
        FindAnyObjectByType<SpaceManager>().IncrementPlayerCount();
    }

}
