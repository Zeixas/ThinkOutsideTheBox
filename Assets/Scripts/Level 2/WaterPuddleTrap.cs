using UnityEngine;
using System.Collections;

public class WaterPuddle : MonoBehaviour
{
    [Header("Settings")]
    public float deathSlideDistance = 1.5f; 
    public float deathSlideDuration = 0.5f; 

    [Header("Audio Settings")]
    [SerializeField] private AudioClip waterSplashSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 10.0f;

    private AudioSource audioSource;
    private bool hasTriggered = false;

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.CompareTag("PlayerFeet") || collision.CompareTag("Player")) && !hasTriggered)
        {
            PlayerMovement move = collision.GetComponentInParent<PlayerMovement>();
            
            if (move != null && move.isAlive)
            {
                hasTriggered = true;
                Transform playerTransform = collision.transform.parent != null ? collision.transform.parent : move.transform;

                if (waterSplashSFX != null && audioSource != null && playerTransform != null)
                {
                    Vector2 puddlePos2D = new Vector2(transform.position.x, transform.position.y);
                    Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
                    float currentDistance = Vector2.Distance(puddlePos2D, playerPos2D);

                    if (currentDistance <= safeAudibilityRangeRadius)
                    {
                        float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                        audioSource.PlayOneShot(waterSplashSFX, Mathf.Clamp01(targetVolume));
                    }
                }

                move.Die();

                StartCoroutine(DeathSlide(playerTransform));
            }
        }
    }

    IEnumerator DeathSlide(Transform joseTransform)
    {
        Vector3 startPos = joseTransform.position;
        Vector3 endPos = startPos + new Vector3(deathSlideDistance, 0, 0);
        float elapsed = 0;

        while (elapsed < deathSlideDuration)
        {
            elapsed += Time.deltaTime;
            joseTransform.position = Vector3.Lerp(startPos, endPos, elapsed / deathSlideDuration);
            yield return null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 0.4f, 1f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0f, 0.4f, 1f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}