using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private float timeBeforeHeal;
    [SerializeField] private float healingRate;
    [SerializeField] private bool heal = true;
    [SerializeField] private float iFrameTime;
    [SerializeField] private SkinnedMeshRenderer[] renderers;
    [SerializeField] private Material damageFlash;
    [SerializeField] private GameObject model;
    [SerializeField] private GameObject ragdoll;
    [SerializeField] private Rigidbody ragdollRoot;
    [SerializeField] private float ragdollThrowIntensity;
    [SerializeField] private ParticleSystem[] ps;
    [SerializeField] private Transform nameTag;
    [SerializeField] private Transform nameTagParent;

    [Header("Poison")]
    [SerializeField] private float poisonDamage = 15;
    [SerializeField] private float timeBetweenPoisonCycles = 1;
    [SerializeField] private float poisonTime = 0;
    [SerializeField] private float timeBetweenPoison = 1;
    [SerializeField] private ParticleSystem poisonParticles;

    [SerializeField] private float health;
    private Coroutine healRoutine = null;
    private bool iFrame = false;
    private List<Material> originalMaterials = new List<Material>();
    private PlayerUI playerUI;
    private bool takeDamage = true;

    private void Awake()
    {
        health = maxHealth;
        foreach (SkinnedMeshRenderer m in renderers)
            originalMaterials.Add(m.material);
    }

    private void Start()
    {
        playerUI = GetComponent<PlayerController>().GetUI();
        playerUI.UpdateHealth(health / maxHealth);
    }

    private void Update()
    {
        if (poisonTime > 0)
        {
            if (!poisonParticles.isPlaying)
                poisonParticles.Play();

            if (timeBetweenPoison >= timeBetweenPoisonCycles)
            {
                TakeDamage(poisonDamage, transform.position + Vector3.down * 5, false);
                timeBetweenPoison = 0;
            }

            timeBetweenPoison += Time.deltaTime;
            poisonTime -= Time.deltaTime;
        }
        else
        {
            poisonParticles.Stop();
            timeBetweenPoison = 1;
        }
    }

    public void TakeDamage(float damage, Vector3 source)
    {
        TakeDamage(damage, source, true);
    }

    public void TakeDamage(float damage, Vector3 source, bool doIFrames)
    {
        if (iFrame || !takeDamage) return;
        health -= damage;
        playerUI.UpdateHealth(health / maxHealth);

        if (health <= 0)
        {
            heal = false;
            Die(source);
            return;
        }

        if (!heal) return;

        if (healRoutine != null)
            StopCoroutine(healRoutine);

        healRoutine = StartCoroutine(HealRoutine());
        if (doIFrames)
            StartCoroutine(IFrameRoutine());
    }

    public void TakePoisonDamage(float poisonTime)
    {
        if (this.poisonTime < poisonTime)
            this.poisonTime = poisonTime;
    }

    private void Die(Vector3 source)
    {
        GetComponent<PlayerController>().enabled = false;
        GetComponent<CharacterController>().enabled = false;
        GetComponent<CapsuleCollider>().enabled = false;
        GetComponent<BaseAttack>().enabled = false;
        RoundManager.Instance.RemovePlayer(int.Parse(gameObject.name.Substring(6))-1);
        FindObjectOfType<MultipleTargetCam>().RemovePlayer(transform);
        model.SetActive(false);
        ragdoll.SetActive(true);
        ragdollRoot.AddForce(Quaternion.Euler(0, 180, 0) * (source - transform.position).normalized * ragdollThrowIntensity, ForceMode.Impulse);
        if (ps.Length != 0)
        {
            foreach (ParticleSystem p in ps)
                p?.Stop();
        }
        GetComponent<Energy>().enabled = false;
        nameTag.SetParent(nameTagParent, true);
        //if (healRoutine != null) StopCoroutine(healRoutine);
        StopAllCoroutines();
        SetLayer(0, transform);
        enabled = false;
    }

    private void SetLayer(int layer, Transform obj)
    {
        obj.gameObject.layer = layer;
        if (obj.transform.childCount != 0)
        {
            foreach (Transform child in obj)
                SetLayer(layer, child);
        }
    }

    public void Heal(float healAmount)
    {
        health += healAmount;
        if (health > maxHealth)
            health = maxHealth;
        playerUI.UpdateHealth(health / maxHealth);
    }

    public void GivePlayerEnergy(Energy energy, float energyAmount)
    {
        if (iFrame || energy == null) return;
        energy.ReplenishEnergy(energyAmount);
    }

    public void SetTakeDamage(bool value)
    {
        takeDamage = value;
    }

    public float GetHealth()
    { return health; }

    public float GetMaxHealth()
    { return maxHealth; }

    /*private IEnumerator PoisonRoutine(float damage, int cycles, float timeBetween)
    {
        for (int i = 0; i < cycles; i++)
        {
            TakeDamage(damage, transform.position - Vector3.down);
            yield return new WaitForSeconds(timeBetween);
        }
    }*/

    private IEnumerator HealRoutine()
    {
        yield return new WaitForSeconds(timeBeforeHeal);

        while (health < maxHealth)
        {
            health += healingRate * Time.deltaTime;
            playerUI.UpdateHealth(health / maxHealth);
            yield return null;
        }

        health = maxHealth;
    }

    private IEnumerator IFrameRoutine()
    {
        iFrame = true;
        foreach (SkinnedMeshRenderer m in renderers)
            m.material = damageFlash;
        yield return new WaitForSeconds(iFrameTime);
        for (int i = 0; i < renderers.Count(); i++)
            renderers[i].material = originalMaterials[i];
        iFrame = false;
    }

    public bool GetIFrame()
    {
        return iFrame;
    }
}
