using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance { get; private set; }
    public List<GameObject> Players { get; private set; }

    [SerializeField] private Transform[] spawnPoints;

    [Header ("Players")]
    [SerializeField] private GameObject airPlayerPrefab;
    [SerializeField] private GameObject waterPlayerPrefab;
    [SerializeField] private GameObject earthPlayerPrefab;
    [SerializeField] private GameObject firePlayerPrefab;
    [SerializeField] private GameObject electricPlayerPrefab;
    [SerializeField] private GameObject poisonPlayerPrefab;
    [SerializeField] private GameObject metalPlayerPrefab;
    [SerializeField] private GameObject crystalPlayerPrefab;

    [Header ("Round Stuff")]
    [SerializeField] private float timeBeforeNextRound = 5;
    [SerializeField] private GameObject playerUIPrefab;
    [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject playerLeaderboardPrefab;
    [SerializeField] private AudioClip playerDieSound;
    [SerializeField] private GameObject[] keyDisplays;
    [SerializeField] private TextMeshProUGUI roundDisplay;
    [SerializeField] private Animation uiAnimation;
    [SerializeField] private GameObject leaderboard;
    [SerializeField] private RectTransform[] readyUp2;
    [SerializeField] private RectTransform[] readyUp3;
    [SerializeField] private RectTransform[] readyUp4;
    [SerializeField] private AudioClip readyUpSound;

    private bool[] playersStatus;
    private GameManager gm;
    private float targetLeaderboardAlpha = 0;
    Dictionary<Elements, GameObject> playerDict;
    private bool gameStarted = false;
    private bool[] playersReady;
    private Dictionary<int, List<KeyCode>> playerKeys = new Dictionary<int, List<KeyCode>>();

    private void Awake()
    {
        Instance = this;
        gm = GameManager.Instance;

        playerDict = new Dictionary<Elements, GameObject>()
        {
            { Elements.air, airPlayerPrefab },
            { Elements.water, waterPlayerPrefab },
            { Elements.earth, earthPlayerPrefab },
            { Elements.fire, firePlayerPrefab },
            { Elements.electric, electricPlayerPrefab },
            { Elements.poison, poisonPlayerPrefab },
            { Elements.metal, metalPlayerPrefab },
            { Elements.crystal, crystalPlayerPrefab }
        };

        Players = new List<GameObject>();
        SpawnPlayers();
        playersReady = new bool[gm.GetPlayerCount()];

        int count = 0;
        foreach (PlayerData p in gm.playersData)
        {
            playerKeys.Add(count, new List<KeyCode>());
            playerKeys[count].Add(p.upKey);
            playerKeys[count].Add(p.downKey);
            playerKeys[count].Add(p.leftKey);
            playerKeys[count].Add(p.rightKey);
            foreach (KeyCode a in p.attackKeys)
                playerKeys[count].Add(a);
            count++;
        }
    }

    private void SpawnPlayers()
    {
        for (int i = 0; i < gm.GetPlayerCount(); i++)
        {
            PlayerData data = gm.playersData[i];
            GameObject player = Instantiate(playerDict[data.element], spawnPoints[i].position, Quaternion.identity);
            
            player.GetComponent<BaseAttack>()?.Initialize(data.attackKeys);
            string name = "Player" + (i + 1);
            AddTagRecursively(player.transform, name);
            player.name = name;
            Players.Add(player);
            GameObject playerUI = Instantiate(playerUIPrefab, canvas.transform);
            playerUI.GetComponent<RectTransform>().localPosition = new Vector3(-960 + (i + 1) * (1920 / (gm.GetPlayerCount() + 1)), -470, 0);
            playerUI.GetComponent<PlayerUI>().UpdatePlayerName(data.name);
            player.GetComponentInChildren<TextMeshProUGUI>().text = data.name;
            player.GetComponent<PlayerController>().Initialize(data.rightKey, data.leftKey, data.upKey, data.downKey, playerUI.GetComponent<PlayerUI>());
            player.GetComponent<PlayerController>().CanMove(false, true);
            player.GetComponent<BaseAttack>().EndAttack();
        }

        playersStatus = new bool[gm.GetPlayerCount()];
        for (int i = 0; i < playersStatus.Length; i++) playersStatus[i] = true;
    }

    private void Start()
    {
        int display = gm.GetPlayerCount() - 2;
        keyDisplays[display].SetActive(true);

        int count = 0;
        foreach (Transform child in keyDisplays[display].transform)
        {
            child.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = gm.playersData[count].name;
            count++;
        }

        if (SceneManager.GetActiveScene().name == "RiftArena")
            roundDisplay.text = "Final Round";
        else
            roundDisplay.text = "Round " + gm.currentRound;
    }

    private void Update()
    {
        leaderboard.GetComponent<CanvasGroup>().alpha = Mathf.Lerp(leaderboard.GetComponent<CanvasGroup>().alpha, targetLeaderboardAlpha, Time.deltaTime * 5);

        for (int i = 0; i < playersReady.Length; i++)
        {
            switch (playersReady.Length)
            {
                case 2:
                    readyUp2[i].sizeDelta = Vector2.Lerp(readyUp2[i].sizeDelta, new Vector2(readyUp2[i].sizeDelta.x, (playersReady[i] ? 1 : 0) * 1100), Time.deltaTime * 10);
                    break;
                case 3:
                    readyUp3[i].sizeDelta = Vector2.Lerp(readyUp3[i].sizeDelta, new Vector2(readyUp3[i].sizeDelta.x, (playersReady[i] ? 1 : 0) * 1100), Time.deltaTime * 10);
                    break;
                case 4:
                    readyUp4[i].sizeDelta = Vector2.Lerp(readyUp4[i].sizeDelta, new Vector2(readyUp4[i].sizeDelta.x, (playersReady[i] ? 1 : 0) * 1100), Time.deltaTime * 10);
                    break;
            }
        }

        if (gameStarted) return;

        for (int i = 0; i < playersReady.Length; i++)
        {
            if (CheckForKeyPressed(playerKeys[i]) && !playersReady[i])
            {
                GetComponent<AudioSource>().PlayOneShot(readyUpSound);
                playersReady[i] = true;
                CheckForGameStart();
            }
        }
    }

    private bool CheckForKeyPressed(List<KeyCode> keys)
    {
        foreach (KeyCode key in keys)
        {
            if (Input.GetKeyDown(key)) return true;
        }
        return false;
    }

    private void CheckForGameStart()
    {
        foreach (bool r in playersReady)
        {
            if (!r) return;
        }

        StartGame();
        gameStarted = true;
    }

    public static void AddTagRecursively(Transform trans, string tag)
    {
        trans.gameObject.tag = tag;
        if (trans.childCount > 0)
            foreach (Transform t in trans)
                AddTagRecursively(t, tag);
    }

    public void RemovePlayer(int playerNumber)
    {
        playersStatus[playerNumber] = false;

        int numAlive = 0;
        foreach (bool player in playersStatus)
        {
            if (player) numAlive++;
        }

        if (numAlive == 1)
        {
            for (int i = 0; i < playersStatus.Length; i++)
            {
                if (playersStatus[i])
                    GameManager.Instance.AddPlayerWin(i);
                GameObject leaderboard = Instantiate(playerLeaderboardPrefab, this.leaderboard.transform);
                leaderboard.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -120 * i, 0);
                leaderboard.GetComponent<PlayerLeaderboardUI>().Initialize(gm.playersData[i].name, gm.playersData[i].wins);
                targetLeaderboardAlpha = 1;
            }
            Invoke(nameof(StartRound), timeBeforeNextRound);
        }
        
        if (numAlive > 0)
            GetComponent<AudioSource>().PlayOneShot(playerDieSound);
    }

    public void StartGame()
    {
        uiAnimation.Play();
        Invoke(nameof(EnablePlayers), 2);
    }

    private void EnablePlayers()
    {
        foreach (GameObject player in Players)
        {
            player.GetComponent<PlayerController>().CanMove(true, false);
            player.GetComponent<BaseAttack>().CanAttack();
        }
    }

    private void StartRound()
    {
        GameManager.Instance.StartRound();
    }
}
