using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

// Groups of the audio mixer. Each one has an exposed parameter, for example "MusicVolume".
public enum SoundGroup { Music, Sound }

public class AudioManager : MonoBehaviour
{
    public const int MaxVolume = 10;
    private const string MenuSceneName = "MenuScene";
    private const float SilentDecibels = -80;

    // Gems picked up in a row go up in pitch, as notes of one chord.
    private static readonly float[] PickupPitches = { 1, 1.122f, 1.189f, 1.498f };

    [SerializeField] private AudioMixer mixer;

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioSource attackSource;
    [SerializeField] private AudioSource hitSource;
    [SerializeField] private AudioSource pickupSource;
    [Tooltip("Explosion sound with a low pitch")]
    [SerializeField] private AudioSource thunderSource;

    [Header("Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;

    [Header("Player")]
    [SerializeField] private AudioClip playerHurtSfx;
    [SerializeField] private AudioClip gameOverSfx;
    [SerializeField] private AudioClip victorySfx;
    [SerializeField] private AudioClip expPickupSfx;
    [SerializeField] private AudioClip levelUpSfx;

    [Header("Combat")]
    [SerializeField] private AudioClip[] hitEnemySfx;
    [SerializeField] private AudioClip explosionSfx;
    [SerializeField] private AudioClip iceBurstSfx;
    [SerializeField] private AudioClip echoSfx;

    [Header("UI")]
    [SerializeField] private AudioClip focusSfx;
    [SerializeField] private AudioClip[] selectSfx;

    [Header("Seconds between two sounds of the same type")]
    [SerializeField] private float hitInterval = 0.065f;
    [SerializeField] private float pickupInterval = 0.085f;
    [SerializeField] private float explosionInterval = 0.15f;
    [SerializeField] private float focusInterval = 0.08f;

    private float nextHitTime;
    private float nextPickupTime;
    private float nextExplosionTime;
    private float nextFocusTime;
    private int hitCount;
    private int attackCount;
    private int pickupCount;

    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance)
        {
            // Do not run Start on the second manager.
            enabled = false;
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        // The mixer ignores changes in Awake.
        ApplyVolume(SoundGroup.Music);
        ApplyVolume(SoundGroup.Sound);
        PlayMusic(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // From 0 to MaxVolume.
    public static int GetVolume(SoundGroup group)
    {
        return PlayerPrefs.GetInt(GetVolumeKey(group), MaxVolume);
    }

    public void SetVolume(SoundGroup group, int volume)
    {
        PlayerPrefs.SetInt(GetVolumeKey(group), volume);
        PlayerPrefs.Save();
        ApplyVolume(group);
    }

    public void PlayWeaponSfx(AudioClip clip)
    {
        attackSource.pitch = 0.96f + 0.04f * (attackCount % 3);
        attackCount++;
        Play(attackSource, clip);
    }

    public void PlayHitEnemySfx()
    {
        if (Time.unscaledTime < nextHitTime) return;
        nextHitTime = Time.unscaledTime + hitInterval;
        Play(hitSource, hitEnemySfx[hitCount % hitEnemySfx.Length]);
        hitCount++;
    }

    public void PlayExpPickupSfx()
    {
        if (Time.unscaledTime < nextPickupTime) return;
        // Start again with the lowest pitch after a short break.
        if (Time.unscaledTime > nextPickupTime + 0.4f) pickupCount = 0;
        nextPickupTime = Time.unscaledTime + pickupInterval;
        pickupSource.pitch = PickupPitches[pickupCount % PickupPitches.Length];
        pickupCount++;
        Play(pickupSource, expPickupSfx);
    }

    public void PlayExplosionSfx(bool isIce)
    {
        if (Time.unscaledTime < nextExplosionTime) return;
        nextExplosionTime = Time.unscaledTime + explosionInterval;
        PlaySfx(isIce ? iceBurstSfx : explosionSfx, 0.64f);
    }

    public void PlayThunderSfx()
    {
        Play(thunderSource, explosionSfx);
    }

    public void PlayPumpkinSfx()
    {
        PlayThunderSfx();
        PlaySfx(levelUpSfx);
    }

    public void PlayLevelUpSfx()
    {
        // The pickup sound would cover the start of the level up sound.
        pickupSource.Stop();
        nextPickupTime = Time.unscaledTime + 0.28f;
        PlaySfx(levelUpSfx);
    }

    public void PlayEchoSfx()
    {
        PlaySfx(echoSfx);
    }

    public void PlayPlayerHurtSfx()
    {
        PlaySfx(playerHurtSfx);
    }

    public void PlayGameOverSfx()
    {
        PlaySfx(gameOverSfx);
    }

    public void PlayVictorySfx()
    {
        PlaySfx(victorySfx);
    }

    public void PlayFocusSfx()
    {
        if (Time.unscaledTime < nextFocusTime) return;
        nextFocusTime = Time.unscaledTime + focusInterval;
        PlaySfx(focusSfx);
    }

    // Every card and button position has its own sound.
    public void PlaySelectSfx(int index)
    {
        PlaySfx(selectSfx[index % selectSfx.Length]);
    }

    public void SetPlayerMoveSfxActive(bool isActive)
    {
        if (isActive == footstepSource.isPlaying) return;
        if (isActive) footstepSource.Play();
        else footstepSource.Stop();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetPlayerMoveSfxActive(false);
        PlayMusic(scene);
    }

    // Also the name of the mixer parameter.
    private static string GetVolumeKey(SoundGroup group)
    {
        return group + "Volume";
    }

    private void ApplyVolume(SoundGroup group)
    {
        float volume = (float)GetVolume(group) / MaxVolume;
        mixer.SetFloat(GetVolumeKey(group), volume > 0 ? Mathf.Log10(volume) * 20 : SilentDecibels);
    }

    private void PlayMusic(Scene scene)
    {
        var music = scene.name == MenuSceneName ? menuMusic : gameplayMusic;
        if (musicSource.clip == music) return;
        musicSource.clip = music;
        musicSource.Play();
    }

    private void PlaySfx(AudioClip clip, float volume = 1)
    {
        sfxSource.PlayOneShot(clip, volume);
    }

    // Replaces the last sound of this source.
    private static void Play(AudioSource source, AudioClip clip)
    {
        source.clip = clip;
        source.Play();
    }
}
