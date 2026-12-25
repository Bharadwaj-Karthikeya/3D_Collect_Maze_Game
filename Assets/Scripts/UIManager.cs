using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("Panels")]
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject pausePanel;

    [Header("Texts")]
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI TimeDisplay;

    bool paused = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        winPanel.SetActive(false);

        losePanel.SetActive(false);

        pausePanel.SetActive(false);
    }

    public void ShowWinPanel()
    {
        paused = false;

        pausePanel.SetActive(false);

        AudioManager.instance.PlaySFX(
            AudioManager.instance.winSound
        );

        winPanel.SetActive(true);

        Time.timeScale = 0;

        float currentTime =
            GameManager.instance.timer;

        string formattedCurrent =
            GameManager.instance
            .GetFormattedTime();

        string levelKey =
            "BestTime_" +
            SceneManager
            .GetActiveScene().name;

        float bestTime =
            PlayerPrefs.GetFloat(
                levelKey,
                9999f
            );

        if (currentTime < bestTime)
        {
            PlayerPrefs.SetFloat(
                levelKey,
                currentTime
            );

            bestTime = currentTime;
        }

        int bestMinutes =
            Mathf.FloorToInt(
                bestTime / 60
            );

        int bestSeconds =
            Mathf.FloorToInt(
                bestTime % 60
            );

        string formattedBest =
            bestMinutes.ToString("00") +
            ":" +
            bestSeconds.ToString("00");

        TimeDisplay.text =
            "Current Time   " +
            formattedCurrent +
            "\nBest Time        " +
            formattedBest;
    }

    public void ShowLosePanel()
    {
        paused = false;

        pausePanel.SetActive(false);

        losePanel.SetActive(true);

        Time.timeScale = 0;
    }

    public void TogglePause()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );

        paused = !paused;

        pausePanel.SetActive(paused);

        Time.timeScale =
            paused ? 0 : 1;
    }

    public void ResumeGame()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        paused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1;
    }

    public void ShowMessage(string message)
    {
        StopAllCoroutines();

        StartCoroutine(
            MessageRoutine(message)
        );
    }

    IEnumerator MessageRoutine(string msg)
    {
        messageText.text = msg;

        yield return new WaitForSecondsRealtime(
            2f
        );

        messageText.text = "";
    }

}
