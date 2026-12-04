using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UIPreGameScreenPlayer : MonoBehaviour
{
    private UIPreGameScreenManager _manager;
    private HandledPlayerInput _playerInput;
    
    [SerializeField] private ArrowContainer _container;
    [SerializeField] private PlayerSpriteManager _spriteManager;
    [SerializeField] private float _inputCooldown = .7f;
    
    private float _inputTimer = 0f;
    
    private void Awake()
    {
        _manager = FindAnyObjectByType<UIPreGameScreenManager>();
    }
    
    public void RegisterPlayerInput(HandledPlayerInput playerInput)
    {
        _playerInput = playerInput;
    }
    
    private void Update()
    {
        _inputTimer = Mathf.Max(_inputTimer - Time.deltaTime, 0f);
        
        if (EventSystem.current.currentSelectedGameObject&&
            EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>())
        {
            return; // disable input if player is typing in a text field...
        }

        if (_inputTimer > 0f) return;
        
        var moveValue = _playerInput.Move.ReadValue<Vector2>();
        if (moveValue != Vector2.zero)
        {
            _container.ChangeHighlighted(-(int)moveValue.y);
            _spriteManager.UpdateClothing(_container.GetHighlight(), (int)moveValue.x);
            
            _inputTimer = _inputCooldown;
        }
    }
}