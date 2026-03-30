using UnityEngine;
using UnityEngine.UI;

public class ReviveManager : MonoBehaviour
{
    public GameObject reviveButton;
    public DamgeableCharacter player;
    public Transform revivePoint;

    void Start()
    {
        reviveButton.SetActive(false);
        reviveButton.GetComponent<Button>().onClick.AddListener(RevivePlayer);
    }

    public void ShowReviveButton()
    {
        reviveButton.SetActive(true);
    }
    public void RevivePlayer()
    {
        // Lấy GameObject từ script
        DamgeableCharacter damageScript = player.GetComponent<DamgeableCharacter>();

        damageScript.gameObject.SetActive(true); // ✅ Bật lại GameObject chứa Player
        damageScript.Revive(revivePoint.position); // Gọi hàm hồi sinh trong script

        // Gọi animation idle
        Animator animator = damageScript.GetComponent<Animator>();
        if (animator != null)
        {
            animator.Play("Knight_idle");
        }

        reviveButton.SetActive(false); // ẩn nút revive
    }

}
