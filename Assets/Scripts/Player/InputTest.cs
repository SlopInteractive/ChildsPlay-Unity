using UnityEngine;
using UnityEngine.InputSystem;

public class InputTest : MonoBehaviour
{
    PlayerInput _playerInput;
    const int _speed = 10;
    
    public void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
    }
    
    
    void Update()
    {
        if (_playerInput.actions["Movement"].IsPressed())
        {
            Vector2 readValueAsObject = _playerInput.actions["Movement"].ReadValue<Vector2>();
            transform.position +=  Time.deltaTime * _speed * (Vector3)readValueAsObject;
        }

        if (_playerInput.actions["Dash"].WasPressedThisFrame())
        {
            Vector2 readValueAsObject = _playerInput.actions["Movement"].ReadValue<Vector2>();
            transform.position +=  _speed * (Vector3)readValueAsObject;
        }
    }
}
