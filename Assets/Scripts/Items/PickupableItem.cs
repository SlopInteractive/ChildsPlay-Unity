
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

    [Header("Despawn Settings")]
    [SerializeField] private float _despawnTime = 15f;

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

    protected override void Simulate(ref State state, float delta)
    {
        if (state.DespawnTimer <= 0f)
            return;

        state.DespawnTimer -= delta;

        if (state.DespawnTimer <= 0f)
        {
            predictionManager.hierarchy.Delete(gameObject);
        }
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

        var holdPoint = player.currentState.FacingLeft
            ? player.ItemHoldPointLeft
            : player.ItemHoldPointRight;

        transform.position = holdPoint.position;
        transform.rotation = holdPoint.rotation;

        currentState.CurrentItemHolder = null;

        player.DetachItem();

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

        _savedItemMass = _rigidbody.mass;
        _rigidbody.mass = 0;

        currentState.CurrentItemHolder = player.id;
        currentState.Pickupable = false;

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
                return;
            }

            var holdPoint = player.currentState.FacingLeft
                ? player.ItemHoldPointLeft
                : player.ItemHoldPointRight;

            if (_predictedViewAttachment.anchor != holdPoint)
            {
                Debug.Log($"Attaching item to player {player.owner} at hold point: {holdPoint.name}");
                _predictedViewAttachment.Attach(holdPoint);
            }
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
            Pickupable = true,
            DespawnTimer = _despawnTime
        };
    }

    public struct State : IPredictedData<State>
    {
        public PredictedComponentID? CurrentItemHolder;
        public bool Pickupable;
        public float DespawnTimer;

        public void Dispose()
        {
        }
    }
}
