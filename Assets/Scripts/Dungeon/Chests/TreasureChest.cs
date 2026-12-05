using UnityEngine;
using TMPro;

public class TreasureChest : MonoBehaviour
{
    [Header("Chest Settings")]
    public ChestType chestType;
    public int cost;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    public GameObject interactionPrompt;
    [SerializeField] private TMP_Text priceText;

    private ChestRoomController roomController;
    private bool playerInRange;
    private bool opened;

    public bool IsOpened => opened;

    public void Initialize(ChestRoomController controller, ChestType type)
    {
        roomController = controller;
        chestType = type;
        cost = GetCost(type);

        playerInRange = false;
        opened = false;

        if (priceText != null)
            priceText.text = cost.ToString();

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        Debug.Log($"Chest initialized: {type}, Cost: {cost}");
    }

    private int GetCost(ChestType type)
    {
        switch (type)
        {
            case ChestType.Weapon:
                return 15;

            case ChestType.Upgrade:
                return 20;

            case ChestType.RareWeapon:
                return 30;

            default:
                return 0;
        }
    }

    private void Update()
    {
        if (!playerInRange || opened || roomController == null)
            return;

        if (Input.GetKeyDown(interactKey))
        {
            Debug.Log($"E pressed on chest: {chestType}");
            roomController.TryOpenChest(this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    public void OpenChest()
    {
        opened = true;
        playerInRange = false;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayChestOpen();

        Debug.Log("Chest successfully claimed!");
    }

    public void DisableInteraction()
    {
        opened = true;
        playerInRange = false;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
