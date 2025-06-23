using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Energy : MonoBehaviour
{
    [SerializeField] private float maxEnergy;

    [SerializeField] private float energy = 0;
    private PlayerUI playerUI;

    private void Start()
    {
        playerUI = GetComponent<PlayerController>().GetUI();
        playerUI.UpdateEnergy(energy / maxEnergy);
    }

    public void UseEnergy(float energyUsed)
    {
        energy -= energyUsed;
        playerUI.UpdateEnergy(energy / maxEnergy);
    }

    public void ReplenishEnergy(float energyAmount)
    {
        energy += energyAmount;
        if (energy > maxEnergy)
            energy = maxEnergy;
        playerUI.UpdateEnergy(energy / maxEnergy);
    }

    public float GetEnergy()
    { return energy; }
}
