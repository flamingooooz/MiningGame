using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public enum OreKind { Rock, Iron, Gold, Amethyst, Emerald, Ruby, Diamond }

[System.Serializable]
public class OreSlot
{
    public OreKind kind;
    public int price;
    public int amount;
    public TMP_Text text;
  
}

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    public OreSlot[] ores;
    public TMP_Text moneyText;
    private int money;
    public int Money => money;

    private void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    private void Update()
    {
        
    }

    public void AddOre(OreKind kind, int count)
    {
        foreach (OreSlot slot in ores)
        {
            if (slot.kind == kind) slot.amount += count;
        }
        UpdateUI();
    }

   

    public OreSlot GetSlot(OreKind kind)
    {
        return System.Array.Find(ores, s => s.kind == kind);
    }

    public void RemoveOre(OreKind kind, int count)
    {
        GetSlot(kind).amount -= count;
        UpdateUI();
    }

    public void AddMoney(int sum)
    {
        money += sum;
        UpdateUI();
    }


    private void UpdateUI()
    {
        foreach (OreSlot slot in ores)
        {
            slot.text.text = "Amount: " + slot.amount;
        }
        moneyText.text = "Money: " + money;
    }

    public bool TrySpend(int cost)
    {
        if (money < cost) return false;
        money -= cost;
        UpdateUI();
        return true;
    }

}