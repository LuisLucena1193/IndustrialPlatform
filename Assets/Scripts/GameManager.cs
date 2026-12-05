using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Valores iniciales")]
    public int startLives = 3;
    public int maxHealth = 3;
    public int keysNeeded = 3;
    public int firstLevelIndex = 1;

    public int Score { get; private set; }
    public int Keys { get; private set; }
    public int Health { get; private set; }
    public int Lives { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsPlaying => !IsGameOver && !IsPaused;

    public event Action OnStatsChanged;

    public event Action OnGameOver;

    public event Action OnWin;

    public event Action OnAllKeysCollected;

    bool restartPending = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        ResetGame();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Keys = 0;

        if (!restartPending)
        {
            OnStatsChanged?.Invoke();
            return;
        }

        restartPending = false;
        ResetGame();
    }

    public void ResetGame()
    {
        Score = 0;
        Keys = 0;
        Lives = startLives;
        Health = maxHealth;
        IsGameOver = false;
        OnStatsChanged?.Invoke();
    }

    public void AddScore(int amount)
    {
        Score += amount;
        OnStatsChanged?.Invoke();
        if (Score % 1000 == 0)
        {
            AddLife();
        }
    }

    public void AddKey()
    {
        if (Keys >= keysNeeded) return;

        Keys++;
        OnStatsChanged?.Invoke();

        if (Keys == keysNeeded)
        {
            OnAllKeysCollected?.Invoke();
        }
    }

    public bool TakeDamage(int amount = 1)
    {
        Health = Mathf.Max(0, Health - amount);
        OnStatsChanged?.Invoke();
        return Health <= 0;
    }

    public void Heal(int amount = 1)
    {
        Health = Mathf.Min(maxHealth, Health + amount);
        OnStatsChanged?.Invoke();
    }

    public void AddLife()
    {
        Lives++;
        OnStatsChanged?.Invoke();
    }

    public bool LoseLife()
    {
        if (IsGameOver) return true;

        Lives--;

        if (Lives <= 0)
        {
            Lives = 0;
            GameOver();
            return true;
        }

        Health = maxHealth;
        OnStatsChanged?.Invoke();
        return false;
    }

    void GameOver()
    {
        IsGameOver = true;
        Time.timeScale = 0f;
        OnStatsChanged?.Invoke();
        OnGameOver?.Invoke();
    }

    public void Win()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        Time.timeScale = 0f;
        OnWin?.Invoke();
    }

    public void SetPaused(bool paused)
    {
        if (IsGameOver) return;

        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
    }

    public void GoToMenu()
    {
        RestartAt(0);
    }

    public void RestartGame()
    {
        RestartAt(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartFromFirstLevel()
    {
        RestartAt(firstLevelIndex);
    }

    void RestartAt(int buildIndex)
    {
        if (restartPending) return;

        restartPending = true;
        IsPaused = false;
        AudioListener.pause = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(buildIndex);
    }
}
