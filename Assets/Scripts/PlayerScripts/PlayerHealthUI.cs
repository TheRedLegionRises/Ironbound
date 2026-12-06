
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    public HealthSystem healthSystem;
    public Slider healthSlider;
    public TMP_Text healthText;

    // void Awake()
    // {
    //     healthSystem = PlayerDataManager.Instance.healthSystem;
    // }
    void Start()
    {

        // PlayerDataManager manager = PlayerDataManager.Initialize();
        // healthSystem = manager.healthSystem;

        // healthSystem.OnHealthChanged += UpdateHealthUI;

        // UpdateHealthUI();

        if (PlayerDataManager.Instance == null)
        {
            Debug.LogError("PlayerDataManager Instance is missing!");
            return;
        }

        healthSystem = PlayerDataManager.Instance.healthSystem;

        if (healthSystem == null)
        {
            Debug.LogError("HealthSystem reference is missing from PlayerDataManager!");
            return;
        }
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged += UpdateHealthUI;
            UpdateHealthUI();
        }
    }

    // void Start()
    // {
    //     UpdateHealthUI();
    // }

    void OnDisable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged -= UpdateHealthUI;
        }
    }

    public void UpdateHealthUI()
    {
        if (healthSystem == null)
            return;

        int currentHealth = healthSystem.currentHealth;
        int maxHealth = healthSystem.MaxHealth;

        // Update slider
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;

        Debug.Log("Health UI updated: " + healthSystem.currentHealth + " / " + healthSystem.MaxHealth);
        // Update text
        healthText.text = currentHealth + " / " + maxHealth;
    }
}
