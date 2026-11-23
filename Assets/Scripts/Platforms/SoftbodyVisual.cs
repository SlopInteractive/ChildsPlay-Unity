
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SoftbodyVisual : MonoBehaviour
{
    [Header("Simulation")]
    [SerializeField] private int simulationSegments = 24;
    [SerializeField] private float radius = 1.5f;
    [SerializeField] private float stiffness = 80f;
    [SerializeField] private float damping = 8f;
    [SerializeField] private float impactRadius = 1f;

    [Header("Visual")]
    [SerializeField] private int visualSegments = 96;

    private Mesh mesh;

    private Vector2[] positions;
    private Vector2[] velocities;
    private Vector2[] restPositions;

    private Vector3[] vertices;
    private int[] triangles;

    private void Start()
    {
        InitializeSimulation();
        InitializeMesh();
    }

    private void InitializeSimulation()
    {
        positions = new Vector2[simulationSegments];
        velocities = new Vector2[simulationSegments];
        restPositions = new Vector2[simulationSegments];

        for (int i = 0; i < simulationSegments; i++)
        {
            float angle = i * Mathf.PI * 2f / simulationSegments;

            Vector2 p = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            ) * radius;

            positions[i] = p;
            restPositions[i] = p;
        }
    }

    private void InitializeMesh()
    {
        vertices = new Vector3[visualSegments + 1];
        triangles = new int[visualSegments * 3];

        for (int i = 0; i < visualSegments; i++)
        {
            int current = i + 1;
            int next = (i + 1) % visualSegments + 1;

            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = current;
            triangles[i * 3 + 2] = next;
        }

        mesh = new Mesh();
        mesh.name = "SoftBodyVisual";

        GetComponent<MeshFilter>().mesh = mesh;

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        UpdateVisual();
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        for (int i = 0; i < simulationSegments; i++)
        {
            Vector2 displacement =
                restPositions[i] - positions[i];

            Vector2 force =
                displacement * stiffness -
                velocities[i] * damping;

            velocities[i] += force * dt;
            positions[i] += velocities[i] * dt;
        }
    }

    private void LateUpdate()
    {
        UpdateVisual();
    }

    public void ApplyImpact(
        Vector2 worldPosition,
        Vector2 direction,
        float strength)
    {
        for (int i = 0; i < simulationSegments; i++)
        {
            Vector2 worldVertex =
                transform.TransformPoint(positions[i]);

            float distance =
                Vector2.Distance(worldVertex, worldPosition);

            float influence = Mathf.Exp(
                -distance / impactRadius
            );

            velocities[i] -=
                direction * strength * influence;
        }
    }

    private void UpdateVisual()
    {
        vertices[0] = Vector3.zero;

        for (int i = 0; i < visualSegments; i++)
        {
            float t = (float)i / visualSegments;

            float particleIndex = t * simulationSegments;

            int index = Mathf.FloorToInt(particleIndex);
            float localT = particleIndex - index;

            int p0 = (index - 1 + simulationSegments) % simulationSegments;
            int p1 = index % simulationSegments;
            int p2 = (index + 1) % simulationSegments;
            int p3 = (index + 2) % simulationSegments;

            Vector2 point = CatmullRom(
                positions[p0],
                positions[p1],
                positions[p2],
                positions[p3],
                localT
            );

            vertices[i + 1] = point;
        }

        mesh.vertices = vertices;
        mesh.RecalculateBounds();
    }

    private Vector2 CatmullRom(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        float t)
    {
        return 0.5f * (
            2f * p1 +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * (t * t) +
            (-p0 + 3f * p1 - 3f * p2 + p3) * (t * t * t)
        );
    }
}
