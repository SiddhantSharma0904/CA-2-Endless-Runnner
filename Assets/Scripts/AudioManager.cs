using System;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioSource audioSource;
    public AudioMixer audioMixer;
    AudioClip buttonClickSound;
    [SerializeField] AudioClip CoinCollectSound;
    AudioClip PowerupCollectSound;
    AudioClip GameOverSound;
    [SerializeField] AudioClip CollisionSound;

    private void Awake()
    {
        if (Instance == true)
        {
            DestroyImmediate(gameObject);
            return;
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void PlayButtonClickSound()
    {
        if (buttonClickSound != null)
            audioSource.PlayOneShot(buttonClickSound, 0.5f);
        else
            Debug.LogError("Button Click Audio is missing");
    }

    public void ToggleAudioMute()
    {
        if (UIManager.instance.isMute)
        audioMixer.SetFloat("MasterVolume", -80f);
        else
        audioMixer.SetFloat("MasterVolume", 0f);
    }
    public void PlayCoinCollectSound()
    {
        if (CoinCollectSound != null)
            audioSource.PlayOneShot(CoinCollectSound, 0.2f);
        else
            Debug.LogError("Coin Collect Audio is missing");
    }
    public void PlayPowerupCollectSound()
    {
        if (PowerupCollectSound != null)
            audioSource.PlayOneShot(PowerupCollectSound, 0.5f);
        else
            Debug.LogError("Powerup Collect Audio is missing");
    }
    public void PlayGameOverSound()
    {
        if (GameOverSound != null)
            audioSource.PlayOneShot(GameOverSound, 0.3f);
        else
            Debug.LogError("Game Over Audio is missing");
    }

    public void PlayCollisionSound()
    {
        if (CollisionSound != null)
            audioSource.PlayOneShot(CollisionSound, 1f);
        else
            Debug.LogError("Collision Audio is missing");

    }
}

