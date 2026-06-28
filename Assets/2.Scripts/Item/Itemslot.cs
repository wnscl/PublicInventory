using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Itemslot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image itemImage;
    [SerializeField] private Item myItem = null;
    public void SetUi()
    {
        if (myItem == null)
        {
            itemImage.sprite = null;
            return;
        }

        itemImage.sprite = myItem.ItemImage;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //아이템 정보창 열기
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //아이템 정보창 닫기
    }
}
