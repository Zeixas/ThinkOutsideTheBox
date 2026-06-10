using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip patrolSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 6.0f;

    private Transform currentTarget;
    private SpriteRenderer spriteRenderer; 
    private AudioSource audioSource;
    private Transform playerTransform;
    
    private bool hasPlayedSound = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; 
        audioSource.volume = 1f; 
        
        audioSource.loop = false; 
    }

    void Start()
    {
        currentTarget = pointB;
        spriteRenderer = GetComponent<SpriteRenderer>(); 

        FindPlayerReference();
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, currentTarget.position) < 0.1f)
        {
            if (currentTarget == pointA)
            {
                currentTarget = pointB;
            }
            else
            {
                currentTarget = pointA;
            }

            Flip();
        }

        ManagePatrolAudio();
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

    private void ManagePatrolAudio()
    {
        if (hasPlayedSound || audioSource == null || patrolSFX == null) return;

        FindPlayerReference();

        if (playerTransform != null)
        {
            Vector2 enemyPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
            float currentDistance = Vector2.Distance(enemyPos2D, playerPos2D);

            if (currentDistance <= safeAudibilityRangeRadius)
            {
                hasPlayedSound = true; 
                
                audioSource.PlayOneShot(patrolSFX);
                Debug.Log($"Cat patrol sound triggered once at distance: {currentDistance}");
            }
        }
    }

    private void Flip()
    {
        if (spriteRenderer == null) return;

        if (currentTarget == pointB)
        {
            spriteRenderer.flipX = false; 
        }
        else
        {
            spriteRenderer.flipX = true; 
        }
    }

    private void OnDrawGizmos()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(pointA.position, pointB.position);
        }

        Gizmos.color = new Color(0f, 1f, 0f, 0.15f);
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0f, 1f, 0f, 0.7f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}