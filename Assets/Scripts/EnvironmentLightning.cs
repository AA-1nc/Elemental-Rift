using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentLightning : MonoBehaviour
{
    [SerializeField] private Animation anim;
    [SerializeField] private Vector2 delay;
    [SerializeField] private float range;

    private void Awake()
    {
        anim = GetComponent<Animation>();
        anim.playAutomatically = false;
        anim.Stop();
    }

    private void Start()
    {
        StartCoroutine(LightningRoutine());
    }

    private IEnumerator LightningRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(delay.x, delay.y));
            transform.position = new Vector3(Random.Range(-range, range), transform.position.y, Random.Range(-range, range));
            anim.Play();
        }
    }
}
