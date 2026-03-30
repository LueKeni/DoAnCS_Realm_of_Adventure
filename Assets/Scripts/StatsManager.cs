using UnityEngine;
using System;

public class StatsManager : MonoBehaviour
{
    public static StatsManager Instance;

    [Header("Combat Stats")]
    public int damage = 1;
    public float weaponRange = 1f;
    public float knockbackForce = 5f;
    public float knockbackTime = 0.2f;
    public float stunTime = 0.5f;
    public float attackCooldown = 1f;

    [Header("Movement Stats")]
    public float moveSpeed = 5f;

    [Header("Health Stats")]
    public int maxHealth = 10;
    public int currentHealth = 10;

    [Header("Character Stats")]
    public int characterIndex = 0; // Ch? s? nhân v?t hi?n t?i
    public string characterName = "Knight";

    [Header("Level & Experience")]
    public int level = 1;
    public int currentExp = 0;
    public int expToNextLevel = 100;

    [Header("Stat Points")]
    public int availableStatPoints = 0;

    // Events ?? thông báo khi stats thay ??i
    public event Action OnStatsChanged;
    public event Action OnLevelUp;
    public event Action OnHealthChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadStats();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Load character index t? CharacterSelect
        characterIndex = PlayerPrefs.GetInt("SelectedCharacterIndex", 0);
        InitializeCharacterStats(characterIndex);
    }

    /// <summary>
    /// Kh?i t?o stats d?a trên nhân v?t ???c ch?n
    /// </summary>
    public void InitializeCharacterStats(int charIndex)
    {
        characterIndex = charIndex;

        // Reset stats v? m?c ??nh cho t?ng nhân v?t
        switch (charIndex)
        {
            case 0: // Knight
                characterName = "Knight";
                maxHealth = 15;
                damage = 2;
                moveSpeed = 5f;
                weaponRange = 1.2f;
                knockbackForce = 6f;
                break;

            case 1: // Rogue/Assassin
                characterName = "Rogue";
                maxHealth = 10;
                damage = 3;
                moveSpeed = 7f;
                weaponRange = 0.8f;
                knockbackForce = 4f;
                break;

            case 2: // Warrior
                characterName = "Warrior";
                maxHealth = 20;
                damage = 1;
                moveSpeed = 4f;
                weaponRange = 1f;
                knockbackForce = 8f;
                break;

            default:
                characterName = "Unknown";
                maxHealth = 10;
                damage = 1;
                moveSpeed = 5f;
                weaponRange = 1f;
                knockbackForce = 5f;
                break;
        }

        currentHealth = maxHealth;
        OnStatsChanged?.Invoke();
        OnHealthChanged?.Invoke();

        Debug.Log($"? Kh?i t?o stats cho {characterName}: HP={maxHealth}, DMG={damage}, SPD={moveSpeed}");
    }

    #region Health Management

    /// <summary>
    /// Thay ??i máu hi?n t?i
    /// </summary>
    public void ChangeHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        OnHealthChanged?.Invoke();

        if (currentHealth <= 0)
        {
            Debug.Log("?? Player ?ã ch?t!");
        }
    }

    /// <summary>
    /// H?i ??y máu
    /// </summary>
    public void RestoreFullHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke();
    }

    /// <summary>
    /// T?ng máu t?i ?a
    /// </summary>
    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth = maxHealth; // H?i ??y khi t?ng max HP
        OnHealthChanged?.Invoke();
        OnStatsChanged?.Invoke();
    }

    #endregion

    #region Experience & Leveling

    /// <summary>
    /// Thêm kinh nghi?m
    /// </summary>
    public void AddExperience(int exp)
    {
        currentExp += exp;

        // Ki?m tra level up
        while (currentExp >= expToNextLevel)
        {
            LevelUp();
        }

        SaveStats();
    }

    /// <summary>
    /// T?ng c?p
    /// </summary>
    private void LevelUp()
    {
        level++;
        currentExp -= expToNextLevel;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.5f); // T?ng exp c?n cho level ti?p theo

        // T?ng stats khi level up
        maxHealth += 2;
        currentHealth = maxHealth;
        damage += 1;
        availableStatPoints += 3; // Nh?n 3 ?i?m stat m?i level

        OnLevelUp?.Invoke();
        OnStatsChanged?.Invoke();
        OnHealthChanged?.Invoke();

        Debug.Log($"?? LEVEL UP! Level {level} - HP: {maxHealth}, DMG: {damage}, Stat Points: {availableStatPoints}");
        SaveStats();
    }

    #endregion

    #region Stat Upgrades

    /// <summary>
    /// Nâng c?p sát th??ng
    /// </summary>
    public bool UpgradeDamage(int cost = 1)
    {
        if (availableStatPoints >= cost)
        {
            availableStatPoints -= cost;
            damage++;
            OnStatsChanged?.Invoke();
            SaveStats();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Nâng c?p máu t?i ?a
    /// </summary>
    public bool UpgradeHealth(int cost = 1)
    {
        if (availableStatPoints >= cost)
        {
            availableStatPoints -= cost;
            maxHealth += 3;
            currentHealth += 3;
            OnStatsChanged?.Invoke();
            OnHealthChanged?.Invoke();
            SaveStats();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Nâng c?p t?c ?? di chuy?n
    /// </summary>
    public bool UpgradeSpeed(int cost = 1)
    {
        if (availableStatPoints >= cost)
        {
            availableStatPoints -= cost;
            moveSpeed += 0.5f;
            OnStatsChanged?.Invoke();
            SaveStats();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Nâng c?p t?m ?ánh
    /// </summary>
    public bool UpgradeWeaponRange(int cost = 1)
    {
        if (availableStatPoints >= cost)
        {
            availableStatPoints -= cost;
            weaponRange += 0.2f;
            OnStatsChanged?.Invoke();
            SaveStats();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Nâng c?p knockback
    /// </summary>
    public bool UpgradeKnockback(int cost = 1)
    {
        if (availableStatPoints >= cost)
        {
            availableStatPoints -= cost;
            knockbackForce += 1f;
            OnStatsChanged?.Invoke();
            SaveStats();
            return true;
        }
        return false;
    }

    #endregion

    #region Save/Load System

    /// <summary>
    /// L?u stats vào PlayerPrefs
    /// </summary>
    public void SaveStats()
    {
        PlayerPrefs.SetInt("CharacterIndex", characterIndex);
        PlayerPrefs.SetInt("Level", level);
        PlayerPrefs.SetInt("CurrentExp", currentExp);
        PlayerPrefs.SetInt("ExpToNextLevel", expToNextLevel);
        PlayerPrefs.SetInt("MaxHealth", maxHealth);
        PlayerPrefs.SetInt("CurrentHealth", currentHealth);
        PlayerPrefs.SetInt("Damage", damage);
        PlayerPrefs.SetFloat("MoveSpeed", moveSpeed);
        PlayerPrefs.SetFloat("WeaponRange", weaponRange);
        PlayerPrefs.SetFloat("KnockbackForce", knockbackForce);
        PlayerPrefs.SetFloat("KnockbackTime", knockbackTime);
        PlayerPrefs.SetFloat("StunTime", stunTime);
        PlayerPrefs.SetInt("AvailableStatPoints", availableStatPoints);
        PlayerPrefs.Save();

        Debug.Log("?? Stats ?ã ???c l?u!");
    }

    /// <summary>
    /// Load stats t? PlayerPrefs
    /// </summary>
    public void LoadStats()
    {
        if (PlayerPrefs.HasKey("Level"))
        {
            characterIndex = PlayerPrefs.GetInt("CharacterIndex", 0);
            level = PlayerPrefs.GetInt("Level", 1);
            currentExp = PlayerPrefs.GetInt("CurrentExp", 0);
            expToNextLevel = PlayerPrefs.GetInt("ExpToNextLevel", 100);
            maxHealth = PlayerPrefs.GetInt("MaxHealth", 10);
            currentHealth = PlayerPrefs.GetInt("CurrentHealth", 10);
            damage = PlayerPrefs.GetInt("Damage", 1);
            moveSpeed = PlayerPrefs.GetFloat("MoveSpeed", 5f);
            weaponRange = PlayerPrefs.GetFloat("WeaponRange", 1f);
            knockbackForce = PlayerPrefs.GetFloat("KnockbackForce", 5f);
            knockbackTime = PlayerPrefs.GetFloat("KnockbackTime", 0.2f);
            stunTime = PlayerPrefs.GetFloat("StunTime", 0.5f);
            availableStatPoints = PlayerPrefs.GetInt("AvailableStatPoints", 0);

            Debug.Log($"?? Stats ?ã ???c load: Level {level}, HP {currentHealth}/{maxHealth}");

            OnStatsChanged?.Invoke();
            OnHealthChanged?.Invoke();
        }
        else
        {
            Debug.Log("?? Không tìm th?y d? li?u ?ã l?u, s? d?ng stats m?c ??nh.");
        }
    }

    /// <summary>
    /// Reset t?t c? stats v? m?c ??nh
    /// </summary>
    public void ResetStats()
    {
        PlayerPrefs.DeleteAll();
        level = 1;
        currentExp = 0;
        expToNextLevel = 100;
        availableStatPoints = 0;
        InitializeCharacterStats(characterIndex);
        Debug.Log("?? Stats ?ã ???c reset!");
    }

    #endregion

    #region Utility Methods

    /// <summary>
    /// L?y % máu hi?n t?i
    /// </summary>
    public float GetHealthPercentage()
    {
        return maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
    }

    /// <summary>
    /// Ki?m tra player còn s?ng không
    /// </summary>
    public bool IsAlive()
    {
        return currentHealth > 0;
    }

    /// <summary>
    /// Áp d?ng stats cho Player khi b?t ??u game
    /// </summary>
    public void ApplyStatsToPlayer()
    {
        // Tìm và áp d?ng cho DamageableCharacter
        DamgeableCharacter playerHealth = FindFirstObjectByType<DamgeableCharacter>();
        if (playerHealth != null && playerHealth.isPlayer)
        {
            playerHealth.playerHP = maxHealth;
            playerHealth.Health = currentHealth;
            Debug.Log($"? ?ã áp d?ng stats cho DamageableCharacter: HP {currentHealth}/{maxHealth}");
        }

        // Áp d?ng cho KnightController
        KnightController controller = FindFirstObjectByType<KnightController>();
        if (controller != null)
        {
            controller.moveSpeed = moveSpeed;
            Debug.Log($"? ?ã áp d?ng t?c ?? di chuy?n: {moveSpeed}");
        }

        // Áp d?ng cho Player_Combat
        Player_Combat combat = FindFirstObjectByType<Player_Combat>();
        if (combat != null)
        {
            combat.damage = damage;
            combat.weaponRange = weaponRange;
            combat.knockbackForce = knockbackForce;
            Debug.Log($"? ?ã áp d?ng combat stats: DMG={damage}, Range={weaponRange}");
        }
    }

    #endregion
}
