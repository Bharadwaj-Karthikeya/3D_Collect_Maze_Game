using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    void Awake()
    {
        instance = this;
    }

    public void RestartLevel()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        Time.timeScale = 1;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void NextLevel()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        Time.timeScale = 1;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex + 1
        );
    }

    public void LoadLevelSelect()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance.buttonSound
        );
        Time.timeScale = 1;

        GameData.openLevelPanel = true;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("QUIT");
    }
}