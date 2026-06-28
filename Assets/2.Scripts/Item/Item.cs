using System;
using UnityEngine;


public enum ItemTier
{
    Normal = 1,
    Rare,
    Epic
}
[Flags]
public enum ItemType
{
    None = 0,
    Usable = 1 << 0,
    Equipment = 1 << 1,
    Consumables = 1 << 2,
    CanTrade = 1 << 3
}

[Serializable]
public class Item
{
    protected int uid;
    protected string name;
    protected ItemType itemType = ItemType.None;
    protected ItemTier itemTier;
    protected int stackCount;
    protected int maxStackCount = 999;
    //protected Sprite itemImage;
    protected string itemImageName;

    public int Uid => uid;
    public string Name => name;
    public ItemTier ItemTier => itemTier;
    public int StackCount => stackCount;
    public int MaxStackCount => maxStackCount;
    public string ItemImage => itemImageName;

    public virtual void Init(
        int uid, 
        string name, 
        ItemType itemType,
        ItemTier tier, 
        int stackCount, 
        int maxStackCount, 
        //Sprite img)
        string imageName)
    {
        this.uid = uid;
        this.name = name;
        this.itemType = itemType;
        this.itemTier = tier;
        this.stackCount = stackCount;
        this.maxStackCount = maxStackCount;
        this.itemImageName = imageName;
    }
    
    public void StackItem(int amount)
    {
        stackCount = Math.Clamp(stackCount + amount, 0, maxStackCount);
    }
}
