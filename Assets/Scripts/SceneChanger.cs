using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [Header("Tên Scene cần chuyển tới")]
    public string sceneToLoad;

    private bool isTriggered = false; // Đảm bảo không gọi trùng

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra va chạm với Player và chưa bị trigger trước đó
        if (!isTriggered && other.CompareTag("Player"))
        {
            isTriggered = true;

            // Gọi hiệu ứng mờ dần trước khi load scene mới
            if (FadeManager.Instance != null)
            {
                FadeManager.Instance.FadeOut(() =>
                {
                    SceneManager.LoadScene(sceneToLoad);
                });
            }
            else
            {
                // Nếu không có FadeManager thì load scene trực tiếp
                SceneManager.LoadScene(sceneToLoad);
            }
        }
    }
}
