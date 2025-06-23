using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Podium : MonoBehaviour
{
    [SerializeField] private Transform[] placeTransforms;
    [SerializeField] private SkinnedMeshRenderer[] places;
    [SerializeField] private TextMeshProUGUI[] placesText;
    [SerializeField] private TextMeshProUGUI[] winsText;
    [SerializeField] private Color[] placeColors;
    [SerializeField] private GameObject thirdPlace;
    [SerializeField] private GameObject fourthPlace;
    [SerializeField] private float waitTime = 10;

    [SerializeField] private Material airMat;
    [SerializeField] private Material waterMat;
    [SerializeField] private Material earthMat;
    [SerializeField] private Material fireMat;
    [SerializeField] private Material electricMat;
    [SerializeField] private Material poisonMat;
    [SerializeField] private Material metalMat;
    [SerializeField] private Material crystalMat;

    [SerializeField] private GameObject fireEffects;
    [SerializeField] private GameObject crystalEffects;
    [SerializeField] private GameObject electricEffects;

    private List<PlayerData> players;
    private Dictionary<Elements, Material> elementToMat = new Dictionary<Elements, Material>();

    private void Awake()
    {
        elementToMat.Add(Elements.air, airMat);
        elementToMat.Add(Elements.water, waterMat);
        elementToMat.Add(Elements.earth, earthMat);
        elementToMat.Add(Elements.fire, fireMat);
        elementToMat.Add(Elements.electric, electricMat);
        elementToMat.Add(Elements.poison, poisonMat);
        elementToMat.Add(Elements.metal, metalMat);
        elementToMat.Add(Elements.crystal, crystalMat);

        Invoke(nameof(SwitchScene), waitTime);
    }

    private void Start()
    {
        players = GameManager.Instance.playersData;
        SortPlayers();
        players.Reverse();

        int[] playerPlaces = new int[players.Count];
        int currentPlace = 1;

        for (int i = 0; i < playerPlaces.Length; i++)
        {
            if (i > 0 && players[i].wins == players[i - 1].wins)
                playerPlaces[i] = playerPlaces[i - 1];
            else
                playerPlaces[i] = currentPlace;
            currentPlace++;
        }

        if (GameManager.Instance.GetPlayerCount() == 4)
        {
            for (int i = 0; i < 4; i++)
            {
                SetupPlayer(i, playerPlaces);
            }
        }
        else if (GameManager.Instance.GetPlayerCount() == 3)
        {
            fourthPlace.SetActive(false);

            for (int i = 0; i < 3; i++)
            {
                SetupPlayer(i, playerPlaces);
            }
        }
        else
        {
            thirdPlace.SetActive(false);
            fourthPlace.SetActive(false);

            for (int i = 0; i < 2; i++)
            {
                SetupPlayer(i, playerPlaces);
            }
        }
    }

    private void SetupPlayer(int i, int[] playerPlaces)
    {
        places[i].material = elementToMat[players[i].element];
        placesText[i].text = players[i].name;
        placesText[i].color = placeColors[playerPlaces[i] - 1];
        winsText[i].text = players[i].wins + " wins";
        winsText[i].color = placeColors[playerPlaces[i] - 1];
        GameObject spawnObj = null;
        if (players[i].element == Elements.fire)
            spawnObj = fireEffects;
        if (players[i].element == Elements.electric)
            spawnObj = electricEffects;
        if (players[i].element == Elements.crystal)
            spawnObj = crystalEffects;
        if (spawnObj != null)
            Instantiate(spawnObj, placeTransforms[i].position, Quaternion.identity, null);
    }

    private void SortPlayers()
    {
        for (int j = 0; j <= players.Count - 2; j++)
        {
            for (int i = 0; i <= players.Count - 2; i++)
            {
                if (players[i].wins > players[i + 1].wins)
                {
                    PlayerData temp = players[i + 1];
                    players[i + 1] = players[i];
                    players[i] = temp;
                }
            }
        }
    }

    private void SwitchScene()
    {
        SceneSwitcher.Instance.LoadScene("MainMenu");
    }
}
