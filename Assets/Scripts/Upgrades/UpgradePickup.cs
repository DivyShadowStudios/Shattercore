
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class UpgradePickup : MonoBehaviour
{
    [Header("Upgrade")]
    [SerializeField] private UpgradeData upgrade;

    [Header("Pickup Protection")]
    [SerializeField] private float pickupDelay = 0.6f;

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool canCollect;

    private void Awake()
    {
        Collider2D pickupCollider = GetComponent<Collider2D>();
        pickupCollider.isTrigger = true;

        if (!spriteRenderer)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        UpdateVisual();
    }

    private void Start()
    {
        StartCoroutine(EnablePickup());
    }

    public void Initialize(UpgradeData data)
    {
        upgrade = data;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (spriteRenderer && upgrade != null)
            spriteRenderer.sprite = upgrade.icon;
    }

    private IEnumerator EnablePickup()
    {
        canCollect = false;

        yield return new WaitForSeconds(pickupDelay);

        canCollect = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canCollect || upgrade == null)
            return;

        if (!other.CompareTag("Player"))
            return;

        UpgradeManager manager = other.GetComponent<UpgradeManager>();

        if (manager == null)
            manager = UpgradeManager.Instance;

        if (manager == null)
        {
            Debug.LogWarning("UpgradeManager missing!");
            return;
        }

        manager.ApplyUpgrade(upgrade);
        Destroy(gameObject);
    }
}
