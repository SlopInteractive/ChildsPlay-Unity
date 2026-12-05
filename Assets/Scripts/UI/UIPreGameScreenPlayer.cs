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
    [SerializeField] private TMP_InputField _nameInput;
    [SerializeField] private float _inputCooldown = .7f;
    
    private float _inputTimer = 0f;
    private bool _isReady = false;
    private TMP_Text _readyButtonLabel;

    public string PlayerName => _nameInput.text.Trim();
    public PlayerSpriteManager SpriteManager => _spriteManager;
    
    public event Action<UIPreGameScreenPlayer, bool> OnReadyChanged;
    
    private void Awake()
    {
        _manager = FindAnyObjectByType<UIPreGameScreenManager>();
        foreach (var label in GetComponentsInChildren<TMP_Text>(true))
        {
            if (!string.Equals(label.text.Trim(), "Ready", StringComparison.OrdinalIgnoreCase))
                continue;

            _readyButtonLabel = label;
            break;
        }

        if (_readyButtonLabel == null)
            Debug.LogError("Pre-game player is missing the Ready button label.", this);
    }
    
    public void RegisterPlayerInput(HandledPlayerInput playerInput)
    {
        _playerInput = playerInput;
    }

    public void ToggleReady()
    {
        _isReady = !_isReady;
        if (_readyButtonLabel != null)
            _readyButtonLabel.text = _isReady ? "Unready" : "Ready";

        OnReadyChanged?.Invoke(this, _isReady);
        if (!_isReady)
        {
            _nameInput.interactable = true;
            _container.EnableHighlight();
        }
        else
        {
            _nameInput.interactable = false;
            _container.DisableHighlight();
        }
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

        if (_playerInput.Interact.WasPressedThisFrame())
        {
            _inputTimer = _inputCooldown;
            ToggleReady();
        }

        if (_isReady) return;
        
        var moveValue = _playerInput.Move.ReadValue<Vector2>();
        if (moveValue != Vector2.zero)
        {
            _container.ChangeHighlighted(-(int)moveValue.y);
            _spriteManager.UpdateClothing(_container.GetHighlight(), (int)moveValue.x);
            
            _inputTimer = _inputCooldown;
        }
    }
}