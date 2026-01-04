using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player; 
    public float moveSpeed = 3.5f; 
    public float stopDistance = 1.5f; 
    public float attackRate = 1.5f;
    public int damage = 10; // YENİ: Düşmanın vuruş gücü
    
    private float nextAttackTime = 0f;
    private Animator animator; 
    private Enemy enemyStats;
    private Rigidbody rb; 
    private PlayerStats playerStats; // YENİ: Oyuncunun can koduna erişim

    void Start()
    {
        animator = GetComponent<Animator>();
        enemyStats = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody>(); 

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) 
        {
            player = p.transform;
            // Oyuncuyu bulduğumuz an can kodunu da hafızaya alalım
            playerStats = p.GetComponent<PlayerStats>();
        }
    }

    void Update()
    {
        if (player == null || (enemyStats != null && enemyStats.health <= 0)) return;

        Vector3 targetLookPos = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(targetLookPos);

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > stopDistance)
        {
            if(animator != null) animator.SetBool("IsRunning", true);

            Vector3 targetPos = Vector3.MoveTowards(transform.position, targetLookPos, moveSpeed * Time.deltaTime);
            targetPos.y = 0.0f; 
            rb.MovePosition(targetPos);
        }
        else 
        {
            if(animator != null) animator.SetBool("IsRunning", false);

            rb.linearVelocity = Vector3.zero; 
            rb.angularVelocity = Vector3.zero;

            if (transform.position.y < -0.1f)
            {
                Vector3 fixPos = transform.position;
                fixPos.y = 0.0f;
                transform.position = fixPos;
            }

            if (Time.time >= nextAttackTime)
            {
                if (animator != null)
                {
                    animator.SetTrigger("Attack");
                }
                
                // YENİ: Saldırı anında oyuncuya hasar ver
                if (playerStats != null)
                {
                    playerStats.TakeDamage(damage);
                }

                nextAttackTime = Time.time + attackRate;
            }
        }
    }
}