using UnityEngine;

public class CeilingTrigger : MonoBehaviour
{
    public CeilingDrop trapToActivate;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (trapToActivate != null)
            {
                trapToActivate.StartDrop();
            }
        }
    }
}