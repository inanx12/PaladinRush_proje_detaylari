using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [Header("Can Ayarları")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Rage (Öfke) Ayarları")]
    public float maxRage = 100f;
    public float currentRage = 0f;
    public bool isRageMode = false; // Rage modu aktif mi?

    private Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        currentRage = 0f;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        // Eğer Rage modundaysak hasar almayalım (Ölümsüzlük!)
        if (isRageMode) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void AddRage(float amount)
    {
        // Rage modunda değilsek barı doldur
        if (!isRageMode)
        {
            currentRage += amount;
            
            // Bar taştıysa 100'e sabitle
            if (currentRage >= maxRage) 
            {
                currentRage = maxRage;
                Debug.Log("RAGE HAZIR! (R Tuşuna Bas)");
            }
        }
    }

    void Update()
    {
        // R Tuşuna basınca ve Rage doluysa -> MODU AÇ
        if (Input.GetKeyDown(KeyCode.R) && currentRage >= maxRage)
        {
            ActivateRageMode();
        }

        // Rage Modu Aktifse -> Barı yavaşça boşalt
        if (isRageMode)
        {
            currentRage -= 10f * Time.deltaTime; // Saniyede 10 birim azalır (10 saniye sürer)

            if (currentRage <= 0)
            {
                DeactivateRageMode();
            }
        }
    }

    void ActivateRageMode()
    {
        isRageMode = true;
        // Karakteri hızlandırabilir veya rengini değiştirebilirsin
        Debug.Log("RAGE MODU AKTİF! SALDIR!");
    }

    void DeactivateRageMode()
    {
        isRageMode = false;
        currentRage = 0;
        Debug.Log("Rage Modu Bitti.");
    }

    void Die()
    {
        Debug.Log("Oyuncu Öldü!");
        if(animator != null) animator.SetTrigger("Death");
        GetComponent<PlayerController>().enabled = false;
        Invoke("RestartGame", 2.0f);
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}