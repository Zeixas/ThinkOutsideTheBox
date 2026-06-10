using UnityEngine;

public class LevelMusicManager : MonoBehaviour
{
    [Header("Level Music Layout")]
    [Tooltip("Drag the specific background track for THIS level right here!")]
    [SerializeField] private AudioClip levelBackgroundMusic;

    [Header("Volume Control")]
    [Range(0f, 1f)]
    [Tooltip("Adjust how loud the background track should be so it doesn't drown out your trap SFX")]
    [SerializeField] private float musicVolume = 0.4f;

    private AudioSource audioSource;

    void Awake()
    {
        // 1. Set up or grab a dedicated background music audio card pipeline
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 2. Configure it specifically for continuous global background music playback
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 0 = Pure 2D (Plays everywhere at equal volume)
        audioSource.loop = true;         // Crucial: Keeps the music looping forever!
        audioSource.volume = musicVolume;
    }

    void Start()
    {
        // 3. Fire up the engine track immediately on launch
        if (levelBackgroundMusic != null && audioSource != null)
        {
            audioSource.clip = levelBackgroundMusic;
            audioSource.Play();
            Debug.Log($"BGM SYSTEM: Now playing background music track: {levelBackgroundMusic.name}");
        }
        else
        {
            Debug.LogWarning("BGM SYSTEM: Missing an AudioClip asset inside the LevelMusicManager slot!");
        }
    }

    // Allows you to change the volume dynamically in real-time if needed
    void OnValidate()
    {
        if (audioSource != null)
        {
            audioSource.volume = musicVolume;
        }
    }
}