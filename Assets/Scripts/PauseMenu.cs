using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public KeyCode pauseKey = KeyCode.Escape;

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (!Input.GetKeyDown(pauseKey)) return;
        if (GameManager.Instance.IsGameOver) return;

        if (GameManager.Instance.IsPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        GameManager.Instance.SetPaused(true);
        panel.SetActive(true);
    }

    public void Resume()
    {
        GameManager.Instance.SetPaused(false);
        panel.SetActive(false);
    }

    public void QuitToMenu()
    {
        GameManager.Instance.GoToMenu();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
