using UnityEngine;

public class InventoryUi : MonoBehaviour
{
    [Header("Ref")]
    [SerializeField] private GameObject itemSlotPrefab;
    [SerializeField] private GameObject equipSlot;
    [SerializeField] private GameObject inventorySlot;

    [Header("Slot")]
    [SerializeField] private int inventorySize;
    [SerializeField] private ItemSlot[] slots;

    public int InventorySize => inventorySize;

    private void Awake()
    {
        ItemArmor newItemArmor_0 = ItemStaticData.GetItemArmor("0");
        ItemArmor newItemArmor_1 = ItemStaticData.GetItemArmor("1");
        ItemArmor newItemArmor_2 = ItemStaticData.GetItemArmor("2");
        ItemArmor newItemArmor_3 = ItemStaticData.GetItemArmor("3");
        
        slots = new ItemSlot[inventorySize];

        //itemSlotPrefab.AddComponent<Item>();
        ItemArmor itemArmor = itemSlotPrefab.GetComponent<ItemArmor>();
        
        
        //slots[0].SetItem(itemArmor);
        for (int i = 0; i < inventorySize; i++)
        {
            GameObject newSlot = Instantiate(itemSlotPrefab, inventorySlot.transform);
            newSlot.gameObject.name = $"itemslot_{i}";
            slots[i] = newSlot.GetComponent<ItemSlot>();
        }
    }

}
