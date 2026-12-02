using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public enum SquishyNormalSide
{
    Left,
    Right
}

public class SquishySurface : MonoBehaviour
{
    private const float MinimumSegmentLengthSquared = 0.000001f;

    [Header("Surface Shape")]
    [SerializeField] private Vector2[] _controlPoints =
    {
        new Vector2(-2f, 0f),
        new Vector2(2f, 0f)
    };
    [SerializeField, Tooltip("Connect the final point back to the first point.")]
    private bool _closed;
    [SerializeField, Min(1), Tooltip("Minimum surface subdivisions per control-point segment.")]
    private int _subdivisionsPerSegment = 1;
    [SerializeField, Min(0.01f), Tooltip("Maximum distance between generated samples in world units. Keeps resolution consistent on scaled platforms.")]
    private float _maximumWorldSampleSpacing = 0.5f;
    [SerializeField, Tooltip("Select which side of the ordered polyline points into the ground. For a left-to-right top edge, Right points downward.")]
    private SquishyNormalSide _inwardNormalSide = SquishyNormalSide.Right;
    [SerializeField, Min(0f), Tooltip("World-space distance used to blend normals around contour corners, preventing sharp displacement kinks.")]
    private float _cornerNormalBlendDistance = 0.5f;

    private Vector2[] _points = Array.Empty<Vector2>();
    private Vector2[] _inwardNormals = Array.Empty<Vector2>();
    private Vector2[] _worldInwardNormals = Array.Empty<Vector2>();
    private float[] _segmentLengths = Array.Empty<float>();

    internal Vector2[] Points => _points;
    internal Vector2[] InwardNormals => _inwardNormals;
    internal Vector2[] WorldInwardNormals => _worldInwardNormals;
    internal float[] SegmentLengths => _segmentLengths;
    internal bool IsClosed => _closed;
    internal bool InwardNormalOnLeft => _inwardNormalSide == SquishyNormalSide.Left;

    public int PointCount => _points.Length;

    internal void SetControlPoints(Vector2[] points, bool closed)
    {
        if (points == null || points.Length < 2)
            throw new ArgumentException("A squishy surface requires at least two control points.", nameof(points));

        _controlPoints = (Vector2[])points.Clone();
        _closed = closed;
    }

    internal void RebuildGeometry()
    {
        if (_controlPoints == null || _controlPoints.Length < 2)
            throw new InvalidOperationException("A squishy surface requires at least two control points.");

        for (int i = 0; i < _controlPoints.Length; i++)
        {
            Vector2 point = _controlPoints[i];
            if (float.IsNaN(point.x) || float.IsInfinity(point.x) ||
                float.IsNaN(point.y) || float.IsInfinity(point.y))
            {
                throw new InvalidOperationException("Squishy surface control points must be finite.");
            }
        }

        int minimumSubdivisions = Mathf.Max(1, _subdivisionsPerSegment);
        int controlSegmentCount = _closed ? _controlPoints.Length : _controlPoints.Length - 1;
        var generatedPoints = new List<Vector2>(controlSegmentCount * minimumSubdivisions + 1);
        Matrix4x4 localToWorld = transform.localToWorldMatrix;

        for (int segment = 0; segment < controlSegmentCount; segment++)
        {
            Vector2 start = _controlPoints[segment];
            Vector2 end = _controlPoints[(segment + 1) % _controlPoints.Length];
            if ((end - start).sqrMagnitude <= MinimumSegmentLengthSquared)
                continue;

            float worldLength = localToWorld.MultiplyVector(end - start).magnitude;
            int subdivisions = Mathf.Max(minimumSubdivisions,
                Mathf.CeilToInt(worldLength / Mathf.Max(0.01f, _maximumWorldSampleSpacing)));
            if (generatedPoints.Count == 0)
                generatedPoints.Add(start);

            for (int step = 1; step <= subdivisions; step++)
                generatedPoints.Add(Vector2.LerpUnclamped(start, end, (float)step / subdivisions));
        }

        if (_closed && generatedPoints.Count > 1 &&
            (generatedPoints[generatedPoints.Count - 1] - generatedPoints[0]).sqrMagnitude <= MinimumSegmentLengthSquared)
        {
            generatedPoints.RemoveAt(generatedPoints.Count - 1);
        }

        if (generatedPoints.Count < (_closed ? 3 : 2))
            throw new InvalidOperationException("Squishy surface control points must describe a non-zero-length polyline.");

        _points = generatedPoints.ToArray();
        _inwardNormals = new Vector2[_points.Length];
        _worldInwardNormals = new Vector2[_points.Length];
        Matrix4x4 localNormalMatrix = localToWorld.transpose;

        int sampleSegmentCount = _closed ? _points.Length : _points.Length - 1;
        _segmentLengths = new float[sampleSegmentCount];
        CalculateSegmentLengths();
        var segmentNormals = new Vector3[sampleSegmentCount];
        for (int i = 0; i < sampleSegmentCount; i++)
        {
            float segmentLength = _segmentLengths[i];
            if (float.IsNaN(segmentLength) || float.IsInfinity(segmentLength) ||
                segmentLength <= MinimumSegmentLengthSquared)
            {
                throw new InvalidOperationException("Squishy surface transform produces a zero-length or invalid segment.");
            }

            Vector3 tangent = localToWorld.MultiplyVector(_points[(i + 1) % _points.Length] - _points[i]);
            tangent.Normalize();
            segmentNormals[i] = _inwardNormalSide == SquishyNormalSide.Left
                ? new Vector3(-tangent.y, tangent.x, 0f)
                : new Vector3(tangent.y, -tangent.x, 0f);
        }

        var worldNormals = new Vector3[_points.Length];
        for (int i = 0; i < _points.Length; i++)
        {
            int previousSegment = i - 1;
            int nextSegment = i;
            if (_closed)
            {
                previousSegment = (previousSegment + sampleSegmentCount) % sampleSegmentCount;
                nextSegment %= sampleSegmentCount;
            }
            else
            {
                previousSegment = Mathf.Max(0, previousSegment);
                nextSegment = Mathf.Min(sampleSegmentCount - 1, nextSegment);
            }

            Vector3 worldNormal = segmentNormals[previousSegment] + segmentNormals[nextSegment];
            if (worldNormal.sqrMagnitude <= MinimumSegmentLengthSquared)
                worldNormal = segmentNormals[nextSegment];
            worldNormals[i] = worldNormal.normalized;
        }

        BlendCornerNormals(worldNormals, segmentNormals, sampleSegmentCount);
        for (int i = 0; i < _points.Length; i++)
        {
            Vector3 worldNormal = worldNormals[i];
            if (worldNormal.sqrMagnitude <= MinimumSegmentLengthSquared ||
                float.IsNaN(worldNormal.x) || float.IsInfinity(worldNormal.x) ||
                float.IsNaN(worldNormal.y) || float.IsInfinity(worldNormal.y))
            {
                throw new InvalidOperationException("Squishy surface requires a transform with non-zero scale.");
            }

            worldNormal.Normalize();
            Vector3 localNormal = localNormalMatrix.MultiplyVector(worldNormal);
            if (float.IsNaN(localNormal.x) || float.IsInfinity(localNormal.x) ||
                float.IsNaN(localNormal.y) || float.IsInfinity(localNormal.y) ||
                float.IsNaN(worldNormal.x) || float.IsInfinity(worldNormal.x) ||
                float.IsNaN(worldNormal.y) || float.IsInfinity(worldNormal.y))
            {
                throw new InvalidOperationException("Squishy surface transform produces an invalid inward normal.");
            }

            _inwardNormals[i] = localNormal.normalized;
            _worldInwardNormals[i] = worldNormal;
        }
    }

    private void BlendCornerNormals(Vector3[] worldNormals, Vector3[] segmentNormals, int segmentCount)
    {
        float blendDistance = _cornerNormalBlendDistance;
        if (blendDistance <= 0f)
            return;

        var nearestCornerDistances = new float[_points.Length];
        for (int i = 0; i < nearestCornerDistances.Length; i++)
            nearestCornerDistances[i] = float.PositiveInfinity;

        for (int corner = 0; corner < _points.Length; corner++)
        {
            int previousSegment = corner - 1;
            int nextSegment = corner;
            if (_closed)
            {
                previousSegment = (previousSegment + segmentCount) % segmentCount;
                nextSegment %= segmentCount;
            }
            else
            {
                previousSegment = Mathf.Max(0, previousSegment);
                nextSegment = Mathf.Min(segmentCount - 1, nextSegment);
            }

            Vector3 previousNormal = segmentNormals[previousSegment];
            Vector3 nextNormal = segmentNormals[nextSegment];
            if (Vector3.Dot(previousNormal, nextNormal) > 0.9999f)
                continue;

            Vector3 cornerNormal = previousNormal + nextNormal;
            if (cornerNormal.sqrMagnitude <= MinimumSegmentLengthSquared)
                cornerNormal = nextNormal;
            cornerNormal.Normalize();
            worldNormals[corner] = cornerNormal;
            nearestCornerDistances[corner] = 0f;
            ApplyCornerNormal(corner, -1, previousNormal, cornerNormal,
                blendDistance, worldNormals, nearestCornerDistances);
            ApplyCornerNormal(corner, 1, nextNormal, cornerNormal,
                blendDistance, worldNormals, nearestCornerDistances);
        }
    }

    private void ApplyCornerNormal(int corner, int direction, Vector3 sideNormal,
        Vector3 cornerNormal, float blendDistance, Vector3[] worldNormals, float[] nearestCornerDistances)
    {
        int pointIndex = corner;
        float distance = 0f;
        for (int step = 0; step < _points.Length; step++)
        {
            if (step == 0)
                continue;

            if (!_closed && (direction < 0 && pointIndex == 0 ||
                             direction > 0 && pointIndex == _points.Length - 1))
            {
                break;
            }

            int edgeIndex = direction < 0
                ? (pointIndex - 1 + _segmentLengths.Length) % _segmentLengths.Length
                : pointIndex;
            distance += _segmentLengths[edgeIndex];
            pointIndex = direction < 0
                ? (pointIndex - 1 + _points.Length) % _points.Length
                : (pointIndex + 1) % _points.Length;

            if (distance > blendDistance || distance >= nearestCornerDistances[pointIndex])
                break;

            nearestCornerDistances[pointIndex] = distance;
            float blend = 1f - distance / blendDistance;
            worldNormals[pointIndex] = Vector3.Lerp(sideNormal, cornerNormal, blend).normalized;
        }
    }

    private void CalculateSegmentLengths()
    {
        for (int i = 0; i < _segmentLengths.Length; i++)
        {
            Vector3 start = transform.TransformPoint(_points[i]);
            Vector3 end = transform.TransformPoint(_points[(i + 1) % _points.Length]);
            _segmentLengths[i] = Vector3.Distance(start, end);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (_controlPoints == null || _controlPoints.Length == 0)
            return;

        int segmentCount = _closed ? _controlPoints.Length : _controlPoints.Length - 1;
        for (int i = 0; i < segmentCount; i++)
        {
            Vector3 start = transform.TransformPoint(_controlPoints[i]);
            Vector3 end = transform.TransformPoint(_controlPoints[(i + 1) % _controlPoints.Length]);
            Gizmos.color = new Color(0.2f, 0.85f, 1f, 1f);
            Gizmos.DrawLine(start, end);

            Vector2 tangent = _controlPoints[(i + 1) % _controlPoints.Length] - _controlPoints[i];
            if (tangent.sqrMagnitude > MinimumSegmentLengthSquared)
            {
                tangent.Normalize();
                Vector2 normal = _inwardNormalSide == SquishyNormalSide.Left
                    ? new Vector2(-tangent.y, tangent.x)
                    : new Vector2(tangent.y, -tangent.x);
                Vector3 midpoint = (start + end) * 0.5f;
                Gizmos.color = new Color(1f, 0.7f, 0.15f, 1f);
                Gizmos.DrawLine(midpoint, transform.TransformPoint(
                    (Vector2)_controlPoints[i] + tangent * 0.5f + normal * 0.35f));
            }
        }

        for (int i = 0; i < _controlPoints.Length; i++)
        {
            Vector3 position = transform.TransformPoint(_controlPoints[i]);
            float radius = HandleUtilitySize(position) * 0.07f;
            Gizmos.color = i == 0 ? new Color(1f, 0.35f, 0.2f, 1f) : Color.white;
            Gizmos.DrawSphere(position, radius);
#if UNITY_EDITOR
            Handles.Label(position + Vector3.up * radius, $"P{i}");
#endif
        }
    }

    private static float HandleUtilitySize(Vector3 position)
    {
#if UNITY_EDITOR
        return HandleUtility.GetHandleSize(position);
#else
        return 1f;
#endif
    }
}
