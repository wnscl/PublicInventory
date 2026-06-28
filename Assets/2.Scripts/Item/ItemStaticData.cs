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
        ItemType itemType_0 = (ItemType)Random.Range(0, 4);   // Equipment_CanTrade_Usable
        int itemTypeInt_0 = (int)itemType_0;
        ItemArmor armor_0 = new ItemArmor(); 
        armor_0.Init(0, "창", itemType_0, ItemTier.Normal,
            0, 1, "item122");
        armorDict.Add("창", armor_0);
        
        ItemType itemType_1 = (ItemType)Random.Range(0, 4);   // Equipment_CanTrade_Usable
        int itemTypeInt_1 = (int)itemType_1;
        ItemArmor armor_1 = new ItemArmor(); 
        armor_1.Init(1, "활", itemType_1, ItemTier.Normal,
            0, 1, "item147");
        armorDict.Add("활", armor_1);
        
        ItemType itemType_2 = (ItemType)Random.Range(0, 4);   // Equipment_CanTrade_Usable
        int itemTypeInt_2 = (int)itemType_2;
        ItemArmor armor_2 = new ItemArmor(); 
        armor_2.Init(2, "머리1", itemType_2, ItemTier.Normal,
            0, 1, "item203");
        armorDict.Add("머리1", armor_2);
        
        ItemType itemType_3 = (ItemType)Random.Range(0, 4);   // Equipment_CanTrade_Usable
        int itemTypeInt_3 = (int)itemType_3;
        ItemArmor armor_3 = new ItemArmor(); 
        armor_3.Init(3, "머리2", itemType_3, ItemTier.Normal,
            0, 1, "item206");
        armorDict.Add("머리2", armor_3);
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
