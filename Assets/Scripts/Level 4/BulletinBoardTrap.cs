using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class BulletinBoardTrap : MonoBehaviour
{
    [Header("Trap Configuration")]
    [SerializeField] private GameObject pinPrefab;

    [SerializeField] private List<Sprite> pinColors = new List<Sprite>();

    [SerializeField] private float spawnHeightAbovePlayer = 4.5f;

    [Header("Stagger Timings")]
    [SerializeField] private float minDelayBetweenDrops = 0.2f;
    [SerializeField] private float maxDelayBetweenDrops = 0.45f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip pinFallSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 10.0f;

    private BoxCollider2D triggerCollider;
    private Coroutine rainCoroutine;
    private Transform playerTransform;
    private AudioSource audioSource;

    void Start()
    {
        triggerCollider = GetComponent<BoxCollider2D>();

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
        if (other.CompareTag("Player") && rainCoroutine == null)
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null && player.isAlive)
            {
                playerTransform = other.transform;
                rainCoroutine = StartCoroutine(InfinitePinRain());
                Debug.Log("TRAP LOOP STARTED: Jose is inside the zone! Raining pins infinitely...");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && rainCoroutine != null)
        {
            StopCoroutine(rainCoroutine);
            rainCoroutine = null;
            playerTransform = null;
            Debug.Log("TRAP LOOP STOPPED: Jose left the zone safely.");
        }
    }

    private IEnumerator InfinitePinRain()
    {
        while (true)
        {
            float minX = transform.position.x;
            float maxX = transform.position.x;

            if (triggerCollider != null)
            {
                minX = triggerCollider.bounds.min.x;
                maxX = triggerCollider.bounds.max.x;
            }

            if (playerTransform == null) yield break;

            float randomX = Random.Range(minX, maxX);

            Vector3 spawnPosition = new Vector3(
                randomX, 
                playerTransform.position.y + spawnHeightAbovePlayer, 
                0f
            );

            GameObject newPin = Instantiate(pinPrefab, spawnPosition, Quaternion.identity);

            if (pinFallSFX != null && audioSource != null)
            {
                Vector2 pinPos2D = new Vector2(spawnPosition.x, spawnPosition.y);
                Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
                float currentDistance = Vector2.Distance(pinPos2D, playerPos2D);

                if (currentDistance <= safeAudibilityRangeRadius)
                {
                    float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                    audioSource.PlayOneShot(pinFallSFX, Mathf.Clamp01(targetVolume));
                }
            }

            SpriteRenderer pinRenderer = newPin.GetComponent<SpriteRenderer>();
            if (pinRenderer != null && pinColors.Count > 0)
            {
                int randomColorIndex = Random.Range(0, pinColors.Count);
                pinRenderer.sprite = pinColors[randomColorIndex];
            }

            Destroy(newPin, 3f);

            float randomWait = Random.Range(minDelayBetweenDrops, maxDelayBetweenDrops);
            yield return new WaitForSeconds(randomWait);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.2f);
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(1f, 0.92f, 0.016f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}