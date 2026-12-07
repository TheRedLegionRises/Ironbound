
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class EquipmentMenuUI : MonoBehaviour
{
    [Header("References")]
    public EquipmentSystem equipmentSystem;
    public GameObject equipMenu;

    [Header("Inventory")]
    public Transform inventoryContent;
    public InventoryItemUI inventoryItemPrefab;

    [Header("Equipment Slots")]
    public EquipmentSlotUI[] equipmentSlots;

    [Header("Selected Item Details")]
    public TMP_Text selectedItemName;
    public TMP_Text selectedItemDescription;
    public TMP_Text selectedItemStats;
    public TMP_Text selectedItemAbilities;

    [Header("Buttons")]
    public Button equipButton;
    public Button unequipButton;

    private EquipmentItem selectedItem;
    private EquipmentSlot? selectedEquippedSlot;

    // void Awake()
    // {
    //     equipmentSystem = PlayerDataManager.Instance.equipmentSystem;
    // }
    void Start()
    {
        equipmentSystem = PlayerDataManager.Instance.equipmentSystem;
        equipButton.onClick.AddListener(EquipSelectedItem);
        unequipButton.onClick.AddListener(UnequipSelectedItem);

        RefreshUI();
        ClearSelection();
    }

    public void OpenEquipMenu()
    {
        equipmentSystem = PlayerDataManager.Instance.equipmentSystem;

        if (equipmentSystem == null)
        {
            Debug.LogError("EquipmentSystem could not be found!");
            return;
        }

        equipMenu.SetActive(true);
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (equipmentSystem == null)
            return;

        // Clear existing inventory buttons.
        foreach (Transform child in inventoryContent)
            Destroy(child.gameObject);

        // Populate inventory.
        foreach (EquipmentItem item in equipmentSystem.inventory)
        {
            if (item == null)
                continue;

            InventoryItemUI itemUI = Instantiate(inventoryItemPrefab, inventoryContent);

            itemUI.Setup(item, SelectInventoryItem);
        }

        // Refresh equipment slots.
        foreach (EquipmentSlotUI slotUI in equipmentSlots)
        {
            if (slotUI == null)
                continue;

            EquipmentItem equippedItem = equipmentSystem.GetEquippedItem(slotUI.slot);

            Debug.Log("Updating slot: " + slotUI.slot);

            slotUI.Setup(equippedItem, SelectEquippedItem);
        }
    }

    void SelectInventoryItem(EquipmentItem item)
    {
        selectedItem = item;
        selectedEquippedSlot = null;

        DisplaySelectedItem();

        equipButton.interactable = item != null;
        unequipButton.interactable = false;
    }

    void SelectEquippedItem(EquipmentSlot slot, EquipmentItem item)
    {
        selectedItem = item;
        selectedEquippedSlot = slot;

        if (item == null)
        {
            ClearSelection();
            return;
        }

        DisplaySelectedItem();

        equipButton.interactable = false;
        unequipButton.interactable = true;
    }

    void DisplaySelectedItem()
    {
        if (selectedItem == null)
            return;

        selectedItemName.text = selectedItem.itemName;
        selectedItemDescription.text = selectedItem.description;

        selectedItemStats.text =
            "Damage Bonus: " + selectedItem.damageBonus +
            "\nArmor Bonus: " + selectedItem.armorBonus +
            "\nMax Health Bonus: " + selectedItem.maxHealthBonus;

        selectedItemAbilities.text =
            "Abilities: " + selectedItem.abilities.Count +
            "\nAttack Options: " + selectedItem.attackOptions.Count;
    }

    void EquipSelectedItem()
    {
        if (selectedItem == null)
            return;

        bool equipped = equipmentSystem.EquipItem(selectedItem);

        if (!equipped)
        {
            Debug.Log("Could not equip item.");
            return;
        }

        ClearSelection();
        RefreshUI();
    }

    void UnequipSelectedItem()
    {
        if (!selectedEquippedSlot.HasValue)
            return;

        bool unequipped = equipmentSystem.UnequipItem(selectedEquippedSlot.Value);

        if (!unequipped)
            return;

        ClearSelection();
        RefreshUI();
    }

    void ClearSelection()
    {
        selectedItem = null;
        selectedEquippedSlot = null;

        selectedItemName.text = "Select an item";
        selectedItemDescription.text = "";
        selectedItemStats.text = "";
        selectedItemAbilities.text = "";

        equipButton.interactable = false;
        unequipButton.interactable = false;
    }
}
