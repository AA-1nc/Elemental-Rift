using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ElectricMagnet : MonoBehaviour
{
    [SerializeField] private ParticleSystem ps;

    private List<Transform> players = new List<Transform>();
    private List<Vector3> originalPos = new List<Vector3>();
    private List<float> pullTimes = new List<float>();
    private LayerMask playerMask;

    private float timer = 0;
    private float pullTime;

    public void Init(LayerMask playerMask, float pullTime)
    {
        this.playerMask = playerMask;
        this.pullTime = pullTime;
    }

    private void Start()
    {
        RaycastHit[] playerHits = Physics.SphereCastAll(transform.position, 1000, transform.forward, 0, playerMask);

        if (playerHits.Length == 0)
            Destroy(gameObject);

        foreach (RaycastHit hit in playerHits)
        {
            if (hit.transform.tag != transform.tag && !players.Contains(hit.transform))
                players.Add(hit.transform);
        }

        foreach (Transform player in players)
        {
            player.GetComponent<PlayerController>()?.CanMove(false, false);
            player.GetComponent<BaseAttack>()?.EndAttack();
            originalPos.Add(player.position);
        }

        StartCoroutine(PullRoutine());
    }

    private IEnumerator PullRoutine()
    {
        foreach (Transform player in players)
        {
            pullTimes.Add(Vector3.Distance(transform.position, player.position) * pullTime);
        }

        float maxTime = pullTimes.Max();

        while (timer < maxTime)
        {
            yield return null;
            timer += Time.deltaTime;

            SetPlayerPositions();
        }

        ps.Stop();
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }

    private void SetPlayerPositions()
    {
        for (int i = players.Count - 1; i >= 0; i--)
        {
            players[i].position = Vector3.Lerp(new Vector3(originalPos[i].x, players[i].position.y, originalPos[i].z), transform.position, Easing(timer / pullTimes[i]));
            SetObjectY(players[i]);

            if (timer >= pullTimes[i])
            {
                players[i].GetComponent<PlayerController>()?.CanMove(true, false);
                players[i].GetComponent<BaseAttack>()?.CanAttack();
                pullTimes.RemoveAt(i);
                originalPos.RemoveAt(i);
                players.RemoveAt(i);
            }
        }
    }

    private void SetObjectY(Transform obj)
    {
        Vector3 originalPos = obj.position;
        RaycastHit hit;
        Physics.Raycast(obj.position, Vector3.up, out hit, 1.5f, ~playerMask);
        if (hit.collider != null && !hit.collider.isTrigger)
        {
            Debug.Log(hit.collider.name);
            obj.position = hit.point;
        }
        else
            obj.position = originalPos;
    }

    private float Easing(float t)
    {
        float sqr = t * t;
        return sqr / (2.1f * (sqr - t) + 1.07f);
    }
}
