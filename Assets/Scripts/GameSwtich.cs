using UnityEngine;
using UnityEngine.Events;

public class GameSwitch : MonoBehaviour
{
    private bool playerInside = false;

    private bool switchActivated = false;
    public UnityEvent onSwitchOn;
    public GameObject toolTip;
    public SpriteRenderer switchSpriteRenderer;
    public Sprite offSprite;
    public Sprite onSprite;

    void Start()
    {
        if (toolTip != null)
        {
            toolTip.SetActive(false);
        }
        ShowSprite(false);
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        if (!switchActivated && playerInside && Input.GetKeyDown(KeyCode.C))
        {
            switchActivated = true;
            onSwitchOn.Invoke();
            ShowSprite(true);
            if (toolTip != null)
            {
                toolTip.SetActive(false);
            }
        }
    }

    public void ResetSwitch()
    {
        switchActivated = false;
        ShowSprite(false);
    }

    void ShowSprite(bool on)
    {
        if (switchSpriteRenderer == null) return;

        Sprite sprite = on ? onSprite : offSprite;
        if (sprite != null)
        {
            switchSpriteRenderer.sprite = sprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (toolTip != null)
            {
                toolTip.SetActive(true);
            }
            playerInside = true;
        }
       
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (toolTip != null)
            {
                toolTip.SetActive(false);
            }
        }

        playerInside = false;
    }
}
