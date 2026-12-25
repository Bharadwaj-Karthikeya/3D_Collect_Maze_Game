using UnityEngine;

public class BallAudio : MonoBehaviour
{
    public Rigidbody rb;

    AudioSource rollingAudio;

    public float maxVolume = 0.5f;

    public float maxPitch = 1.5f;

    void Start()
    {
        rollingAudio =
            GetComponent<AudioSource>();
    }

    void Update()
    {
        float speed =
            rb.linearVelocity.magnitude;

        rollingAudio.volume =
            Mathf.Clamp01(
                speed / 10f
            ) * maxVolume;

        rollingAudio.pitch =
            Mathf.Lerp(
                0.8f,
                maxPitch,
                speed / 10f
            );
    }

}
