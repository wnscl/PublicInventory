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

    private void Start()
    {
        ItemArmor newItemArmor_0 = ItemStaticData.GetItemArmor("0");
        ItemArmor newItemArmor_1 = ItemStaticData.GetItemArmor("1");
        ItemArmor newItemArmor_2 = ItemStaticData.GetItemArmor("2");
        ItemArmor newItemArmor_3 = ItemStaticData.GetItemArmor("3");
        
        slots = new ItemSlot[inventorySize];
        
        // 인벤토리 슬롯 전체 비어있음
        for (int i = 0; i < inventorySize; i++)
        {
            GameObject newSlot = Instantiate(itemSlotPrefab, inventorySlot.transform);
            newSlot.gameObject.name = $"itemslot_{i}";
            slots[i] = newSlot.GetComponent<ItemSlot>();
        }
        
        newItemArmor_0 = ItemStaticData.GetItemArmor("창");
        newItemArmor_1 = ItemStaticData.GetItemArmor("활");
        newItemArmor_2 = ItemStaticData.GetItemArmor("머리1");
        newItemArmor_3 = ItemStaticData.GetItemArmor("머리2");
        
        slots[0].SetItem(newItemArmor_0);
        slots[1].SetItem(newItemArmor_1);
        slots[2].SetItem(newItemArmor_2);
        slots[3].SetItem(newItemArmor_3);
    }

}
