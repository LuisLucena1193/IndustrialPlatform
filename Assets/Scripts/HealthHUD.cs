using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthHUD : MonoBehaviour
{
    public Image heartPrefab;
    public Color fullColor = Color.white;
    public Color emptyColor = Color.black;

    readonly List<Image> hearts = new List<Image>();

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

        while (hearts.Count < gm.maxHealth)
        {
            hearts.Add(Instantiate(heartPrefab, transform));
        }

        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].gameObject.SetActive(i < gm.maxHealth);
            hearts[i].color = i < gm.Health ? fullColor : emptyColor;
        }
    }
}