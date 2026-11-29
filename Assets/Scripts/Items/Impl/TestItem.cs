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
    [SerializeField] private float _playerVelocityScale = 0.4f;
    [SerializeField] private float _throwForce = 5f;
    [SerializeField] private float _throwUpwardForce = 2f;
    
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
        throwDirection.y += 0.4f;
        
        // Apply force to the item based on the player's velocity
        var playerVelocity = player.GetComponent<Rigidbody2D>().linearVelocity;
        var throwAngle = new Vector2(playerVelocity.x * _playerVelocityScale, _throwUpwardForce) + throwDirection;
        
        _rigidbody.AddForce(throwAngle * _throwForce, ForceMode2D.Impulse);
    }
}
