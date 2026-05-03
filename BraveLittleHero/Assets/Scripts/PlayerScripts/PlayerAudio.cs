using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Hang beállítások")]
    public AudioSource audioSource;
    public AudioClip attackSound;

    [Header("Rendszer hangok")]
    public AudioClip levelUpSound;

    public void PlayAttackSound()
    {
        audioSource.pitch = Random.Range(1f, 2f);
        audioSource.PlayOneShot(attackSound);
    }

    public void PlayLevelUpSound()
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(levelUpSound);
    }
}
