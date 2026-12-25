using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;
    bool collected = false;

    void Update()
    {
        transform.Rotate(
            0,
            100 * Time.deltaTime,
            0
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") &&
           !collected)
        {
            collected = true;

            GameManager.instance
                .AddCoin(value);

            AudioManager.instance.PlaySFX(
                AudioManager.instance
                .coinSound
            );

            gameObject.SetActive(false);
        }
    }

    void OnEnable()
    {
        collected = false;
    }

}
