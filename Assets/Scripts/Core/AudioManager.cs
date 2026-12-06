using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Jukebox")]
    [SerializeField] private string musicResourcesPath = "Audio/Music";
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.65f;
    [SerializeField] private bool playMusicOnStart = true;

    [Header("SFX")]
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;
    [SerializeField] private int audioSourcePoolSize = 16;

    [Header("Player SFX")]
    [SerializeField] private AudioClip shoot;
    [SerializeField] private AudioClip dash;
    [SerializeField] private AudioClip death;
    [SerializeField] private AudioClip takeDamage;

    [Header("Enemy SFX")]
    [SerializeField] private AudioClip enemyShoot;
    [SerializeField] private AudioClip enemyTakeDamage;

    [Header("Environment SFX")]
    [SerializeField] private AudioClip doorOpen;
    [SerializeField] private AudioClip doorClose;
    [SerializeField] private AudioClip portalActivate;

    [Header("Gameplay SFX")]
    [SerializeField] private AudioClip coreShardPickup;
    [SerializeField] private AudioClip chestOpen;
    [SerializeField] private AudioClip weaponPickup;
    [SerializeField] private AudioClip upgradePickup;

    [Header("UI SFX")]
    [SerializeField] private AudioClip buttonClick;

    private AudioSource musicSource;
    private AudioSource[] sfxSources;
    private AudioClip[] musicTracks;
    private AudioClip previousTrack;
    private bool isMusicPaused;

    private int lastUsedSourceIndex = -1;

    public AudioClip CurrentTrack { get; private set; }
    public bool IsMusicPlaying => musicSource != null && musicSource.isPlaying;
    public bool IsMusicPaused => isMusicPaused;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeMusicSource();
        InitializeSFXPool();
        LoadMusicTracks();
    }

    private void Start()
    {
        if (playMusicOnStart)
            PlayRandomTrack();
    }

    private void Update()
    {
        if (isMusicPaused || musicTracks == null || musicTracks.Length == 0)
            return;

        if (!musicSource.isPlaying && CurrentTrack != null)
            PlayRandomTrack();
    }

    private void InitializeMusicSource()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = false;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume;
    }

    private void InitializeSFXPool()
    {
        int poolSize = Mathf.Max(1, audioSourcePoolSize);
        sfxSources = new AudioSource[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            GameObject sourceObject = new GameObject("SFX Source " + i);
            sourceObject.transform.SetParent(transform);

            AudioSource source = sourceObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            source.volume = sfxVolume;

            sfxSources[i] = source;
        }
    }

    private void LoadMusicTracks()
    {
        musicTracks = Resources.LoadAll<AudioClip>(musicResourcesPath);

        if (musicTracks == null || musicTracks.Length == 0)
        {
            Debug.LogWarning("AudioManager: No music tracks found at Resources/" + musicResourcesPath);
            return;
        }

        Debug.Log("AudioManager: Loaded " + musicTracks.Length + " music tracks.");
    }

    public void PlayRandomTrack()
    {
        if (musicTracks == null || musicTracks.Length == 0 || isMusicPaused)
            return;

        AudioClip nextTrack = musicTracks[Random.Range(0, musicTracks.Length)];

        if (musicTracks.Length > 1)
        {
            while (nextTrack == previousTrack)
                nextTrack = musicTracks[Random.Range(0, musicTracks.Length)];
        }

        previousTrack = nextTrack;
        CurrentTrack = nextTrack;

        musicSource.clip = nextTrack;
        musicSource.volume = musicVolume;
        musicSource.Play();

        Debug.Log("AudioManager: Now playing " + nextTrack.name);
    }

    public void PauseMusic()
    {
        if (musicSource == null || !musicSource.isPlaying)
            return;

        musicSource.Pause();
        isMusicPaused = true;
    }

    public void ResumeMusic()
    {
        if (musicSource == null)
            return;

        isMusicPaused = false;

        if (CurrentTrack != null && musicSource.clip == CurrentTrack)
        {
            if (!musicSource.isPlaying)
                musicSource.UnPause();
        }
        else if (CurrentTrack == null)
        {
            PlayRandomTrack();
        }
    }

    public void StopMusic()
    {
        if (musicSource == null)
            return;

        musicSource.Stop();
        CurrentTrack = null;
        isMusicPaused = false;
    }

    public void StopAllAudio()
    {
        StopMusic();

        if (sfxSources == null)
            return;

        foreach (AudioSource source in sfxSources)
        {
            if (source != null)
                source.Stop();
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        if (musicSource != null)
            musicSource.volume = musicVolume;
    }

    public float GetMusicVolume()
    {
        return musicVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);

        if (sfxSources == null)
            return;

        foreach (AudioSource source in sfxSources)
            source.volume = sfxVolume;
    }

    public float GetSFXVolume()
    {
        return sfxVolume;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSources == null)
            return;

        AudioSource source = GetAvailableSFXSource();
        source.volume = sfxVolume;
        source.PlayOneShot(clip);
    }

    private AudioSource GetAvailableSFXSource()
    {
        for (int i = 0; i < sfxSources.Length; i++)
        {
            int index = (lastUsedSourceIndex + 1 + i) % sfxSources.Length;

            if (!sfxSources[index].isPlaying)
            {
                lastUsedSourceIndex = index;
                return sfxSources[index];
            }
        }

        lastUsedSourceIndex = (lastUsedSourceIndex + 1) % sfxSources.Length;
        return sfxSources[lastUsedSourceIndex];
    }

    public void StartNewRunMusic()
    {
        if (musicSource == null)
            return;

        musicSource.Stop();
        CurrentTrack = null;
        isMusicPaused = false;

        PlayRandomTrack();
    }

    public void PlayShoot() => PlaySFX(shoot);
    public void PlayDash() => PlaySFX(dash);
    public void PlayDeath() => PlaySFX(death);
    public void PlayTakeDamage() => PlaySFX(takeDamage);

    public void PlayEnemyShoot() => PlaySFX(enemyShoot);
    public void PlayEnemyTakeDamage() => PlaySFX(enemyTakeDamage);

    public void PlayDoorOpen() => PlaySFX(doorOpen);
    public void PlayDoorClose() => PlaySFX(doorClose);
    public void PlayPortalActivate() => PlaySFX(portalActivate);

    public void PlayCoreShardPickup() => PlaySFX(coreShardPickup);
    public void PlayChestOpen() => PlaySFX(chestOpen);
    public void PlayWeaponPickup() => PlaySFX(weaponPickup);
    public void PlayUpgradePickup() => PlaySFX(upgradePickup);

    public void PlayButtonClick() => PlaySFX(buttonClick);
}
