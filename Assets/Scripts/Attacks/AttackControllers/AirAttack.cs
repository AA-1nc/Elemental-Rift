using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirAttack : BaseAttack
{
    [Header("Air Punches")]
    [SerializeField] private float startDelay;
    [SerializeField] private float delayBetweenPunches;
    [SerializeField] private GameObject punchPrefab;
    [SerializeField] private Transform[] punchStartPositions;
    [SerializeField] private AudioClip airPunchClip;

    [Header("Jump")]
    [SerializeField] private float jumpDelay = 0.2f;
    [SerializeField] private GameObject jumpTarget;
    [SerializeField] private Vector2 jumpMinMaxDistance;
    [SerializeField] private float targetMoveSpeed;
    [SerializeField] private Vector3 targetOffset;
    [SerializeField] private AnimationCurve jumpCurve;
    [SerializeField] private float jumpLength;
    [SerializeField] private float jumpHeight;
    [SerializeField] private GameObject crackDecal;
    [SerializeField] private ParticleSystem shockwave;
    [SerializeField] private AudioClip airJumpLandClip;

    private PlayerController playerController;
    private bool canJump = false;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    protected override IEnumerator LightAttack()
    {
        animator.SetTrigger("LightAttack");

        yield return new WaitForSeconds(startDelay);
        SpawnPunch(0);
        yield return new WaitForSeconds(delayBetweenPunches);
        SpawnPunch(1);
        StartCoroutine(base.LightAttack());
    }

    private void SpawnPunch(int punchIndex)
    {
        GameObject punch = Instantiate(punchPrefab, punchStartPositions[punchIndex].position, transform.GetChild(0).rotation, null);
        punch.tag = transform.tag;
        audioSource.PlayOneShot(airPunchClip);
    }

    protected override IEnumerator HeavyAttack()
    {
        float timer = 0;
        jumpTarget.SetActive(true);
        while (Input.GetKey(currentAttackKey) || !canJump)
        {
            yield return null;
            timer += Time.deltaTime * targetMoveSpeed;
            
            jumpTarget.transform.position = transform.position + transform.GetChild(0).forward * Mathf.Lerp(jumpMinMaxDistance.x, jumpMinMaxDistance.y, Mathf.PingPong(timer, 1f));
            SetTargetY();
        }
        playerController.CanMove(false, true);
        jumpTarget.SetActive(false);
        energy.UseEnergy(HEAVY_ENERGY_USE);

        animator.SetTrigger("HeavyAttack");
        yield return new WaitForSeconds(jumpDelay);

        timer = 0;
        Vector3 originalPos = transform.position;
        Vector3 targetPos = jumpTarget.transform.position - targetOffset;
        while (timer <= jumpLength)
        {
            yield return null;
            timer += Time.deltaTime;
            transform.position = Vector3.Lerp(originalPos, targetPos, timer / jumpLength) + Vector3.up * (jumpCurve.Evaluate(timer / jumpLength) * jumpHeight);
        }
        GameObject cracks = Instantiate(crackDecal, transform.position + Vector3.up, crackDecal.transform.rotation, null);
        cracks.tag = transform.tag;
        shockwave.Play();
        animator.SetTrigger("HeavyAttackEnd");
        audioSource.PlayOneShot(airJumpLandClip);

        playerController.CanMove(true, false);
        StartCoroutine(base.HeavyAttack());
    }

    private void SetTargetY()
    {
        jumpTarget.transform.localPosition += Vector3.up * 5;
        RaycastHit hit;
        Physics.Raycast(jumpTarget.transform.position, Vector3.down, out hit);
        if (hit.collider != null && !hit.collider.isTrigger)
        {
            jumpTarget.transform.position = hit.point + targetOffset;
            canJump = true;
        }
        else
        {
            canJump = false;
        }
        jumpTarget.SetActive(canJump);
    }

    public override void EndAttack()
    {
        jumpTarget.SetActive(false);
        StopAllCoroutines();
        base.EndAttack();
    }
}
