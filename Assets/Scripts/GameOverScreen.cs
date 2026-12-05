using System.Collections;
using TMPro;
using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
    public GameObject panel;
    public KeyCode restartKey = KeyCode.Return;

    void Start()
    {
        panel.SetActive(false);
        GameManager.Instance.OnGameOver += HandleGameOver;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameOver -= HandleGameOver;
        }
    }

    void Update()
    {
        if (panel.activeSelf && Input.GetKeyDown(restartKey))
        {
            Restart();
        }
    }

    void HandleGameOver()
    {
        panel.SetActive(true);
    }

    public void Restart()
    {
        GameManager.Instance.RestartGame();
    }
}