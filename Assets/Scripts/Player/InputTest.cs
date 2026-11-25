using UnityEngine;
using UnityEngine.InputSystem;
public class InputTest : MonoBehaviour
{
    PlayerInput inpsys;

    public void Awake()
    {
        inpsys = GetComponent<PlayerInput>();
        Debug.Log(inpsys.actions.FindAction("Dash"));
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
        
        if (inpsys.actions.FindAction("Dash").WasPressedThisFrame()) 
        {
            Debug.Log("QKeyPressed");
        }
    }
}
