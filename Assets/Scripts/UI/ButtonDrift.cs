using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ButtonDrift : MonoBehaviour
{
    [SerializeField] private Vector2 driftAmount = new Vector2(40, 0);
    [SerializeField] private float driftSpeed = 5;
    [SerializeField] private AudioSource source;
    [SerializeField] private TextMeshProUGUI text;

    private MainMenu mainMenu;

    private RectTransform rt;
    private Vector2 originalPosition;
    private Vector2 targetPosition;
    private Color originalColor;
    private Color targetColor;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
        mainMenu = FindObjectOfType<MainMenu>();
        originalPosition = rt.anchoredPosition;
        targetPosition = originalPosition;
        originalColor = text.color;
        targetColor = originalColor;
    }

    private void Update()
    {
        rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, targetPosition, Time.deltaTime * driftSpeed);
        text.color = Color.Lerp(text.color, targetColor, Time.deltaTime * driftSpeed);
    }

    public void ButtonHovered()
    {
        mainMenu.SwitchImage();
        targetPosition = originalPosition + driftAmount;
        source.Play();
        targetColor = Color.white;
    }

    public void ButtonNotHovered()
    {
        targetPosition = originalPosition;
        targetColor = originalColor;
    }

    public void ResetOriginalPosition()
    {
        originalPosition = rt.anchoredPosition;
        targetPosition = originalPosition;
    }
}
