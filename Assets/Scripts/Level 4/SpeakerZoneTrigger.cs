using UnityEngine;

public class SpeakerZoneTrigger : MonoBehaviour
{
    [Tooltip("Drag your main Speaker Wall object here from the Hierarchy list slot!")]
    [SerializeField] private SpeakerTrap speakerScript;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && speakerScript != null)
        {
            speakerScript.ActivateTrap(other.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && speakerScript != null)
        {
            speakerScript.DeactivateTrap();
        }
    }
}