using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SquishyMeshRenderer : MonoBehaviour
{
    private const int MaximumImpacts = 4;
    private static readonly int ImpactPointsId = Shader.PropertyToID("_ImpactPoints");
    private static readonly int ImpactParamsId = Shader.PropertyToID("_ImpactParams");
    private static readonly int ImpactNormalsId = Shader.PropertyToID("_ImpactNormals");
    private static readonly int MaximumDisplacementId = Shader.PropertyToID("_MaxDisplacement");

    [Header("Ground Mesh")]
    [SerializeField, Min(0.01f), Tooltip("Ribbon thickness for an open surface, extruded along inward normals in local units. A closed contour defines the whole ground outline.")]
    private float _thickness = 0.5f;
    [SerializeField, Min(1), Tooltip("Number of mesh rows across the ribbon. More rows smooth the interior transition.")]
    private int _interiorSegments = 2;
    [SerializeField, Range(0f, 1f), Tooltip("Fraction of the surface displacement followed by the deepest interior row on an open surface.")]
    private float _interiorDeformationMultiplier = 0.5f;
    [SerializeField, Min(0f), Tooltip("Extra visible mesh extent beyond the undeformed surface in world units. Does not change physics colliders.")]
    private float _visualOverhang = 0.35f;
    [SerializeField, Min(0f), Tooltip("Converts impact strength into shader displacement in world units.")]
    private float _impactStrengthToDisplacement = 0.02f;
    [SerializeField, Min(0.01f), Tooltip("Maximum shader-driven displacement in world units.")]
    private float _maximumBounceDisplacement = 1.3f;
    [SerializeField, Min(0.01f), Tooltip("Time in seconds for a shader bounce to fade back to the rest mesh.")]
    private float _bounceDuration = 0.6f;
    [SerializeField, Tooltip("Assign the bounce shader here so Unity includes it in player builds.")]
    private Shader _bounceShader;

    private MeshFilter _meshFilter;
    private MeshRenderer _targetRenderer;
    private Mesh _mesh;
    private Material _sourceMaterial;
    private Material _runtimeMaterial;
    private MaterialPropertyBlock _propertyBlock;
    private Vector3[] _vertices;
    private Color[] _vertexData;
    private Vector2[] _uvs;
    private int[] _triangles;
    private SquishySurface _surface;
    private readonly BounceImpact[] _impacts = new BounceImpact[MaximumImpacts];
    private readonly Vector4[] _impactPoints = new Vector4[MaximumImpacts];
    private readonly Vector4[] _impactParams = new Vector4[MaximumImpacts];
    private readonly Vector4[] _impactNormals = new Vector4[MaximumImpacts];
    private bool _initialized;
    private bool _radialClosedFill;
    private Vector2 _closedSurfaceCenter;
    private int _closedCenterVertexIndex;

    private struct BounceImpact
    {
        public Vector3 Position;
        public Vector3 InwardNormal;
        public float Radius;
        public float Amplitude;
        public float Age;
        public bool Active;
    }

    internal void Initialize(SquishySurface surface)
    {
        ReleaseMesh();

        _surface = surface;
        _meshFilter = GetComponent<MeshFilter>();
        _targetRenderer = GetComponent<MeshRenderer>();
        EnsureBounceMaterial();

        _radialClosedFill = surface.IsClosed && IsConvex(surface.Points);
        _closedSurfaceCenter = CalculateCenter(surface.Points);
        int rowCount = surface.IsClosed
            ? _radialClosedFill ? Mathf.Max(2, _interiorSegments + 1) : 1
            : Mathf.Max(1, _interiorSegments) + 1;
        int vertexCount = surface.PointCount * rowCount + (_radialClosedFill ? 1 : 0);
        _closedCenterVertexIndex = _radialClosedFill ? vertexCount - 1 : -1;
        int segmentCount = surface.IsClosed ? surface.PointCount : surface.PointCount - 1;
        _vertices = new Vector3[vertexCount];
        _vertexData = new Color[vertexCount];
        _uvs = new Vector2[vertexCount];
        int ribbonIndexCount = segmentCount * (rowCount - 1) * 6;
        int closedFillIndexCount = surface.IsClosed
            ? _radialClosedFill ? surface.PointCount * 3 : (surface.PointCount - 2) * 3
            : 0;
        _triangles = new int[ribbonIndexCount + closedFillIndexCount];

        int triangleIndex = 0;
        Array.Clear(_impacts, 0, _impacts.Length);
        for (int segment = 0; segment < segmentCount; segment++)
        {
            int next = (segment + 1) % surface.PointCount;
            for (int row = 0; row < rowCount - 1; row++)
            {
                int outer = row * surface.PointCount;
                int inner = (row + 1) * surface.PointCount;
                int outerCurrent = outer + segment;
                int outerNext = outer + next;
                int innerCurrent = inner + segment;
                int innerNext = inner + next;

                AddSurfaceQuad(ref triangleIndex, outerCurrent, outerNext, innerCurrent, innerNext);
            }
        }

        if (surface.IsClosed)
        {
            if (_radialClosedFill)
                AddRadialClosedFill(ref triangleIndex, surface.PointCount, rowCount,
                    surface.InwardNormalOnLeft ? 1f : -1f);
            else
                AddClosedSurfaceFill(ref triangleIndex, surface);
        }

        _mesh = new Mesh
        {
            name = "Squishy Ground Mesh",
            indexFormat = vertexCount > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16
        };
        _mesh.MarkDynamic();
        _mesh.vertices = _vertices;
        _mesh.triangles = _triangles;
        _mesh.colors = _vertexData;
        _meshFilter.sharedMesh = _mesh;
        _initialized = true;
        UpdateMesh();
        _propertyBlock = new MaterialPropertyBlock();
        _targetRenderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetFloat(MaximumDisplacementId, Mathf.Max(0.01f, _maximumBounceDisplacement));
        UpdateImpactProperties();
    }

    internal void UpdateMesh()
    {
        if (!_initialized)
            return;

        BuildVertices();
        _mesh.vertices = _vertices;
        _mesh.colors = _vertexData;
        _mesh.uv = _uvs;
        _mesh.RecalculateBounds();
        ExpandBoundsForShaderDisplacement();
    }

    private void BuildVertices()
    {
        Vector2[] points = _surface.Points;
        Vector2[] normals = _surface.InwardNormals;
        Vector2[] worldNormals = _surface.WorldInwardNormals;
        Matrix4x4 worldToLocal = transform.worldToLocalMatrix;
        Vector3 worldCenter = transform.TransformPoint(_closedSurfaceCenter);
        int pointCount = points.Length;
        int ringCount = _radialClosedFill
            ? (_vertices.Length - 1) / pointCount
            : _vertices.Length / pointCount;
        float thickness = _surface.IsClosed ? 0f : Mathf.Max(0.01f, _thickness);
        float interiorMultiplier = Mathf.Clamp01(_interiorDeformationMultiplier);

        for (int row = 0; row < ringCount; row++)
        {
            float depthFraction = _radialClosedFill
                ? (float)row / ringCount
                : ringCount == 1 ? 0f : (float)row / (ringCount - 1);
            float deformationDepth = ringCount == 1 ? 0f : (float)row / (ringCount - 1);
            float deformationFraction = Mathf.Lerp(1f, interiorMultiplier, deformationDepth);
            float overhangFraction = 1f - deformationDepth;
            int rowOffset = row * pointCount;

            for (int i = 0; i < pointCount; i++)
            {
                Vector2 position;
                Vector3 worldSurfacePoint = transform.TransformPoint(points[i]);
                Vector3 worldNormal = worldNormals[i];
                Vector3 worldOffset = -worldNormal * (Mathf.Max(0f, _visualOverhang) * overhangFraction);
                if (_radialClosedFill)
                {
                    Vector2 radial = (Vector2)(worldSurfacePoint - worldCenter);
                    float radialLength = radial.magnitude;
                    if (radialLength <= 0.0001f)
                    {
                        position = Vector2.Lerp(points[i], _closedSurfaceCenter, depthFraction);
                    }
                    else
                    {
                        Vector2 outward = radial / radialLength;
                        float radialOffset = Vector2.Dot(worldOffset, outward);
                        float limitedRadialOffset = Mathf.Min(radialOffset, radialLength * 0.9f);
                        worldOffset += (Vector3)(outward * (limitedRadialOffset - radialOffset));
                        Vector3 deformedSurfacePoint = worldSurfacePoint + worldOffset;
                        Vector3 worldPosition = Vector3.Lerp(deformedSurfacePoint, worldCenter, depthFraction);
                        position = worldToLocal.MultiplyPoint3x4(worldPosition);
                    }
                }
                else
                {
                    Vector2 localDisplacement = worldToLocal.MultiplyVector(worldOffset);
                    Vector2 deformedSurfacePosition = points[i] + localDisplacement;
                    position = deformedSurfacePosition + normals[i] * (thickness * depthFraction);
                }

                int vertexIndex = rowOffset + i;
                _vertices[vertexIndex] = new Vector3(position.x, position.y, 0f);
                _vertexData[vertexIndex] = new Color(
                    normals[i].x * 0.5f + 0.5f,
                    normals[i].y * 0.5f + 0.5f,
                    deformationFraction,
                    1f);
                _uvs[vertexIndex] = position;
            }
        }

        if (_radialClosedFill)
        {
            Vector3 center = Vector3.zero;
            int innermostRingOffset = (ringCount - 1) * pointCount;
            for (int i = 0; i < pointCount; i++)
                center += _vertices[innermostRingOffset + i];
            _vertices[_closedCenterVertexIndex] = center / pointCount;
            _vertexData[_closedCenterVertexIndex] = new Color(0.5f, 0.5f, 0f, 1f);
            _uvs[_closedCenterVertexIndex] = center / pointCount;
        }
    }

    internal void ApplyImpact(Vector2 worldPosition, float strength, float radius)
    {
        Vector2[] surfacePoints = _surface.Points;
        Vector2[] surfaceNormals = _surface.WorldInwardNormals;
        int segmentCount = _surface.SegmentLengths.Length;
        Vector2 closestSurfacePoint = Vector2.zero;
        Vector3 closestNormal = Vector3.down;
        float closestDistanceSquared = float.PositiveInfinity;
        for (int i = 0; i < segmentCount; i++)
        {
            int next = (i + 1) % surfacePoints.Length;
            Vector2 start = transform.TransformPoint(surfacePoints[i]);
            Vector2 segment = (Vector2)transform.TransformPoint(surfacePoints[next]) - start;
            float t = Mathf.Clamp01(Vector2.Dot(worldPosition - start, segment) / segment.sqrMagnitude);
            Vector2 point = start + segment * t;
            float distanceSquared = (point - worldPosition).sqrMagnitude;
            if (distanceSquared < closestDistanceSquared)
            {
                closestDistanceSquared = distanceSquared;
                closestSurfacePoint = point;
                closestNormal = Vector3.Lerp(surfaceNormals[i], surfaceNormals[next], t).normalized;
            }
        }

        int slot = FindImpactSlot();
        BounceImpact impact = new BounceImpact
        {
            Position = new Vector3(closestSurfacePoint.x, closestSurfacePoint.y, transform.position.z),
            InwardNormal = closestNormal,
            Radius = Mathf.Max(0.01f, radius),
            Amplitude = Mathf.Min(Mathf.Max(0f, _maximumBounceDisplacement),
                Mathf.Abs(strength) * Mathf.Max(0f, _impactStrengthToDisplacement)),
            Age = 0f,
            Active = true
        };
        _impacts[slot] = impact;
        UpdateImpactProperties();
    }

    internal void UpdateBounces(float deltaTime)
    {
        bool changed = false;
        for (int i = 0; i < _impacts.Length; i++)
        {
            if (!_impacts[i].Active)
                continue;

            BounceImpact impact = _impacts[i];
            impact.Age += Mathf.Max(0f, deltaTime);
            if (impact.Age >= Mathf.Max(0.01f, _bounceDuration))
                impact.Active = false;
            _impacts[i] = impact;
            changed = true;
        }

        if (changed)
            UpdateImpactProperties();
    }

    private int FindImpactSlot()
    {
        int oldestSlot = 0;
        float oldestAge = -1f;
        for (int i = 0; i < _impacts.Length; i++)
        {
            if (!_impacts[i].Active)
                return i;
            if (_impacts[i].Age > oldestAge)
            {
                oldestAge = _impacts[i].Age;
                oldestSlot = i;
            }
        }

        return oldestSlot;
    }

    private void UpdateImpactProperties()
    {
        if (_propertyBlock == null || _targetRenderer == null)
            return;

        float duration = Mathf.Max(0.01f, _bounceDuration);
        for (int i = 0; i < _impacts.Length; i++)
        {
            BounceImpact impact = _impacts[i];
            _impactPoints[i] = impact.Active
                ? new Vector4(impact.Position.x, impact.Position.y, impact.Position.z, impact.Radius)
                : Vector4.zero;
            _impactParams[i] = impact.Active
                ? new Vector4(impact.Amplitude, impact.Age, duration, 1f)
                : Vector4.zero;
            _impactNormals[i] = impact.Active
                ? new Vector4(impact.InwardNormal.x, impact.InwardNormal.y, impact.InwardNormal.z, 1f)
                : Vector4.zero;
        }

        _propertyBlock.SetVectorArray(ImpactPointsId, _impactPoints);
        _propertyBlock.SetVectorArray(ImpactParamsId, _impactParams);
        _propertyBlock.SetVectorArray(ImpactNormalsId, _impactNormals);
        _targetRenderer.SetPropertyBlock(_propertyBlock);
    }

    private void EnsureBounceMaterial()
    {
        Material currentMaterial = _targetRenderer.sharedMaterial;
        if (_runtimeMaterial != null && currentMaterial == _runtimeMaterial)
            return;

        if (_runtimeMaterial != null)
        {
            DestroyRuntimeMaterial();
            _runtimeMaterial = null;
        }

        _sourceMaterial = currentMaterial;
        Shader bounceShader = _bounceShader != null ? _bounceShader : Shader.Find("Squishy/Vertex Bounce");
        if (bounceShader == null)
            throw new InvalidOperationException("Could not find the Squishy/Vertex Bounce shader.");

        _runtimeMaterial = new Material(bounceShader);
        _runtimeMaterial.name = "Squishy Bounce Runtime Material";

        if (_sourceMaterial != null)
        {
            if (_sourceMaterial.HasProperty("_BaseColor"))
                _runtimeMaterial.SetColor("_BaseColor", _sourceMaterial.GetColor("_BaseColor"));
            else if (_sourceMaterial.HasProperty("_Color"))
                _runtimeMaterial.SetColor("_BaseColor", _sourceMaterial.GetColor("_Color"));

            if (_sourceMaterial.HasProperty("_BaseMap"))
            {
                _runtimeMaterial.SetTexture("_BaseMap", _sourceMaterial.GetTexture("_BaseMap"));
                _runtimeMaterial.SetTextureScale("_BaseMap", _sourceMaterial.GetTextureScale("_BaseMap"));
                _runtimeMaterial.SetTextureOffset("_BaseMap", _sourceMaterial.GetTextureOffset("_BaseMap"));
            }
            else if (_sourceMaterial.HasProperty("_MainTex"))
            {
                _runtimeMaterial.SetTexture("_BaseMap", _sourceMaterial.GetTexture("_MainTex"));
                _runtimeMaterial.SetTextureScale("_BaseMap", _sourceMaterial.GetTextureScale("_MainTex"));
                _runtimeMaterial.SetTextureOffset("_BaseMap", _sourceMaterial.GetTextureOffset("_MainTex"));
            }
        }

        _targetRenderer.sharedMaterial = _runtimeMaterial;
    }

    private void ExpandBoundsForShaderDisplacement()
    {
        Matrix4x4 worldToLocal = transform.worldToLocalMatrix;
        float displacement = Mathf.Max(0.01f, _maximumBounceDisplacement);
        float xExpansion = displacement * Mathf.Sqrt(
            worldToLocal.m00 * worldToLocal.m00 + worldToLocal.m01 * worldToLocal.m01);
        float yExpansion = displacement * Mathf.Sqrt(
            worldToLocal.m10 * worldToLocal.m10 + worldToLocal.m11 * worldToLocal.m11);
        Bounds bounds = _mesh.bounds;
        bounds.Expand(new Vector3(xExpansion * 2f, yExpansion * 2f, 0f));
        _mesh.bounds = bounds;
    }

    private void AddClosedSurfaceFill(ref int triangleIndex, SquishySurface surface)
    {
        int pointCount = surface.PointCount;
        Vector2[] points = surface.Points;
        var polygon = new List<int>(pointCount);
        for (int i = 0; i < pointCount; i++)
            polygon.Add(i);

        float signedArea = 0f;
        for (int i = 0; i < pointCount; i++)
        {
            Vector2 current = points[i];
            Vector2 next = points[(i + 1) % pointCount];
            signedArea += current.x * next.y - next.x * current.y;
        }

        if (Mathf.Abs(signedArea) <= 0.000001f)
            throw new InvalidOperationException("The closed squishy surface must enclose a non-zero area.");

        float winding = Mathf.Sign(signedArea);
        int attemptsRemaining = pointCount * pointCount;
        while (polygon.Count > 3 && attemptsRemaining-- > 0)
        {
            bool clippedEar = false;
            for (int i = 0; i < polygon.Count; i++)
            {
                int previous = polygon[(i + polygon.Count - 1) % polygon.Count];
                int current = polygon[i];
                int next = polygon[(i + 1) % polygon.Count];
                Vector2 a = points[previous];
                Vector2 b = points[current];
                Vector2 c = points[next];

                if (Cross(b - a, c - b) * winding <= 0.000001f)
                    continue;

                bool containsVertex = false;
                for (int j = 0; j < polygon.Count; j++)
                {
                    int candidate = polygon[j];
                    if (candidate == previous || candidate == current || candidate == next)
                        continue;

                    Vector2 point = points[candidate];
                    if (IsInsideTriangle(point, a, b, c, winding))
                    {
                        containsVertex = true;
                        break;
                    }
                }

                if (containsVertex)
                    continue;

                AddFrontFacingTriangle(ref triangleIndex, previous, current, next, winding);
                polygon.RemoveAt(i);
                clippedEar = true;
                break;
            }

            if (!clippedEar)
                throw new InvalidOperationException(
                    "Could not triangulate the closed squishy surface. Check that its contour is simple and non-self-intersecting.");
        }

        AddFrontFacingTriangle(ref triangleIndex, polygon[0], polygon[1], polygon[2], winding);
    }

    private void AddRadialClosedFill(ref int triangleIndex, int pointCount, int ringCount, float winding)
    {
        int lastRingOffset = (ringCount - 1) * pointCount;
        for (int i = 0; i < pointCount; i++)
            AddFrontFacingTriangle(ref triangleIndex, lastRingOffset + i,
                lastRingOffset + (i + 1) % pointCount, _closedCenterVertexIndex, winding);
    }

    private void AddSurfaceQuad(ref int triangleIndex, int outerCurrent, int outerNext,
        int innerCurrent, int innerNext)
    {
        if (_surface.InwardNormalOnLeft)
        {
            AddTriangle(ref triangleIndex, outerCurrent, outerNext, innerCurrent);
            AddTriangle(ref triangleIndex, outerNext, innerNext, innerCurrent);
        }
        else
        {
            AddTriangle(ref triangleIndex, outerCurrent, innerCurrent, outerNext);
            AddTriangle(ref triangleIndex, outerNext, innerCurrent, innerNext);
        }
    }

    private static Vector2 CalculateCenter(Vector2[] points)
    {
        Vector2 center = Vector2.zero;
        for (int i = 0; i < points.Length; i++)
            center += points[i];
        return center / points.Length;
    }

    private static bool IsConvex(Vector2[] points)
    {
        float winding = 0f;
        for (int i = 0; i < points.Length; i++)
        {
            Vector2 first = points[(i + 1) % points.Length] - points[i];
            Vector2 second = points[(i + 2) % points.Length] - points[(i + 1) % points.Length];
            float cross = Cross(first, second);
            if (Mathf.Abs(cross) <= 0.000001f)
                continue;
            if (winding == 0f)
                winding = Mathf.Sign(cross);
            else if (Mathf.Sign(cross) != winding)
                return false;
        }

        return winding != 0f;
    }

    private void AddFrontFacingTriangle(ref int index, int first, int second, int third, float winding)
    {
        if (winding < 0f)
            AddTriangle(ref index, first, third, second);
        else
            AddTriangle(ref index, first, second, third);
    }

    private static float Cross(Vector2 first, Vector2 second)
    {
        return first.x * second.y - first.y * second.x;
    }

    private static bool IsInsideTriangle(Vector2 point, Vector2 a, Vector2 b, Vector2 c, float winding)
    {
        return Cross(b - a, point - a) * winding >= -0.000001f &&
               Cross(c - b, point - b) * winding >= -0.000001f &&
               Cross(a - c, point - c) * winding >= -0.000001f;
    }

    private void AddTriangle(ref int index, int first, int second, int third)
    {
        _triangles[index++] = first;
        _triangles[index++] = second;
        _triangles[index++] = third;
    }

    private void OnDestroy()
    {
        ReleaseMesh();
        if (_targetRenderer != null && _targetRenderer.sharedMaterial == _runtimeMaterial)
            _targetRenderer.sharedMaterial = _sourceMaterial;
        DestroyRuntimeMaterial();
    }

    private void ReleaseMesh()
    {
        _initialized = false;
        if (_meshFilter != null && _meshFilter.sharedMesh == _mesh)
            _meshFilter.sharedMesh = null;

        if (_mesh == null)
            return;

        if (Application.isPlaying)
            Destroy(_mesh);
        else
            DestroyImmediate(_mesh);

        _mesh = null;
    }

    private void DestroyRuntimeMaterial()
    {
        if (_runtimeMaterial == null)
            return;

        if (Application.isPlaying)
            Destroy(_runtimeMaterial);
        else
            DestroyImmediate(_runtimeMaterial);
    }
}
