using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ElectricAttack : BaseAttack
{
    [Header("Electric Border")]
    [SerializeField] private GameObject polePrefab;
    [SerializeField] private GameObject connectionPrefab;
    [SerializeField] private int connections = 3;
    [SerializeField] private float cooldown = 4;
    [SerializeField] private Material deactivationMat;
    [SerializeField] private Transform lightStartPos;
    [SerializeField] private float lightDelay;
    [SerializeField] private Slider cooldownSlider;
    [SerializeField] private Gradient cooldownGradient;
    [SerializeField] private Image fillImage;
    
    private ElectricPoleManager poleParent;

    [Header("Magnet")]
    [SerializeField] private GameObject magnetPrefab;
    [SerializeField] private LayerMask playerMask;
    [SerializeField] private float pullTime = 4;
    [SerializeField] private float heavyDelay;

    private void Start()
    {
        GameObject poleParentG = new GameObject("PoleParent");
        poleParentG.tag = gameObject.tag;
        poleParent = poleParentG.AddComponent<ElectricPoleManager>();
    }

    protected override IEnumerator LightAttack()
    {
        canLightAttack = false;
        animator.SetTrigger("LightAttack");
        yield return new WaitForSeconds(lightDelay);
        poleParent.SpawnPole(polePrefab, connectionPrefab, lightStartPos.position, connections, deactivationMat);
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(base.LightAttack());
        float timer = 0;
        cooldownSlider.gameObject.SetActive(true);
        while (timer < cooldown)
        {
            cooldownSlider.value = timer / cooldown;
            fillImage.color = cooldownGradient.Evaluate(timer / cooldown);
            timer += Time.deltaTime;
            yield return null;
        }
        cooldownSlider.gameObject.SetActive(false);
        canLightAttack = true;
    }

    protected override IEnumerator HeavyAttack()
    {
        canAttack = false;
        animator.SetTrigger("HeavyAttack");
        yield return new WaitForSeconds(heavyDelay);
        GameObject magnet = Instantiate(magnetPrefab, lightStartPos.position, Quaternion.identity, null);
        magnet.tag = transform.tag;
        magnet.GetComponent<ElectricMagnet>().Init(playerMask, pullTime);
        energy.UseEnergy(HEAVY_ENERGY_USE);
        StartCoroutine(base.HeavyAttack());
    }
}
