using UnityEngine;

public class Zombie : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public float speed = 2f;

    public SpriteRenderer spriteRenderer;

    public GameObject DeathEffectPrefab;

    public AudioClip[] deathSounds;
    [Range(0f, 1f)] public float deathVolume = 1f;

    [Header("Corazón")]
        public HeartPickup heartPrefab;
        [Range(0f, 1f)] public float heartDropChance = 0.3f;
    void Start()
    {
        transform.position = startPoint.position;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, endPoint.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, endPoint.position) < 0.1f)
        {
            Transform temp = startPoint;
            startPoint = endPoint;
            endPoint = temp;
        }
        if (transform.position.x < endPoint.position.x)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }
    }

    public void Die()
    {
        Destroy(gameObject);
        Instantiate(DeathEffectPrefab, transform.position, Quaternion.identity);
        if (deathSounds.Length > 0)
        {
            AudioClip clip = deathSounds[Random.Range(0, deathSounds.Length)];
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, deathVolume);
        }
        if (heartPrefab != null && Random.value < heartDropChance)
            {
                Instantiate(heartPrefab, transform.position + Vector3.up * 0.3f, Quaternion.identity);
            }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // walk the other way
            Transform temp = startPoint;
            startPoint = endPoint;
            endPoint = temp;
        }
    }
}
