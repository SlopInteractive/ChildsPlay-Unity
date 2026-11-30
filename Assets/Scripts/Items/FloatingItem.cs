using System;
using PurrNet.Prediction;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(PickupableItem))]
public class FloatingItem :  PredictedIdentity<FloatingItem.State>
{
    private PickupableItem _pickupableItem;
    
    [SerializeField] private float _floatSpeed = 1f;
    
    private void Start()
    {
        _pickupableItem = GetComponent<PickupableItem>();
        _pickupableItem.DisablePhysics();
        
        _pickupableItem.OnPickedUp += () =>
        {
            currentState.Active = false;
        };
    }

    protected override void Simulate(ref State state, float delta)
    {
        if (!state.Active) return;
        
        if (state.Direction == Vector2.zero)
        {
            var directions = new []
            {
                Vector2.up + Vector2.left,
                Vector2.up + Vector2.right,
                Vector2.down + Vector2.left,
                Vector2.down + Vector2.right
            };

            state.Direction = directions[predictionManager.random.Next(0, directions.Length)];
        }
        
        transform.Translate(state.Direction * _floatSpeed * delta);
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!currentState.Active) return;
        Debug.Log("OnCollisionEnter2D");
        
        currentState.Direction = -currentState.Direction;
        
        // if (other.CompareTag("ScreenBounds"))
        // {
        //     currentState.Direction = -currentState.Direction;
        // }
    }

    protected override State GetInitialState()
    {
        return new State
        {
            Direction = Vector2.zero,
            Active = true
        };
    }

    public struct State : IPredictedData<State>
    {
        public Vector2 Direction;
        public bool Active;
        
        public void Dispose()
        {
        }
    }
}
