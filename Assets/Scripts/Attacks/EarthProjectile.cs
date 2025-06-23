using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EarthProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 20;
    [SerializeField] private float growRate = 0.5f;
    [SerializeField] private float aliveTime = 1.5f;
    [SerializeField] private LayerMask checkMask;
    [SerializeField] private float rotateSpeed = 360;
    [SerializeField] private Transform model;

    private float radius;
    private SphereCollider sphereCollider;

    private void Awake()
    {
        sphereCollider = GetComponent<SphereCollider>();
        radius = sphereCollider.radius * transform.localScale.x;
        Invoke(nameof(DestroyThis), aliveTime);
    }

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        SetY();

        //Check if object is in front
        //if (Physics.Raycast(transform.position + Vector3.up * radius, transform.forward, radius + 0.75f, checkMask))
        if (Physics.BoxCast(transform.position + Vector3.up * radius, new Vector3(radius/2, radius/4, radius), transform.forward, Quaternion.identity, 0.75f, checkMask))
            DestroyThis();

        float growAmt = growRate * Time.deltaTime;
        transform.localScale += new Vector3(growAmt, growAmt, growAmt);
        radius = sphereCollider.radius * transform.localScale.x;
        model.Rotate(Vector3.right, rotateSpeed * Time.deltaTime);
    }

    private void SetY()
    {
        transform.position += Vector3.up * transform.localScale.x;
        RaycastHit hit;
        Physics.SphereCast(transform.position + Vector3.down * radius, radius, Vector3.down, out hit, 100, checkMask);
        if (hit.collider == null) DestroyThis();
        if (hit.collider.isTrigger) DestroyThis();
        transform.position = new Vector3(transform.position.x, hit.point.y + radius, transform.position.z);
    }

    private void DestroyThis()
    {
        GameObject g = Instantiate(GetComponent<DamageSource>().destroyParticles, transform.position, Quaternion.identity, null);
        g.transform.localScale = transform.localScale;
        Destroy(gameObject);
    }
}
