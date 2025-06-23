using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DamageSource : MonoBehaviour
{
    [SerializeField] private bool destroyOnHit;
    [SerializeField] private float damage;
    [SerializeField] public GameObject destroyParticles;
    [SerializeField] private Transform startSource;
    [SerializeField] private float energyGainOnHit;
    [SerializeField] private bool environmental = false;
    [SerializeField] private float disableTime = 0;

    [Header("Poison Damage")]
    [SerializeField] private bool isPoison;
    [SerializeField] private float poisonTime;

    public UnityEvent HitEvent;

    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;

        if (disableTime != 0)
            Invoke(nameof(DisableObject), disableTime);
    }

    private void DisableObject()
    {
        Destroy(this);
    }

    private void OnTriggerStay(Collider other)
    {
        if (gameObject.tag == other.tag) return;

        if (other.GetComponent<Health>() != null)
        {
            if ((!environmental && CheckCollisions(other)) || environmental)
            {
                other.GetComponent<Health>().GivePlayerEnergy(GetPlayer(), energyGainOnHit);

                if (!other.GetComponent<Health>().GetIFrame())
                    HitEvent?.Invoke();

                if (isPoison) other.GetComponent<Health>().TakePoisonDamage(poisonTime);
                else other.GetComponent<Health>().TakeDamage(damage, startSource != null ? startSource.position : transform.position);
            }
        }

        if (destroyOnHit && !(other.tag.Substring(0, other.tag.Length - 1) == "Player" && other.GetComponent<PlayerController>() == null))
        {
            Destroy();
        }
    }

    public void Destroy()
    {
        if (destroyParticles != null)
        {
            GameObject p = Instantiate(destroyParticles, transform.position, transform.rotation, null);
            p.transform.Rotate(Vector3.up, 180, Space.World);
            p.tag = transform.tag;
        }
        Destroy(gameObject);
    }

    private Energy GetPlayer()
    {
        foreach (GameObject player in RoundManager.Instance.Players)
        {
            if (player.tag == gameObject.tag)
            {
                return player.GetComponent<Energy>();
            }
        }

        return null;
    }

    private bool CheckCollisions(Collider other)
    {
        //Checks if first object hit is player
        if (startSource != null) startPos = startSource.position;
        Vector3 direction = (other.ClosestPoint(transform.position) - startPos).normalized;
        RaycastHit hit;
        Physics.Raycast(startPos, direction, out hit);
        if (hit.collider == null) return false;
        if (hit.collider.tag.Substring(0, 6) == "Player") return true;
        return false;
    }
}
