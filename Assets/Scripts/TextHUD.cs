using UnityEngine;
using TMPro;

public class LivesHUD : MonoBehaviour
{
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        GameManager.Instance.OnStatsChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStatsChanged -= Refresh;
        }
    }

    void Refresh()
    {
        GameManager gm = GameManager.Instance;

        livesText.text = $"x {gm.Lives}";
        scoreText.text = $"Score: {gm.Score}";
    }
}