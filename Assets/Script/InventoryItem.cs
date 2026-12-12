using UnityEngine;

  [System.Serializable]
public class InventoryItem
{
    public string itemName, type, kind;
    public int capacity;
    public int amount, power;

    public InventoryItem(string name, string type, int capacity, int amount)
    {
        itemName = name;
        this.type = type;
        this.capacity = capacity;
        this.amount = amount;
    }
}
