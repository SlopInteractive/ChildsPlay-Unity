using System;
using System.Globalization;
using NUnit.Framework;
using PurrNet;
using PurrNet.Prediction;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(ThrowableItem))]
public class GrenadeItem : PredictedIdentity<GrenadeItem.State>, IItem
{
    private ThrowableItem _throwableItem;
    private PickupableItem _pickupableItem;
    private Rigidbody2D _rigidbody;

    private PredictedEvent _explosionEvent;
    private PredictedEvent _deleteEvent;
    
    [SerializeField] private GameObject _visuals;
    
    [Header("Explosion")] 
    [SerializeField] private GameObject _explosionEffectPrefab;
    [SerializeField] private Collider2D _blastRadiusCollider;
    [SerializeField] private float _explosionTimer = 0.5f;
    [SerializeField] private float _explosionForce = 10f;
    [SerializeField] private float _armTime = 0.3f;

    private void Awake()
    {
        _throwableItem = GetComponent<ThrowableItem>();
        _pickupableItem = GetComponent<PickupableItem>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    protected override void LateAwake()
    {
        _explosionEvent = new PredictedEvent(predictionManager, this);
        _explosionEvent.AddListener(ExplodeVisuals);
        _deleteEvent = new PredictedEvent(predictionManager, this);
        _deleteEvent.AddListener(() =>
        {
            Destroy(gameObject);
        });
    }

    protected override void Simulate(ref State state, float delta)
    {
        if (state.ExplosionTimer > 0f)
        {
            state.ExplosionTimer = Math.Max(0, state.ExplosionTimer - delta);
            if (state.ExplosionTimer <= 0f)
            {
                _blastRadiusCollider.enabled = false;
                _deleteEvent.Invoke();
            }
        }

        if (state.ArmTime > 0f)
        {
            state.ArmTime = Math.Max(0, state.ArmTime - delta);
            if (state.ArmTime <= 0f)
            {
                state.Armed = true;
            }
        }
    }

    private void ExplodeVisuals()
    {
        var obj = Instantiate(_explosionEffectPrefab, _visuals.transform.position, Quaternion.identity);
        obj.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
    }

    protected override void UpdateView(State view, State? verified)
    {
        _visuals.SetActive(!view.Armed || !view.Exploded);
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (!currentState.Armed) return;
        if (!other.collider.CompareTag("Player")) return;

        Debug.Log("GrenadeItem collided with: " + other.collider.name);
        Explode();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(currentState.ExplosionTimer <= 0f) return;
        
        Debug.Log("GrenadeItem collided with: " + other.name);
        
        if (other.CompareTag("Player"))
        {
            var playerMovement = other.GetComponent<PlayerMovement>();
            
            // Calculate the direction from the bomb to the player
            var direction = (other.transform.position - transform.position).normalized;
            var force = direction * _explosionForce;
            
            // Apply velocity to the player
            playerMovement.ApplyExternalForce(force);
        }
    }

    private void Explode()
    {
        if (currentState.Exploded) return;
        currentState.Exploded = true;
        
        if(!predictionManager.isReplaying) ExplodeVisuals();
        
        if (_pickupableItem.PickedUp)
        {
            _pickupableItem.DetachFromPlayer();
        }
        
        _rigidbody.bodyType = RigidbodyType2D.Static;
        
        //_explosionEvent.Invoke();

        _blastRadiusCollider.enabled = true;
        currentState.ExplosionTimer = _explosionTimer;
    }

    public void OnPickup(PlayerMovement player)
    {
    }

    public void UseItem(PlayerMovement player)
    {
        Debug.Log("GrenadeItem used by player: " + player.owner);
        _throwableItem.ThrowItem(player);
        currentState.ArmTime = _armTime;
    }

    protected override State GetInitialState()
    {
        return new State
        {
            ArmTime = 0f,
            Armed = false,
            Exploded = false,
            ExplosionTimer = 0f
        };
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }

        public float ArmTime;
        public bool Armed;
        public bool Exploded;
        public float ExplosionTimer;
    }
}