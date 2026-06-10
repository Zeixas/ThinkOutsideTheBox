using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 moveInput; 
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpingPower = 16f;
    private SpriteRenderer spriteRenderer; 

    public bool isAlive = true;

    [Header("Death Timer Configuration")]
    [Tooltip("How many seconds the death animation lasts before the menu opens")]
    [SerializeField] private float deathAnimationDuration = 1.5f;

    [SerializeField] private Rigidbody2D rb = default;
    [SerializeField] private Transform groundCheck = default;
    [SerializeField] private LayerMask groundLayer = default;

    [Header("UI Reference Pipeline")]
    [Tooltip("Drag your 'Winning Panel' or 'Winning Menu' GameObject from the Hierarchy straight into this slot box!")]
    [SerializeField] private GameObject winMenuObject;

    [Header("Player Footsteps Audio")]
    [Tooltip("Drag your walking/footstep sound effect asset file right here!")]
    [SerializeField] private AudioClip walkSFX;
    [Tooltip("How fast the footsteps repeat. Smaller number = faster footsteps (e.g., 0.3f)")]
    [SerializeField] private float footstepRate = 0.35f;

    [Header("Player Jump Audio")]
    [Tooltip("Drag your jumping / lift-off sound effect asset file right here!")]
    [SerializeField] private AudioClip jumpSFX;

    [Header("Player Death Audio")]
    [Tooltip("Drag your death scream / hit sound effect asset file right here!")]
    [SerializeField] private AudioClip deathSFX;
    
    private AudioSource footstepSource;
    private AudioSource actionSource;
    private float footstepTimer = 0f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        AudioSource[] existingSources = GetComponents<AudioSource>();
        
        if (existingSources.Length > 0) footstepSource = existingSources[0];
        else footstepSource = gameObject.AddComponent<AudioSource>();

        if (existingSources.Length > 1) actionSource = existingSources[1];
        else actionSource = gameObject.AddComponent<AudioSource>();

        footstepSource.playOnAwake = false;
        footstepSource.loop = false;

        actionSource.playOnAwake = false;
        actionSource.loop = false;
    }

    public void OnMove(InputValue value)
    {
        if (!isAlive) { moveInput = Vector2.zero; return; }
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (!isAlive || rb.bodyType == RigidbodyType2D.Static) return;

        if (value.isPressed && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);

            if (actionSource != null && jumpSFX != null)
            {
                if (footstepSource != null) 
                {
                    footstepSource.Stop();
                    footstepSource.clip = null; 
                }
                
                actionSource.PlayOneShot(jumpSFX);
            }
        }
    }

    private void FixedUpdate()
    {
        if (rb == null || !isAlive || rb.bodyType == RigidbodyType2D.Static) return;

        rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
        
        bool isMovingHorizontally = Mathf.Abs(moveInput.x) > 0.1f;
        bool grounded = IsGrounded();

        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("isWalking", isMovingHorizontally);
            anim.SetBool("isGrounded", grounded);
        }

        Flip();

        if (isMovingHorizontally && grounded)
        {
            footstepTimer += Time.fixedDeltaTime;
            if (footstepTimer >= footstepRate)
            {
                PlayFootstep();
                footstepTimer = 0f; 
            }
        }
        else
        {
            if (footstepSource != null && footstepSource.clip != null)
            {
                footstepSource.Stop();
                footstepSource.clip = null;
            }
            footstepTimer = footstepRate; 
        }
    }

    private void PlayFootstep()
    {
        if (footstepSource != null && walkSFX != null)
        {
            footstepSource.clip = walkSFX;
            footstepSource.Play();
        }
    }

    private bool IsGrounded() => Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

    private void Flip()
    {
        if (moveInput.x < 0f) spriteRenderer.flipX = true;
        else if (moveInput.x > 0f) spriteRenderer.flipX = false;
    }

    public void Die() 
    {
        if (isAlive)
        {
            isAlive = false;
            
            if (footstepSource != null) footstepSource.Stop();
            if (actionSource != null) actionSource.Stop();

            if (actionSource != null && deathSFX != null)
            {
                actionSource.PlayOneShot(deathSFX);
            }

            rb.linearVelocity = Vector2.zero; 
            rb.bodyType = RigidbodyType2D.Static; 
            
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            Animator anim = GetComponent<Animator>();
            if (anim != null) anim.Play("DeathAnim");

            SpotlightDrop lightScript = GetComponentInChildren<SpotlightDrop>(true);
            if (lightScript != null)
            {
                lightScript.StartDrop();
            }

            StartCoroutine(WaitAndDie());
        }
    }

    private IEnumerator WaitAndDie()
    {
        yield return new WaitForSeconds(deathAnimationDuration);

        PauseMenuManager pauseManager = FindAnyObjectByType<PauseMenuManager>();
        if (pauseManager != null)
        {
            pauseManager.TriggerDeath();
        }
        else
        {
            Debug.LogError("CRITICAL ERROR: Jose cannot find a PauseMenuManager in this scene!");
        }
    }

    public void Celebrate()
    {
        if (!isAlive) return;
        isAlive = false; 

        if (footstepSource != null) footstepSource.Stop();
        if (actionSource != null) actionSource.Stop();

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static; 

        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.Play("JoseWin"); 

        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (sceneName.Contains("1")) ProgressManager.UnlockNextLevel(2); 
        if (sceneName.Contains("2")) ProgressManager.UnlockNextLevel(3); 
        if (sceneName.Contains("3")) ProgressManager.UnlockNextLevel(4); 

        Debug.Log("Attendance Recorded! Progress Saved.");
        StartCoroutine(WaitAndShowVictory());
    }

    private IEnumerator WaitAndShowVictory()
    {
        yield return new WaitForSeconds(2f);

        if (winMenuObject != null)
        {
            winMenuObject.SetActive(true);
        }
        else
        {
            GameObject victoryScreen = null;
            Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
            foreach (Transform t in allTransforms)
            {
                if (t.gameObject.name.Trim() == "Winning Panel" || t.gameObject.name.Trim() == "Winning Menu")
                {
                    victoryScreen = t.gameObject;
                    break;
                }
            }

            if (victoryScreen != null)
            {
                victoryScreen.SetActive(true);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Cat") || collision.gameObject.CompareTag("Trap"))
        {
            Die();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Cat") || other.CompareTag("Trap"))
        {
            Die();
        }
    }

    public bool IsGroundedPublic()
    {
        return IsGrounded();
    }

    public Vector2 GetMoveInput()
    {
        return moveInput;
    }
}