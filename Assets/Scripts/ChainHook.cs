using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class ChainHook : MonoBehaviour
{
    [Header("Points (must NOT be children of the hook)")]
    public Transform upPoint;
    public Transform downPoint;

    public UnityEvent onCycleComplete;

    public AudioSource audioSource;

    private bool playerInside = false;

    public GameObject toolTip;

    [Header("Movement")]
    public float speed = 2f;
    public float waitAtBottom = 2f;
    public float waitAtTop = 1f;
    public bool loop = false;

    [Header("Chain")]
    public SpriteRenderer chain;
    public float chainOffset = 0f;

    Rigidbody2D rb;
    bool isRunning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        transform.position = upPoint.position;
        UpdateChain();

        if (toolTip != null)
        {
            toolTip.SetActive(false);
        }
    }

    void Update()
    {
        UpdateChain();

        if (playerInside && Input.GetKeyDown(KeyCode.C))
        {
            toolTip.SetActive(false);
        }
    }

    public void Activate()
    {
        if (isRunning) return;
        StartCoroutine(MoveCycle());
    }

    IEnumerator MoveCycle()
    {
        isRunning = true;
        audioSource.Play();

        do
        {
            yield return MoveTo(downPoint.position);
            audioSource.Pause();
            yield return new WaitForSeconds(waitAtBottom);
            audioSource.UnPause();
            yield return MoveTo(upPoint.position);
            onCycleComplete.Invoke();

            if (loop) yield return new WaitForSeconds(waitAtTop);
        }
        while (loop);

        isRunning = false;
        audioSource.Stop();
    }

    IEnumerator MoveTo(Vector2 target)
    {
        while (Vector2.Distance(rb.position, target) > 0.01f)
        {
            Vector2 next = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
            rb.MovePosition(next);
            yield return new WaitForFixedUpdate();
        }

        rb.MovePosition(target);
    }

    void UpdateChain()
    {
        if (chain == null) return;

        float length = chain.transform.position.y - transform.position.y + chainOffset;
        chain.size = new Vector2(chain.size.x, Mathf.Max(0f, length));
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (toolTip != null)
            {
                toolTip.SetActive(true);
            }
        }

        playerInside = true;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (toolTip != null)
            {
                toolTip.SetActive(false);
            }
        }
    }
}