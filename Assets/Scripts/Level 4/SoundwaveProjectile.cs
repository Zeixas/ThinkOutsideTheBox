using UnityEngine;

public class SoundwaveProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = -transform.right * speed;
        }
        Destroy(gameObject, 3f); 
    }
}