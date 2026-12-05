using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeysHUD : MonoBehaviour
{
    public Image keyPrefab;
    public Sprite emptyKeySprite;
    public Sprite fullKeySprite;

    readonly List<Image> keys = new List<Image>();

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

        while (keys.Count < gm.keysNeeded)
        {
            keys.Add(Instantiate(keyPrefab, transform));
        }

        for (int i = 0; i < keys.Count; i++)
        {
            keys[i].gameObject.SetActive(i < gm.keysNeeded);
            keys[i].sprite = i < gm.Keys ? fullKeySprite : emptyKeySprite;
        }
    }
}
