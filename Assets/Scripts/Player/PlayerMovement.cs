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
    
    [SerializeField] private float _deathHeight = -10;

    private PredictedEvent _onDeath;
    public static Action<PlayerID?> OnPlayerDeath;

    protected override void Simulate(Input input, ref State state, float delta)
    {
        var moveDir = input.Direction.normalized * _moveForce;
        _rigidbody.AddForce(moveDir);

        if (transform.position.y <= _deathHeight && !state.IsDead)
        {
            state.IsDead = true;
            _onDeath?.Invoke();
            OnPlayerDeath?.Invoke(owner);
            
            predictionManager.hierarchy.Delete(gameObject);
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
            IsDead = false
        };
    }

    public struct State : IPredictedData<State>
    {
        public bool IsDead;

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
