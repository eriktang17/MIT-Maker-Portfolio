using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthMaskUI : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth target;

    [Header("Sprites / Colors")]
    public Sprite fullSprite;
    public Sprite emptySprite;
    public Color fullColor = Color.white;
    public Color emptyColor = Color.gray;

    [Header("Layout")]
    public Vector2 iconSize = new Vector2(32, 32);
    public float spacing = 8f;

    private readonly List<Image> icons = new List<Image>();
    private int builtForMax = -1;

    void Awake()
    {
        // Try to find the player AFTER the PlayerSpawner Awake runs
        // (we don't use DontDestroyOnLoad)
    }

    void Start()
    {
        FindPlayer();
        SetupListener();
        BuildIcons();
        Refresh();
    }

    void OnEnable()
    {
        // In case player spawns slightly late
        FindPlayer();
        SetupListener();
    }

    void OnDisable()
    {
        if (target != null)
            target.OnHealthChanged -= Refresh;
    }

    private void FindPlayer()
    {
        if (target != null) return;

        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            target = playerObj.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogWarning("HealthMaskUI: No Player found in scene!");
        }
    }

    private void SetupListener()
    {
        if (target == null) return;

        // Avoid double subscription
        target.OnHealthChanged -= Refresh;
        target.OnHealthChanged += Refresh;
    }

    private void BuildIcons()
    {
        if (target == null) return;

        if (builtForMax == target.maxHP) return;

        // Clear existing icons
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        icons.Clear();

        for (int i = 0; i < target.maxHP; i++)
        {
            var go = new GameObject($"Mask_{i + 1}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);

            var img = go.GetComponent<Image>();
            img.sprite = fullSprite != null ? fullSprite : emptySprite;
            img.color = fullColor;
            img.preserveAspect = true;

            var rect = img.GetComponent<RectTransform>();
            rect.sizeDelta = iconSize;
            rect.anchoredPosition =
                new Vector2(i * (iconSize.x + spacing), 0);

            icons.Add(img);
        }

        builtForMax = target.maxHP;
    }

    private void Refresh()
    {
        if (target == null) return;

        // Rebuild icons if max HP changed
        if (builtForMax != target.maxHP)
            BuildIcons();

        for (int i = 0; i < icons.Count; i++)
        {
            bool filled = i < target.currentHP;
            var img = icons[i];

            if (fullSprite != null && emptySprite != null)
            {
                img.sprite = filled ? fullSprite : emptySprite;
                img.color = Color.white;
            }
            else
            {
                img.color = filled ? fullColor : emptyColor;
            }
        }
    }
}
