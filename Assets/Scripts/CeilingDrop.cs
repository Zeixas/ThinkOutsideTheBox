using UnityEngine;
using System.Collections;

public class CeilingDrop : MonoBehaviour
{
    [Header("Settings")]
    public float dropDistance = 10f;   
    public float dropSpeed = 20f;      
    public float rotationSpeed = 700f; 
    
    [Header("Audio Settings")]
    [SerializeField] private AudioClip dropSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 12.0f;

    private AudioSource audioSource;
    private Transform playerTransform;
    private bool isTriggered = false;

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

    public void StartDrop()
    {
        if (isTriggered) return;
        isTriggered = true;

        FindPlayerReference();

        if (dropSFX != null && audioSource != null && playerTransform != null)
        {
            Vector2 trapPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
            float currentDistance = Vector2.Distance(trapPos2D, playerPos2D);

            if (currentDistance <= safeAudibilityRangeRadius)
            {
                float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                audioSource.PlayOneShot(dropSFX, Mathf.Clamp01(targetVolume));
            }
        }

        StartCoroutine(DropRoutine());
    }

    IEnumerator DropRoutine()
    {
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + Vector3.down * dropDistance;

        while (Vector3.Distance(transform.position, targetPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, dropSpeed * Time.deltaTime);
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement move = other.GetComponent<PlayerMovement>();
            if (move != null && move.isAlive)
            {
                move.Die();
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0f, 1f, 1f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}