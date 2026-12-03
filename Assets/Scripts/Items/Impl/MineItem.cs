using System;
using PurrNet.Prediction;
using UnityEngine;

public class MineItem : PredictedIdentity<MineItem.State>, IItem
{
    private Rigidbody2D _body;
    private ThrowableItem _throwableItem;
    private PredictedEvent _deleteEvent;
    private PredictedEvent _explosionEvent;
    
    [SerializeField] private GameObject _visuals;
    [SerializeField] private GameObject _explosionEffectPrefab;
    [SerializeField] private Collider2D _blastRadiusCollider;
    [SerializeField] private float _collisionForce = 20f;
    [SerializeField] private float _armTime = 0.3f;
    void Start()
    {
        _body = GetComponent<Rigidbody2D>();
        _throwableItem = GetComponent<ThrowableItem>();
    }
    public struct State : IPredictedData<State>
    {
        public float ArmTime;
        public bool Armed;
        public bool PickedUp;
        public void Dispose()
        {
            
        }
    }
    protected override void Simulate(ref State state, float delta)
    {

        if (state.ArmTime > 0f)
        {
            state.ArmTime = Math.Max(0, state.ArmTime - delta);
            if (state.ArmTime <= 0f)
            {
                state.Armed = true;
            }
        }
    }
    private void ExplodeVisuals()
    {
        var obj = Instantiate(_explosionEffectPrefab, _visuals.transform.position, Quaternion.identity);
        obj.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
    }
    protected override void LateAwake()
    {
        _explosionEvent = new PredictedEvent(predictionManager, this);
        _explosionEvent.AddListener(ExplodeVisuals);
        _deleteEvent = new PredictedEvent(predictionManager, this);
        _deleteEvent.AddListener(() =>
        {
            Destroy(gameObject);
        });
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!currentState.PickedUp) return;
        
        if (other.gameObject.CompareTag("Player"))
        {
            if (!currentState.Armed) return;
            if(!other.collider.TryGetComponent(out PlayerMovement playerMovement))
            {
                Debug.LogWarning("PlayerMovement component not found on the collided object.");
                return;
            }
            
            var direction = (other.transform.position - transform.position).normalized;
            playerMovement.ApplyExternalForce(direction * _collisionForce);
            Explode();
            _deleteEvent.Invoke();
        }
        else
        {
            _body.bodyType = RigidbodyType2D.Static;
        }
    }
    
    private void Explode()
    {
        
        if(!predictionManager.isReplaying) ExplodeVisuals();
        
        
        
        //_explosionEvent.Invoke();

        _blastRadiusCollider.enabled = true;
    }
    
    public void UseItem(PlayerMovement movement)
    {
        Debug.Log("Sword used");
        _throwableItem.ThrowItem(movement);
        currentState.ArmTime = _armTime;
    }

    public void OnPickup(PlayerMovement player)
    {
        currentState.PickedUp = true;
    }
}