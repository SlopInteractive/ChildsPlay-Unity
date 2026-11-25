using UnityEngine;
using UnityEngine.InputSystem;

public class InputTest : MonoBehaviour
{
    [SerializeField] private PlayerInput _input;

    private InputAction _dashAction;
    
    public void Awake()
    {
        _dashAction = _input.actions["Dash"];
    }
    
    
    public void OnDash()
    {
        Debug.Log("Dash");
    }
    
    public void OnMovement()
    {
        Debug.Log("Movement");
    }

    void Update()
    {
        if (_dashAction.IsPressed())
        {
            Debug.Log("heyo");
        }
    }
}
