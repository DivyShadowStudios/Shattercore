
using UnityEngine;
using System.Collections;

public class EnemySpawnEffect : MonoBehaviour
{
    [Header("Outer Ring")]
    [SerializeField] private int ringPixelCount = 20;
    [SerializeField] private float ringDistance = 1.2f;
    [SerializeField] private float ringPixelSize = 0.16f;

    [Header("Centre Cloud")]
    [SerializeField] private int cloudPixelCount = 35;
    [SerializeField] private float cloudRadius = 0.45f;
    [SerializeField] private float cloudPixelSize = 0.12f;

    [Header("Animation")]
    [SerializeField] private float duration = 0.45f;

    private static Sprite pixelSprite;

    private SpriteRenderer[] ringPixels;
    private SpriteRenderer[] cloudPixels;

    private Vector2[] ringDirections;
    private Vector2[] cloudDirections;

    private float[] ringSizes;
    private float[] cloudSizes;
    private Vector2[] cloudOffsets;

    private Color effectColor;

    private void Awake()
    {
        CreateSprite();
    }

    private void CreateSprite()
    {
        if (pixelSprite != null)
            return;

        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();

        pixelSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    public void Play(Color color)
    {
        effectColor = color;

        CreateRing();
        CreateCloud();

        StartCoroutine(AnimateBurst());
    }

    private void CreateRing()
    {
        ringPixels = new SpriteRenderer[ringPixelCount];
        ringDirections = new Vector2[ringPixelCount];
        ringSizes = new float[ringPixelCount];

        for (int i = 0; i < ringPixelCount; i++)
        {
            GameObject pixel = CreatePixel("RingPixel");

            ringPixels[i] = pixel.GetComponent<SpriteRenderer>();

            float angle = (360f / ringPixelCount) * i;

            ringDirections[i] = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            ringSizes[i] = Random.Range(0.7f, 1.4f);
        }
    }

    
    private void CreateCloud()
    {
        int gridSize = 13;
        float spacing = cloudPixelSize * 1.15f;

        System.Collections.Generic.List<SpriteRenderer> cloudList =
            new System.Collections.Generic.List<SpriteRenderer>();

        System.Collections.Generic.List<Vector2> offsetList =
            new System.Collections.Generic.List<Vector2>();

        System.Collections.Generic.List<float> sizeList =
            new System.Collections.Generic.List<float>();

        for (int x = -gridSize / 2; x <= gridSize / 2; x++)
        {
            for (int y = -gridSize / 2; y <= gridSize / 2; y++)
            {
                Vector2 position = new Vector2(x, y);

                float distance = position.magnitude;

                float edgeVariation = Random.Range(-1.5f, 1.5f);

                if (distance > gridSize / 2f + edgeVariation)
                    continue;

                if (Random.value < 0.12f && distance > 2f)
                    continue;

                GameObject pixel = CreatePixel("CloudPixel");

                cloudList.Add(pixel.GetComponent<SpriteRenderer>());

                offsetList.Add(position * spacing);

                sizeList.Add(Random.Range(0.85f, 1.25f));
            }
        }

        cloudPixels = cloudList.ToArray();
        cloudOffsets = offsetList.ToArray();
        cloudSizes = sizeList.ToArray();

        cloudDirections = new Vector2[cloudPixels.Length];

        for (int i = 0; i < cloudDirections.Length; i++)
        {
            cloudDirections[i] = Random.insideUnitCircle.normalized;
        }
    }


    private GameObject CreatePixel(string objectName)
    {
        GameObject pixel = new GameObject(objectName);
        pixel.transform.SetParent(transform);

        SpriteRenderer sr = pixel.AddComponent<SpriteRenderer>();
        sr.sprite = pixelSprite;
        sr.color = effectColor;
        sr.sortingOrder = 100;

        pixel.transform.localScale = Vector3.zero;

        return pixel;
    }

    private IEnumerator AnimateBurst()
    {
        float timer = 0f;

        while (timer < duration)
        {
            float t = timer / duration;

            float fade = 1f - t;

            for (int i = 0; i < ringPixels.Length; i++)
            {
                SpriteRenderer sr = ringPixels[i];

                if (sr == null)
                    continue;

                sr.transform.localPosition =
                    ringDirections[i] * ringDistance * t;

                sr.transform.localScale =
                    Vector3.one * ringPixelSize * ringSizes[i];

                Color c = effectColor;
                c.a = fade;
                sr.color = c;
            }

            
        for (int i = 0; i < cloudPixels.Length; i++)
        {
            SpriteRenderer sr = cloudPixels[i];

            if (sr == null)
                continue;

            float cloudExpansion = Mathf.Lerp(0.85f, 1.35f, t);

            Vector2 drift = cloudDirections[i] * 0.12f * t;

            sr.transform.localPosition =
                cloudOffsets[i] * cloudExpansion + drift;

            float scale = Mathf.Lerp(1f, 0.65f, t);

            sr.transform.localScale =
                Vector3.one * cloudPixelSize * cloudSizes[i] * scale;

            Color c = effectColor;
            c.a = fade;
            sr.color = c;
        }


            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}
