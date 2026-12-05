using UnityEngine;

public class PlayerGraphics : MonoBehaviour
{
    SpriteRenderer sr;
    PlatformerPlayer playerScript;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        playerScript = GetComponent<PlatformerPlayer>();
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        float horizontalInput = Input.GetAxis("Horizontal");

        if (horizontalInput > 0)
        {
            sr.flipX = false;
        }
        else if (horizontalInput < 0)
        {
            sr.flipX = true;
        }
    }
}
