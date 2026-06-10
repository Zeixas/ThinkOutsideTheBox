using UnityEngine;
using Unity.Cinemachine; 

public class TransitionTrigger : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Vector3 targetPosition = new Vector3(37.71f, -2.52f, 0f);

    [Header("Camera Room Swap")]
    public CinemachineConfiner2D confiner; 
    public PolygonCollider2D secondAreaBounds;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerFeet"))
        {
            GameObject player = collision.transform.parent.gameObject;
            PlayerMovement playerMove = player.GetComponent<PlayerMovement>();

            if (playerMove != null && playerMove.isAlive)
            {
                player.transform.position = targetPosition;

                if (confiner != null && secondAreaBounds != null)
                {
                    confiner.BoundingShape2D = secondAreaBounds;
                    
                    confiner.InvalidateBoundingShapeCache();
                }

                RocketChaser professor = FindAnyObjectByType<RocketChaser>();
                if (professor != null)
                {
                    professor.StartChase();
                    Debug.Log("Evil Professor Awakened at Part 2!");
                }
                else
                {
                    Debug.LogWarning("TransitionTrigger couldn't find an Evil Professor object with a RocketChaser script attached!");
                }

                GetComponent<Collider2D>().enabled = false;
            }
        }
    }
}