using System;
using JetBrains.Annotations;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;
using UnityEngine.Assertions;

[RequireComponent(typeof(PredictedViewAttachment))]
public class PickupableItem : PredictedIdentity<PickupableItem.State>
{
    [SerializeField] private Collider2D _collider;
    [SerializeField] private Rigidbody2D _rigidbody;
    
    
    private IItem _itemComponent;
    private PredictedViewAttachment _predictedViewAttachment;
    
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
        
        _predictedViewAttachment = GetComponent<PredictedViewAttachment>();
        
        Debug.Log("Item: " + _itemComponent.GetType().Name + " has been initialized.");
    }

    public void DetachFromPlayer()
    {
        if (!currentState.CurrentItemHolder.HasValue) return;
        if (!currentState.CurrentItemHolder.TryGetIdentity(predictionManager, out PlayerMovement player))
        {
            Debug.LogError("Failed to detach from player!");
            return;
        }

        _predictedViewAttachment.Detach();
        
        var holdPoint = player.currentState.FacingLeft ? player.ItemHoldPointLeft : player.ItemHoldPointRight;

        transform.position = holdPoint.position;
        transform.rotation = holdPoint.rotation;
        currentState.CurrentItemHolder = null;
        
        EnablePhysics();
        _rigidbody.linearVelocity = Vector2.zero;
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

        _savedItemMass = _rigidbody.mass; // WARNING: hack, but should be fine as long as I don't change the mass of the item on runtime...
        _rigidbody.mass = 0; // Loll
        
        currentState.CurrentItemHolder = player.id;
        currentState.Pickupable = false; // performance wise it could be better to just disable the script or something but this works

        DisablePhysics();
        
        OnPickedUp?.Invoke();
        _itemComponent.OnPickup(player);
    }

    protected override void UpdateView(State view, State? verified)
    {
        if (view.CurrentItemHolder.HasValue)
        {
            if (!view.CurrentItemHolder.TryGetIdentity(predictionManager, out PlayerMovement player))
            {
                Debug.LogError("Failed to update view for PickupableItem!");
                return;
            }
            
            // Get the correct hold point based on the player's facing direction
            var holdPoint = player.currentState.FacingLeft ? player.ItemHoldPointLeft : player.ItemHoldPointRight;
            if (_predictedViewAttachment.anchor != holdPoint)
            {
                _predictedViewAttachment.Attach(holdPoint);
            }
            
            // if (_predictedViewAttachment.anchor != player.ItemHoldPoint)
            // {
            //     _predictedViewAttachment.Attach(player.ItemHoldPoint);
            // }
        }
        else
        {
            _predictedViewAttachment.Detach();
        }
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