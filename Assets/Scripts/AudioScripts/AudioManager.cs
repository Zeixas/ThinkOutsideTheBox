using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // The global hook that lets other scripts find this manager instantly
    public static AudioManager instance;

    [Header("Audio Source Channels")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Classroom Level Sound Clips Library")]
    public AudioClip speakerBlastSFX;
    public AudioClip teacherScreamSFX;
    public AudioClip joseDeathSFX;
    public AudioClip joseWinSFX;

    private void Awake()
    {
        // Ensure only one instance of the AudioManager exists in the scene
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Optional: Keeps music playing between level changes
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Auto-configure the AudioSources if they aren't assigned
        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
        if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
        
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
    }

    // Call this from ANY script using: AudioManager.instance.PlaySFX(AudioManager.instance.yourSound);
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // Call this to change background tracks
    public void PlayMusic(AudioClip musicClip)
    {
        if (musicSource != null && musicClip != null)
        {
            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
}