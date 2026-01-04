using UnityEngine;
using UnityEngine.UI; // UI işlemleri için şart

public class UIManager : MonoBehaviour
{
    public Image healthBarFill; // Kırmızı Bar
    public Image rageBarFill;   // Sarı Bar
    
    public PlayerStats playerStats; // Verileri buradan çekeceğiz

    void Update()
    {
        if (playerStats != null)
        {
            // 1. Can Barını Güncelle
            // FillAmount 0 ile 1 arasında değer alır. (Mevcut / Maksimum)
            healthBarFill.fillAmount = playerStats.currentHealth / playerStats.maxHealth;

            // 2. Rage Barını Güncelle
            rageBarFill.fillAmount = playerStats.currentRage / playerStats.maxRage;
        }
    }
}