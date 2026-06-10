using System.Collections;
using UnityEngine;

public class RocketChaser : MonoBehaviour
{
    [Header("Target Setup")]
    public Transform playerTarget;

    [Header("Intro Rise Settings")]
    public float targetYHeight = -1.5f; 
    public float riseSpeed = 4f;

    [Header("Standard Movement Rhythm")]
    public float surgeSpeed = 10f;
    public float driftSpeed = 2f;
    public float surgeDuration = 0.8f;
    public float pauseDuration = 0.5f;

    [Header("Aggro / Aggressive Charge Settings")]
    public float detectionRange = 4f;
    public float chargeSpeed = 16f;
    public float chargeDuration = 1.2f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip rocketEngineLoopSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 16.0f;

    [Header("Activation State")]
    public bool isChasing = false;

    private Rigidbody2D rb;
    private Animator anim;
    private AudioSource audioSource;
    private bool hasRisen = false;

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

        if (rocketEngineLoopSFX != null)
        {
            audioSource.clip = rocketEngineLoopSFX;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        if (playerTarget == null)
        {
            GameObject player = GameObject.Find("Jose");
            if (player != null) playerTarget = player.transform;
        }

        StartCoroutine(RocketMovementLoop());
    }

    void Update()
    {
        ManageRocketAudio();
    }

    private void ManageRocketAudio()
    {
        if (audioSource == null || rocketEngineLoopSFX == null || playerTarget == null) return;

        PlayerMovement playerScript = playerTarget.GetComponent<PlayerMovement>();
        if (!isChasing || (playerScript != null && !playerScript.isAlive))
        {
            if (audioSource.isPlaying) audioSource.Stop();
            return;
        }

        Vector2 bossPos2D = new Vector2(transform.position.x, transform.position.y);
        Vector2 playerPos2D = new Vector2(playerTarget.position.x, playerTarget.position.y);
        float currentDistance = Vector2.Distance(bossPos2D, playerPos2D);

        if (currentDistance <= safeAudibilityRangeRadius)
        {
            if (!audioSource.isPlaying) audioSource.Play();

            float proximityVolumeFactor = 1f - (currentDistance / safeAudibilityRangeRadius);
            proximityVolumeFactor = Mathf.Clamp01(proximityVolumeFactor);

            bool isThrusterBlasting = anim != null && anim.GetBool("isSurging");

            if (isThrusterBlasting)
            {
                audioSource.volume = proximityVolumeFactor * 1.0f; 
                audioSource.pitch = Mathf.MoveTowards(audioSource.pitch, 1.25f, Time.deltaTime * 3f);
            }
            else
            {
                audioSource.volume = proximityVolumeFactor * 0.25f; 
                audioSource.pitch = Mathf.MoveTowards(audioSource.pitch, 0.85f, Time.deltaTime * 3f);
            }
        }
        else
        {
            audioSource.volume = 0f; 
        }
    }

    private IEnumerator RocketMovementLoop()
    {
        while (true)
        {
            if (!isChasing)
            {
                if (rb != null) rb.linearVelocity = Vector2.zero;
                yield return null;
                continue;
            }

            if (!hasRisen)
            {
                if (anim != null) anim.SetBool("isSurging", true); 

                while (transform.position.y < targetYHeight)
                {
                    rb.linearVelocity = new Vector2(0f, riseSpeed);
                    yield return null;
                }

                rb.linearVelocity = Vector2.zero;
                if (anim != null) anim.SetBool("isSurging", false); 
                hasRisen = true;

                yield return new WaitForSeconds(0.5f); 
                continue; 
            }

            if (playerTarget != null && Vector2.Distance(transform.position, playerTarget.position) <= detectionRange)
            {
                yield return StartCoroutine(ChargeAtPlayerSequence());
                continue; 
            }

            float timer = 0f;
            if (anim != null) anim.SetBool("isSurging", true); 

            while (timer < surgeDuration)
            {
                if (playerTarget != null && Vector2.Distance(transform.position, playerTarget.position) <= detectionRange) break;

                rb.linearVelocity = Vector2.right * surgeSpeed;
                timer += Time.deltaTime;
                yield return null;
            }

            timer = 0f;
            if (anim != null) anim.SetBool("isSurging", false); 

            while (timer < pauseDuration)
            {
                if (playerTarget != null && Vector2.Distance(transform.position, playerTarget.position) <= detectionRange) break;

                rb.linearVelocity = Vector2.right * driftSpeed;
                timer += Time.deltaTime;
                yield return null;
            }
        }
    }

    private IEnumerator ChargeAtPlayerSequence()
    {
        if (anim != null) anim.SetBool("isSurging", true); 

        float timer = 0f;
        while (timer < chargeDuration)
        {
            rb.linearVelocity = Vector2.right * chargeSpeed;
            timer += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.right * driftSpeed;
        if (anim != null) anim.SetBool("isSurging", false); 
        yield return new WaitForSeconds(0.4f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = new Color(1f, 0.6f, 0f, 0.15f);
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(1f, 0.6f, 0f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }

    public void StartChase()
    {
        isChasing = true;
    }
}