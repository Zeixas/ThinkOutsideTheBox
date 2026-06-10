using UnityEngine;

public class BananaPeelTrap : MonoBehaviour
{
    [Header("Visuals")]
    public GameObject bananaVisual; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerFeet"))
        {
            PlayerMovement playerMove = collision.GetComponentInParent<PlayerMovement>();
            Animator playerAnim = collision.GetComponentInParent<Animator>();
            Rigidbody2D rb = collision.GetComponentInParent<Rigidbody2D>();

            if (playerMove != null && playerMove.isAlive)
            {
                playerMove.isAlive = false;

                if (rb != null)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x * 1.2f, rb.linearVelocity.y);
                }

                if (playerAnim != null)
                {
                    playerAnim.SetTrigger("Die"); 
                }

                if (bananaVisual != null)
                {
                    bananaVisual.SetActive(false); 
                }

                GetComponent<Collider2D>().enabled = false;
                
                Debug.Log("Jose slipped on a banana!");
            }
        }
    }
}