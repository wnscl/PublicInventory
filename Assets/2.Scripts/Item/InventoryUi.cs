using UnityEngine;

public class InventoryUi : MonoBehaviour
{
    [Header("Ref")]
    [SerializeField] private GameObject itemSlotPrefab;
    [SerializeField] private GameObject equipSlot;
    [SerializeField] private GameObject inventorySlot;

    [Header("Slot")]
    [SerializeField] private int inventorySize;
    [SerializeField] private Itemslot[] slots;

    public int InventorySize => inventorySize;

    private void Awake()
    {
        slots = new Itemslot[inventorySize];
        for (int i = 0; i < inventorySize; i++)
        {
            GameObject newSlot = Instantiate(itemSlotPrefab, inventorySlot.transform);
            newSlot.gameObject.name = $"itemslot_{i}";
            slots[i] = newSlot.GetComponent<Itemslot>();
        }
    }

}
