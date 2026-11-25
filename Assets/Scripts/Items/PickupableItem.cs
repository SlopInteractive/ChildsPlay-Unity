using System;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public class PickupableItem : PredictedIdentity<PickupableItem.State>
{
    [SerializeField] private Collider2D _collider;
    [SerializeField] private Rigidbody2D _rigidbody;
    
    private IItem _itemComponent;

    private bool _pickupable = true;
    private bool _pickedUp = false;
    
    protected override void LateAwake()
    {
        _itemComponent = GetComponent<IItem>();
        if (_itemComponent == null)
        {
            throw new Exception("Item prefab does not have an IItem component.");
        }
        
        Debug.Log("Item: " + _itemComponent.GetType().Name + " has been initialized.");
    }
    
    public void OnPickup(PlayerMovement player)
    {
        if (!_pickupable || _pickedUp) return;

        _pickedUp = true;
        _collider.enabled = false;
        // set rb to kinematic to prevent physics interactions
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody.mass = 0; // Loll
        
        // Parent the item to the player's ItemHoldPoint transform
        transform.SetParent(player.ItemHoldPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        
        _itemComponent.OnPickup(player);
    }
    
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}