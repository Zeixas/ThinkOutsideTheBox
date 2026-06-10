using UnityEngine;
using System.Collections;

public class CatLeapTrap : MonoBehaviour
{
    [Header("Detection")]
    public Transform player;
    public float detectionX = 41f; 

    [Header("Leap Settings")]
    public float leapHeight = 3f;
    public float leapDuration = 1.0f; 

    [Header("Audio Settings")]
    [SerializeField] private AudioClip catPounceSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 12.0f;

    private bool hasLeaped = false;
    private Vector3 startPos;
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

    void Start()
    {
        startPos = transform.position;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null || hasLeaped) return;

        if (player.position.x > detectionX)
        {
            ExternalTriggerLeap();
        }
    }

    public void ExternalTriggerLeap()
    {
        if (!hasLeaped)
        {
            hasLeaped = true;
            
            Vector3 targetPos = new Vector3(player.position.x, startPos.y, player.position.z);
            
            StartCoroutine(PerformLeap(targetPos));
        }
    }

    IEnumerator PerformLeap(Vector3 targetPos)
    {
        if (catPounceSFX != null && audioSource != null && player != null)
        {
            Vector2 catPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 playerPos2D = new Vector2(player.position.x, player.position.y);
            float currentDistance = Vector2.Distance(catPos2D, playerPos2D);

            if (currentDistance <= safeAudibilityRangeRadius)
            {
                float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                audioSource.PlayOneShot(catPounceSFX, Mathf.Clamp01(targetVolume));
            }
        }

        float elapsed = 0f;
        Vector3 initialPos = transform.position;

        while (elapsed < leapDuration)
        {
            elapsed += Time.deltaTime;
            
            float normalizedTime = elapsed / leapDuration;

            Vector3 currentPos = Vector3.Lerp(initialPos, targetPos, normalizedTime);

            float height = 4 * leapHeight * (normalizedTime - normalizedTime * normalizedTime);
            currentPos.y += height;

            transform.position = currentPos;

            yield return null; 
        }
        
        transform.position = targetPos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMovement moveScript = collision.GetComponentInParent<PlayerMovement>();

            if (moveScript != null && moveScript.isAlive) 
            {
                moveScript.Invoke("Die", 0); 
                
                Debug.Log("Cat landed on Jose during the slip!");
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(1f, 0f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}