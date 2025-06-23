using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultipleTargetCam : MonoBehaviour
{
    [SerializeField] private float smoothTime = 0.5f;
    [SerializeField] private float lerpSpeed = 5;
    [SerializeField] private Vector3 minZoom;
    [SerializeField] private Vector3 maxZoom;
    [SerializeField] private float mapSize;

    private Vector3 offset;
    private Vector3 targetPoint;
    private Vector3 targetPos;
    private List<Transform> targets = new List<Transform>();

    private Vector3 velocity;
    Bounds bounds;

    private void Awake()
    {
        offset = transform.position;
    }

    private void Start()
    {
        foreach (PlayerController p in FindObjectsOfType<PlayerController>())
        {
            targets.Add(p.transform);
        }
    }

    private void LateUpdate()
    {
        if (targets.Count == 0) return;

        targetPoint = offset + GetCenterPoint();
        targetPoint.y = offset.y;
        transform.position = Vector3.SmoothDamp(transform.position, targetPoint, ref velocity, smoothTime);
        targetPos = Vector3.Lerp(maxZoom, minZoom, GetGreatestDistance() / mapSize);
        Camera.main.transform.localPosition = Vector3.Lerp(Camera.main.transform.localPosition, targetPos + Vector3.up * (bounds.size.y/3 + bounds.center.y), Time.deltaTime * lerpSpeed);
    }

    private float GetGreatestDistance()
    {
        bounds = new Bounds(targets[0].position, Vector3.zero);
        for (int i = 0; i < targets.Count; i++)
        {
            bounds.Encapsulate(targets[i].position);
        }
        return bounds.size.x > bounds.size.z ? bounds.size.x : bounds.size.z;
    }

    private Vector3 GetCenterPoint()
    {
        if (targets.Count == 1) return targets[0].position;

        Bounds bounds = new Bounds(targets[0].position, Vector3.zero);
        for (int i = 0; i < targets.Count; i++)
        {
            bounds.Encapsulate(targets[i].position);
        }

        return bounds.center;
    }

    public void RemovePlayer(Transform player)
    {
        targets.Remove(player);
    }
}
