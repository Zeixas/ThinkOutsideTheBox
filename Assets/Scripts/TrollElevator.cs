using UnityEngine;
using System.Collections;

public class TrollElevator : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveAmount = 3f; 
    public float speed = 12f;     
    public float waitTime = 2f;    
    
    [Header("Audio Settings")]
    [SerializeField] private AudioClip elevatorRiseSFX;
    [SerializeField] private AudioClip elevatorDropSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 12.0f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private AudioSource audioSource;
    private Transform playerTransform;
    private bool isMoving = false;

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
        targetPos = startPos + Vector3.up * moveAmount;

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

    private void PlaySpatialSFX(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;

        FindPlayerReference();

        if (playerTransform != null)
        {
            Vector2 elevatorPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 playerPos2D = new Vector2(playerTransform.position.x, playerTransform.position.y);
            float currentDistance = Vector2.Distance(elevatorPos2D, playerPos2D);

            if (currentDistance <= safeAudibilityRangeRadius)
            {
                float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                audioSource.PlayOneShot(clip, Mathf.Clamp01(targetVolume));
            }
        }
    }

    public void TriggerMove()
    {
        if (!isMoving)
        {
            StartCoroutine(ElevatorSequence());
        }
    }

    IEnumerator ElevatorSequence()
    {
        isMoving = true;

        PlaySpatialSFX(elevatorRiseSFX);

        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
            yield return null;
        }

        yield return new WaitForSeconds(waitTime);

        PlaySpatialSFX(elevatorDropSFX);

        while (Vector3.Distance(transform.position, startPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, startPos, speed * Time.deltaTime);
            yield return null;
        }

        isMoving = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.5f, 0f, 1f, 0.2f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(0.5f, 0f, 1f, 1f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}