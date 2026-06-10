using UnityEngine;

public class ElevateTrigger : MonoBehaviour
{
    public TrollElevator platform; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (platform != null) platform.TriggerMove();
            
            Destroy(gameObject); 
        }
    }
}