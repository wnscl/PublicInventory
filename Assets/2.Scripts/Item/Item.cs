using System;
using UnityEngine;


public enum ItemTier
{
    Normal = 0,
    Rare,
    Epic,
    Length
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
    private int uid;
    private string name;
    private ItemType itemType = ItemType.None;
    private ItemTier itemTier;
    private int stackCount;
    private int maxStackCount = 999;
    private Sprite itemImage;

    public int Uid => uid;
    public string Name => name;
    public ItemTier ItemTier => itemTier;
    public int StackCount => stackCount;
    public int MaxStackCount => maxStackCount;
    public Sprite ItemImage => itemImage;

    public void Init(
        int uid, 
        string name, 
        ItemType itemType,
        ItemTier tier, 
        int stackCount, 
        int maxStackCount, 
        Sprite img)
    {
        this.uid = uid;
        this.name = name;
        this.itemType = itemType;
        this.itemTier = tier;
        this.stackCount = stackCount;
        this.maxStackCount = maxStackCount;
        this.itemImage = img;
    }

    public void StackItem(int amount)
    {
        stackCount = Math.Clamp(stackCount + amount, 0, maxStackCount);
    }
}
