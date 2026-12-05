using UnityEngine;
using UnityEngine.Events;

public class Key : MonoBehaviour
{
    public UnityEvent onKeyCollected;
    public AudioClip pickupSound;

    bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;
        Destroy(gameObject);
        GameManager.Instance.AddKey();
        onKeyCollected.Invoke();

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.5f);
        }
    }
}
