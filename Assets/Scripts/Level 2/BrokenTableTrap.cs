using UnityEngine;

public class BrokenTableTrap : MonoBehaviour
{
    [Header("Table Graphics to Swap")]
    public GameObject intactTableGraphic; 
    public GameObject brokenTableGraphic; 

    [Header("Connect the Animator Here")]
    public Animator tableAnimator;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip tableSmashSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 12.0f;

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerFeet"))
        {
            PlayerMovement player = collision.GetComponentInParent<PlayerMovement>();
            Rigidbody2D rb = collision.GetComponentInParent<Rigidbody2D>();

            if (player != null && rb != null && rb.linearVelocity.y <= 0.01f)
            {
                Debug.Log("Player smashed the table!");
                playerTransform = player.transform;

                if (tableSmashSFX != null && audioSource != null && playerTransform != null)
                {
                    Vector2 tablePos2D = new Vector2(transform.position.x, transform.position.y);
                    Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
                    float currentDistance = Vector2.Distance(tablePos2D, playerPos2D);

                    if (currentDistance <= safeAudibilityRangeRadius)
                    {
                        float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                        audioSource.PlayOneShot(tableSmashSFX, Mathf.Clamp01(targetVolume));
                    }
                }

                player.Invoke("Die", 0); 

                if (intactTableGraphic != null && brokenTableGraphic != null)
                {
                    intactTableGraphic.SetActive(false);
                    brokenTableGraphic.SetActive(true);
                }

                if (tableAnimator != null)
                {
                    tableAnimator.SetTrigger("Smash");
                }

                GetComponent<Collider2D>().enabled = false;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.6f, 0.3f, 0f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0.6f, 0.3f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}