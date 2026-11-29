using System;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

[RequireComponent(typeof(PickupableItem), typeof(Rigidbody2D))]
public class TestItem : PredictedIdentity<TestItem.State>, IItem
{
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }

    private PickupableItem _pickupableItem;
    private Rigidbody2D _rigidbody;

    [Header("Throwing")]
    [SerializeField] private float _throwForce = 15f;
    [SerializeField] private float _throwUpwardProportion = 0.6f;
    
    private void Awake()
    {
        _pickupableItem = GetComponent<PickupableItem>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void OnPickup(PlayerMovement player)
    {
        Debug.Log("TestItem picked up by player: " + player.owner);
    }

    public void UseItem(PlayerMovement player)
    {
        Debug.Log("TestItem used by player: " + player.owner);
        _pickupableItem.DetachFromPlayer();
        
        var throwDirection = player.FacingLeft ? Vector2.left : Vector2.right;
        throwDirection.y += _throwUpwardProportion;
        
        _rigidbody.linearVelocity = Vector2.zero; // Reset velocity before applying throw force
        _rigidbody.AddForce(throwDirection * _throwForce, ForceMode2D.Impulse);
    }
}
