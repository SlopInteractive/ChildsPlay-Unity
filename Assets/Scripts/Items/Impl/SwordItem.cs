using PurrNet.Prediction;
using UnityEngine;

public class SwordItem : PredictedIdentity<SwordItem.State>, IItem
{
    private Animator _animator;
    private PredictedEvent _deleteEvent;
    
    [SerializeField] private int _hitCount = 3;
    [SerializeField] private float _collisionForce = 10f;
    void Start()
    {
        _animator = GetComponentInChildren<Animator>();
    }
    public struct State : IPredictedData<State>
    {
        public int Hits;
        public bool PickedUp;
        
        public void Dispose()
        {
            
        }
    }
    protected override void LateAwake()
    {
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
            if(!other.collider.TryGetComponent(out PlayerMovement playerMovement))
            {
                Debug.LogWarning("PlayerMovement component not found on the collided object.");
                return;
            }
            
            var direction = (other.transform.position - transform.position).normalized;
            playerMovement.ApplyExternalForce(direction * _collisionForce);
            currentState.Hits++;
        }
    }
    
    
    public void UseItem(PlayerMovement movement)
    {
        _animator.Play("SwordSwingDown");
        Debug.Log("Sword used");
    }

    public void OnPickup(PlayerMovement player)
    {
        currentState.PickedUp = true;
    }
}
