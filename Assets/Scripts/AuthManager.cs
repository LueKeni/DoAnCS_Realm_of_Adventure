using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BypassCertificate : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}

public class AuthManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject registerPanel;
    public GameObject resetPasswordPanel;

    [Header("Login Input Fields")]
    public TMP_InputField loginUsernameInput;
    public TMP_InputField loginPasswordInput;

    [Header("Register Input Fields")]
    public TMP_InputField registerUsernameInput;
    public TMP_InputField registerPasswordInput;
    public TMP_InputField confirmPasswordInput;
    public TMP_InputField emailInput;

    [Header("Reset Password Inputs")]
    public TMP_InputField resetEmailInput;
    public TMP_InputField newPasswordInput;
    public TMP_InputField confirmNewPasswordInput;
    public TMP_InputField verificationCodeInput;

    [Header("Change Password Panel")]
    public GameObject changePasswordPanel;

    [Header("Change Password Inputs")]
    public TMP_InputField changeEmailInput;
    public TMP_InputField oldPasswordInput;
    public TMP_InputField NewPasswordInput;
    public TMP_InputField ConfirmNewPasswordInput;
    public TMP_InputField changeCodeInput;


    [Header("API URL")]
    public string apiUrl = "https://localhost:7025/api/Auth";

    [Header("Notification Panel")]
    public GameObject notificationPanel;
    public TMP_Text notificationTextTMP;

    [Header("Forgot Password Panel")]
    public GameObject forgotPasswordPanel;


    private Coroutine currentNotificationRoutine;

    private void Awake()
    {
        Debug.Log("🔄 AuthManager Awake");
        gameObject.SetActive(true);
    }

    private void OnEnable()
    {
        Debug.Log("✅ AuthManager ENABLED");
    }

    private void OnDisable()
    {
        Debug.LogWarning("❌ AuthManager DISABLED");
    }

    private void Start()
    {
        ShowLoginPanel();
        HideNotificationImmediate();
    }

    public void ShowLoginPanel()
    {
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        forgotPasswordPanel.SetActive(false);

    }

    public void ShowRegisterPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
    }

    public void OnLoginButton()
    {
        StartCoroutine(Login());
    }

    public void OnRegisterButton()
    {
        StartCoroutine(Register());
    }

    public void OnResetPasswordSubmit()
    {
        StartCoroutine(ResetPassword());
    }
    public void OnSendResetCode()
    {
        StartCoroutine(SendResetCode());
    }
    public void ShowForgotPasswordPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
        forgotPasswordPanel.SetActive(true);
    }
    public void ShowChangePasswordPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
        resetPasswordPanel.SetActive(false);
        changePasswordPanel.SetActive(true);
    }



    IEnumerator Login()
    {
        string username = loginUsernameInput.text;
        string password = loginPasswordInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowNotification("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", Color.red);
            yield break;
        }

        string json = JsonUtility.ToJson(new Account(username, password));
        using UnityWebRequest request = CreatePostRequest(apiUrl + "/login", json);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✅ Đăng nhập thành công!");
            StartCoroutine(ShowNotificationAndContinue());
        }
        else
        {
            ShowNotification("Sai tên đăng nhập hoặc mật khẩu.", Color.red);
        }
    }

    IEnumerator Register()
    {
        string username = registerUsernameInput.text;
        string password = registerPasswordInput.text;
        string confirmPassword = confirmPasswordInput.text;
        string email = emailInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(email))
        {
            ShowNotification("Vui lòng nhập đầy đủ thông tin!", Color.red);
            yield break;
        }

        if (password != confirmPassword)
        {
            ShowNotification("Mật khẩu và xác nhận không khớp!", Color.red);
            yield break;
        }

        if (!IsValidEmail(email))
        {
            ShowNotification("Email không hợp lệ!", Color.red);
            yield break;
        }

        string json = JsonUtility.ToJson(new Account(username, password, email));
        using UnityWebRequest request = CreatePostRequest(apiUrl + "/register", json);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            ShowNotification("Đăng ký thành công! Mời bạn đăng nhập.", Color.green);
            yield return new WaitForSeconds(1f);
            ShowLoginPanel();
        }
        else
        {
            ShowNotification("Đăng ký thất bại. Tài khoản đã tồn tại?", Color.red);
        }
    }

    IEnumerator ResetPassword()
    {
        string email = resetEmailInput.text;
        string code = verificationCodeInput.text;
        string newPass = newPasswordInput.text;
        string confirmPass = confirmNewPasswordInput.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(code) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
        {
            ShowNotification("Vui lòng nhập đầy đủ thông tin!", Color.red);
            yield break;
        }

        if (newPass != confirmPass)
        {
            ShowNotification("Mật khẩu xác nhận không khớp!", Color.red);
            yield break;
        }

        ResetPasswordRequest requestData = new ResetPasswordRequest
        {
            email = email,
            code = code,
            newPassword = newPass
        };

        string json = JsonUtility.ToJson(requestData);
        using UnityWebRequest request = CreatePostRequest(apiUrl + "/reset-password", json);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            ShowNotification("🎉 Mật khẩu đã được đặt lại!", Color.green);
            yield return new WaitForSeconds(1f);
            ShowLoginPanel();
        }
        else
        {
            Debug.Log("Phản hồi API: " + request.downloadHandler.text);
            Debug.LogWarning("Status Code: " + request.responseCode); // In mã phản hồi HTTP
            Debug.LogWarning("Error: " + request.error);              // In lỗi cụ thể
            Debug.LogWarning("Download Text: " + request.downloadHandler.text); // Nội dung phản hồi
                                                                                // 👈 DÒNG NÀY
            ShowNotification("❌ Đặt lại mật khẩu thất bại: " + request.downloadHandler.text, Color.red);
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

    bool IsValidEmail(string email)
    {
        if (string.IsNullOrEmpty(email)) return false;
        email = email.Trim(); // ✅ Loại bỏ khoảng trắng
        System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        return regex.IsMatch(email);
    }


    void ShowNotification(string message, Color _ = default)
    {
        Debug.Log(" ShowNotification: " + message);

        if (notificationPanel != null)
            notificationPanel.SetActive(true);

        if (notificationTextTMP != null)
        {
            notificationTextTMP.text = message;
            notificationTextTMP.color = Color.white; // ✅ Luôn đặt màu trắng tại đây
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

    void HideNotificationImmediate()
    {
        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

    IEnumerator ShowNotificationAndContinue()
    {
        ShowNotification("Đăng nhập thành công!", Color.green);
        yield return new WaitForSeconds(1f);
        Debug.Log("👉 Chuẩn bị chuyển scene...");
        SceneManager.LoadScene("MenuGame");
    }

    [System.Serializable]
    public class Account
    {
        public string Username;
        public string Password;
        public string Email;

        public Account(string username, string password, string email = "")
        {
            this.Username = username;
            this.Password = password;
            this.Email = email;
        }
    }

    [System.Serializable]
    public class ResetPasswordRequest
    {
        public string email;
        public string code;
        public string newPassword;
    }
    IEnumerator SendResetCode()
    {
        string email = resetEmailInput.text;

        if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
        {
            ShowNotification("Email không hợp lệ!", Color.red);
            yield break;
        }

        EmailRequest data = new EmailRequest { email = email };
        string json = JsonUtility.ToJson(data);

        using UnityWebRequest request = CreatePostRequest(apiUrl + "/send-reset-code", json);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            ShowNotification("Mã xác nhận đã được gửi tới email!", Color.green);
        }
        else
        {
            ShowNotification("Gửi mã thất bại: " + request.downloadHandler.text, Color.red);
        }
    }

    [System.Serializable]
    public class EmailRequest
    {
        public string email;
    }
    public void OnSendChangePasswordCode()
    {
        StartCoroutine(SendChangePasswordCode());
    }

    IEnumerator SendChangePasswordCode()
    {
        string email = changeEmailInput.text;

        if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
        {
            ShowNotification("Email không hợp lệ!", Color.red);
            yield break;
        }

        string json = JsonUtility.ToJson(new EmailRequest { email = email });

        using UnityWebRequest request = CreatePostRequest(apiUrl + "/send-reset-code", json);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
            ShowNotification("✅ Mã xác nhận đã gửi đến email!", Color.green);
        else
            ShowNotification("❌ Gửi mã thất bại: " + request.downloadHandler.text, Color.red);
    }
    public void OnChangePassword()
    {
        StartCoroutine(ChangePassword());
    }

    IEnumerator ChangePassword()
    {
        string email = changeEmailInput.text;
        string oldPass = oldPasswordInput.text;
        string newPass = NewPasswordInput.text;
        string confirmPass = ConfirmNewPasswordInput.text;
        string code = changeCodeInput.text;

        // Log giá trị người dùng nhập
        Debug.Log($"[🟡DEBUG] Email: {email}, OldPass: {oldPass}, NewPass: {newPass}, ConfirmPass: {confirmPass}, Code: {code}");

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) ||
            string.IsNullOrEmpty(confirmPass) || string.IsNullOrEmpty(code))
        {
            ShowNotification("Vui lòng điền đầy đủ thông tin!", Color.red);
            yield break;
        }

        if (newPass != confirmPass)
        {
            ShowNotification("Mật khẩu mới không khớp!", Color.red);
            yield break;
        }

        ChangePasswordRequest data = new ChangePasswordRequest
        {
            Email = email,
            OldPassword = oldPass,
            NewPassword = newPass,
            Code = code
        };

        string json = JsonUtility.ToJson(data);
        Debug.Log($"[ Gửi JSON]: {json}"); // Log nội dung JSON gửi đi

        using UnityWebRequest request = CreatePostRequest(apiUrl + "/change-password", json);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            ShowNotification(" Mật khẩu đã đổi thành công!", Color.green);
            yield return new WaitForSeconds(1f);
            ShowLoginPanel();
        }
        else
        {
            Debug.LogWarning($"[ Lỗi]: {request.downloadHandler.text}"); // Log chi tiết lỗi trả về
            ShowNotification(" Đổi mật khẩu thất bại: " + request.downloadHandler.text, Color.red);
        }
    }


    [System.Serializable]
    public class ChangePasswordRequest
    {
        public string Email;
        public string OldPassword;
        public string NewPassword;
        public string Code;
    }





}
