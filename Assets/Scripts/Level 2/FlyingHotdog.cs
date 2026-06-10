using UnityEngine;

public class FlyingHotdog : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 5f; 

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("PlayerFeet"))
        {
            PlayerMovement jose = collision.GetComponentInParent<PlayerMovement>();
            if (jose != null) jose.Die();
            
            Destroy(gameObject); 
        }
    }
}