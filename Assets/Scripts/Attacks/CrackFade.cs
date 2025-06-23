using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CrackFade : MonoBehaviour
{
    [SerializeField] private float fadeTime = 4;

    private DecalProjector projector;
    private Collider col;

    private void Awake()
    {
        projector = GetComponent<DecalProjector>();
        col = GetComponent<Collider>();
        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        float time = 0;
        while (time < fadeTime)
        {
            if (time > 0.1f && col != null)
                col.enabled = false;

            projector.fadeFactor = 1 - time / fadeTime;
            time += Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }
}
