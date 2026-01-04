using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 30;
    public float rageValue = 20f; // Rage puanı
    
    // HOCANIN 3. MADDESİ: Partikül Efektleri
    // Buraya hazırladığın "BloodEffect" prefabını sürükleyeceksin.
    public GameObject deathEffect; 

    public void TakeDamage(int damage)
    {
        health -= damage;

        // İstersen her vuruşta da ufak bir efekt çıkarabilirsin ama
        // biz PlayerCombat içinde zaten vuruş efekti yapmıştık.

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // 1. Oyuncuya Rage Puanı Ver
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerStats stats = player.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.AddRage(rageValue);
            }
        }

        // 2. ÖLÜM EFEKTİNİ PATLAT (Partikül)
        if (deathEffect != null)
        {
            // Instantiate(Efekt, Pozisyon, Açı)
            // Quaternion.identity = Düz açı
            // Yere düşen bir efekt olduğu için ayak hizasında değil göğüs hizasında çıksın (transform.position + Vector3.up)
            Instantiate(deathEffect, transform.position + Vector3.up, Quaternion.identity);
        }

        // 3. Düşmanı Yok Et
        Destroy(gameObject);
    }
}