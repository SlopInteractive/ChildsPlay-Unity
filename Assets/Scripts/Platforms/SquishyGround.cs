using System;
using UnityEngine;

[RequireComponent(typeof(SquishySurface), typeof(SquishyMeshRenderer))]
public class SquishyGround : MonoBehaviour
{
    [Header("Impact Defaults")]
    [SerializeField, Min(0f), Tooltip("Base impact strength, scaled by landing speed for contacts and used directly by ApplyImpact.")]
    private float _defaultImpactStrength = 40f;
    [SerializeField, Min(0.01f), Tooltip("Gaussian impact radius in world units. Larger values affect a wider region.")]
    private float _defaultImpactRadius = 1f;

    private SquishySurface _surface;
    private SquishyMeshRenderer _meshRenderer;
    private bool _initialized;

    public float DefaultImpactStrength => _defaultImpactStrength;
    public float DefaultImpactRadius => _defaultImpactRadius;
    public SquishySurface Surface => _surface;

    private void Awake()
    {
        RebuildSurface();
    }

    private void Update()
    {
        if (_initialized)
            _meshRenderer.UpdateBounces(Time.deltaTime);
    }

    public void ApplyImpact(Vector2 worldPosition)
    {
        ApplyImpact(worldPosition, _defaultImpactStrength, _defaultImpactRadius);
    }

    public void ApplyImpact(Vector2 worldPosition, float strength, float radius)
    {
        if (float.IsNaN(worldPosition.x) || float.IsInfinity(worldPosition.x) ||
            float.IsNaN(worldPosition.y) || float.IsInfinity(worldPosition.y))
        {
            throw new ArgumentException("Impact position must be finite.", nameof(worldPosition));
        }
        if (float.IsNaN(strength) || float.IsInfinity(strength))
            throw new ArgumentOutOfRangeException(nameof(strength), "Impact strength must be finite.");
        if (float.IsNaN(radius) || float.IsInfinity(radius) || radius <= 0f)
            throw new ArgumentOutOfRangeException(nameof(radius), "Impact radius must be finite and greater than zero.");
        if (!_initialized)
            throw new InvalidOperationException("SquishyGround is not initialized. Ensure the component is active.");

        _meshRenderer.ApplyImpact(worldPosition, strength, radius);
    }

    public void SetControlPoints(Vector2[] localPoints, bool closed = false)
    {
        if (_surface == null)
            _surface = GetComponent<SquishySurface>();

        _surface.SetControlPoints(localPoints, closed);
        _surface.RebuildGeometry();
        InitializeSurface();
    }

    public void RebuildSurface()
    {
        if (_surface == null)
            _surface = GetComponent<SquishySurface>();
        if (_meshRenderer == null)
            _meshRenderer = GetComponent<SquishyMeshRenderer>();

        _surface.RebuildGeometry();
        InitializeSurface();
    }

    private void InitializeSurface()
    {
        if (_meshRenderer == null)
            _meshRenderer = GetComponent<SquishyMeshRenderer>();

        _meshRenderer.Initialize(_surface);
        _initialized = true;
    }
}
