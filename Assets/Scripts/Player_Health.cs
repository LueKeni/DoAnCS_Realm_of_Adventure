using UnityEngine;
using TMPro;

public class Player_Health : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;

    public TMP_Text healthText;
    public Animator healthTextAinm;

    private void Start()
    {
        healthText.text = "HP: " + currentHealth + "/" + maxHealth;
    }

    public void ChangeHealh(int mount)
    {
        currentHealth += mount;
        healthTextAinm.Play("TextUpdate");
        healthText.text = "HP: " + currentHealth + "/" + maxHealth;
        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
