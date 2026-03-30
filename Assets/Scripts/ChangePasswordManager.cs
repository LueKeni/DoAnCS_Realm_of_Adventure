using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;

public class ChangePasswordManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject changePasswordPanel;

    [Header("Inputs")]
    public TMP_InputField emailInput;
    public TMP_InputField oldPasswordInput;
    public TMP_InputField newPasswordInput;
    public TMP_InputField confirmPasswordInput;
    public TMP_InputField codeInput;

    [Header("Notification")]
    public GameObject notificationPanel;
    public TMP_Text notificationText;

    [Header("API")]
    public string apiUrl = "https://localhost:7025/api/Auth";

    private Coroutine currentNotificationRoutine;

    public void OnSendCode()
    {
        StartCoroutine(SendResetCode());
    }

    public void OnChangePassword()
    {
        StartCoroutine(ChangePassword());
    }

    IEnumerator SendResetCode()
    {
        string email = emailInput.text;
        Debug.Log("[📤 Gửi mã tới email]: " + email);
        if (string.IsNullOrEmpty(email))
        {
            ShowNotification("Vui lòng nhập email!");
            yield break;
        }

        string json = JsonUtility.ToJson(new EmailRequest { email = email });

        using UnityWebRequest request = CreatePostRequest(apiUrl + "/send-reset-code", json);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
            ShowNotification("✅ Mã xác nhận đã gửi!");
        else
            ShowNotification("❌ Gửi mã thất bại: " + request.downloadHandler.text);
    }

    IEnumerator ChangePassword()
    {
        string email = emailInput.text;
        string oldPass = oldPasswordInput.text;
        string newPass = newPasswordInput.text;
        string confirmPass = confirmPasswordInput.text;
        string code = codeInput.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(oldPass) ||
            string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass) || string.IsNullOrEmpty(code))
        {
            ShowNotification("Vui lòng nhập đầy đủ thông tin!");
            yield break;
        }

        if (newPass != confirmPass)
        {
            ShowNotification("Mật khẩu mới không khớp!");
            yield break;
        }

        var data = new ChangePasswordRequest
        {
            Email = email,
            OldPassword = oldPass,
            NewPassword = newPass,
            Code = code
        };

        string json = JsonUtility.ToJson(data);

        using UnityWebRequest request = CreatePostRequest(apiUrl + "/change-password", json);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            ShowNotification("🎉 Mật khẩu đã đổi thành công! Đang chuyển về đăng nhập...");
            yield return new WaitForSeconds(2f);

            // 🔐 Xoá token nếu có (tuỳ cách bạn lưu, ví dụ PlayerPrefs)
            PlayerPrefs.DeleteKey("token");
            PlayerPrefs.Save();

            // 🔁 Chuyển về AuthScene để đăng nhập lại
            UnityEngine.SceneManagement.SceneManager.LoadScene("AuthScene");
        }
        else
        {
            ShowNotification("❌ Đổi mật khẩu thất bại: " + request.downloadHandler.text);
        }
    }


    UnityWebRequest CreatePostRequest(string url, string json)
    {
        var request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.certificateHandler = new BypassCertificate();
        return request;
    }

    void ShowNotification(string message)
    {
        Debug.Log("🔔 ShowNotification: " + message);

        if (notificationPanel != null)
            notificationPanel.SetActive(true);

        if (notificationText != null)
        {
            notificationText.text = message;
            notificationText.color = Color.white; // chữ màu trắng
        }

        if (currentNotificationRoutine != null)
            StopCoroutine(currentNotificationRoutine);

        currentNotificationRoutine = StartCoroutine(HideNotificationAfterSeconds(2.5f));
    }

    IEnumerator HideNotificationAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

    public void ShowChangePasswordPanel()
    {
        if (changePasswordPanel != null)
            changePasswordPanel.SetActive(true);
    }

    [System.Serializable]
    public class ChangePasswordRequest
    {
        public string Email;
        public string OldPassword;
        public string NewPassword;
        public string Code;
    }

    [System.Serializable]
    public class EmailRequest
    {
        public string email;
    }
}

