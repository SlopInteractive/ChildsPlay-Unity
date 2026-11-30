using System;
using PurrNet;
using PurrNet.Prediction;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(ThrowableItem))]
public class StickItem : PredictedIdentity<StickItem.State>, IItem
{
    public struct State : IPredictedData<State>
    {
        public bool Armed;
        public float ArmTimer;
        
        public void Dispose()
        {
        }
    }
    
    [SerializeField] private float _armTime = 1f;
    [SerializeField] private float _collisionForce = 10f;

    private ThrowableItem _throwableItem;
    private PickupableItem _pickupableItem;
    private Rigidbody2D _rigidbody;

    private PredictedEvent _deleteEvent;

    private void Awake()
    {
        _throwableItem = GetComponent<ThrowableItem>();
        _pickupableItem = GetComponent<PickupableItem>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    protected override void LateAwake()
    {
        _deleteEvent = new PredictedEvent(predictionManager, this);
        _deleteEvent.AddListener(() =>
        {
            Destroy(gameObject);
        });
    }

    protected override void Simulate(ref State state, float delta)
    {
        if (state.ArmTimer > 0f)
        {
            state.ArmTimer = Math.Max(0, state.ArmTimer - delta);
            if (state.ArmTimer <= 0f)
            {
                state.Armed = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!currentState.Armed) return;
        
        if (other.gameObject.CompareTag("Player"))
        {
            if(!other.collider.TryGetComponent(out PlayerMovement playerMovement))
            {
                Debug.LogWarning("PlayerMovement component not found on the collided object.");
                return;
            }
            
            var direction = (other.transform.position - transform.position).normalized;
            playerMovement.ApplyExternalForce(direction * _collisionForce);
            _deleteEvent.Invoke();
        }
    }

    public void OnPickup(PlayerMovement player)
    {
        Debug.Log("StickItem picked up by player: " + player.owner);
    }

    public void UseItem(PlayerMovement player)
    {
        Debug.Log("StickItem used by player: " + player.owner);
        _throwableItem.ThrowItem(player);
        currentState.ArmTimer = _armTime;
    }
}
