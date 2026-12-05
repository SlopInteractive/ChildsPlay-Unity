
using System;
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public class PlayerMovement : PredictedIdentity<PlayerMovement.Input, PlayerMovement.State>
{
    [SerializeField] private PredictedRigidbody2D _rigidbody;
    [SerializeField] private PlayerSpriteManager _playerSprite;

    [Header("Movement Settings")]
    [SerializeField] private float _moveForce = 5;
    [SerializeField] private float _acceleration = 50;
    [SerializeField] private float _deceleration = 1;

    [Header("Dash Settings")]
    [SerializeField] private float _dashCooldown = 1.0f;
    [SerializeField] private float _dashForce = 20;

    [Header("Ground Pound Settings")]
    [SerializeField] private float _groundPoundForce = 30;

    [Header("Double Jump Settings")]
    [SerializeField] private float _doubleJumpForce = 10;

    [Header("Slap Settings")]
    [SerializeField] private float _slapForce = 10;
    [SerializeField] private float _slapCooldown = 1.0f;
    [SerializeField] private float _slapDuration = 0.5f;

    [Header("Misc")]
    [SerializeField] private float _maxBounceStrength = 15f;
    [SerializeField] private float _itemPickupCooldown = 0.2f;

    [Header("Hold Points")]
    [SerializeField] public Transform ItemHoldPointRight;
    [SerializeField] public Transform ItemHoldPointLeft;

    [Header("Hurtboxes")]
    [SerializeField] private Collider2D _hurtboxRight;
    [SerializeField] private Collider2D _hurtboxLeft;

    private HandledPlayerInput _playerInput;
    private bool _jumpInputWasPressed;
    private bool _groundPoundInputWasPressed;

    private PredictedEvent _onDeath;
    public static Action<PlayerID?> OnPlayerDeath;

    protected override void Simulate(Input input, ref State state, float delta)
    {
        UpdateSimTimers(ref state, delta);

        state.IsWalking = Mathf.Abs(input.Direction.x) > 0.01f;
        SimHandleHorizontalMovement(input);

        SimHandlePlayerFacing(input, ref state);
        SimHandleDash(input, ref state);

        SimHandleAction(input, ref state);
        SimHandleGroundPound(input, ref state);

        SimHandleJump(input, ref state);

        if (SimHandleDeath(ref state)) return;

        if (!predictionManager.isReplaying)
        {
            _playerSprite.UpdateAnimators(state);
        }
    }

    private bool SimHandleDeath(ref State state)
    {
        if (state.HitDeathBounds && !state.IsDead)
        {
            state.IsDead = true;
            _onDeath?.Invoke();
            OnPlayerDeath?.Invoke(owner);

            predictionManager.hierarchy.Delete(gameObject);
            return true;
        }

        return false;
    }

    private void SimHandleJump(Input input, ref State state)
    {
        if (input.JumpQueued && state.CanJump)
        {
            state.CanJump = false;

            _rigidbody.linearVelocity = new Vector2(
                _rigidbody.linearVelocity.x,
                Math.Max(_rigidbody.linearVelocity.y + _doubleJumpForce, _doubleJumpForce)
            );

            if (!predictionManager.isReplaying)
                _playerSprite.DoubleJumpVisual();
        }
    }

    private void SimHandleGroundPound(Input input, ref State state)
    {
        if (input.GroundPoundQueued && state.CanGroundPound)
        {
            state.CanGroundPound = false;
            _rigidbody.linearVelocity += Vector2.down * _groundPoundForce;

            if (!predictionManager.isReplaying)
                _playerSprite.GroundPoundVisual();
        }
    }

    private void SimHandleAction(Input input, ref State state)
    {
        if (input.ActionButtonQueued)
        {
            if (state.HoldingItem)
            {
                if (!predictionManager.hierarchy.TryGetGameObject(state.HeldItemID, out var itemObj))
                    return;

                if (itemObj && itemObj.TryGetComponent(out IItem iItem))
                {
                    iItem.UseItem(this);
                }
            }
            else
            {
                if (state.SlapCooldownTimer > 0f) return;

                state.SlapCooldownTimer = _slapCooldown;
                state.SlapDurationTimer = _slapDuration;

                if (!predictionManager.isReplaying)
                    _playerSprite.SlapVisual();
            }
        }

        if (state.SlapDurationTimer > 0f)
        {
            var hurtbox = state.FacingLeft ? _hurtboxLeft : _hurtboxRight;

            var colliders = Physics2D.OverlapBoxAll(
                hurtbox.bounds.center,
                hurtbox.bounds.size,
                0f
            );

            foreach (var collider in colliders)
            {
                if (collider.TryGetComponent(out PlayerMovement otherPlayer))
                {
                    if (otherPlayer.owner == owner) continue;

                    var direction = (otherPlayer.transform.position - transform.position).normalized;
                    otherPlayer.ApplyExternalForce(direction * _slapForce);
                }
            }
        }
    }

    private void SimHandleDash(Input input, ref State state)
    {
        if (input.DashQueued && state.DashTimer <= 0f)
        {
            state.DashTimer = _dashCooldown;

            var dashDirection = state.FacingLeft ? -1 : 1;

            _rigidbody.linearVelocity = new Vector2(
                Math.Max(
                    _rigidbody.linearVelocity.x + dashDirection * _dashForce,
                    dashDirection * _dashForce
                ),
                _rigidbody.linearVelocity.y
            );

            if (!predictionManager.isReplaying)
                _playerSprite.DashVisual();
        }
    }

    private void SimHandlePlayerFacing(Input input, ref State state)
    {
        var facingNow = input.Direction.x < 0;

        if (facingNow != state.FacingLeft && input.Direction.x != 0)
        {
            state.FacingLeft = facingNow;
            _playerSprite.transform.localScale = new Vector3(
                facingNow ? -1 : 1,
                1,
                1
            );
        }
    }

    private void UpdateSimTimers(ref State state, float delta)
    {
        state.DashTimer = Mathf.Max(0, state.DashTimer - delta);
        state.ItemPickupTimer = Mathf.Max(0, state.ItemPickupTimer - delta);
        state.SlapCooldownTimer = Mathf.Max(0, state.SlapCooldownTimer - delta);
        state.SlapDurationTimer = Mathf.Max(0, state.SlapDurationTimer - delta);
    }

    private void SimHandleHorizontalMovement(Input input)
    {
        var direction = input.Direction.normalized;
        var velocity = _rigidbody.linearVelocity;

        var acceleration = Vector2.zero;

        if (Mathf.Abs(direction.x) > 0.01f)
        {
            if (direction.x > 0f && velocity.x < _moveForce)
                acceleration.x = _acceleration;

            else if (direction.x < 0f && velocity.x > -_moveForce)
                acceleration.x = -_acceleration;
        }
        else
        {
            acceleration.x = -velocity.x * _deceleration;
        }

        _rigidbody.AddForce(
            acceleration * _rigidbody.rigidbody.mass,
            ForceMode2D.Force
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeathBounds"))
        {
            // currentState.HitDeathBounds = true;
            currentState.IsDead = true;
            _onDeath?.Invoke();
            OnPlayerDeath?.Invoke(owner);

            predictionManager.hierarchy.Delete(gameObject);
            return true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (currentState is { ItemPickupTimer: 0f, HoldingItem: false } &&
            collision.collider.CompareTag("PickupableItem"))
        {
            if (!collision.collider.TryGetComponent(out PickupableItem pickupable))
            {
                Debug.LogWarning(
                    $"Collided object {collision.collider.name} does not have a PickupableItem component."
                );
                return;
            }

            if (!pickupable.currentState.Pickupable) return;

            PickupItem(pickupable);
            return;
        }

        currentState.CanJump = true;
        currentState.CanGroundPound = true;

        var contact = collision.GetContact(0);

        var normal = contact.normal;
        var velocity = _rigidbody.linearVelocity;

        var normalVelocity = Vector2.Dot(velocity, normal);

        if (normalVelocity > _maxBounceStrength)
        {
            var newVelocity = velocity - normal * (normalVelocity - _maxBounceStrength);
            _rigidbody.linearVelocity = newVelocity;
        }
    }

    public void ApplyExternalForce(Vector2 force)
    {
        _rigidbody.AddForce(force, ForceMode2D.Impulse);
    }

    public void PickupItem(PickupableItem item)
    {
        if (currentState.HoldingItem) return;

        currentState.HoldingItem = true;
        currentState.HeldItemID = item.rootObjectId;
        item.OnPickup(this);
    }

    public void DetachItem()
    {
        currentState.HoldingItem = false;
        currentState.HeldItemID = null;
        currentState.ItemPickupTimer = _itemPickupCooldown;
    }

    private void OnDeath()
    {
        Debug.Log($"Player (ID: {owner}) has died");
    }

    protected override void GetFinalInput(ref Input input)
    {
        input.Direction = _playerInput != null
            ? _playerInput.Move.ReadValue<Vector2>()
            : Vector2.zero;
    }

    protected override void UpdateInput(ref Input input)
    {
        if (_playerInput == null)
        {
            _jumpInputWasPressed = false;
            _groundPoundInputWasPressed = false;
            return;
        }

        var movement = _playerInput.Move.ReadValue<Vector2>();

        var jumpPressed = movement.y > 0.5f;
        var groundPoundPressed = movement.y < -0.5f;

        input.DashQueued |= _playerInput.Dash.WasPressedThisFrame();
        input.ActionButtonQueued |= _playerInput.Interact.WasPressedThisFrame();
        input.JumpQueued |= jumpPressed && !_jumpInputWasPressed;
        input.GroundPoundQueued |= groundPoundPressed && !_groundPoundInputWasPressed;

        _jumpInputWasPressed = jumpPressed;
        _groundPoundInputWasPressed = groundPoundPressed;
    }

    public void SetPlayerInput(HandledPlayerInput playerInput)
    {
        _playerInput = playerInput;
    }

    protected override void LateAwake()
    {
        _onDeath = new PredictedEvent(predictionManager, this);
        _onDeath.AddListener(OnDeath);
    }

    protected override void OnDestroy()
    {
        _onDeath.RemoveListener(OnDeath);
    }

    protected override State GetInitialState()
    {
        return new State
        {
            IsDead = false,
            HitDeathBounds = false,
            DashTimer = 0.0f,
            ItemPickupTimer = 0.0f,
            CanGroundPound = true,
            CanJump = true,
            FacingLeft = false,
            IsWalking = false,
            SlapCooldownTimer = 0.0f,
            SlapDurationTimer = 0.0f
        };
    }

    public struct State : IPredictedData<State>
    {
        public bool IsDead;
        public bool HitDeathBounds;

        public float DashTimer;
        public float ItemPickupTimer;
        public float SlapCooldownTimer;
        public float SlapDurationTimer;

        public bool CanJump;
        public bool CanGroundPound;

        public bool HoldingItem;
        public bool FacingLeft;
        public bool IsWalking;

        public PredictedObjectID? HeldItemID;

        public void Dispose()
        {
        }

        public override string ToString()
        {
            return $"IsDead: {IsDead}\nDashTimer: {DashTimer}\nItemPickupTimer: {ItemPickupTimer}\n" +
                   $"CanJump: {CanJump}\nCanGroundPound: {CanGroundPound}\nFacingLeft: {FacingLeft}\n" +
                   $"HoldingItem: {HoldingItem}\nHeldItemID: {HeldItemID}\nSlapCooldownTimer: {SlapCooldownTimer}\n" +
                   $"SlapDurationTimer: {SlapDurationTimer}";
        }
    }

    public struct Input : IPredictedData
    {
        public Vector2 Direction;
        public bool DashQueued;
        public bool ActionButtonQueued;
        public bool GroundPoundQueued;
        public bool JumpQueued;

        public override string ToString()
        {
            return $"Dir: {Direction}\nDashQueued: {DashQueued}\nActionBtnQueued: {ActionButtonQueued}" +
                   $"GroundPoundQueued: {GroundPoundQueued}\nJumpQueued: {JumpQueued}";
        }

        public void Dispose()
        {
        }
    }
}
