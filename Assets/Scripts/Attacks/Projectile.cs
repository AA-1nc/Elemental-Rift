using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float aliveTime;
    [SerializeField] private AnimationCurve speedCurve;
    [SerializeField] private AnimationCurve heightCurve;
    [SerializeField] private float heightMultiplier;
    [SerializeField] private string materialProperty;

    private float timeAlive = 0;
    private Vector3 originalPos;

    private void Awake()
    {
        originalPos = transform.position;
    }

    private void Start()
    {
        Invoke(nameof(Destroy), aliveTime);
    }

    private void Update()
    {
        transform.Translate(transform.forward * (speedCurve.Evaluate(timeAlive / aliveTime) * speed * Time.deltaTime), Space.World);
        if (heightMultiplier != 0)
            transform.position = new Vector3(transform.position.x, originalPos.y + (heightCurve.Evaluate(timeAlive / aliveTime) * heightMultiplier), transform.position.z);
        timeAlive += Time.deltaTime;

        if (materialProperty != "")
        {
            GetComponentInChildren<MeshRenderer>().material.SetFloat(materialProperty, 1 - timeAlive / aliveTime);
        }
    }

    private void Destroy()
    {
        GetComponent<DamageSource>()?.Destroy();
        Destroy(gameObject);
    }
}
