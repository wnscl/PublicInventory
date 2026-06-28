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
        //SetUi();
    }

    public void SetItem(Item newItem)
    {
        myItem = newItem;
        
        SetUi();
    }

    public void SetUi()
    {
        if (myItem == null)
        {
            itemImage.sprite = null;
            return;
        }

        Sprite newSprite = SpritesContainer.Instance.GetSprite(myItem.Name);
        itemImage.sprite = newSprite;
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
