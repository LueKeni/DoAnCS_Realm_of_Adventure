using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    public GameObject inventoryPanel;
    public KnightController playerController;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            bool isActive = !inventoryPanel.activeSelf;
            inventoryPanel.SetActive(isActive);
            if (playerController != null)
            {
                playerController.canMove = !isActive;
            }
        }
    }
}
