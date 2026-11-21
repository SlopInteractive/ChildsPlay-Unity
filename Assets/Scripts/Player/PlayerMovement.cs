using PurrNet.Prediction;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMovement : PredictedIdentity<PlayerMovement.Input, PlayerMovement.State>
{
    [SerializeField] private PredictedRigidbody2D _rigidbody;
    [SerializeField] private float _moveForce = 5;
    
    protected override void Simulate(Input input, ref State state, float delta)
    {
        var moveDir = input.Direction.normalized * _moveForce;
        _rigidbody.AddForce(moveDir);
    }
    
    protected override void GetFinalInput(ref Input input)
    {
        input.Direction = new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"), UnityEngine.Input.GetAxisRaw("Vertical"));
    }
    
    public struct State : IPredictedData<State>
    {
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
