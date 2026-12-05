using UnityEngine;
using UnityEngine.Tilemaps;

public class PlatformerPlayer : MonoBehaviour
{
    float horizontalInput;
    float verticalInput;
    public float moveSpeed;
    public float jumpForce;
    public float climbSpeed = 4f;

    public AudioClip hitSound;

    public AudioClip jumpSound;

    public AudioClip deathSound;
    public AudioSource sfxSource;
    public AudioClip[] climbSounds;

    [Header("Hang")]
    public KeyCode hangKey = KeyCode.C;
    public Vector2 hangOffset = new Vector2(0f, -0.5f);

    [Header("Knockback")]
    public Vector2 knockbackForce = new Vector2(5f, 4f);
    public float knockbackTime = 0.25f;
    float knockbackTimer = 0f;

    Rigidbody2D rb;
    Collider2D playerCollider;
    public bool canJump = false;
    public bool canClimb = false;
    public bool isClimbing = false;
    public bool canHang = false;
    public bool isHanging = false;

    float defaultGravity;
    Collider2D currentLadder;
    Transform currentHook;

    int playerLayer;
    int oneWayLayer;

    public Transform respawnPoint;

    public Animator animator;

    public SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        defaultGravity = rb.gravityScale;
        playerLayer = gameObject.layer;
        oneWayLayer = LayerMask.NameToLayer("OneWayPlatform");
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
        }

        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (!isHanging && !isClimbing && canHang && Input.GetKey(hangKey))
        {
            StartHanging();
        }
        else if (isHanging && !Input.GetKey(hangKey))
        {
            StopHanging();
        }

        bool pressUp = verticalInput > 0.1f;
        bool pressDown = verticalInput < -0.1f && canClimb && (!canJump || LadderContinuesBelow());

        if (canClimb && !isClimbing && !isHanging && (pressUp || pressDown))
        {
            StartClimbing();
        }

        if (canJump && !isClimbing && !isHanging)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                canJump = false;
                AudioSource.PlayClipAtPoint(jumpSound, Camera.main.transform.position, 1f);
            }
        }

        if (rb.linearVelocity.y < -2 && !isClimbing && !isHanging)
        {
            canJump = false;
        }

        if (transform.position.y < -5)
        {
            Death();
        }

        animator.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("isJumping", !canJump && !isClimbing && !isHanging);
        animator.SetBool("isClimbing", isClimbing);
        animator.SetBool("isHanging", isHanging);
        animator.speed = isClimbing && verticalInput == 0 ? 0f : 1f;
    }

    void FixedUpdate()
    {
        if (isHanging)
        {
            rb.linearVelocity = Vector2.zero;
            rb.MovePosition((Vector2)currentHook.position + hangOffset);
            return;
        }

        if (isClimbing)
        {
            rb.linearVelocity = new Vector2(0f, verticalInput * climbSpeed);
            return;
        }

        if (knockbackTimer > 0f)
        {
            return;
        }

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    void StartHanging()
    {
        isHanging = true;
        canJump = false;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        Physics2D.IgnoreLayerCollision(playerLayer, oneWayLayer, true);
    }

    void StopHanging()
    {
        if (!isHanging) return;

        isHanging = false;
        rb.gravityScale = defaultGravity;
        rb.linearVelocity = Vector2.zero;
        Physics2D.IgnoreLayerCollision(playerLayer, oneWayLayer, false);
    }

    void StartClimbing()
    {
        isClimbing = true;
        canJump = false;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.position = new Vector2(GetLadderCenterX(), rb.position.y);

        Physics2D.IgnoreLayerCollision(playerLayer, oneWayLayer, true);
    }

    void StopClimbing()
    {
        if (!isClimbing) return;

        isClimbing = false;
        rb.gravityScale = defaultGravity;
        Physics2D.IgnoreLayerCollision(playerLayer, oneWayLayer, false);
    }

    float GetLadderCenterX()
    {
        Tilemap tilemap = currentLadder.GetComponent<Tilemap>();
        if (tilemap == null)
        {
            return currentLadder.bounds.center.x;
        }

        Vector2 touchPoint = currentLadder.ClosestPoint(transform.position);
        Vector3Int cell = tilemap.WorldToCell(touchPoint);
        return tilemap.GetCellCenterWorld(cell).x;
    }

    bool LadderContinuesBelow()
    {
        float feetY = playerCollider.bounds.min.y;
        Vector2 pointBelowFeet = new Vector2(GetLadderCenterX(), feetY - 0.2f);
        return currentLadder.OverlapPoint(pointBelowFeet);
    }

    public void AddScore(int addedScore)
    {
        GameManager.Instance.AddScore(addedScore);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            canJump = true;
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (IsUnderFeet(collision))
            {
                StompEnemy(collision.gameObject);
            }
            else
            {
                Damage(collision.transform);
            }
            return;
        }

    }

    void StompEnemy(GameObject enemy)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.5f);
        AddScore(200);
        if (enemy.TryGetComponent<Zombie>(out Zombie zombie))
        {
            zombie.Die();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if ((isClimbing || isHanging) && collision.gameObject.layer == oneWayLayer)
        {
            return;
        }

        if (isClimbing && verticalInput < 0 && collision.gameObject.CompareTag("Ground") && IsUnderFeet(collision))
        {
            StopClimbing();
            canJump = true;
        }
    }

    bool IsUnderFeet(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                return true;
            }
        }
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("ladder"))
        {
            canClimb = true;
            currentLadder = collision;
        }

        if (collision.gameObject.CompareTag("hook"))
        {
            canHang = true;
            Transform grabPoint = collision.transform.Find("GrabPoint");
            currentHook = grabPoint != null ? grabPoint : collision.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("ladder"))
        {
            canClimb = false;
            currentLadder = null;
            StopClimbing();
        }

        if (collision.gameObject.CompareTag("hook"))
        {
            canHang = false;
        }
    }

    public void Damage(Transform source)
    {
        if (knockbackTimer > 0f) return;

        spriteRenderer.color = Color.red;
        Invoke("ResetColor", 0.5f);

        bool outOfHealth = GameManager.Instance.TakeDamage(1);
        AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position, 1f);

        if (outOfHealth)
        {
            Death();
            return;
        }

        StopClimbing();
        StopHanging();

        float direction = transform.position.x < source.position.x ? -1f : 1f;
        rb.linearVelocity = new Vector2(direction * knockbackForce.x, knockbackForce.y);
        canJump = false;
        knockbackTimer = knockbackTime;
    }

    void ResetColor()
    {
        spriteRenderer.color = Color.white;
    }

    public void Death()
    {
        if (GameManager.Instance.IsGameOver) return;

        StopClimbing();
        StopHanging();
        knockbackTimer = 0f;
        AudioSource.PlayClipAtPoint(deathSound, Camera.main.transform.position, 1f);

        bool gameOver = GameManager.Instance.LoseLife();
        if (gameOver) return;

        transform.position = respawnPoint.position;
        rb.linearVelocity = Vector2.zero;
    }

    public void PlayClimbStep()
{
    if (climbSounds.Length == 0) return;

    sfxSource.pitch = Random.Range(0.9f, 1.1f);
    sfxSource.PlayOneShot(climbSounds[Random.Range(0, climbSounds.Length)], 0.5f);
}
}
