using UnityEngine;
using UnityEngine.UI;

public class HeartHUD : MonoBehaviour
{
    [Header("Heart Sprites")]
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Sprite halfRedHeart;
    [SerializeField] private Sprite fullRedHeart;
    [SerializeField] private Sprite fullPinkHeart;

    [Header("UI")]
    [SerializeField] private Transform heartContainer;
    [SerializeField] private Vector2 heartSize = new Vector2(48, 48);

    [Header("Health Reference")]
    [SerializeField] private PlayerHealth playerHealth;

    private Image[] heartImages;

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        CreateHearts();
        UpdateHearts();
    }

    private void Update()
    {
        UpdateHearts();
    }

    private void CreateHearts()
    {
        heartImages = new Image[5];

        for (int i = 0; i < 5; i++)
        {
            GameObject heartObject = new GameObject("Heart_" + (i + 1));
            heartObject.transform.SetParent(heartContainer, false);

            Image image = heartObject.AddComponent<Image>();
            image.preserveAspect = true;

            RectTransform rectTransform = heartObject.GetComponent<RectTransform>();
            rectTransform.sizeDelta = heartSize;

            heartImages[i] = image;
        }
    }

    private void UpdateHearts()
    {
        if (playerHealth == null || heartImages == null)
            return;

        float health = playerHealth.CurrentHealth;

        // Each 20 HP above 100 converts one heart to pink.
        int pinkCount = Mathf.Clamp(
            Mathf.FloorToInt((health - 100f) / 20f),
            0,
            5
        );

        // Pink hearts occupy slots from the left.
        for (int i = 0; i < 5; i++)
        {
            if (i < pinkCount)
            {
                heartImages[i].sprite = fullPinkHeart;
                continue;
            }

            // The remaining slots represent the 100 HP base layer.
            int redIndex = i - pinkCount;
            float redHealth = Mathf.Min(health, 100f);
            float slotHealth = redHealth - (redIndex * 20f);

            if (slotHealth >= 20f)
                heartImages[i].sprite = fullRedHeart;
            else if (slotHealth >= 10f)
                heartImages[i].sprite = halfRedHeart;
            else
                heartImages[i].sprite = emptyHeart;
        }
    }
}