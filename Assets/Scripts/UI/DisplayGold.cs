using UnityEngine;
using TMPro;

public class DisplayGold : MonoBehaviour
{

    public TMP_Text goldText;
    public PlayerMoneySystem moneySystem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moneySystem = PlayerDataManager.Instance.moneySystem;

        moneySystem.OnMoneyChanged += UpdateGoldUI;

        UpdateGoldUI();
    }

    void OnDestroy()
    {
        if (moneySystem != null)
            moneySystem.OnMoneyChanged -= UpdateGoldUI;
    }

    void UpdateGoldUI()
    {
        if (moneySystem == null)
            return;

        goldText.text = moneySystem.currentMoney.ToString() + " Gold";
    }
}
