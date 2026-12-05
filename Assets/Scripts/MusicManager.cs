using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    public AudioClip gameOverClip;
    public AudioClip winClip;

    AudioSource source;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        source = GetComponent<AudioSource>();
    }

    void Start()
    {
        GameManager.Instance.OnGameOver += PlayGameOver;
        GameManager.Instance.OnWin += PlayWin;
    }

    void OnDestroy()
    {
        if (Instance != this || GameManager.Instance == null) return;

        GameManager.Instance.OnGameOver -= PlayGameOver;
        GameManager.Instance.OnWin -= PlayWin;
    }

    public void PlayLoop(AudioClip clip)
    {
        if (clip == null) return;
        if (source.clip == clip && source.isPlaying) return;

        source.clip = clip;
        source.loop = true;
        source.Play();
    }

    void PlayOnce(AudioClip clip)
    {
        source.Stop();
        if (clip == null) return;

        source.clip = clip;
        source.loop = false;
        source.Play();
    }

    void PlayGameOver()
    {
        PlayOnce(gameOverClip);
    }

    void PlayWin()
    {
        PlayOnce(winClip);
    }
}
