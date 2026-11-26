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
        
        _rigidbody.AddForce(throwDirection * 5f, ForceMode2D.Impulse);
    }
}
