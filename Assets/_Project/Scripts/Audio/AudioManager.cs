using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [Tooltip("For SFX AudioSource")]
    [SerializeField] private AudioSource sfxSource;

    [Tooltip("For BGM AudioSource")]
    [SerializeField] private AudioSource bgmSource;

    [Header("BGM Sounds")]
    [Tooltip("BGM for Mainmenu and LevelSelect")]
    [SerializeField] private AudioClip MenuBGM;
    private string mainMenuSceneName = "Mainmenu";
    private string levelSelectSceneName = "LevelSelect";

    [Tooltip("BGM for Level 1")]
    [SerializeField] private AudioClip Level1BGM;
    private string level1SceneName = "Level1";

    [Header("BGM Sounds Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float bgmVolume = 0.15f;

    [Header("SFX Sounds")]
    [Tooltip("Pop Sound")]
    [SerializeField] private AudioClip BtnPopSound;

    [Tooltip("Hold R Sound")]
    [SerializeField] private AudioClip RespawnSound;

    [Tooltip("Checkpoint / Flag Raise Sound")]
    [SerializeField] private AudioClip Checkpoint_FlagSound;

    [Tooltip("Stage Win Sound")]
    [SerializeField] private AudioClip WinSound;

    [Tooltip("Game Over Sound")]
    [SerializeField] private AudioClip GameOverSound;

    [Tooltip("10s Countdown Warning Sound")]
    [SerializeField] private AudioClip TimerWarningSound;

    [Header("SFX Sounds Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 0.3f;

    private AudioSource holdRSource;
    private AudioSource timerWarningSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupAudioSources();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void SetupAudioSources()
    {
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (bgmSource == null || bgmSource == sfxSource)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
        }
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.ignoreListenerPause = true;
        bgmSource.volume = bgmVolume;

        sfxSource.volume = sfxVolume;

        holdRSource = gameObject.AddComponent<AudioSource>();
        holdRSource.playOnAwake = false;
        holdRSource.volume = sfxVolume;

        timerWarningSource = gameObject.AddComponent<AudioSource>();
        timerWarningSource.playOnAwake = false;
        timerWarningSource.volume = sfxVolume;
    }

    private void Update()
    {
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }

        if (holdRSource != null)
        {
            holdRSource.volume = sfxVolume;
        }

        if (timerWarningSource != null)
        {
            timerWarningSource.volume = sfxVolume;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        UpdateBGMForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        UpdateBGMForScene(scene.name);
    }

    private void UpdateBGMForScene(string sceneName)
    {
        if (string.Equals(sceneName, mainMenuSceneName, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(sceneName, levelSelectSceneName, StringComparison.OrdinalIgnoreCase))
        {
            PlayBGM(MenuBGM);
        }
        else if (string.Equals(sceneName, level1SceneName, StringComparison.OrdinalIgnoreCase))
        {
            PlayBGM(Level1BGM);
        }
        else
        {
            StopBGM();
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null) return;

        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
            bgmSource.clip = null;
        }
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null) sfxSource.volume = sfxVolume;
        if (holdRSource != null) holdRSource.volume = sfxVolume;
        if (timerWarningSource != null) timerWarningSource.volume = sfxVolume;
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