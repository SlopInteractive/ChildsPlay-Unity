using UnityEngine;

public class SquishyGroundContact : MonoBehaviour
{
    [Header("Impact Detection")]
    [SerializeField, Min(0f), Tooltip("Impacts below this incoming speed are ignored.")]
    private float _minimumImpactSpeed = 0.1f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        SquishyGround ground = collision.collider.GetComponentInParent<SquishyGround>();
        if (ground == null && collision.otherCollider != null)
            ground = collision.otherCollider.GetComponentInParent<SquishyGround>();
        if (ground == null || collision.contactCount == 0)
            return;

        Vector2 relativeVelocity = collision.relativeVelocity;

        float strongestImpactSpeed = 0f;
        Vector2 impactPoint = Vector2.zero;
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);
            float incomingSpeed = Mathf.Abs(Vector2.Dot(relativeVelocity, contact.normal));
            if (incomingSpeed > strongestImpactSpeed)
            {
                strongestImpactSpeed = incomingSpeed;
                impactPoint = contact.point;
            }
        }

        if (strongestImpactSpeed < _minimumImpactSpeed)
            return;

        float strength = strongestImpactSpeed * ground.DefaultImpactStrength;
        ground.ApplyImpact(impactPoint, strength, ground.DefaultImpactRadius);
    }
}
