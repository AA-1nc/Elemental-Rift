using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CrystalAttack : BaseAttack
{
    [Header("Throwing Crystals")]
    [SerializeField] private int maxCrystals;
    [SerializeField] private GameObject crystalPrefab;
    [SerializeField] private Transform crystalStart;
    [SerializeField] private float crystalSpread;
    [SerializeField] private float cooldown = 0.7f;
    [SerializeField] private float lightDelay;
    [SerializeField] private AudioClip throwClip;
    private int projectileAmount = 1;

    [Header("Crystal Rain")]
    [SerializeField] private GameObject crystalRaindrop;
    [SerializeField] private GameObject crystalRaindropWarning;
    [SerializeField] private LayerMask crystalRaindropLayerMask;
    [SerializeField] private int rainAmount;
    [SerializeField] private float timeBetweenDrops;
    [SerializeField] private float range = 20;
    [SerializeField] private float dropHeight;

    private List<Transform> players = new List<Transform>();

    protected override IEnumerator LightAttack()
    {
        animator.SetTrigger("LightAttack");
        yield return new WaitForSeconds(lightDelay);
        audioSource.PlayOneShot(throwClip);
        for (int i = 0; i < projectileAmount; i++)
        {
            GameObject bullet = Instantiate(crystalPrefab, crystalStart.position, transform.GetChild(0).rotation, null);
            bullet.tag = gameObject.tag;
            bullet.transform.rotation = Quaternion.Euler(0, bullet.transform.rotation.eulerAngles.y, 0);
            bullet.transform.Rotate(Vector3.up, (i - (projectileAmount / 2)) * crystalSpread);
        }
        projectileAmount += 1;
        if (projectileAmount > maxCrystals) projectileAmount = 1;

        yield return new WaitForSeconds(cooldown);

        StartCoroutine(base.LightAttack());
    }

    protected override IEnumerator HeavyAttack()
    {
        animator.SetTrigger("HeavyAttack");

        foreach (PlayerController p in FindObjectsOfType<PlayerController>())
        {
            if (p.gameObject.layer != 0 && p.tag != gameObject.tag)
                players.Add(p.transform);
        }

        energy.UseEnergy(HEAVY_ENERGY_USE);
        for (int i = 0; i < rainAmount; i++)
        {
            Transform player = players[Random.Range(0, players.Count)];
            GameObject drop = Instantiate(crystalRaindrop, player.position + new Vector3(Random.Range(-range, range)/players.Count, dropHeight, Random.Range(-range, range)/players.Count), Quaternion.identity, null);
            drop.transform.rotation = Quaternion.Euler(90, 0, 0);
            drop.tag = gameObject.tag;
            GameObject warning = Instantiate(crystalRaindropWarning, drop.transform.position, Quaternion.identity, null);
            SetY(warning.transform);
            yield return new WaitForSeconds(timeBetweenDrops);
        }

        animator.SetTrigger("HeavyAttackEnd");
        StartCoroutine(base.HeavyAttack());
    }

    private void SetY(Transform obj)
    {
        obj.position += Vector3.up;
        RaycastHit hit;
        Physics.SphereCast(obj.position + Vector3.down, 1, Vector3.down, out hit, 100000, crystalRaindropLayerMask);
        if (hit.collider != null && !hit.collider.isTrigger)
        {
            obj.position = new Vector3(obj.position.x, hit.point.y + 0.1f, obj.position.z);
        }
        else
        {
            Destroy(obj.gameObject);
        }
    }
}
