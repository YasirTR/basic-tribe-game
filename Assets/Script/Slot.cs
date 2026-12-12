using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Slot
{
    public string itemID,type;
    public int count,maxStock;

    public bool IsEmpty()
    {
        return count <= 0 || string.IsNullOrEmpty(itemID);
    }
    public int AddItem(string id, int amount, int maxCapacity)
    {
        if (IsEmpty())
        {
            itemID = id;
            maxStock = maxCapacity;
            count = 0;
        }

        if (itemID == id)
        {
            int spaceLeft = maxStock - count; 

            if (amount <= spaceLeft)
            {
                count += amount;
                return 0; 
            }
            else
            {
                count = maxStock; 
                return amount - spaceLeft;
            }
        }

       
        return amount;
    }
}
