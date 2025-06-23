using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Elements { air, water, earth, fire, electric, poison, metal, crystal }

public class GameManager : MonoBehaviour
{
    [SerializeField] private string[] arenaScenes;
    [SerializeField] private string finalArena;
    [SerializeField] private string podium;
    [SerializeField] private int maxRounds = 4;

    [SerializeField] private string testScene;

    public static GameManager Instance { get; private set; }
    public List<PlayerData> playersData { get; private set; }
    public int currentRound { get; private set; }

    private List<string> arenaSceneBag;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

        playersData = new List<PlayerData>();
        arenaSceneBag = new List<string>(arenaScenes);
    }

    public void AddPlayer(KeyCode leftKey, KeyCode rightKey, KeyCode upKey, KeyCode downKey, KeyCode[] attackKeys, int num, string name)
    {
        playersData.Add(new PlayerData());
        playersData[playersData.Count - 1].Initialize(leftKey, rightKey, upKey, downKey, attackKeys, num, name);
    }

    public void SetPlayerElement(int playerIndex, Elements element)
    {
        playersData[playerIndex].SetElement(element);
    }

    public int GetPlayerCount()
    {
        return playersData.Count;
    }

    public void StartRound()
    {
        if (currentRound == maxRounds - 1)
            SceneSwitcher.Instance.LoadScene(finalArena);
        else if (currentRound == maxRounds)
        {
            SceneSwitcher.Instance.LoadScene(podium);
        }
        else if (testScene != "")
        {
            SceneSwitcher.Instance.LoadScene(testScene);
        }
        else
        {
            string scene = arenaSceneBag[Random.Range(0, arenaSceneBag.Count)];
            arenaSceneBag.Remove(scene);
            SceneSwitcher.Instance.LoadScene(scene);
        }

        currentRound += 1;
    }

    public void AddPlayerWin(int player)
    {
        playersData[player].AddWin();
    }

    public void ClearData()
    {
        playersData.Clear();
        arenaSceneBag = new List<string>(arenaScenes);
        currentRound = 0;
    }

    public void SetRounds(int rounds)
    {
        maxRounds = rounds;
    }
}

public class PlayerData
{
    public KeyCode leftKey { get; private set; }
    public KeyCode rightKey { get; private set; }
    public KeyCode upKey { get; private set; }
    public KeyCode downKey { get; private set; }
    public KeyCode[] attackKeys { get; private set; }
    public Elements element { get; private set; }
    public int wins { get; private set; }
    //public int num { get; private set; }
    public string name { get; private set; }

    public void Initialize(KeyCode lk, KeyCode rk, KeyCode uk, KeyCode dk, KeyCode[] ak, int num, string name)
    {
        leftKey = lk;
        rightKey = rk;
        upKey = uk;
        downKey = dk;
        attackKeys = ak;
        wins = 0;
        //this.num = num;
        this.name = name;
    }

    public void SetElement(Elements e)
    {
        element = e;
    }

    public void AddWin()
    {
        wins += 1;
    }
}