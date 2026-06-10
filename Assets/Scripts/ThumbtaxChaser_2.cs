using UnityEngine;
using System.Collections;

public class ThumbtaxChaser_2 : MonoBehaviour
{
    public enum TrapType { StopOnLeft, AmbushToTrigger } 
    
    [Header("Behavior Selection")]
    public TrapType behavior = TrapType.StopOnLeft;

    [Header("General Settings")]
    public Transform player;
    public float chaseSpeed = 8f;
    public float activationX = 48f; 
    public float triggerLineX = 58f; 
    public float ambushDelay = 2.5f;

    [Header("Sensor Link")]
    public ThumbtaxTrigger zoneTrigger; 

    [Header("Audio Settings")]
    [SerializeField] private AudioClip movementLoopSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 14.0f;

    private float floorY;
    private PlayerMovement playerScript;
    private Rigidbody2D playerRb;
    private AudioSource audioSource;
    private bool isActivated = false;
    private bool isFinished = false;
    private float stationaryTimer = 0f;
    
    private Vector3 lastPosition; 

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; 
        audioSource.volume = 0f; 
        
        audioSource.loop = true;
        if (movementLoopSFX != null)
        {
            audioSource.clip = movementLoopSFX;
        }
    }

    void Start()
    {
        floorY = transform.position.y;
        lastPosition = transform.position;

        if (player != null)
        {
            playerScript = player.GetComponent<PlayerMovement>();
            playerRb = player.GetComponent<Rigidbody2D>();
        }
    }

    void Update()
    {
        if (player == null || playerScript == null || !playerScript.isAlive || isFinished)
        {
            StopMovementAudio();
            return;
        }

        float currentX = transform.position.x;
        float playerX = player.position.x;

        if (behavior == TrapType.StopOnLeft)
        {
            if (!isActivated && playerX > activationX) isActivated = true;

            if (isActivated)
            {
                bool hasPassedLine = playerX > triggerLineX;
                bool isMovingLeft = playerRb != null && playerRb.linearVelocity.x < -0.1f;

                if (hasPassedLine && isMovingLeft)
                {
                    isFinished = true; 
                }
                else if (playerX > currentX)
                {
                    float newX = Mathf.MoveTowards(currentX, playerX, chaseSpeed * Time.deltaTime);
                    transform.position = new Vector3(newX, floorY, transform.position.z);
                }
            }
        }
        else if (behavior == TrapType.AmbushToTrigger)
        {
            bool isInside = zoneTrigger != null && zoneTrigger.IsPlayerInside();
            bool isGrounded = playerScript.IsGroundedPublic();

            if (isInside && isGrounded)
            {
                stationaryTimer += Time.deltaTime;
            }
            else if (!isActivated) 
            {
                stationaryTimer = 0f;
            }

            if (stationaryTimer >= ambushDelay)
            {
                isActivated = true;
            }

            if (isActivated)
            {
                float targetX = zoneTrigger.transform.position.x;
                float newX = Mathf.MoveTowards(currentX, targetX, chaseSpeed * 2 * Time.deltaTime);
                transform.position = new Vector3(newX, floorY, transform.position.z);

                if (Mathf.Abs(currentX - targetX) < 0.05f)
                {
                    isFinished = true;
                    Debug.Log("Thumbtax 4 has parked at the trigger zone.");
                }
            }
        }

        ManageMovementAudio();
    }

    private void ManageMovementAudio()
    {
        if (audioSource == null || movementLoopSFX == null || player == null) return;

        float distanceMovedThisFrame = Vector3.Distance(transform.position, lastPosition);
        bool isCurrentlyMoving = distanceMovedThisFrame > 0.001f;

        lastPosition = transform.position;

        if (isCurrentlyMoving && !isFinished)
        {
            Vector2 tackPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 playerPos2D = new Vector2(player.position.x, player.position.y);
            float currentDistance = Vector2.Distance(tackPos2D, playerPos2D);

            if (currentDistance <= safeAudibilityRangeRadius)
            {
                if (!audioSource.isPlaying) audioSource.Play();

                float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                audioSource.volume = Mathf.Clamp01(targetVolume);
            }
            else
            {
                audioSource.volume = 0f; 
            }
        }
        else
        {
            StopMovementAudio();
        }
    }

    private void StopMovementAudio()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            audioSource.volume = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerFeet") && playerScript.isAlive)
        {
            playerScript.Die();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.7f, 0f, 0f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0.7f, 0f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}