using System.Collections;
using UnityEngine;

public class PhoneCollectible : MonoBehaviour
{
    [Header("Level Settings")]
    [Tooltip("Enter the level number Jose is CURRENTLY playing (1, 2, 3, or 4)")]
    [SerializeField] private int currentLevelNumber = 1;

    [Header("Audio Settings")]
    [Tooltip("Drag your victory item pickup SFX asset here!")]
    [SerializeField] private AudioClip pickupSFX;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f; 
        audioSource.volume = 1f; 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Jose")
        {
            if (pickupSFX != null && audioSource != null)
            {
                audioSource.PlayOneShot(pickupSFX);
            }

            int nextLevelIndex = currentLevelNumber + 1;
            ProgressManager.UnlockNextLevel(nextLevelIndex);

            PlayerMovement jose = other.GetComponent<PlayerMovement>();
            if (jose != null)
            {
                jose.Celebrate();
            }

            GetComponent<Collider2D>().enabled = false;
            
            var spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = false;
            }

            Debug.Log($"Phone collected! Level {currentLevelNumber} complete. Unlocking level {nextLevelIndex}.");
        }
    }
}