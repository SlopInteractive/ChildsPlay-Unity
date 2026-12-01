using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerForm : IHandledInput
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector2 _lastDirection;
    private bool _makeMove = false;
    private ArrowContainer _container;
    private PlayerSpriteManager _manager;
    void Start()
    {
    }

    private void Awake()
    {
        _container = transform.Find("CustomizeButtons").GetComponent<ArrowContainer>();
        _manager = transform.Find("PlayerSprite").GetComponent<PlayerSpriteManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_makeMove && _lastDirection != Vector2.zero)
        {
            _container.ChangeHighlighted(-(int)_lastDirection.y);
            _manager.UpdateClothing(_container.GetHighlight(), (int)_lastDirection.x);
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
    public override void Interact() {}
    public override void Dash() {}

    public void Ready(bool ready)
    {
        
    }
}

