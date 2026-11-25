using System;
using PurrNet;
using PurrNet.Prediction;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMovement : PredictedIdentity<PlayerMovement.Input, PlayerMovement.State>
{
    [SerializeField] private PredictedRigidbody2D _rigidbody;
    [SerializeField] private float _moveForce = 5;
    [SerializeField] private float _acceleration = 50;
    [SerializeField] private float _maxAcceleration = 50f;
    [SerializeField] private float _deceleration = 100;
    
    [SerializeField] private float _maxBounceStrength = 15f;
    [SerializeField] private float _deathHeight = -10;

    private PredictedEvent _onDeath;
    public static Action<PlayerID?> OnPlayerDeath;

    protected override void Simulate(Input input, ref State state, float delta)
    {
        var direction = input.Direction.normalized;
        var velocity = _rigidbody.linearVelocity;

        var acceleration = Vector2.zero;

// Horizontal movement
        if (Mathf.Abs(direction.x) > 0.01f)
        {
            if (direction.x > 0f && velocity.x < _moveForce)
                acceleration.x = _acceleration;

            else if (direction.x < 0f && velocity.x > -_moveForce)
                acceleration.x = -_acceleration;
        }
        else
        {
            acceleration.x = -velocity.x * _deceleration;
        }

// Vertical movement (only if you still want vertical control)
        if (Mathf.Abs(direction.y) > 0.01f)
        {
            if (direction.y > 0f && velocity.y < _moveForce)
                acceleration.y = _acceleration;

            else if (direction.y < 0f && velocity.y > -_moveForce)
                acceleration.y = -_acceleration;
        }

        _rigidbody.AddForce(
            acceleration * _rigidbody.rigidbody.mass,
            ForceMode2D.Force
        );
        
        if (transform.position.y <= _deathHeight && !state.IsDead)
        {
            state.IsDead = true;
            _onDeath?.Invoke();
            OnPlayerDeath?.Invoke(owner);
            
            predictionManager.hierarchy.Delete(gameObject);
            return;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D contact = collision.GetContact(0);

        Vector2 normal = contact.normal;
        Vector2 velocity = _rigidbody.linearVelocity;

        // Velocity along the collision normal.
        float normalVelocity = Vector2.Dot(velocity, normal);

        // Only limit velocity moving away from the surface.
        if (normalVelocity > _maxBounceStrength)
        {
            velocity -= normal * (normalVelocity - _maxBounceStrength);

            _rigidbody.linearVelocity = velocity;
        }
    }
    
    private void OnDeath()
    {
        Debug.Log($"Player (ID: {owner}) has died");
    }

    protected override void GetFinalInput(ref Input input)
    {
        input.Direction = new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"), UnityEngine.Input.GetAxisRaw("Vertical"));
    }
    
    protected override void LateAwake()
    {
        _onDeath = new PredictedEvent(predictionManager, this);
        _onDeath.AddListener(OnDeath);
    }

    protected override void OnDestroy()
    {
        _onDeath.RemoveListener(OnDeath);
    }

    protected override State GetInitialState()
    {
        return new State
        {
            IsDead = false,
            MotorVelocity = Vector2.zero
        };
    }

    public struct State : IPredictedData<State>
    {
        public bool IsDead;
        public Vector2 MotorVelocity;
        public float MovementLockTime;

        public void Dispose()
        {
        }
    }
    
    public struct Input : IPredictedData
    {
        public Vector2 Direction;
        
        public void Dispose()
        {
        }
    }
}
