using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;

    public EquipmentSystem equipmentSystem;
    public HealthSystem healthSystem;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        equipmentSystem = GetComponent<EquipmentSystem>();
        healthSystem = GetComponent<HealthSystem>();
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
    }
//     public static PlayerDataManager Initialize()
//     {
//         if (Instance != null)
//             return Instance;

//         GameObject managerObject = new GameObject("PlayerDataManager");
//         PlayerDataManager manager = managerObject.AddComponent<PlayerDataManager>();

//         manager.equipmentSystem = managerObject.AddComponent<EquipmentSystem>();
//         manager.healthSystem = managerObject.AddComponent<HealthSystem>();

//         return manager;
//     }
}
