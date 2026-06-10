using UnityEngine;

public class AmbushTrigger : MonoBehaviour
{
    [Tooltip("Drag the AmbushChair object from the Hierarchy into this slot")]
    public AmbushChair trapToActivate;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (trapToActivate != null)
            {
                trapToActivate.StartAmbush();
            }
        }
    }
}