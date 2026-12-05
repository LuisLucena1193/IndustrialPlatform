using UnityEngine;

public class WinScreen : MonoBehaviour
{
    public GameObject panel;
    public KeyCode restartKey = KeyCode.Return;

    void Start()
    {
        panel.SetActive(false);
        GameManager.Instance.OnWin += HandleWin;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWin -= HandleWin;
        }
    }

    void Update()
    {
        if (panel.activeSelf && Input.GetKeyDown(restartKey))
        {
            Restart();
        }
    }

    void HandleWin()
    {
        panel.SetActive(true);
    }

    public void Restart()
    {
        GameManager.Instance.RestartFromFirstLevel();
    }
}
