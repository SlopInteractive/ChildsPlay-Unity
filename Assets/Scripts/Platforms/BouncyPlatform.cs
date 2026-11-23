using System;
using UnityEngine;

public class BouncyPlatform : MonoBehaviour
{
    [SerializeField] private SoftbodyVisual _softbodyVisual;
    [SerializeField] private float _bounceStrength = 12f;
    [SerializeField] private float _deformationStrength = 0.5f;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        Debug.Log("collision");
        
        var contact = other.GetContact(0);
        var normal = contact.normal;
        
        _softbodyVisual.ApplyImpact(contact.point, -normal, _deformationStrength);
        
        // TODO: apply bounce force to player rigidbody
    }
}
