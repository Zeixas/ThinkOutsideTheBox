using UnityEngine;
using System.Collections;

public class SpeakerTrap : MonoBehaviour
{
    [Header("Trap Targets")]
    [SerializeField] private GameObject soundwavePrefab;
    [SerializeField] private Transform spawnPoint;

    [Header("Timing Loops")]
    [SerializeField] private float delayBetweenBlasts = 0.8f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip blastSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 12.0f;

    private Transform playerTransform;
    private Coroutine blastCoroutine;
    private AudioSource audioSource;
    private bool isTracking = false;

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

    void Start()
    {
        FindPlayerReference();
    }

    private void FindPlayerReference()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }
    }

    public void ActivateTrap(Transform targetPlayer)
    {
        playerTransform = targetPlayer;
        isTracking = true;

        if (blastCoroutine == null)
        {
            blastCoroutine = StartCoroutine(FireSoundwavesLoop());
        }
    }

    public void DeactivateTrap()
    {
        isTracking = false;

        if (blastCoroutine != null)
        {
            StopCoroutine(blastCoroutine);
            blastCoroutine = null;
        }
    }

    void Update()
    {
        if (isTracking && playerTransform != null)
        {
            RotateTowardsPlayer();
        }
    }

    private void RotateTowardsPlayer()
    {
        Vector3 direction = playerTransform.position - transform.position;
        direction.z = 0; 

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle + 180f));
    }

    private IEnumerator FireSoundwavesLoop()
    {
        while (true)
        {
            if (soundwavePrefab != null && spawnPoint != null)
            {
                Instantiate(soundwavePrefab, spawnPoint.position, transform.rotation);

                FindPlayerReference();

                if (blastSFX != null && audioSource != null && playerTransform != null)
                {
                    Vector2 speakerPos2D = new Vector2(transform.position.x, transform.position.y);
                    Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
                    float currentDistance = Vector2.Distance(speakerPos2D, playerPos2D);

                    if (currentDistance <= safeAudibilityRangeRadius)
                    {
                        float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                        audioSource.PlayOneShot(blastSFX, Mathf.Clamp01(targetVolume));
                    }
                }
            }
            yield return new WaitForSeconds(delayBetweenBlasts);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0.5f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(1f, 0f, 0.5f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}