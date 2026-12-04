using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerForm : IHandledInput
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector2 _lastDirection;
    private bool _makeMove = false;
    private ArrowContainer _container;
    private PlayerSpriteManager _manager;
    private TextMeshProUGUI _meshPro;
    private bool _ready = false;
    private string _playerName;
    private GameObject _nameInput;
    
    void Start()
    {
    }

    private void Awake()
    {
        _container = transform.Find("CustomizeButtons").GetComponent<ArrowContainer>();
        _manager = transform.Find("PlayerSprite").GetComponent<PlayerSpriteManager>();
        _meshPro = transform.Find("Ready").Find("Text").gameObject.GetComponent<TextMeshProUGUI>();
        _nameInput = transform.Find("NameInput").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (_makeMove && _lastDirection != Vector2.zero)
        {
            _container.ChangeHighlighted(-(int)_lastDirection.y);
            if (!_ready)
            {
                _manager.UpdateClothing(_container.GetHighlight(), (int)_lastDirection.x);
            }
            _makeMove = false;
        }
    }

    public override void Move(Vector2 direction)
    {
        _lastDirection = direction;
        if (_makeMove == false && direction == Vector2.zero )
        {
            _makeMove = true;
        }
    }

    public override void Interact()
    {
        Ready();
    }
    public override void Dash() {}

    public void Ready()
    {
        _nameInput.GetComponent<TMP_InputField>().interactable = _ready; // use readOnly instead of interactable for selection
        _ready = !_ready;
        _meshPro.text = _ready ? "Cancel" : "Ready";
    }
}

