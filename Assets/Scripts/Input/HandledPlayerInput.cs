using UnityEngine;
using UnityEngine.InputSystem;

public class HandledPlayerInput : MonoBehaviour
{
    public PlayerInput Input;
    
    public InputAction Dash => Input.actions["Dash"];
    public InputAction Interact => Input.actions["Interact"];
    public InputAction Move => Input.actions["Movement"];
    
    private void Awake()
    {
        Input = GetComponent<PlayerInput>();
    }
}