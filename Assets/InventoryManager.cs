using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public List<Item> items = new List<Item>();

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Add(Item item)
    {
        if (item == null) return;

        items.Add(item);
        Debug.Log("Đã thêm vào kho: " + item.itemName);

        if (InventoryUI.Instance != null)
        {
            InventoryUI.Instance.AddItemToUI(item);  // Cập nhật UI chỉ cho item mới
        }
        else
        {
            Debug.LogWarning("InventoryUI chưa được khởi tạo!");
        }
    }

    public void RefreshDataFromUI()
    {
        items.Clear();

        if (InventoryUI.Instance == null)
        {
            Debug.LogWarning("InventoryUI chưa được khởi tạo! Không thể lấy dữ liệu từ UI.");
            return;
        }

        foreach (var slot in InventoryUI.Instance.GetSlots())
        {
            Item item = slot.GetItem();
            int count = slot.GetCount();

            if (item != null && count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    items.Add(item);
                }
            }
        }

        Debug.Log("Inventory updated vào UI.");
    }
}
