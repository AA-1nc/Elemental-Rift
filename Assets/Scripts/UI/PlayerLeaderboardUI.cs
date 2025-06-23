using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerLeaderboardUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerName;
    [SerializeField] private TextMeshProUGUI playerWins;

    public void Initialize(string name, int wins)
    {
        playerName.text = name;
        playerWins.text = wins.ToString();
    }
}
