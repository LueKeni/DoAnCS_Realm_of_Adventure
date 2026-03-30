using UnityEngine;

public class HomeCharacterLoader : MonoBehaviour
{
    public GameObject[] characterPrefabs; // kéo các prefab Archer, Knight, Wizard vào đây
    public Transform spawnPoint; // điểm spawn, kéo object đặt trong scene vào

    void Start()
    {
        int index = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);
        if (index >= 0 && index < characterPrefabs.Length)
        {
            GameObject character = Instantiate(characterPrefabs[index], spawnPoint.position, Quaternion.identity);
            character.transform.localScale = Vector3.one * 0.6f; // 👈 chỉnh scale nhỏ lại ở scene Home
        }
        else
        {
            Debug.LogWarning("⚠ Không tìm thấy nhân vật phù hợp!");
        }
    }


}
