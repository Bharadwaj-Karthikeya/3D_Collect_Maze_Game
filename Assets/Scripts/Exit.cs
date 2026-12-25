using UnityEngine;

public class Exit : MonoBehaviour
{
    public Transform spawnPoint;

    Coin[] allCoins;

    bool completed = false;

    void Start()
    {
        allCoins =
            FindObjectsByType<Coin>(
                FindObjectsSortMode.None
            );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") &&
           !completed)
        {
            if (GameManager.instance
               .AllCoinsCollected())
            {
                completed = true;

                GameManager.instance
                    .levelFinished = true;

                FindFirstObjectByType
                    <MazeTilt>()
                    .enabled = false;

                Invoke(
                    nameof(LevelComplete),
                    1f
                );
            }
            else
            {
                HandleWrongExit(other);
            }
        }
    }

    void HandleWrongExit(Collider player)
    {
        Difficulty difficulty =
            GameManager.instance
            .currentDifficulty;

        if (difficulty ==
           Difficulty.Medium ||
           difficulty ==
           Difficulty.Hard)
        {
            ResetCoins();
        }

        AudioManager.instance.PlaySFX(
            AudioManager.instance
            .respawnSound
        );

        RespawnPlayer(player);

        UIManager.instance.ShowMessage(
            "Let's try that again!"
        );
    }

    void ResetCoins()
    {
        foreach (Coin coin in allCoins)
        {
            coin.gameObject
                .SetActive(true);
        }

        GameManager.instance
            .ResetCoins();
    }

    void RespawnPlayer(Collider player)
    {
        Rigidbody rb =
            player.GetComponent
            <Rigidbody>();

        rb.linearVelocity =
            Vector3.zero;

        rb.angularVelocity =
            Vector3.zero;

        player.transform.position =
            spawnPoint.position;
    }

    void LevelComplete()
    {
        AudioManager.instance.PlaySFX(
            AudioManager.instance
            .winSound
        );

        UIManager.instance
            .ShowWinPanel();
    }

}
