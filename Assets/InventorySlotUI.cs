using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public Image icon;
    public TextMeshProUGUI countText;

    private Item currentItem;
    private int currentCount;

    private Transform originalParent;
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private GameObject dragIconGO;
    private RectTransform dragIconRT;
    private Image dragIconImage;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Set(Item item, int count)
    {
        currentItem = item;
        currentCount = count;

        if (item != null)
        {
            icon.sprite = item.icon;
            icon.enabled = true;
            countText.text = count > 1 ? count.ToString() : "";
        }
        else
        {
            Clear();
        }
    }

    public void Clear()
    {
        currentItem = null;
        currentCount = 0;
        icon.sprite = null;
        icon.enabled = false;
        countText.text = "";
    }

    public Item GetItem() => currentItem;
    public int GetCount() => currentCount;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentItem == null) return;

        InventoryUI.Instance.draggedSlot = this;

        // Tạo ghost icon
        dragIconGO = new GameObject("DragIcon");
        dragIconGO.transform.SetParent(canvas.transform);
        dragIconRT = dragIconGO.AddComponent<RectTransform>();
        dragIconRT.sizeDelta = rectTransform.sizeDelta;
        dragIconImage = dragIconGO.AddComponent<Image>();
        dragIconImage.sprite = icon.sprite;
        dragIconImage.raycastTarget = false;

        CanvasGroup cg = dragIconGO.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;

        dragIconGO.transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragIconRT != null)
        {
            Vector2 pos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out pos
            );
            dragIconRT.anchoredPosition = pos;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        InventoryUI.Instance.draggedSlot = null;

        if (dragIconGO != null)
        {
            Destroy(dragIconGO);
            dragIconGO = null;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        var dragged = InventoryUI.Instance.draggedSlot;
        if (dragged != null && dragged != this)
        {
            // Hoán đổi item + số lượng
            Item tempItem = currentItem;
            int tempCount = currentCount;

            Set(dragged.GetItem(), dragged.GetCount());
            dragged.Set(tempItem, tempCount);

            InventoryManager.Instance.RefreshDataFromUI();
        }
    }
}
