using System;
using PurrNet;
using UnityEngine;

public class PlayerPingNetBehavior : NetworkBehaviour
{
    public readonly SyncVar<int> PingMs = new(0, 1f, ownerAuth: true);

    private float _next;

    private void Update()
    {
        if (!isOwner || !isSpawned || Time.unscaledTime < _next) return;

        _next = Time.unscaledTime + 1f;
        var nm = networkManager;
        PingMs.value = nm.isServer ? 0 : Mathf.RoundToInt((float)nm.tickModule.rtt * 1000.0f);
        // Debug.Log("Player ping: " + pingMs.value + "ms");
    }
}
