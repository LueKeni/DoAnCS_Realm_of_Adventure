using NUnit.Framework.Interfaces;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public Item item; // Gán trong prefab

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            InventoryManager inventory = other.GetComponent<InventoryManager>();
            if (inventory != null && item != null)
            {
                inventory.Add(item);
                Destroy(gameObject); // Xoá item sau khi nhặt
            }
        }
    }
}
