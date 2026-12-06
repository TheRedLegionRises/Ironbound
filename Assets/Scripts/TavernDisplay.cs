using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TavernDisplay : MonoBehaviour
{
    public TMP_Text healthText;
    public Button healButton;

    [Header("Healing")]
    public int healAmount = 25;

    private HealthSystem healthSystem;

    void OnEnable()
    {
        healthSystem = PlayerDataManager.Instance.healthSystem;

        if (healthSystem == null)
        {
            Debug.LogError("HealthSystem could not be found!");
            return;
        }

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
        UpdateHealthDisplay();
    }

    void UpdateHealthDisplay()
    {
        healthText.text = "Health: " + healthSystem.currentHealth + " / " + healthSystem.MaxHealth;

        healButton.interactable = !healthSystem.IsDefeated && healthSystem.currentHealth < healthSystem.MaxHealth;
    }
}
