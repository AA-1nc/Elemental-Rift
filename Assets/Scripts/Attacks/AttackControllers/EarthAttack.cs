using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EarthAttack : BaseAttack
{
    [Header("Rock Throw")]
    [SerializeField] private GameObject projectile;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float delay = 0.5f;
    [SerializeField] private float cooldown = 0.5f;

    [Header("Ground Stomp")]
    [SerializeField] private float stompDelay = 0.5f;
    [SerializeField] private AnimationCurve enemyKnockbackCurve;
    [SerializeField] private float enemyKnockbackTime;
    [SerializeField] private float enemyKnockbackAmount;
    [SerializeField] private float enemyKnockbackHeight;
    [SerializeField] private LayerMask playerMask;
    [SerializeField] private SphereCollider damageSource;
    [SerializeField] private GameObject crackPrefab;
    [SerializeField] private Transform foot;
    [SerializeField] private AudioClip stompSound;

    private float stompRadius = 5;

    private void Awake()
    {
        stompRadius = damageSource.radius;
    }

    protected override IEnumerator LightAttack()
    {
        yield return new WaitForSeconds(delay);
        animator.SetTrigger("LightAttack");
        GameObject p = Instantiate(projectile, spawnPoint.position, transform.GetChild(0).rotation, null);
        p.tag = transform.tag;
        yield return new WaitForSeconds(cooldown);
        StartCoroutine(base.LightAttack());
    }

    protected override IEnumerator HeavyAttack()
    {
        GetComponent<PlayerController>().CanMove(false, true);
        animator.SetTrigger("HeavyAttack");
        yield return new WaitForSeconds(stompDelay);
        damageSource.enabled = true;

        RaycastHit[] playerHits = Physics.SphereCastAll(transform.position, stompRadius, transform.forward, 0, playerMask);
        List<Transform> players = new List<Transform>();
        foreach (RaycastHit hit in playerHits)
        {
            if (hit.transform.tag != transform.tag && !players.Contains(hit.transform))
                players.Add(hit.transform);
        }

        float timer = 0;
        Vector3[] originalPos = new Vector3[players.Count];
        Vector3[] targetPos = new Vector3[players.Count];

        for (int i = 0; i < players.Count; i++)
        {
            players[i].GetComponent<PlayerController>().CanMove(false, true);
            players[i].GetComponent<BaseAttack>().EndAttack();
            originalPos[i] = players[i].position;
            targetPos[i] = players[i].position + (players[i].position - transform.position).normalized * enemyKnockbackAmount;
            targetPos[i] = GetY(targetPos[i]);
        }

        Instantiate(crackPrefab, foot.position + Vector3.up, crackPrefab.transform.rotation, null);
        audioSource.PlayOneShot(stompSound);
        energy.UseEnergy(HEAVY_ENERGY_USE);

        while (timer <= enemyKnockbackTime)
        {
            yield return null;
            timer += Time.deltaTime;

            if (timer > 0.1f)
                damageSource.enabled = false;

            for (int i = 0; i < players.Count; i++)
            {
                players[i].position = Vector3.Lerp(originalPos[i], targetPos[i], timer / enemyKnockbackTime) + Vector3.up * (enemyKnockbackCurve.Evaluate(timer / enemyKnockbackTime) * enemyKnockbackHeight);
            }
        }

        for (int i = 0; i < players.Count; i++)
        {
            players[i].GetComponent<PlayerController>().CanMove(true, false);
            players[i].GetComponent<BaseAttack>().CanAttack();
        }

        GetComponent<PlayerController>().CanMove(true, false);
        StartCoroutine(base.HeavyAttack());
    }

    private Vector3 GetY(Vector3 originalPos)
    {
        RaycastHit hit;
        Physics.Raycast(originalPos + Vector3.up * 3, Vector3.down, out hit, 100);
        if (hit.collider != null && !hit.collider.isTrigger)
        {
            return new Vector3(originalPos.x, hit.point.y, originalPos.z);
        }
        else
        {
            return originalPos;
        }
    }
}
