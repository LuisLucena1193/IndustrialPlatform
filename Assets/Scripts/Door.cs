using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public Sprite openDoorTopSprite;
    public Sprite openDoorBottomSprite;

    public bool isOpen = false;
    public bool playerInside = false;

    void Start()
    {
        GameManager.Instance.OnAllKeysCollected += OpenDoor;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnAllKeysCollected -= OpenDoor;
        }
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        bool isPlayerPressingUp = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
        if (playerInside && isPlayerPressingUp && isOpen)
        {
            int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextLevel < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextLevel);
            }
            else
            {
                GameManager.Instance.Win();
            }
        }
    }

    public void OpenDoor()
    {
        SpriteRenderer[] spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        isOpen = true;
        foreach (SpriteRenderer sr in spriteRenderers)
        {
            if (sr.gameObject.name == "DoorTop")
            {
                sr.sprite = openDoorTopSprite;
            }
            else if (sr.gameObject.name == "DoorBottom")
            {
                sr.sprite = openDoorBottomSprite;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}
