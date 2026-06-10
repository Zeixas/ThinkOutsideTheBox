using System.Collections;
using UnityEngine;

public class RhythmLockerTrap : MonoBehaviour
{
    [Header("Rhythm Timings")]
    [SerializeField] private float safeDuration = 3f;

    [SerializeField] private float shakeWarningDuration = 1.5f;

    [Header("Debris Configuration")]
    [SerializeField] private BoxCollider2D solidDebrisCollider;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip shakeWarningSFX;
    [SerializeField] private AudioClip explosionSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    public float safeAudibilityRangeRadius = 10.0f;

    private Animator anim;
    private BoxCollider2D triggerHitbox;
    private AudioSource audioSource;
    private Transform playerTransform;

    private bool isShaking = false;
    private bool isBlownUp = false;
    private bool hasPlayedExplosionSFX = false;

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
        audioSource.volume = 0f;       
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        triggerHitbox = GetComponent<BoxCollider2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        if (solidDebrisCollider != null)
        {
            solidDebrisCollider.enabled = false;
        }

        StartCoroutine(RhythmCycle());
    }

    void Update()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
            return;
        }

        Vector2 lockerPos2D = new Vector2(transform.position.x, transform.position.y);
        Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
        float currentDistance = Vector2.Distance(lockerPos2D, playerPos2D);

        if (currentDistance <= safeAudibilityRangeRadius)
        {
            float calculatedVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
            audioSource.volume = Mathf.Clamp01(calculatedVolume);
        }
        else
        {
            audioSource.volume = 0f; 
        }
    }

    private IEnumerator RhythmCycle()
    {
        while (!isBlownUp)
        {
            isShaking = false;
            if (anim != null) anim.Play("Locker_Idle");

            if (audioSource != null && audioSource.clip == shakeWarningSFX)
            {
                audioSource.Stop();
            }

            yield return new WaitForSeconds(safeDuration);

            if (isBlownUp) yield break;

            isShaking = true;
            if (anim != null) anim.Play("Locker_Shaking");

            if (!isBlownUp && audioSource != null && shakeWarningSFX != null)
            {
                audioSource.Stop();
                audioSource.clip = shakeWarningSFX;
                audioSource.Play();
            }

            yield return new WaitForSeconds(shakeWarningDuration);
        }
    }

    private void FixedUpdate()
    {
        if (isBlownUp && !hasPlayedExplosionSFX)
        {
            if (anim != null && anim.GetCurrentAnimatorStateInfo(0).IsName("Locker_Explosion"))
            {
                hasPlayedExplosionSFX = true;
                
                if (audioSource != null && explosionSFX != null)
                {
                    audioSource.Stop(); 
                    audioSource.clip = explosionSFX; 
                    audioSource.Play(); 
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0.5f, 0.2f);
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0f, 1f, 0.5f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isBlownUp || !other.CompareTag("Player")) return;

        if (isShaking)
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null && player.isAlive)
            {
                TriggerExplosion(player);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isShaking && !isBlownUp && other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null && player.isAlive)
            {
                TriggerExplosion(player);
            }
        }
    }

    private void TriggerExplosion(PlayerMovement player)
    {
        isBlownUp = true;
        isShaking = false;
        StopAllCoroutines(); 

        if (anim != null) anim.Play("Locker_Explosion");
        Debug.Log("BOOM! Jose touched a shaking locker!");

        if (triggerHitbox != null) triggerHitbox.enabled = false;

        if (solidDebrisCollider != null)
        {
            solidDebrisCollider.enabled = true;
        }

        if (player != null)
        {
            player.Die(); 
        }
    }
}