using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    // Public yerine Private yapıyoruz.
    private Animator animator; 

    public float attackRange = 3.0f; 
    public int attackDamage = 10;    
    
    public LayerMask enemyLayers;

    // YENİ: Vuruş Efekti (Kan, kıvılcım veya toz)
    // Hocanın 3. Maddesi: Partikül Efektleri burada kullanılabilir
    public GameObject hitEffect;

    public float attackRate = 2f;
    private float nextAttackTime = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.time >= nextAttackTime)
        {
            // Sol Tık
            if (Input.GetMouseButtonDown(0))
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    void Attack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }
        
        RaycastHit hit;
        Vector3 rayOrigin = transform.position + Vector3.up; 
        
        if (Physics.Raycast(rayOrigin, transform.forward, out hit, attackRange, enemyLayers))
        {
            Debug.Log("Vurulan Obje: " + hit.collider.name);

            // YENİ: Eğer "Hit Effect" kutusuna bir efekt koyduysan, vurduğumuz yerde oluştur
            if (hitEffect != null)
            {
                // Instantiate(Efekt, Vurulan Nokta, Vurulan Yüzeyin Açısı)
                Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }

            Enemy enemy = hit.collider.GetComponent<Enemy>();
            
            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 rayOrigin = transform.position + Vector3.up;
        Gizmos.DrawLine(rayOrigin, rayOrigin + transform.forward * attackRange);
    }
}