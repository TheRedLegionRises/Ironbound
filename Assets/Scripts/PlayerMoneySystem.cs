using UnityEngine;
using System;

public class PlayerMoneySystem : MonoBehaviour
{
    public int startingMoney = 100;
    public int currentMoney;

    public event Action OnMoneyChanged;

    void Awake()
    {
        currentMoney = startingMoney;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        currentMoney += amount;

        Debug.Log("Received " + amount + " gold. Current balance: " + currentMoney);

        OnMoneyChanged?.Invoke();
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0)
            return false;

        if (!CanAfford(amount))
        {
            Debug.Log("Not enough money!");
            return false;
        }

        currentMoney -= amount;

        Debug.Log("Spent " + amount + " gold. Current balance: " + currentMoney);

        OnMoneyChanged?.Invoke();

        return true;
    }

    public bool CanAfford(int amount)
    {
        return amount > 0 && currentMoney >= amount;
    }
}
