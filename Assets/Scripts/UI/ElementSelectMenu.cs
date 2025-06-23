using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ElementSelectMenu : MonoBehaviour
{
    [SerializeField] private ElementData[] elementData;
    [SerializeField] private TextMeshProUGUI playerSelectedText;
    [SerializeField] private int currentPlayer = 0;
    [SerializeField] private SkinnedMeshRenderer[] playerDisplays;
    [SerializeField] private Transform[] playerDisplayTransforms;
    [SerializeField] private Transform[] lights;
    [SerializeField] private float lightSpeed = 5;
    [SerializeField] private TextMeshProUGUI elementDesc;

    private bool buttonPressed = false;
    private Quaternion[] lightRotations;
    private GameObject currentEffect = null;

    private void Start()
    {
        StartCoroutine(ElementSelectRoutine());

        for (int i = 0; i < playerDisplayTransforms.Length; i++)
        {
            if (i >= GameManager.Instance.GetPlayerCount())
                playerDisplayTransforms[i].gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].rotation = Quaternion.Slerp(lights[i].rotation, lightRotations[i], Time.deltaTime * lightSpeed);
        }
    }

    public void ChooseElement(string element)
    {
        buttonPressed = true;
        ElementData data = FindElement(element);
        Button button = data.button;
        button.interactable = false;
        button.GetComponent<EventTrigger>().enabled = false;
        GameManager.Instance.SetPlayerElement(currentPlayer, data.element);
    }

    public void ButtonHover(string element)
    {
        if (currentPlayer >= playerDisplays.Length)
            return;

        ElementData data = FindElement(element);
        playerDisplays[currentPlayer].material = data.material;
        elementDesc.text = data.desc;
        if (currentEffect != null)
        {
            Destroy(currentEffect);
            currentEffect = null;
        }

        if (data.effects != null)
            currentEffect = Instantiate(data.effects, playerDisplays[currentPlayer].transform.position + Vector3.down * 1.1f + data.effects.transform.position, data.effects.transform.rotation, null);
    }

    private IEnumerator ElementSelectRoutine()
    {
        lightRotations = new Quaternion[lights.Length];

        for (int i = 0; i < GameManager.Instance.GetPlayerCount(); i++)
        {
            playerSelectedText.text = GameManager.Instance.playersData[i].name + " Is Selecting";
            for (int l = 0; l < lights.Length; l++)
            {
                Quaternion temp = lights[l].rotation;
                lights[l].LookAt(playerDisplayTransforms[currentPlayer].position + Vector3.up);
                lightRotations[l] = lights[l].rotation;
                lights[l].rotation = temp;
            }

            while (!buttonPressed)
            {
                yield return null;
            }

            buttonPressed = false;
            currentPlayer++;
            currentEffect = null;
        }

        Destroy(FindObjectOfType<MusicPlayer>().gameObject);
        GameManager.Instance.StartRound();
    }

    private ElementData FindElement(string name)
    {
        foreach (ElementData data in elementData)
        {
            if (data.name == name)
                return data;
        }

        return null;
    }
}

[System.Serializable]
public class ElementData
{
    public string name;
    public Button button;
    public Elements element;
    public Material material;
    [TextArea] public string desc;
    public GameObject effects;
}