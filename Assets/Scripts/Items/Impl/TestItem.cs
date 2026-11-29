using System;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

[RequireComponent(typeof(ThrowableItem))]
public class TestItem : PredictedIdentity<TestItem.State>, IItem
{
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }

    private ThrowableItem _throwableItem;
    private PickupableItem _pickupableItem;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _throwableItem = GetComponent<ThrowableItem>();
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
        _throwableItem.ThrowItem(player);
    }
}
