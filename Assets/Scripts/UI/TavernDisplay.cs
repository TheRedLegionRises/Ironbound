using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TavernDisplay : MonoBehaviour
{
    public TMP_Text healthText;
    public TMP_Text healCostText;
    public Button healButton;

    [Header("Healing")]
    public int healAmount = 25;
    public int healCost = 100;

    private HealthSystem healthSystem;
    private PlayerMoneySystem moneySystem;

    void OnEnable()
    {
        healthSystem = PlayerDataManager.Instance.healthSystem;
        moneySystem = PlayerDataManager.Instance.moneySystem;

        if (healthSystem == null)
        {
            Debug.LogError("HealthSystem could not be found!");
            return;
        }

        healCostText.text = "Cost: " + healCost + " gold";

        healthSystem.OnHealthChanged += UpdateHealthDisplay;
        healButton.onClick.AddListener(HealPlayer);

        UpdateHealthDisplay();
    }

    void OnDisable()
    {
        if (healthSystem != null)
            healthSystem.OnHealthChanged -= UpdateHealthDisplay;

        if (healButton != null)
            healButton.onClick.RemoveListener(HealPlayer);
    }

    void HealPlayer()
    {
        if (healthSystem == null)
            return;

        healthSystem.Heal(healAmount);
        moneySystem.SpendMoney(healCost);
        UpdateHealthDisplay();
    }

    void UpdateHealthDisplay()
    {
        healthText.text = "Health: " + healthSystem.currentHealth + " / " + healthSystem.MaxHealth;

        healButton.interactable = !healthSystem.IsDefeated && healthSystem.currentHealth < healthSystem.MaxHealth;
    }
}
