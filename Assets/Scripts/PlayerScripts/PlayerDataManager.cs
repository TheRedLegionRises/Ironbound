using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;

    public EquipmentSystem equipmentSystem;
    public HealthSystem healthSystem;
    public PlayerMoneySystem moneySystem;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        equipmentSystem = GetComponent<EquipmentSystem>();
        healthSystem = GetComponent<HealthSystem>();
        moneySystem = GetComponent<PlayerMoneySystem>();
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
    }
}
