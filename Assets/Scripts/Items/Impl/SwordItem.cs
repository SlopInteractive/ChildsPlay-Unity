using System;
using PurrNet.Prediction;
using UnityEngine;
public class SwordItem : PredictedIdentity<SwordItem.State>, IItem
{
    private Animator _animator;
    private PredictedEvent _deleteEvent;
    
    [SerializeField] private int _hitCount = 3;
    [SerializeField] private float _collisionForce = 10f;
    [SerializeField] private float _hitCooldown = 2f;
    [SerializeField] private Collider2D _slashCollider;
    void Start()
    {
        _animator = GetComponentInChildren<Animator>();
    }
    public struct State : IPredictedData<State>
    {
        public int Hits;
        public bool PickedUp;
        public float HitCooldown;
        
        public void Dispose()
        {
            
        }
    }
    /*
    protected override void UpdateView(State view, State? verified)
    {
    }
    */

    protected override State GetInitialState()
    {
        return new State()
        {
            Hits = 0,
            PickedUp = false,
            HitCooldown = 0f,
        };
    }
    protected override void LateAwake()
    {
        _deleteEvent = new PredictedEvent(predictionManager, this);
        _deleteEvent.AddListener(() =>
        {
            Destroy(gameObject);
        });
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("Collision! Picked up: " + (currentState.PickedUp));
        
        if (!currentState.PickedUp) return;
        if (other.gameObject.CompareTag("Player"))
        {
            if(!other.collider.TryGetComponent(out PlayerMovement playerMovement))
            {
                Debug.LogWarning("PlayerMovement component not found on the collided object.");
                return;
            }
            var direction = (other.transform.position - transform.position).normalized;
            playerMovement.ApplyExternalForce(direction * _collisionForce);
            currentState.Hits++;
        }
    }
    
    
    public void UseItem(PlayerMovement movement)
    {
        if (currentState.HitCooldown > 0f) return;
        _animator.Play("SwordSwingDown");
        Debug.Log("Sword used");
        _slashCollider.enabled = true;
        currentState.HitCooldown = _hitCooldown;
    }

    public void OnPickup(PlayerMovement player)
    {
        currentState.PickedUp = true;
    }
    protected override void Simulate(ref State state, float delta)
    {
        if (state.HitCooldown > 0f)
        {
            state.HitCooldown = Math.Max(0, state.HitCooldown - delta);
            if (state.HitCooldown <= 0f)
            {
                Debug.Log("Disabling slash");
                _slashCollider.enabled = false;
            }
        }

    }
}
