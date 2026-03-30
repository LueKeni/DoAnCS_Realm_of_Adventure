using UnityEngine;
using System.Collections.Generic;

public class trap : MonoBehaviour
{
    public int damage = 2;
    private bool canDamage = false;

    // Danh sách các Player (có isPlayer = true) trong trap
    private List<IDamageable> playersInTrap = new List<IDamageable>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        DamgeableCharacter target = collision.GetComponent<DamgeableCharacter>();
        if (target != null && target.isPlayer && !playersInTrap.Contains(target))
        {
            playersInTrap.Add(target);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        DamgeableCharacter target = collision.GetComponent<DamgeableCharacter>();
        if (target != null && target.isPlayer && playersInTrap.Contains(target))
        {
            playersInTrap.Remove(target);
        }
    }

    // Gọi khi bẫy nhô lên
    public void EnableDamage()
    {
        canDamage = true;
        DealDamageToPlayers();
    }

    // Gọi khi bẫy hạ xuống
    public void DisableDamage()
    {
        canDamage = false;
    }

    private void DealDamageToPlayers()
    {
        if (!canDamage) return;

        foreach (var p in new List<IDamageable>(playersInTrap))
        {
            if (p != null)
            {
                p.OnHit(damage);
            }
        }
    }
}
