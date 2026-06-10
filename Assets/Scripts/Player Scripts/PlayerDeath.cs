using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [Tooltip("The length of the death animation in seconds before the menu pops up.")]
    public float deathAnimationDuration = 1.9f; 

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap") || collision.gameObject.CompareTag("Cat"))
        {
            Die();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Trap") || collision.gameObject.CompareTag("Cat"))
        {
            Die();
        }
    }

    public void Die()
    {
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {

        }

        StartCoroutine(WaitAndDie());
    }

    private IEnumerator WaitAndDie()
    {

        yield return new WaitForSeconds(deathAnimationDuration);

        FindAnyObjectByType<PauseMenuManager>().TriggerDeath();

        gameObject.SetActive(false);
    }
}