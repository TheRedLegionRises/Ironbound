using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class EquipmentSlotUI : MonoBehaviour
{
    public EquipmentSlot slot;

    public Button button;
    public TMP_Text slotNameText;
    public TMP_Text equippedItemText;

    public void Setup(EquipmentItem item, Action<EquipmentSlot, EquipmentItem> onSelected)
    {
        Debug.Log(gameObject.name + " has slot: " + slot);
        slotNameText.text = slot.ToString();

        equippedItemText.text = item != null ? item.itemName : "Empty";

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onSelected?.Invoke(slot, item));
    }
}