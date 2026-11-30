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
    
    public bool PickedUp => currentState.CurrentItemHolder != null;

    public Action OnPickedUp;
    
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
        // Assert.IsNotNull(currentState.CurrentItemHolder, "Cannot detach item from player because it is not currently held by any player.");

        transform.SetParent(null);
        EnablePhysics();

        //var player = currentState.CurrentItemHolder.TryGetIdentity<PlayerMovement>(predictionManager);
        //player.currentState.HoldingItem = false; // Reset the player's holding item state
        //currentState.CurrentItemHolder = null;

        //Debug.Log(player);

        if (!currentState.CurrentItemHolder.TryGetIdentity<PlayerMovement>(predictionManager, out PlayerMovement player))
        {
            Debug.LogError("Failed to detach from player!");
            return;
        }
        player.DetachItem();

        // TODO: Maybe some items could be pickupable after use?
    }
    
    public void DisablePhysics()
    {
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _collider.enabled = false;
    }
    
    public void EnablePhysics()
    {
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.mass = _savedItemMass;
        _collider.enabled = true;
    }
    
    public void OnPickup(PlayerMovement player)
    {
        if (!currentState.Pickupable || PickedUp) return;

        currentState.CurrentItemHolder = player.id;
        currentState.Pickupable = false; // performance wise it could be better to just disable the script or something but this works

        DisablePhysics();
        
        _savedItemMass = _rigidbody.mass; // WARNING: hack, but should be fine as long as I don't change the mass of the item on runtime...
        _rigidbody.mass = 0; // Loll
        
        transform.SetParent(player.ItemHoldPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        
        OnPickedUp?.Invoke();
        _itemComponent.OnPickup(player);
    }

    protected override State GetInitialState()
    {
        return new State
        {
            CurrentItemHolder = null,
            Pickupable = true
        };
    }

    public struct State : IPredictedData<State>
    {
        public PredictedComponentID? CurrentItemHolder;
        public bool Pickupable;
        
        public void Dispose()
        {
        }
    }
}