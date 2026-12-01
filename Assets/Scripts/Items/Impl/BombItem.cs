using System;
using System.Globalization;
using NUnit.Framework;
using PurrNet;
using PurrNet.Prediction;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(ThrowableItem))]
public class BombItem : PredictedIdentity<BombItem.State>, IItem
{

    private ThrowableItem _throwableItem;
    private PickupableItem _pickupableItem;
    private Rigidbody2D _rigidbody;
    
    private PredictedEvent _deleteEvent;
    
    [SerializeField] private TextMeshProUGUI _detonationLabel;
    [SerializeField] private GameObject _visuals;
    
    [Header("Explosion")] 
    [SerializeField] private GameObject _explosionEffectPrefab;
    [SerializeField] private Collider2D _blastRadiusCollider;
    [SerializeField] private float _detonationTimer = 5f;
    [SerializeField] private float _explosionTimer = 0.5f;
    [SerializeField] private float _explosionForce = 10f;
    
    
    private void Awake()
    {
        _throwableItem = GetComponent<ThrowableItem>();
        _pickupableItem = GetComponent<PickupableItem>();
        _rigidbody = GetComponent<Rigidbody2D>();
        
        Assert.IsNotNull(_detonationLabel, "Explosion timer label is not assigned in the inspector.");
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
        if (currentState.ExplosionTimer > 0f)
        {
            currentState.ExplosionTimer = Math.Max(0, currentState.ExplosionTimer - delta);
            if (currentState.ExplosionTimer <= 0f)
            {
                _blastRadiusCollider.enabled = false;
                _deleteEvent.Invoke();
            }
        }
        
        if (state.DetonationTimer <= 0f) return;
        
        state.DetonationTimer = Math.Max(0, state.DetonationTimer - delta);
        if (state.DetonationTimer <= 0)
        {
            Explode();
        }
    }

    protected override void UpdateView(State viewState, State? verified)
    {
        _detonationLabel.text = 
            !viewState.Armed ? "" 
                : $"{viewState.DetonationTimer.ToString("F1", CultureInfo.InvariantCulture)}s";
        
        _visuals.SetActive(!viewState.Armed || viewState.DetonationTimer > 0f);
    }

    private void ExplodeVisuals()
    {
        Instantiate(_explosionEffectPrefab, _visuals.transform.position, Quaternion.identity);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(currentState.ExplosionTimer <= 0f) return;
        
        Debug.Log("BombItem collided with: " + other.name);
        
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
        if (!predictionManager.isReplaying) ExplodeVisuals();
        
        if (_pickupableItem.PickedUp)
        {
            _pickupableItem.DetachFromPlayer();
        }
        
        _rigidbody.bodyType = RigidbodyType2D.Static;
        
        _blastRadiusCollider.enabled = true;
        currentState.ExplosionTimer = _explosionTimer;
    }

    public void OnPickup(PlayerMovement player)
    {
        currentState.Armed = true;
        currentState.DetonationTimer = _detonationTimer;
    }

    public void UseItem(PlayerMovement player)
    {
        Debug.Log("BombItem used by player: " + player.owner);
        _throwableItem.ThrowItem(player);
    }
    
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }

        public bool Armed;
        public float DetonationTimer;
        public float ExplosionTimer;
    }
}