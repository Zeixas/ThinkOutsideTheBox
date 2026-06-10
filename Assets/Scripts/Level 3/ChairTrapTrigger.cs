using System.Collections;
using UnityEngine;

public class ChairTrapTrigger : MonoBehaviour
{
    [Header("Target Settings")]
    public GameObject targetChair;

    [Header("Expand Settings")]
    public float expandSpeed = 5f;
    public Vector3 targetScale = new Vector3(1.5f, 1.5f, 1f);

    [Header("Reset Settings")]
    public float timeSpentExpanded = 2.0f; 
    public float shrinkSpeed = 4f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip chairExpandSFX;
    [SerializeField] private AudioClip chairShrinkSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 11.0f;

    private Vector3 initialScale;
    private bool hasTriggered = false; 
    private AudioSource audioSource;
    private Transform playerTransform;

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

    private void Start()
    {
        if (targetChair != null)
        {
            initialScale = targetChair.transform.localScale;
        }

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

    private void PlaySpatialSFX(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;

        FindPlayerReference();

        if (playerTransform != null)
        {
            Vector2 triggerPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
            float currentDistance = Vector2.Distance(triggerPos2D, playerPos2D);

            if (currentDistance <= safeAudibilityRangeRadius)
            {
                float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                audioSource.PlayOneShot(clip, Mathf.Clamp01(targetVolume));
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasTriggered && (other.CompareTag("Player") || other.name == "Jose"))
        {
            hasTriggered = true; 
            playerTransform = other.transform; 
            StartCoroutine(OneTimeTrapSequence());
        }
    }

    private IEnumerator OneTimeTrapSequence()
    {
        PlaySpatialSFX(chairExpandSFX);

        float time = 0;
        while (time < 1)
        {
            time += Time.deltaTime * expandSpeed;
            if (targetChair != null)
            {
                targetChair.transform.localScale = Vector3.Lerp(initialScale, targetScale, time);
            }
            yield return null;
        }
        if (targetChair != null) targetChair.transform.localScale = targetScale;

        yield return new WaitForSeconds(timeSpentExpanded);

        PlaySpatialSFX(chairShrinkSFX);

        time = 0;
        while (time < 1)
        {
            time += Time.deltaTime * shrinkSpeed;
            if (targetChair != null)
            {
                targetChair.transform.localScale = Vector3.Lerp(targetScale, initialScale, time);
            }
            yield return null;
        }
        if (targetChair != null) targetChair.transform.localScale = initialScale;

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0.5f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(1f, 0.5f, 0.5f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}