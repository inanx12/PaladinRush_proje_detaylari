using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Hocanın İstediği 8. Madde: Değişkenler
    public float moveSpeed = 10.0f; // FPS'de biraz daha hızlı olmak iyidir
    public float jumpForce = 7.0f;     
    
    private Rigidbody rb;
    private Animator animator; 
    
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Animator bileşenini buluyoruz
        animator = GetComponent<Animator>();

        // ÇÖZÜM 1: Karakterin fiziksel darbelerle dönmesini kilitliyoruz.
        // Düşmanlar çarpınca karakter topaç gibi dönmeyecek.
        rb.freezeRotation = true; 
    }

    void Update()
    {
        // --- 1. Hareket Girdileri ---
        float x = Input.GetAxis("Horizontal"); // A-D (Yan adım)
        float z = Input.GetAxis("Vertical");   // W-S (İleri-Geri)

        // --- 2. FPS HAREKET MANTIĞI (ÖNEMLİ KISIM) ---
        // transform.right -> Karakterin SAĞ tarafı (Kafayı çevirince değişir)
        // transform.forward -> Karakterin ÖN tarafı (Kafayı çevirince değişir)
        // Bu ikisini toplayarak "Baktığım yöne göre git" diyoruz.
        Vector3 move = transform.right * x + transform.forward * z;

        // --- 3. Hareketi Uygula ---
        // Space.World kullanıyoruz çünkü 'move' vektörünü zaten dünya yönlerine göre hesapladık
        transform.Translate(move * moveSpeed * Time.deltaTime, Space.World);

        // --- 4. Animasyon Kontrolü ---
        // Hareket varsa koşma animasyonunu aç
        if (move.magnitude > 0.1f)
        {
            animator.SetBool("IsRunning", true);
        }
        else
        {
            animator.SetBool("IsRunning", false);
        }

        // --- 5. Zıplama Kontrolü ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        // Raycast ile zemin kontrolü (Hocanın 5. Maddesi)
        if (Physics.Raycast(transform.position, Vector3.down, 1.1f))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    void Jump()
    {
        // Fiziksel zıplama
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        
        // Zıplama Animasyonu Tetikle
        animator.SetTrigger("Jump");
    }
}