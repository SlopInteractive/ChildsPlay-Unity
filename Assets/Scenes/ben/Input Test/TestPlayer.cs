using UnityEngine;
using UnityEngine.InputSystem;

public class TestPlayer : MonoBehaviour
{
    PlayerInput _playerInput;
    const int _speed = 10;
    private Vector2 _direction;
    
    public void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
    }
    
    
    void Update()
    {
        transform.Translate( _speed * Time.deltaTime * _direction);
    }

    public void Interact()
    {
        Debug.Log("Interact");
    }
    public void Dash()
    {
        transform.Translate(_direction * _speed);
    }

    public void Move(Vector2 direction)
    {
        _direction = direction.normalized;
    }
}
