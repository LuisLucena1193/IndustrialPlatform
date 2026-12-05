using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HeartPickup : MonoBehaviour
{
    [Header("Salto inicial")]
    public Vector2 upSpeedRange = new Vector2(4f, 6f);
    public Vector2 sideSpeedRange = new Vector2(1.5f, 3f);

    [Header("Recoger")]
    public int healAmount = 1;
    public float pickupDelay = 0.4f;
    public int scoreWhenFull = 200;
    public GameObject pickupEffect;
    public AudioClip pickupSound;

    [Header("Tiempo de vida")]
    public float lifetime = 8f;
    public float blinkTime = 2f;
    public float blinkInterval = 0.1f;

    [Header("Flotar al quedarse quieto")]
    public float floatHeight = 0.05f;
    public float floatSpeed = 3f;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;

    float age = 0f;
    float stillTime = 0f;
    float floatTime = 0f;
    bool isFloating = false;
    bool collected = false;
    Vector2 restPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        float side = Random.value < 0.5f ? -1f : 1f;
        float sideSpeed = Random.Range(sideSpeedRange.x, sideSpeedRange.y);
        float upSpeed = Random.Range(upSpeedRange.x, upSpeedRange.y);
        rb.linearVelocity = new Vector2(side * sideSpeed, upSpeed);
    }

    void Update()
    {
        age += Time.deltaTime;

        if (age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        float timeLeft = lifetime - age;
        if (timeLeft <= blinkTime)
        {
            spriteRenderer.enabled = Mathf.FloorToInt(timeLeft / blinkInterval) % 2 == 0;
        }
    }

    void FixedUpdate()
    {
        if (isFloating)
        {
            floatTime += Time.fixedDeltaTime;
            float offset = (1f - Mathf.Cos(floatTime * floatSpeed)) * floatHeight;
            rb.MovePosition(restPosition + new Vector2(0f, offset));
            return;
        }

        if (rb.linearVelocity.sqrMagnitude < 0.01f)
        {
            stillTime += Time.fixedDeltaTime;
            if (stillTime > 0.15f)
            {
                StartFloating();
            }
        }
        else
        {
            stillTime = 0f;
        }
    }

    void StartFloating()
    {
        isFloating = true;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        restPosition = rb.position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryCollect(other);
    }

    void TryCollect(Collider2D other)
    {
        if (collected) return;
        if (age < pickupDelay) return;
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance;
        collected = true;

        if (gm.Health >= gm.maxHealth)
        {
            gm.AddScore(scoreWhenFull);
        }
        else
        {
            gm.Heal(healAmount);
        }

        if (pickupEffect != null)
        {
            Instantiate(pickupEffect, transform.position, pickupEffect.transform.rotation);
        }

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 1f);
        }

        Destroy(gameObject);
    }
}
