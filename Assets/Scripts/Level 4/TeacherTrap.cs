using UnityEngine;
using System.Collections;

public class TeacherTrap : MonoBehaviour
{
    private enum TeacherState { Reading, Warning, Caught }
    private TeacherState currentState = TeacherState.Reading;

    [Header("Phase Durations")]
    [SerializeField] private float readingDuration = 4.0f;
    [SerializeField] private float warningDuration = 2.0f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip scanningWarningSFX;
    [SerializeField] private AudioClip catchScreamSFX;

    [Header("HARD PRECISION AUDIBILITY RANGE")]
    [SerializeField] private float safeAudibilityRangeRadius = 14.0f;

    private Animator anim;
    private PlayerMovement playerScript;
    private AudioSource audioSource;
    private Transform fallbackPlayerTransform;
    
    private bool isPlayerInRange = false;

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
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        
        FindFallbackPlayer();
        
        StartCoroutine(ClassroomRoutine());
    }

    private void FindFallbackPlayer()
    {
        if (fallbackPlayerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                fallbackPlayerTransform = playerObj.transform;
            }
        }
    }

    private IEnumerator ClassroomRoutine()
    {
        while (currentState != TeacherState.Caught)
        {
            currentState = TeacherState.Reading;
            StopWarningAudio(); 

            if (anim != null) anim.Play("Teacher_Reading");
            yield return new WaitForSeconds(readingDuration);

            if (currentState == TeacherState.Caught) yield break;

            currentState = TeacherState.Warning;
            if (anim != null) anim.Play("Teacher_Warning");
            
            if (scanningWarningSFX != null && audioSource != null)
            {
                audioSource.clip = scanningWarningSFX;
                audioSource.loop = true;
                audioSource.volume = 0f; 
                audioSource.Play();
            }

            yield return new WaitForSeconds(warningDuration);
        }
    }

    void Update()
    {
        ManageDynamicAudioVolume();

        if (currentState == TeacherState.Warning && isPlayerInRange && playerScript != null)
        {
            Vector2 currentInput = playerScript.GetMoveInput();
            bool isPressingButtons = Mathf.Abs(currentInput.x) > 0.05f || Mathf.Abs(currentInput.y) > 0.05f;

            if (isPressingButtons && playerScript.isAlive)
            {
                TriggerScreamKill();
            }
        }
    }

    private void ManageDynamicAudioVolume()
    {
        if (audioSource == null || !audioSource.isPlaying || currentState == TeacherState.Caught) return;

        if (playerScript != null) fallbackPlayerTransform = playerScript.transform;
        else FindFallbackPlayer();

        if (fallbackPlayerTransform != null)
        {
            Vector2 teacherPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 playerPos2D = new Vector2(fallbackPlayerTransform.position.x, fallbackPlayerTransform.position.y);
            float currentDistance = Vector2.Distance(teacherPos2D, playerPos2D);

            if (currentDistance <= safeAudibilityRangeRadius)
            {
                float targetVolume = 1f - (currentDistance / safeAudibilityRangeRadius);
                audioSource.volume = Mathf.Clamp01(targetVolume);
            }
            else
            {
                audioSource.volume = 0f; 
            }
        }
    }

    private void StopWarningAudio()
    {
        if (audioSource != null && audioSource.isPlaying && currentState != TeacherState.Caught)
        {
            audioSource.Stop();
            audioSource.clip = null;
            audioSource.volume = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerScript = other.GetComponent<PlayerMovement>();
            isPlayerInRange = true;
            Debug.Log("Jose entered the Teacher's vision range!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            playerScript = null;
            Debug.Log("Jose left the Teacher's vision range. Safe!");
        }
    }

    private void TriggerScreamKill()
    {
        currentState = TeacherState.Caught;
        StopAllCoroutines();

        if (catchScreamSFX != null && audioSource != null)
        {
            audioSource.Stop(); 
            audioSource.loop = false; 
            audioSource.clip = null;

            if (playerScript != null) fallbackPlayerTransform = playerScript.transform;
            if (fallbackPlayerTransform != null)
            {
                Vector2 teacherPos2D = new Vector2(transform.position.x, transform.position.y);
                Vector2 playerPos2D = new Vector2(fallbackPlayerTransform.position.x, fallbackPlayerTransform.position.y);
                float finalDistance = Vector2.Distance(teacherPos2D, playerPos2D);

                if (finalDistance <= safeAudibilityRangeRadius)
                {
                    float screamVolume = 1f - (finalDistance / safeAudibilityRangeRadius);
                    audioSource.PlayOneShot(catchScreamSFX, Mathf.Clamp01(screamVolume));
                }
            }
        }

        if (anim != null) anim.Play("Teacher_Caught");
        Debug.Log("CLASSROOM FAILURE: Teacher caught Jose moving inside her vision zone!");

        if (playerScript != null)
        {
            playerScript.Die(); 
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.15f); 
        Gizmos.DrawSphere(transform.position, safeAudibilityRangeRadius);
        Gizmos.color = new Color(1f, 0f, 0f, 0.7f);
        Gizmos.DrawWireSphere(transform.position, safeAudibilityRangeRadius);
    }
}