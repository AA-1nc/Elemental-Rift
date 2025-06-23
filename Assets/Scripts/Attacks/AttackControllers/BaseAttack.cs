using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseAttack : MonoBehaviour
{
    public static int HEAVY_ENERGY_USE = 200;

    [SerializeField] protected float heavyHoldTime;
    [SerializeField] protected Animator animator;
    [SerializeField] protected bool autoHeavyAttack = false;
    
    protected KeyCode[] attackKeys;
    protected KeyCode currentAttackKey;
    protected bool canAttack = true;
    protected bool canLightAttack = true;
    protected Energy energy;
    protected AudioSource audioSource;

    protected float keyHoldTime = 0;

    public void Initialize(KeyCode[] attackKeys)
    {
        this.attackKeys = attackKeys;
        canAttack = true;
        energy = GetComponent<Energy>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        BaseUpdate();
    }

    protected void BaseUpdate()
    {
        if (!canAttack) return;
        foreach (KeyCode attackKey in attackKeys)
        {
            if (Input.GetKeyDown(attackKey))
            {
                currentAttackKey = attackKey;
                StartCoroutine(KeyHoldRoutine());
            }
        }
    }

    private IEnumerator KeyHoldRoutine()
    {
        canAttack = false;
        keyHoldTime = 0;
        while (Input.GetKey(currentAttackKey))
        {
            keyHoldTime += Time.deltaTime;
            yield return null;
            if (keyHoldTime >= heavyHoldTime && autoHeavyAttack && energy.GetEnergy() >= HEAVY_ENERGY_USE)
            {
                StartCoroutine(HeavyAttack());
                yield break;
            }
        }
        if (keyHoldTime >= heavyHoldTime && energy.GetEnergy() >= HEAVY_ENERGY_USE)
            StartCoroutine(HeavyAttack());
        else if (canLightAttack)
            StartCoroutine(LightAttack());
        else
            canAttack = true;
    }

    protected virtual IEnumerator LightAttack()
    {
        yield return null;
        canAttack = true;
    }

    protected virtual IEnumerator HeavyAttack()
    {
        yield return null;
        canAttack = true;
    }

    public virtual void EndAttack()
    {
        StopAllCoroutines();
        animator.SetTrigger("StopAttack");
        canAttack = false;
    }

    public void CanAttack()
    {
        canAttack = true;
    }
}
