using UnityEngine;
using System.Collections;

public class ThumbtackChaser : MonoBehaviour
{
    [Header("Phase 1 - The First Trap")]
    public Transform player;         
    public float chaseSpeed = 5f;    
    public float activationX = 48f;  
    public float stopX = 55f;        

    [Header("Phase 2 - The Troll (Faster)")]
    public float trollActivationX = 65f; 
    public float trollSpeed = 12f;       
    public float finalStopX = 85f;       

    [Header("Audio Settings")]
    [SerializeField] private AudioClip movementLoopSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 14.0f;

    private int currentPhase = 0; 
    private float floorY;
    private PlayerMovement playerScript;
    private AudioSource audioSource;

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
        if (player != null)
        {
            playerScript = player.GetComponent<PlayerMovement>();
        }
    }

    void Update()
    {
        if (player == null || playerScript == null) return;

        if (!playerScript.isAlive)
        {
            StopMovementAudio();
            return;
        }

        float currentX = player.position.x;

        if (currentPhase == 0 && currentX > activationX)
        {
            currentPhase = 1;
        }
        else if (currentPhase == 1 && currentX > stopX)
        {
            currentPhase = 2;
            Debug.Log("Player thinks they are safe...");
        }
        else if (currentPhase == 2 && currentX > trollActivationX)
        {
            currentPhase = 3;
            Debug.Log("Troll activated! Thumbtacks are faster now.");
        }
        else if (currentPhase == 3 && currentX > finalStopX)
        {
            currentPhase = 4;
        }

        MoveLogic();

        ManagePhaseAudio();
    }

    void MoveLogic()
    {
        float activeSpeed = 0f;

        if (currentPhase == 1) activeSpeed = chaseSpeed;
        else if (currentPhase == 3) activeSpeed = trollSpeed;

        if (activeSpeed > 0)
        {
            float targetX = Mathf.MoveTowards(transform.position.x, player.position.x, activeSpeed * Time.deltaTime);
            transform.position = new Vector3(targetX, floorY, transform.position.z);
        }
    }

    private void ManagePhaseAudio()
    {
        if (audioSource == null || movementLoopSFX == null || player == null) return;

        bool isMovingPhase = (currentPhase == 1 || currentPhase == 3);

        if (isMovingPhase)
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
        if (collision.CompareTag("PlayerFeet"))
        {
            PlayerMovement moveScript = collision.GetComponentInParent<PlayerMovement>();
            Rigidbody2D playerRb = collision.GetComponentInParent<Rigidbody2D>();

            if (moveScript != null && moveScript.isAlive)
            {
                if (playerRb != null)
                {
                    playerRb.linearVelocity = Vector2.zero;
                }

                moveScript.Die();

                currentPhase = 4; 
                StopMovementAudio(); 
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.9f, 0.1f, 0f, 0.2f);
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0.9f, 0.1f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}