using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public KeyCode playKey = KeyCode.Return;

    void Update()
    {
        if (Input.GetKeyDown(playKey))
        {
            Play();
        }
    }

    public void Play()
    {
        GameManager.Instance.RestartFromFirstLevel();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
