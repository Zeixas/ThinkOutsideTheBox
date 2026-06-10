using UnityEngine;
using System.Collections;

public class AmbushChair : MonoBehaviour
{
    [Header("Movement Settings")]
    public float popUpHeight = 2.5f;    
    public float slideDistance = 12f;  
    public float moveSpeed = 8f;       
    public float rotationSpeed = 600f; 

    [Header("Audio Settings")]
    [SerializeField] private AudioClip popUpSFX;
    [SerializeField] private AudioClip flyingLoopSFX;

    private AudioSource audioSource;
    private bool isTriggered = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void StartAmbush()
    {
        if (isTriggered) return;
        isTriggered = true;
        StartCoroutine(AmbushRoutine());
    }

    IEnumerator AmbushRoutine()
    {
        Vector3 startPos = transform.position;
        Vector3 peakPos = startPos + Vector3.up * popUpHeight;
        Vector3 finalPos = peakPos + Vector3.left * slideDistance;

        if (audioSource != null && popUpSFX != null)
        {
            audioSource.PlayOneShot(popUpSFX);
        }

        while (Vector3.Distance(transform.position, peakPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, peakPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        if (audioSource != null && flyingLoopSFX != null)
        {
            audioSource.clip = flyingLoopSFX;
            audioSource.loop = false; 
            audioSource.Play();
        }

        while (Vector3.Distance(transform.position, finalPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, finalPos, moveSpeed * 1.5f * Time.deltaTime);
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement moveScript = other.GetComponent<PlayerMovement>();
            if (moveScript != null && moveScript.isAlive)
            {
                if (audioSource != null && audioSource.isPlaying)
                {
                    audioSource.Stop();
                }

                moveScript.Die();
                Debug.Log("Jose was hit by the ambush chair!");
            }
        }
    }
}