using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip birdFlapSound;
    [SerializeField] private AudioClip pointSound;
    [SerializeField] private AudioClip collisionSound;
    [SerializeField] private AudioClip gameOverSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayFlap()
    {
        audioSource.PlayOneShot(birdFlapSound, 0.2f);
    }

    public void PlayPoint()
    {
        audioSource.PlayOneShot(pointSound, 0.5f);
    }

    public void PlayCollision()
    {
        audioSource.PlayOneShot(collisionSound, 0.5f);
    }

    public void PlayGameOver()
    {
        audioSource.PlayOneShot(gameOverSound);
    }
}
