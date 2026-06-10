using UnityEngine;

public class ChairTrigger : MonoBehaviour
{
    private BreakingChair parentScript;

    void Start()
    {
        parentScript = GetComponentInParent<BreakingChair>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (parentScript != null)
            {
                parentScript.ActivateTrap(other.gameObject);
            }
        }
    }
}