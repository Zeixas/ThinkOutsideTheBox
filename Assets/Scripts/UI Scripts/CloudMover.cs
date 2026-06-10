using UnityEngine;

public class CloudMover : MonoBehaviour
{
    public float speed = 20f;          
    public float leftBoundary = -1100f; 
    public float rightBoundary = 1100f; 

    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        rectTransform.anchoredPosition += Vector2.left * speed * Time.deltaTime;

        if (rectTransform.anchoredPosition.x < leftBoundary)
        {
            Vector2 newPos = rectTransform.anchoredPosition;
            newPos.x = rightBoundary;
            
            rectTransform.anchoredPosition = newPos;
        }
    }
}