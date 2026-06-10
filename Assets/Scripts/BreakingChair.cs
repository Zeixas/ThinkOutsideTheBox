using UnityEngine;

public class BreakingChair : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip chairBreakSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 10.0f;

    private Animator anim;
    private BoxCollider2D solidFloor;
    private AudioSource audioSource;
    private Transform playerTransform;
    private bool isBroken = false;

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
        anim = GetComponent<Animator>();
        solidFloor = GetComponent<BoxCollider2D>();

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

    public void ActivateTrap(GameObject player)
    {
        if (isBroken) return;
        isBroken = true;

        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            FindPlayerReference();
        }

        if (chairBreakSFX != null && audioSource != null && playerTransform != null)
        {
            Vector2 chairPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
            float currentDistance = Vector2.Distance(chairPos2D, playerPos2D);

            if (currentDistance <= safeAudibilityRangeRadius)
            {
                float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                audioSource.PlayOneShot(chairBreakSFX, Mathf.Clamp01(targetVolume));
            }
        }

        if (anim != null) 
        {
            anim.SetTrigger("Break");
        }

        PlayerMovement move = player.GetComponent<PlayerMovement>();
        if (move != null) move.Die();

        if (solidFloor != null) Invoke("FallThrough", 0.1f);
    }

    void FallThrough()
    {
        if (solidFloor != null) solidFloor.enabled = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.8f, 0.4f, 0f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0.8f, 0.4f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}