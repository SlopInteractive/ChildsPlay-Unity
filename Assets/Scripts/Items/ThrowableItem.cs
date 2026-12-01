using System;
using PurrNet.Prediction;
using UnityEngine;

[RequireComponent(typeof(PickupableItem), typeof(Rigidbody2D))]
public class ThrowableItem : PredictedIdentity<PickupableItem.State>
{
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
    
    private PickupableItem _pickupableItem;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _pickupableItem = GetComponent<PickupableItem>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    [Header("Throwing")]
    [SerializeField] private float _throwForce = 15f;
    [SerializeField] private float _throwUpwardProportion = 0.6f;
    
    public void ThrowItem(PlayerMovement player)
    {
        _pickupableItem.DetachFromPlayer();
        
        var throwDirection = player.currentState.FacingLeft ? Vector2.left : Vector2.right;
        throwDirection.y += _throwUpwardProportion;
        
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.AddForce(throwDirection * _throwForce, ForceMode2D.Impulse);
    }
}