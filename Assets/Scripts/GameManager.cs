using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

[Header("Coins")]
    public int currentCoins;
    public int totalCoins;

    [Header("Timer")]
    public float timer;

    public bool levelFinished = false;

    [Header("UI")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI timerText;

    [Header("Difficulty")]
    public Difficulty currentDifficulty;

    [Header("Camera")]
    public CameraFollow mainCamera;

    public Transform mazeCenter;

    public Transform ball;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentDifficulty =
            GameData.selectedDifficulty;

        ApplyDifficultySettings();

        totalCoins = FindObjectsByType<Coin>(
            FindObjectsSortMode.None
        ).Length;

        UpdateUI();
    }

    void ApplyDifficultySettings()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy:

                mainCamera.target = mazeCenter;

                mainCamera.offset =
                    new Vector3(0, 110, -60);

                break;

            case Difficulty.Medium:

                mainCamera.target = mazeCenter;

                mainCamera.offset =
                    new Vector3(0, 110, -60);

                break;

            case Difficulty.Hard:

                mainCamera.target = ball;

                mainCamera.offset =
                    new Vector3(0, 16, -12);

                break;
        }
    }

    void Update()
    {
        if (!levelFinished && Time.timeScale > 0)
        {
            timer += Time.deltaTime;

            UpdateTimerUI();
        }
    }

    public void AddCoin(int amount)
    {
        currentCoins += amount;

        UpdateUI();
    }

    public void ResetCoins()
    {
        currentCoins = 0;

        UpdateUI();
    }

    public void UpdateUI()
    {
        coinText.text =
            "Coins: " +
            currentCoins +
            " / " +
            totalCoins;
    }

    void UpdateTimerUI()
    {
        timerText.text =
            "Time: " + GetFormattedTime();
    }

    public string GetFormattedTime()
    {
        int minutes =
            Mathf.FloorToInt(timer / 60);

        int seconds =
            Mathf.FloorToInt(timer % 60);

        return
            minutes.ToString("00") + ":" +
            seconds.ToString("00");
    }

    public bool AllCoinsCollected()
    {
        return currentCoins >= totalCoins;
    }

}
