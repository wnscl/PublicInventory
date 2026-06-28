using UnityEngine;
using UnityEngine.UI;

public class QuickslotManager : MonoBehaviour
{
    [Header("Ref")]
    [SerializeField] private GameObject quickslotPrefab;

    [Header("Slot")]
    [SerializeField] private int quickslotSize;
    [SerializeField] private Quickslot[] slots;

    [Header("UserInput")]
    [SerializeField] private bool[] isQuickslotValid;

    private void Awake()
    {
        slots = new Quickslot[quickslotSize];
        isQuickslotValid = new bool[quickslotSize];

        for (int i = 0; i < quickslotSize; i++)
        {
            GameObject newSlot = Instantiate(quickslotPrefab, this.transform);
            newSlot.name = $"Quickslot_{i}";
            slots[i] = newSlot.GetComponent<Quickslot>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {

        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {

        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {

        }
          
    }

    public void SetQuickslotUi(Sprite slotImg)
    {

    }
    private void UseQuickSlot()
    {
        
    }
}
