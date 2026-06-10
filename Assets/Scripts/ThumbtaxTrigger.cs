using UnityEngine;

public class ThumbtaxTrigger : MonoBehaviour
{
    private bool playerInside = false;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = false;
    }

    public bool IsPlayerInside()
    {
        return playerInside;
    }
}