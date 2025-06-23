using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class ElectricPoleManager : MonoBehaviour
{
    private List<GameObject> poles = new List<GameObject>();
    private List<GameObject> poleConections = new List<GameObject>();
    private int connections;

    public void SpawnPole(GameObject polePrefab, GameObject connectionPrefab, Vector3 spawnPos, int connections, Material deactivateMat)
    {
        this.connections = connections;

        GameObject pole = Instantiate(polePrefab, spawnPos, Quaternion.identity, transform);
        pole.tag = transform.tag;
        RoundManager.AddTagRecursively(pole.transform, pole.tag);
        poles.Add(pole);

        if (poles.Count > this.connections)
        {
            Destroy(poles[0]);
            poles.RemoveAt(0);
        }

        if (poles.Count > 1)
            CreateConnections(connectionPrefab);
        if (poles.Count == 3)
            poles[0].GetComponentInChildren<MeshRenderer>().material = deactivateMat;
    }

    private void CreateConnections(GameObject connectionPrefab)
    {
        for (int i = 0; i < poleConections.Count; i++)
            Destroy(poleConections[i]);
        poleConections.Clear();

        for (int i = 0; i < poles.Count; i++)
        {
            for (int j = i + 1; j < poles.Count; j++)
            {
                float distance = Vector3.Distance(poles[i].transform.position, poles[j].transform.position);

                GameObject connection = Instantiate(connectionPrefab, (poles[i].transform.position + poles[j].transform.position) / 2, Quaternion.identity, transform);
                connection.transform.LookAt(poles[i].transform.position);
                connection.transform.localScale = new Vector3(1, 1, distance);
                connection.transform.Translate(Vector3.up * 1.7f);
                connection.tag = transform.tag;

                poleConections.Add(connection);
            }
        }
    }
}
