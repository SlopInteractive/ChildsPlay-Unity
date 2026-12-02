using UnityEngine;
using System.Collections.Generic;

public class MultiplayerCamera : MonoBehaviour
{
    [SerializeField] private List<Transform> players;

    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 12f;
    [SerializeField] private float zoomMultiplier = 1.2f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (players.Count == 0) return;

        Vector3 center = Vector3.zero;

        foreach (Transform player in players)
        {
            if (player == null) continue;
            center += player.position;
        }

        center /= players.Count;

        Vector3 targetPosition = new Vector3(
            center.x,
            center.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        float maxDistance = 0f;

        foreach (Transform player in players)
        {
            if (player == null) continue;

            float distance = Vector2.Distance(
                center,
                player.position
            );

            maxDistance = Mathf.Max(maxDistance, distance);
        }

        float targetZoom = Mathf.Clamp(
            minZoom + maxDistance * zoomMultiplier,
            minZoom,
            maxZoom
        );

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            smoothSpeed * Time.deltaTime
        );
    }
}