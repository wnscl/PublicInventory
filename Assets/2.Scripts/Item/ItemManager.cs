using UnityEngine;
using System.Collections.Generic;

public class ItemManager : Singleton<ItemManager>
{
    [Header("Ref")]
    private ItemPool itemPool;
    [SerializeField] private InventoryUi inventoryUi;
    private Item[] playerInventory;

    protected override void Awake()
    {
        base.Awake();
        
        ItemStaticData.LoadAllSprites();
        ItemStaticData.Initialize();
        
        itemPool = new ItemPool();
        itemPool.Init();
        
        playerInventory = new Item[inventoryUi.InventorySize];
    }
    
    public void DropItem()
    {

    }
    public void AquireItem()
    {

    }
    public void AddItem()
    {
        
    }
    public void SellItem()
    {

    }
    public void EquipItem()
    {

    }
    private void ResetInventory()
    {
        Item[] newInven = new Item[inventoryUi.InventorySize];
        for (int i = 0; i < playerInventory.Length; i++)
        {
            newInven[i] = playerInventory[i];
        }
        playerInventory = newInven;
    }
}
