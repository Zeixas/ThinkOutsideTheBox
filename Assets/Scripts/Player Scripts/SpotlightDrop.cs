using UnityEngine;

public class SpotlightDrop : MonoBehaviour
{
    [Header("Drop Settings")]
    [SerializeField] private float startingHeight = 5f;
    
    [SerializeField] private float dropSpeed = 3f;

    private Vector3 targetLocalPosition;
    private bool isDropping = false;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        targetLocalPosition = transform.localPosition;
        
        transform.localPosition = new Vector3(targetLocalPosition.x, targetLocalPosition.y + startingHeight, targetLocalPosition.z);
        if (spriteRenderer != null) spriteRenderer.enabled = false;
    }

    void Update()
    {
        if (!isDropping) return;

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetLocalPosition, Time.deltaTime * dropSpeed);

        if (Vector3.Distance(transform.localPosition, targetLocalPosition) < 0.01f)
        {
            transform.localPosition = targetLocalPosition;
            isDropping = false;
        }
    }

    public void StartDrop()
    {
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        isDropping = true;
    }
}