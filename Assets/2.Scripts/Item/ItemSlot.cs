using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image itemImage;
    [SerializeField] private Item myItem = null;

    private void Awake()
    {
    }

    public void SetItem(Item newItem)
    {
        myItem = newItem;
        
        SetUi();
    }

    private void SetUi()
    {
        if (myItem == null)
        {
            itemImage.sprite = null;
            return;
        }

        Sprite newSprite = SpritesContainer.Instance.GetSprite(myItem.Name);
        itemImage.sprite = newSprite;
        //itemImage.SetNativeSize();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //������ ����â ����
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //������ ����â �ݱ�
    }
}
