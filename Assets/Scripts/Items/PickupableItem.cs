using System;
using JetBrains.Annotations;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;
using UnityEngine.Assertions;

public class PickupableItem : PredictedIdentity<PickupableItem.State>
{
    [SerializeField] private Collider2D _collider;
    [SerializeField] private Rigidbody2D _rigidbody;
    
    private IItem _itemComponent;
    
    private float _savedItemMass = 1f;
    
    private bool PickedUp => currentState.CurrentItemHolder != null;

    private bool _pickupable = true;
    
    protected override void LateAwake()
    {
        _itemComponent = GetComponent<IItem>();
        if (_itemComponent == null)
        {
            throw new Exception("Item prefab does not have an IItem component.");
        }
        
        Debug.Log("Item: " + _itemComponent.GetType().Name + " has been initialized.");
    }

    public void DetachFromPlayer()
    {
        Assert.IsNotNull(currentState.CurrentItemHolder, "Cannot detach item from player because it is not currently held by any player.");
        
        transform.SetParent(null);
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.mass = _savedItemMass; // Reset mass to default
        _collider.enabled = true;
        
        currentState.CurrentItemHolder = null;
        
        // TODO: Maybe some items could be pickupable after use?
    }
    
    public void OnPickup(PlayerMovement player)
    {
        if (!_pickupable || PickedUp) return;

        currentState.CurrentItemHolder = player;
        _pickupable = false; // performance wise it could be better to just disable the script or something but this works
        
        _collider.enabled = false;
        // set rb to kinematic to prevent physics interactions
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        
        _savedItemMass = _rigidbody.mass;
        _rigidbody.mass = 0; // Loll
        
        transform.SetParent(player.ItemHoldPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        
        _itemComponent.OnPickup(player);
    }
    
    public struct State : IPredictedData<State>
    {
        [CanBeNull] public PlayerMovement CurrentItemHolder;
        
        public void Dispose()
        {
        }
    }
}