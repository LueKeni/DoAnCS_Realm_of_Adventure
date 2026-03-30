using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject optionsPanel; // ← kéo từ Hierarchy vào trong Inspector

    // Bắt đầu game
    public void PlayGame()
    {
        SceneManager.LoadScene(2); // hoặc SceneManager.LoadScene("GameScene");
    }

    // Thoát về màn hình đăng nhập
    public void QuitGame()
    {
        SceneManager.LoadScene("AuthScene");
    }

    // Mở panel tùy chọn
    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
    }

    // Đóng panel tùy chọn
    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }
}
