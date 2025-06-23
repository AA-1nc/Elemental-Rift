using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerName;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider energySlider;
    [SerializeField] private Gradient healthGradient;
    [SerializeField] private Gradient energyGradient;
    [SerializeField] private Image healthFillImage;
    [SerializeField] private Image energyFillImage;
    [SerializeField] private float lerpSpeed;

    private float targetHealth;
    private float targetEnergy;

    private void Start()
    {
        healthSlider.value = targetHealth;
        energySlider.value = targetEnergy;
    }

    private void Update()
    {
        healthSlider.value = Mathf.Lerp(healthSlider.value, targetHealth, Time.deltaTime * lerpSpeed);
        energySlider.value = Mathf.Lerp(energySlider.value, targetEnergy, Time.deltaTime * lerpSpeed);

        healthFillImage.color = healthGradient.Evaluate(healthSlider.value);
        energyFillImage.color = energyGradient.Evaluate(energySlider.value);
    }

    public void UpdatePlayerName(string name)
    {
        playerName.text = name;
    }

    public void UpdateHealth(float health)
    {
        targetHealth = health;
    }

    public void UpdateEnergy(float energy)
    {
        targetEnergy = energy;
    }
}
