using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class InventoryItemUI : MonoBehaviour
{
    public Button button;
    public TMP_Text itemNameText;

    private EquipmentItem item;

    public void Setup(EquipmentItem equipmentItem, Action<EquipmentItem> onSelected)
    {
        item = equipmentItem;

        itemNameText.text = item.itemName;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onSelected?.Invoke(item));
    }
}
