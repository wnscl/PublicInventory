using System.Collections.Generic;
using UnityEngine;

public static class ItemStaticData
{
    public static ItemArmor armor;
    public static ItemWeapon weapon;
    
    public static Dictionary<string, ItemArmor> armorDict = new Dictionary<string, ItemArmor>();
    
    public static Dictionary<string, Sprite> dictSprites =  new Dictionary<string, Sprite>();

    public static void LoadAllSprites()
    {
        // TODO: 
    }
    
    public static void Initialize()
    {
        armorDict = new Dictionary<string, ItemArmor>();
     
        ItemType itemType = (ItemType)Random.Range(0, 4);   // Equipment_CanTrade_Usable
        armorDict["0"].Init(0, "창", itemType, ItemTier.Normal,
            0, 1, "item122");
        armorDict.Add(itemType.ToString(), armor);
        
        itemType = (ItemType)Random.Range(0, 4);
        armorDict["1"].Init(1, "활", itemType, ItemTier.Rare,
            0, 1, "item147");
        
        itemType = (ItemType)Random.Range(0, 4);
        armorDict["2"].Init(2, "머리1", itemType, ItemTier.Normal,
            0, 1, "item203");
        
        itemType = (ItemType)Random.Range(0, 4);
        armorDict["3"].Init(3, "머리2", itemType, ItemTier.Rare,
            0, 1, "item206");
    }

    public static ItemArmor GetItemArmor(string _name)
    {
        bool result = armorDict.TryGetValue(_name, out ItemArmor item);
        if (result == true)
        {
            return armorDict[_name];   
        }
        else
        {
            return null;
        }
    }
}
