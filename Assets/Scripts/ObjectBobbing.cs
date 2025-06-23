using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectBobbing : MonoBehaviour
{
    [SerializeField] private float bobAmount = 1;
    [SerializeField] private float bobSpeed = 1;
    [SerializeField] private float bobOffset = 0;

    private RectTransform rectTransform;
    private Vector3 originalPos;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (rectTransform != null)
            originalPos = GetComponent<RectTransform>().localPosition;
        else
            originalPos = transform.position;
    }

    private void Update()
    {
        if (rectTransform != null)
            rectTransform.localPosition = originalPos + (Vector3.up * Mathf.Sin((Time.time + bobOffset) * bobSpeed) * bobAmount);
        else
            transform.position = originalPos + (Vector3.up * Mathf.Sin((Time.time + bobOffset) * bobSpeed) * bobAmount);
    }
}
