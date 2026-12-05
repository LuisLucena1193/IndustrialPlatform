using UnityEngine;

public class LevelMusic : MonoBehaviour
{
    public AudioClip music;

    void Start()
    {
        if (MusicManager.Instance == null) return;

        MusicManager.Instance.PlayLoop(music);
    }
}
