using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    public GameObject slotPrefab;
    public Transform slotParent;

    private List<InventorySlotUI> slots = new List<InventorySlotUI>();

    [HideInInspector] public InventorySlotUI draggedSlot;

    // 👇 Ghost icon
    public GameObject dragIconGO;
    public Image dragIconImage;
    public TextMeshProUGUI dragIconCountText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        foreach (Transform child in slotParent)
        {
            InventorySlotUI slotUI = child.GetComponent<InventorySlotUI>();
            slots.Add(slotUI);
        }

        dragIconGO.SetActive(false); // ẩn icon khi chưa kéo

        RefreshInventory();
    }

    public void ShowDragIcon(Item item, int count)
    {
        dragIconImage.sprite = item.icon;
        dragIconImage.enabled = true;
        dragIconCountText.text = count > 1 ? count.ToString() : "";
        dragIconGO.SetActive(true);
    }

    public void HideDragIcon()
    {
        dragIconGO.SetActive(false);
    }

    public void UpdateDragIconPosition(Vector2 position)
    {
        dragIconGO.transform.position = position;
    }

    public void RefreshInventory()
    {
        foreach (var slot in slots)
            slot.Clear();

        Dictionary<Item, int> itemCounts = new Dictionary<Item, int>();
        foreach (var item in InventoryManager.Instance.items)
        {
            if (item.isStackable && itemCounts.ContainsKey(item))
                itemCounts[item]++;
            else
                itemCounts[item] = 1;
        }

        int index = 0;
        foreach (var kvp in itemCounts)
        {
            if (index >= slots.Count) break;
            slots[index].Set(kvp.Key, kvp.Value);
            index++;
        }
    }

    // Hàm mới: cập nhật UI cho 1 item khi thêm, không reset toàn bộ
    public void AddItemToUI(Item item)
    {
        // Tìm slot có item đó và tăng số lượng nếu có thể
        foreach (var slot in slots)
        {
            if (slot.GetItem() == item && item.isStackable)
            {
                int newCount = slot.GetCount() + 1;
                slot.Set(item, newCount);
                return;
            }
        }

        // Nếu không tìm được slot có item đó, tìm slot trống
        foreach (var slot in slots)
        {
            if (slot.GetItem() == null)
            {
                slot.Set(item, 1);
                return;
            }
        }

        Debug.LogWarning("Không còn slot trống trong UI để thêm item.");
    }

    public List<InventorySlotUI> GetSlots() => slots;
}
