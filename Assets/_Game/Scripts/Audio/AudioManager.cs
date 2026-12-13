using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip arenaMusic;

    [Header("Combat")]
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip enemyDeathSound;

    [Header("Resources")]
    [SerializeField] private AudioClip treeHitSound;
    [SerializeField] private AudioClip treeDestroySound;
    [SerializeField] private AudioClip woodPickupSound;
    [SerializeField] private AudioClip goldPickupSound;

    [Header("Interface")]
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip selectionSound;
    [SerializeField] private AudioClip pauseSound;
    [SerializeField] private AudioClip resumeSound;
    [SerializeField] private AudioClip gameOverSound;

    [Header("Movement")]
    [SerializeField] private AudioClip footstepSound;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)]
    private float musicVolume = 0.25f;

    [SerializeField, Range(0f, 1f)]
    private float sfxVolume = 0.65f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        musicSource.volume = musicVolume;
        musicSource.loop = true;

        sfxSource.volume = sfxVolume;
        sfxSource.loop = false;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        UpdateSceneMusic(
            SceneManager.GetActiveScene().name
        );
    }

    private void OnSceneLoaded(
    Scene scene,
    LoadSceneMode mode)
    {
        SetMusicReduced(false);

        UpdateSceneMusic(scene.name);
    }

    private void UpdateSceneMusic(string sceneName)
    {
        switch (sceneName)
        {
            case "MainMenu":
                PlayMusic(menuMusic);
                break;

            case "Arena":
                PlayMusic(arenaMusic);
                break;

            default:
                musicSource.Stop();
                break;
        }
    }

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null)
        {
            musicSource.Stop();
            return;
        }

        if (musicSource.clip == clip &&
            musicSource.isPlaying)
        {
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void PlayAttack()
        => PlaySFX(attackSound);

    public void PlayDamage()
        => PlaySFX(damageSound);

    public void PlayEnemyDeath()
        => PlaySFX(enemyDeathSound);

    public void PlayTreeHit()
        => PlaySFX(treeHitSound);

    public void PlayTreeDestroy()
        => PlaySFX(treeDestroySound);

    public void PlayWoodPickup()
        => PlaySFX(woodPickupSound);

    public void PlayGoldPickup()
        => PlaySFX(goldPickupSound);

    public void PlayButtonClick()
        => PlaySFX(buttonClickSound);

    public void PlaySelection()
        => PlaySFX(selectionSound);

    public void PlayPause()
        => PlaySFX(pauseSound);

    public void PlayResume()
        => PlaySFX(resumeSound);

    public void PlayGameOver()
        => PlaySFX(gameOverSound);

    public void PlayFootstep()
        => PlaySFX(footstepSound);

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = sfxVolume;
    }

    public void SetMusicReduced(bool reduced)
    {
        musicSource.volume = reduced
            ? musicVolume * 0.4f
            : musicVolume;
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;

        Instance = null;
    }
}