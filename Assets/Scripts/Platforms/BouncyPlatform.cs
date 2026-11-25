using System;
using UnityEngine;
using PurrNet.Prediction;

public class BouncyPlatform : MonoBehaviour
{
    [SerializeField] private SoftbodyVisual _softbodyVisual;
    [SerializeField] private float _bounceStrength = 12f;
    [SerializeField] private float _deformationStrength = 0.5f;

    private void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log($"[Bouncy platform] Collision entered with {other.gameObject.name}", gameObject);

        if (!other.gameObject.CompareTag("Player"))
        {
            Debug.Log("[Bouncy platform] Colliding object is not tagged Player", gameObject);
            return;
        }

        var contact = other.GetContact(0);
        var normal = contact.normal;

        _softbodyVisual.ApplyImpact(contact.point, -normal, _deformationStrength);

        var predictedRigidbody = other.gameObject.GetComponent<PredictedRigidbody2D>();
        if (!predictedRigidbody)
        {
            Debug.Log("[Bouncy platform] Player has no PredictedRigidbody2D", gameObject);
            return;
        }

        var incomingVelocity = predictedRigidbody.linearVelocity;
        if (Vector2.Dot(normal, incomingVelocity) >= -0.01f)
        {
            Debug.Log($"[Bouncy platform] Ignored separating collision: normal={normal}, velocity={incomingVelocity}", gameObject);
            return;
        }

        var reflectedVelocity = Vector2.Reflect(incomingVelocity, normal);
        if (reflectedVelocity.sqrMagnitude < _bounceStrength * _bounceStrength)
            reflectedVelocity = reflectedVelocity.normalized * _bounceStrength;

        predictedRigidbody.linearVelocity = reflectedVelocity;
    }
}
