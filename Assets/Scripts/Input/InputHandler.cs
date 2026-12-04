using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using TMPro;
using UnityEngine.EventSystems;
public class InputHandler : MonoBehaviour
{
    [SerializeField] IHandledInput playerPrefab;
    IHandledInput _player;
    IHandledInput _playerSecondary;

    private PlayerInput _input;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _input = GetComponent<PlayerInput>();
        _player = Instantiate(playerPrefab, FindAnyObjectByType<Canvas>().transform );
        _player.transform.position = CalculatePosition();
    }

    // Update is called once per frame
    void Update()
    {
        //NOTE: put all non-input code before this
        if (EventSystem.current.currentSelectedGameObject&&
            EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>())
        {
            return;
        }
        _player.Move( _input.actions["Movement"].ReadValue<Vector2>());
        if (_input.actions["Interact"].WasPressedThisFrame())
        {
            _player.Interact();
        }
        if (_input.actions["Dash"].WasPressedThisFrame())
        {
            _player.Dash();
        }

        if (_input.currentControlScheme == "Keyboard")
        {
            if (_playerSecondary)
            {
                Vector2 direction = Vector2.zero;
                Dictionary<KeyControl, Vector2> map = new Dictionary<KeyControl, Vector2>
                {
                    { Keyboard.current.jKey, Vector2.left },
                    { Keyboard.current.kKey, Vector2.down },
                    { Keyboard.current.lKey, Vector2.right },
                    { Keyboard.current.iKey, Vector2.up },
                };
                foreach (KeyValuePair<KeyControl, Vector2> m in map)
                {
                    if (m.Key.isPressed)
                    {
                        direction += m.Value;
                    }
                }
                _playerSecondary.Move(direction);
                if (Keyboard.current.oKey.wasPressedThisFrame)
                {
                    _playerSecondary.Interact();
                }
                if (Keyboard.current.uKey.wasPressedThisFrame)
                {
                    _playerSecondary.Dash();
                }
            }
            else if (Keyboard.current.oKey.wasPressedThisFrame)
            {
                _playerSecondary = Instantiate(playerPrefab, FindAnyObjectByType<Canvas>().transform );
                FindAnyObjectByType<SpaceManager>().IncrementPlayerCount();
                _playerSecondary.transform.position = CalculatePosition();
            }

        }
    }

    public void HandleInput()
    {
        
    }
    public Vector3 CalculatePosition()
    {
        return new Vector3((FindAnyObjectByType<SpaceManager>().GetPlayerCount() - 1) * 480, 540, 1);
    }
}