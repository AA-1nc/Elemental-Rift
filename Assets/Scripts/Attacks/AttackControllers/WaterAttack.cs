using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterAttack : BaseAttack
{
    [Header("Water Bullet")]
    [SerializeField] private GameObject waterBulletPrefab;
    [SerializeField] private float bulletStartDelay;
    [SerializeField] private Transform bulletStart;
    [SerializeField] private ParticleSystem shockwave;
    [SerializeField] private int bullets;
    [SerializeField] private float spread;
    [SerializeField] private AudioClip shootSound;
    
    [Header("Healing")]
    [SerializeField] private float startDelay;
    [SerializeField] private float healRate = 50;
    [SerializeField] private ParticleSystem healingParticles;
    [SerializeField] private Transform healingFlare;
    [SerializeField] private Material healingMat;
    [SerializeField] private float lerpSpeed;
    [SerializeField] private float originalHealingMatAlpha;
    [SerializeField] private float heavyAttackEnergyCost;

    private Vector3 targetHealingFlareScale;
    private Vector3 originaltargetHealingFlareScale;
    private float targetHealingMatAlpha;

    private Health health;
    private PlayerController playerController;
    private float maxHealth;

    private void Awake()
    {
        health = GetComponent<Health>();
        playerController = GetComponent<PlayerController>();
        maxHealth = health.GetMaxHealth();

        originaltargetHealingFlareScale = healingFlare.localScale;
        healingFlare.localScale = Vector3.zero;
        Color c = healingMat.GetColor("_BottomColor");
        healingMat.SetColor("_BottomColor", new Color(c.r, c.g, c.b, 0));
    }

    private void Update()
    {
        //Lerp values
        healingFlare.localScale = Vector3.Lerp(healingFlare.localScale, targetHealingFlareScale, Time.deltaTime * lerpSpeed);
        Color c = healingMat.GetColor("_BottomColor");
        healingMat.SetColor("_BottomColor", Color.Lerp(c, new Color(c.r, c.g, c.b, targetHealingMatAlpha), Time.deltaTime * lerpSpeed));
        BaseUpdate();
    }

    protected override IEnumerator LightAttack()
    {
        animator.SetTrigger("LightAttack");

        yield return new WaitForSeconds(bulletStartDelay);
        for (int i = 0; i < bullets; i++)
        {
            GameObject bullet = Instantiate(waterBulletPrefab, bulletStart.position, transform.GetChild(0).rotation, null);
            bullet.tag = gameObject.tag;
            bullet.transform.rotation = Quaternion.Euler(0, bullet.transform.rotation.eulerAngles.y, 0);
            bullet.transform.Rotate(Vector3.up, (i - (bullets / 2)) * spread);
        }
        audioSource.PlayOneShot(shootSound);
        shockwave.Play();
        StartCoroutine(base.LightAttack());
    }

    protected override IEnumerator HeavyAttack()
    {
        animator.SetTrigger("HeavyAttack");

        playerController.CanMove(false);
        yield return new WaitForSeconds(startDelay);
        healingParticles.Play();
        targetHealingFlareScale = originaltargetHealingFlareScale;
        targetHealingMatAlpha = originalHealingMatAlpha;

        audioSource.Play();

        health.SetTakeDamage(false);

        while (health.GetHealth() < maxHealth && Input.GetKey(currentAttackKey) && energy.GetEnergy() > 0)
        {
            energy.UseEnergy(heavyAttackEnergyCost * Time.deltaTime);
            health.Heal(healRate * Time.deltaTime);
            yield return null;
        }

        health.SetTakeDamage(true);

        audioSource.Stop();
        healingParticles.Stop();
        targetHealingFlareScale = Vector3.zero;
        targetHealingMatAlpha = 0;
        playerController.CanMove(true);
        animator.SetTrigger("HeavyAttackEnd");
        StartCoroutine(base.HeavyAttack());
    }

    public override void EndAttack()
    {
        health.SetTakeDamage(true);
        audioSource.Stop();
        healingParticles.Stop();
        targetHealingFlareScale = Vector3.zero;
        targetHealingMatAlpha = 0;
        StopAllCoroutines();
        base.EndAttack();
    }
}
