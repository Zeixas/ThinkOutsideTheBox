using UnityEngine;

public class HoleTrap : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip holeSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 12.0f;

    private AudioSource audioSource;
    private bool isPlayerInsideTrigger = false;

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
        if (!isPlayerInsideTrigger && (collision.CompareTag("PlayerFeet") || collision.CompareTag("Player")))
        {
            PlayerMovement moveScript = collision.GetComponentInParent<PlayerMovement>();

            if (moveScript != null && moveScript.isAlive)
            {
                isPlayerInsideTrigger = true; 
                Transform playerTransform = collision.transform.parent != null ? collision.transform.parent : moveScript.transform;

                if (holeSFX != null && audioSource != null && playerTransform != null)
                {
                    Vector2 trapPos2D = new Vector2(transform.position.x, transform.position.y);
                    Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
                    float currentDistance = Vector2.Distance(trapPos2D, playerPos2D);

                    if (currentDistance <= safeAudibilityRangeRadius)
                    {
                        float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                        
                        audioSource.PlayOneShot(holeSFX, Mathf.Clamp01(targetVolume));
                        Debug.Log("Jose stepped on the hole! Playing ambient sound effect safely.");
                    }
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerFeet") || collision.CompareTag("Player"))
        {
            isPlayerInsideTrigger = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.1f, 0.1f, 0.1f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0.1f, 0.1f, 0.1f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}