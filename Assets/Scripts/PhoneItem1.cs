using UnityEngine;

public class PhoneItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement jose = other.GetComponent<PlayerMovement>();
            if (jose != null)
            {
                jose.Celebrate();
            }
            Destroy(gameObject);
            Debug.Log("Phone collected! Celebration starting...");
        }
    }
}