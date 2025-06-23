using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Image bg;
    [SerializeField] private Image bgCover;
    [SerializeField] private Sprite[] bgImages;
    [SerializeField] private float fadeSpeed = 5;
    [SerializeField] private float parallaxAmount;
    [SerializeField] private float parallaxSpeed;
    [SerializeField] private Slider roundSlider;
    [SerializeField] private GameObject cover;
    [SerializeField] private ButtonDrift playButton;
    [SerializeField] private GameObject roundSliderDisplay;

    [Header("Players Settings")]
    [SerializeField] private float spacing = -55;
    [SerializeField] private GameObject[] playerNameFields;
    [SerializeField] private RectTransform addButton;
    [SerializeField] private RectTransform subtractButton;

    private RectTransform bgTransform;
    private Animation anim;
    private Vector3 parallaxOriginalPos;
    private GameManager gameManager;
    private int playerCount = 2;
    private bool menuExpanded = false;
    private float targetRoundOpacity;

    private void Awake()
    {
        bgTransform = bg.GetComponent<RectTransform>();
        parallaxOriginalPos = bgTransform.anchoredPosition;
        anim = GetComponent<Animation>();
    }

    private void Start()
    {
        gameManager = GameManager.Instance;
        gameManager.ClearData();
    }

    private void Update()
    {
        Color c = bgCover.color;
        bgCover.color = new Color(c.r, c.g, c.b, Mathf.Lerp(c.a, 0, fadeSpeed * Time.deltaTime));

        Vector2 mousePos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        float px = Mathf.Lerp(bgTransform.anchoredPosition.x, parallaxOriginalPos.x + mousePos.x * parallaxAmount, parallaxSpeed * Time.deltaTime);
        float py = Mathf.Lerp(bgTransform.anchoredPosition.y, parallaxOriginalPos.y + mousePos.y * parallaxAmount, parallaxSpeed * Time.deltaTime);
        bgTransform.anchoredPosition = new Vector2(px, py);
        roundSliderDisplay.GetComponent<CanvasGroup>().alpha = Mathf.Lerp(roundSliderDisplay.GetComponent<CanvasGroup>().alpha, targetRoundOpacity, 15 * Time.deltaTime);
    }

    public void SwitchImage()
    {
        Color c = bgCover.color;
        bgCover.color = new Color(c.r, c.g, c.b, 1);

        Sprite current = bg.sprite;
        while (current == bg.sprite)
            current = bgImages[Random.Range(0, bgImages.Length)];
        bg.sprite = current;
    }

    public void ExpandMenu()
    {
        if (menuExpanded)
        {
            cover.SetActive(true);
            switch (playerCount)
            {
                case 2:
                    Start2PlayerGame();
                    break;
                case 3:
                    Start3PlayerGame();
                    break;
                case 4:
                    Start4PlayerGame();
                    break;
            }
        }
        else
        {
            menuExpanded = true;
            anim.Play();
        }
    }

    public void ChangeRounds()
    {
        int val = (int)(roundSlider.value + 0.5f);
        gameManager.SetRounds(val);
        roundSliderDisplay.GetComponent<TextMeshProUGUI>().text = val.ToString();
    }

    public void SetRoundsTextOpacity(float opacity)
    {
        targetRoundOpacity = opacity;
    }

    public void AddPlayer()
    {
        if (playerCount < 4)
        {
            playerCount++;
            addButton.localPosition += Vector3.up * spacing;
            subtractButton.localPosition += Vector3.up * spacing;
            playerNameFields[playerCount-1].SetActive(true);
            subtractButton.GetComponent<Button>().interactable = true;

            if (playerCount == 4)
                addButton.GetComponent<Button>().interactable = false;
        }
    }

    public void RemovePlayer()
    {
        if (playerCount > 2)
        {
            playerCount--;
            addButton.localPosition -= Vector3.up * spacing;
            subtractButton.localPosition -= Vector3.up * spacing;
            playerNameFields[playerCount].SetActive(false);
            addButton.GetComponent<Button>().interactable = true;

            if (playerCount == 2)
                subtractButton.GetComponent<Button>().interactable = false;
        }
    }

    public void Start2PlayerGame()
    {
        //Player 1
        gameManager.AddPlayer(KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, new KeyCode[] { KeyCode.Q, KeyCode.E }, 1, GetName(0));
        //Player 2
        gameManager.AddPlayer(KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow, new KeyCode[] { KeyCode.RightShift }, 2, GetName(1));

        SceneSwitcher.Instance.NextScene();
    }

    public void Start3PlayerGame()
    {
        //Player 1
        gameManager.AddPlayer(KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, new KeyCode[] { KeyCode.Q, KeyCode.E }, 1, GetName(0));
        //Player 2
        gameManager.AddPlayer(KeyCode.J, KeyCode.L, KeyCode.I, KeyCode.K, new KeyCode[] { KeyCode.U, KeyCode.O }, 2, GetName(1));
        //Player 3
        gameManager.AddPlayer(KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow, new KeyCode[] { KeyCode.RightShift }, 3, GetName(2));

        SceneSwitcher.Instance.NextScene();
    }

    public void Start4PlayerGame()
    {
        //Player 1
        gameManager.AddPlayer(KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, new KeyCode[] { KeyCode.Q, KeyCode.E }, 1, GetName(0));
        //Player 2
        gameManager.AddPlayer(KeyCode.F, KeyCode.H, KeyCode.T, KeyCode.G, new KeyCode[] { KeyCode.R, KeyCode.Y }, 2, GetName(1));
        //Player 3
        gameManager.AddPlayer(KeyCode.J, KeyCode.L, KeyCode.I, KeyCode.K, new KeyCode[] { KeyCode.U, KeyCode.O }, 3, GetName(2));
        //Player 4
        gameManager.AddPlayer(KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow, new KeyCode[] { KeyCode.RightShift }, 4, GetName(3));

        SceneSwitcher.Instance.NextScene();
    }

    private string GetName(int index)
    {
        string name = playerNameFields[index].GetComponent<TMP_InputField>().text;
        if (name == "")
        {
            return "Player " + (index + 1);
        }
        return name;
    }

    public void ResetPlayButton()
    {
        playButton.ResetOriginalPosition();
    }
}
