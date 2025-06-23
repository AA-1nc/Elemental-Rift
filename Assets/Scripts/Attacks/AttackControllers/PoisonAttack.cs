using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonAttack : BaseAttack
{
    [Header("Poison Throw")]
    [SerializeField] private float cooldown;
    [SerializeField] private GameObject poisonProjectile;
    [SerializeField] private Transform projectileSpawn;
    [SerializeField] private float lightDelay;
    [SerializeField] private AudioClip throwClip;

    [Header("Poison Cloud")]
    [SerializeField] private GameObject poisonCloud;
    [SerializeField] private float cloudTime = 8;
    [SerializeField] private Transform cloudObj;
    [SerializeField] private ParticleSystem steamParticles;
    [SerializeField] private float lerpSpeed;
    
    private Vector3 cloudOriginalSize;
    private Vector3 cloudTargetSize;

    private void Awake()
    {
        cloudOriginalSize = cloudObj.localScale;
        cloudObj.localScale = Vector3.zero;
        cloudTargetSize = Vector3.zero;
    }

    private void Update()
    {
        cloudObj.localScale = Vector3.Lerp(cloudObj.localScale, cloudTargetSize, Time.deltaTime * lerpSpeed);
        BaseUpdate();
    }

    protected override IEnumerator LightAttack()
    {
        animator.SetTrigger("LightAttack");
        yield return new WaitForSeconds(lightDelay);
        audioSource.PlayOneShot(throwClip);
        GameObject proj = Instantiate(poisonProjectile, projectileSpawn.position, transform.GetChild(0).rotation, null);
        proj.tag = transform.tag;
        proj.transform.rotation = Quaternion.Euler(0, proj.transform.rotation.eulerAngles.y, 0);
        yield return new WaitForSeconds(cooldown);
        StartCoroutine(base.LightAttack());
    }

    protected override IEnumerator HeavyAttack()
    {
        poisonCloud.SetActive(true);
        steamParticles.Play();
        cloudTargetSize = cloudOriginalSize;
        canAttack = true;
        energy.UseEnergy(HEAVY_ENERGY_USE);
        yield return new WaitForSeconds(cloudTime);
        poisonCloud.SetActive(false);
        steamParticles.Stop();
        cloudTargetSize = Vector3.zero;
    }
}
