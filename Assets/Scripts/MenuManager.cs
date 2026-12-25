using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject levelPanel;
    public GameObject difficultyPanel;
    void Start()
    {
        if (GameData.openLevelPanel)
        {
            mainPanel.SetActive(false);
            levelPanel.SetActive(true);
            difficultyPanel.SetActive(false);
            GameData.openLevelPanel = false;
        }
    }
    public void OpenLevelPanel()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        mainPanel.SetActive(false);
        levelPanel.SetActive(true);
    }
    public void BackToMain()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        levelPanel.SetActive(false);
        difficultyPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
    public void SelectLevel(int level)
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        GameData.selectedLevel = level;
        levelPanel.SetActive(false);
        difficultyPanel.SetActive(true);
    }
    public void BackToLevels()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        difficultyPanel.SetActive(false);
        levelPanel.SetActive(true);
    }
    public void SelectDifficulty(int difficulty)
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        GameData.selectedDifficulty = (Difficulty)difficulty;
        SceneManager.LoadScene("Level_0" + GameData.selectedLevel);
    }
    public void QuitGame()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        Application.Quit();
        Debug.Log("QUIT");
    }
}