using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MetalAttack : BaseAttack
{
    [Header("Light Attack")]
    [SerializeField] private Transform[] projectileStart;
    [SerializeField] private float[] delays;
    [SerializeField] private float[] cooldowns;
    [SerializeField] private Color[] levelColors;
    [SerializeField] private Slider levelSlider;
    [SerializeField] private Image sliderFill;
    [SerializeField] private ParticleSystem upgradeParticles;
    [SerializeField] private AudioClip[] stageClips;
    [SerializeField] private AudioClip upgradeSound;

    [SerializeField] private int currentStage = 1;
    [SerializeField] private int hits = 0;

    private float targetSliderValue = 0;

    [Header("Stage 1")]
    [SerializeField] private GameObject stage1Collier;
    [SerializeField] private float stage1ColliderActiveTime = 0.15f;

    [Header("Stage 2")]
    [SerializeField] private GameObject stage2Collier;
    [SerializeField] private float stage2ColliderActiveTime = 0.15f;
    [SerializeField] private int stage2RequiredHits = 2;

    [Header("Stage 3")]
    [SerializeField] private GameObject stage3Projectile;
    [SerializeField] private int stage3Amt;
    [SerializeField] private int stage3Spread;
    [SerializeField] private int stage3RequiredHits = 5;

    [Header("Stage 4")]
    [SerializeField] private GameObject stage4Projectile;
    [SerializeField] private int stage4Amt;
    [SerializeField] private int stage4Spread;
    [SerializeField] private int stage4RequiredHits = 8;

    [Header("Overheat")]
    [SerializeField] private float newMoveSpeed;
    [SerializeField] private GameObject overheatCollider;
    [SerializeField] private float overheatTime;
    [SerializeField] private Transform drillModel;
    [SerializeField] private AudioClip overheatAudio;

    private float targetDrillScale;
    private float originalDrillScale;

    private void Start()
    {
        originalDrillScale = drillModel.localScale.x;
        drillModel.localScale = Vector3.zero;
        targetDrillScale = 0;

        stage1Collier.GetComponent<DamageSource>().HitEvent.AddListener(LandedHit);
        stage2Collier.GetComponent<DamageSource>().HitEvent.AddListener(LandedHit);
    }

    private void Update()
    {
        drillModel.localScale = Vector3.Lerp(drillModel.localScale, new Vector3(targetDrillScale, targetDrillScale, targetDrillScale), Time.deltaTime * 5);
        levelSlider.value = Mathf.Lerp(levelSlider.value, targetSliderValue, Time.deltaTime * 10);
        BaseUpdate();
    }

    protected override IEnumerator LightAttack()
    {
        float cooldown = cooldowns[currentStage - 1];

        audioSource.PlayOneShot(stageClips[currentStage-1]);
        animator.SetTrigger("LightAttack" + currentStage);
        yield return new WaitForSeconds(delays[currentStage - 1]);
        if (currentStage == 1)
        {
            stage1Collier.SetActive(true);
            yield return new WaitForSeconds(stage1ColliderActiveTime);
            stage1Collier.SetActive(false);
        }
        else if (currentStage == 2)
        {
            stage2Collier.SetActive(true);
            yield return new WaitForSeconds(stage2ColliderActiveTime);
            stage2Collier.SetActive(false);
        }
        else if (currentStage == 3)
        {
            ShootProjectile(stage3Projectile, stage3Amt, stage3Spread, 0);
        }
        else if (currentStage == 4)
        {
            ShootProjectile(stage4Projectile, stage4Amt, stage4Spread, 1);
        }

        yield return new WaitForSeconds(cooldown);
        StartCoroutine(base.LightAttack());
    }

    protected override IEnumerator HeavyAttack()
    {
        GetComponent<PlayerController>().ChangeSpeed(newMoveSpeed, overheatTime);
        audioSource.PlayOneShot(overheatAudio);
        targetDrillScale = originalDrillScale;
        animator.SetTrigger("HeavyAttack");
        energy.UseEnergy(HEAVY_ENERGY_USE);
        overheatCollider.SetActive(true);
        yield return new WaitForSeconds(overheatTime);
        overheatCollider.SetActive(false);
        animator.SetTrigger("HeavyAttackEnd");
        targetDrillScale = 0;
        StartCoroutine(base.HeavyAttack());
    }

    private void ShootProjectile(GameObject proj, int amt, float spread, int projectileID)
    {
        for (int i = 0; i < amt; i++)
        {
            GameObject bullet = Instantiate(proj, projectileStart[projectileID].position, transform.GetChild(0).rotation, null);
            bullet.tag = gameObject.tag;
            bullet.transform.rotation = Quaternion.Euler(0, bullet.transform.rotation.eulerAngles.y, 0);
            bullet.transform.Rotate(Vector3.up, (i - (amt / 2)) * spread);
            bullet.GetComponent<DamageSource>().HitEvent.AddListener(LandedHit);
        }
    }

    public void LandedHit()
    {
        sliderFill.color = levelColors[currentStage - 1];
        if (currentStage == 4) return;

        hits++;
        
        if (currentStage == 1)
        {
            targetSliderValue = (float)hits / stage2RequiredHits;
            if (hits == stage2RequiredHits)
            {
                Upgrade(2);
            }
        }
        else if (currentStage == 2)
        {
            targetSliderValue = (float)hits / stage3RequiredHits;
            if (hits == stage3RequiredHits)
            {
                Upgrade(3);
            }
        }
        else if (currentStage == 3)
        {
            targetSliderValue = (float)hits / stage4RequiredHits;
            if (hits == stage4RequiredHits)
            {
                Upgrade(4);
            }
        }
    }

    private void Upgrade(int stage)
    {
        audioSource.PlayOneShot(upgradeSound);
        upgradeParticles.Play();
        targetSliderValue = 1;
        currentStage = stage;
        hits = 0;
    }
}
