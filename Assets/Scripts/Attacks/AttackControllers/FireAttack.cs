using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireAttack : BaseAttack
{
    [Header("Fire Punch")]
    [SerializeField] private Transform firePunchParent;
    [SerializeField] private ParticleSystem[] firePunchParticles;
    [SerializeField] private float firePunchDelay;
    [SerializeField] private float firePunchCooldown;
    [SerializeField] private GameObject firePunchCollider;
    [SerializeField] private AudioClip firePunchSound;

    [Header("Flame Thrower")]
    [SerializeField] private ParticleSystem[] flamethrowerParticles;
    [SerializeField] private float flamethrowerDelay;
    [SerializeField] private float flamethrowerDuration;
    [SerializeField] private GameObject[] flameThrowerColliders;
    [SerializeField] private AudioClip flamethrowerSound;

    protected override IEnumerator LightAttack()
    {
        animator.SetTrigger("LightAttack");

        yield return new WaitForSeconds(firePunchDelay);
        firePunchParent.rotation = transform.GetChild(0).rotation;
        foreach (ParticleSystem p in firePunchParticles)
            p.Play();
        GameObject punch = Instantiate(firePunchCollider, firePunchParticles[0].transform.position, transform.GetChild(0).rotation, null);
        punch.tag = transform.tag;
        audioSource.PlayOneShot(firePunchSound);

        yield return new WaitForSeconds(firePunchCooldown);
        StartCoroutine(base.LightAttack());
    }

    protected override IEnumerator HeavyAttack()
    {
        animator.SetTrigger("HeavyAttack");

        audioSource.PlayOneShot(flamethrowerSound);
        yield return new WaitForSeconds(flamethrowerDelay);
        foreach (ParticleSystem p in flamethrowerParticles)
            p.Play();
        foreach (GameObject g in flameThrowerColliders)
            g.SetActive(true);
        energy.UseEnergy(HEAVY_ENERGY_USE);

        yield return new WaitForSeconds(flamethrowerDuration);
        foreach (ParticleSystem p in flamethrowerParticles)
            p.Stop();
        foreach (GameObject g in flameThrowerColliders)
            g.SetActive(false);
        animator.SetTrigger("HeavyAttackEnd");
        StartCoroutine(base.LightAttack());
    }

    public override void EndAttack()
    {
        foreach (ParticleSystem p in flamethrowerParticles)
            p.Stop();
        foreach (GameObject g in flameThrowerColliders)
            g.SetActive(false);
        StopAllCoroutines();
        base.EndAttack();
    }
}
