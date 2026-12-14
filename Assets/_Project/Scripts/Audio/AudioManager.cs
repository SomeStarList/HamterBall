using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [Tooltip("For AudioSource")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Button Audio Clips")]
    [Tooltip("Pop Sound")]
    [SerializeField] private AudioClip BtnPopSound;

    [Header("Reset Audio Clips")]
    [Tooltip("Hold R Sound")]
    [SerializeField] private AudioClip RespawnSound;

    [Header("Checkpoint Audio Clips")]
    [Tooltip("Checkpoint / Flag Raise Sound")]
    [SerializeField] private AudioClip Checkpoint_FlagSound;

    [Header("Stage Clear Audio Clips")]
    [Tooltip("Stage Win Sound")]
    [SerializeField] private AudioClip WinSound;

    [Header("Game Over Audio Clips")]
    [Tooltip("Game Over Sound")]
    [SerializeField] private AudioClip GameOverSound;

    [Header("Timer Audio Clips")]
    [Tooltip("10s Countdown Warning Sound")]
    [SerializeField] private AudioClip TimerWarningSound;

    private AudioSource holdRSource;
    private AudioSource timerWarningSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        holdRSource = gameObject.AddComponent<AudioSource>();
        holdRSource.playOnAwake = false;

        timerWarningSource = gameObject.AddComponent<AudioSource>();
        timerWarningSource.playOnAwake = false;
    }

    public void PlayButtonPop()
    {
        if (sfxSource != null && BtnPopSound != null)
        {
            sfxSource.PlayOneShot(BtnPopSound);
        }
    }

    public void PlayHoldRSound()
    {
        if (holdRSource != null && RespawnSound != null)
        {
            holdRSource.clip = RespawnSound;
            holdRSource.Play();
        }
    }

    public void StopHoldRSound()
    {
        if (holdRSource != null && holdRSource.isPlaying)
        {
            holdRSource.Stop();
        }
    }

    public void PlayCheckpoint()
    {
        if (sfxSource != null && Checkpoint_FlagSound != null)
        {
            sfxSource.PlayOneShot(Checkpoint_FlagSound);
        }
    }

    public void PlayWin()
    {
        if (sfxSource != null && WinSound != null)
        {
            sfxSource.PlayOneShot(WinSound);
        }
    }

    public void PlayGameOver()
    {
        if (sfxSource != null && GameOverSound != null)
        {
            sfxSource.PlayOneShot(GameOverSound);
        }
    }

    public void PlayTimerWarning()
    {
        if (timerWarningSource != null && TimerWarningSound != null && !timerWarningSource.isPlaying)
        {
            timerWarningSource.clip = TimerWarningSound;
            timerWarningSource.Play();
        }
    }

    public void StopTimerWarning()
    {
        if (timerWarningSource != null && timerWarningSource.isPlaying)
        {
            timerWarningSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volumeScale);
        }
    }
}