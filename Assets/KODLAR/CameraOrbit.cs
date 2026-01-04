using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target; // Takip edilecek Paladin

    public float distance = 8.0f; // Karakterden ne kadar uzaktayız?
    public float sensitivity = 2.0f; // Mouse hassasiyeti

    // Kameranın dikeyde ne kadar dönebileceği (Tavana veya yere girmesin)
    public float yMinLimit = -20f;
    public float yMaxLimit = 80f;

    private float currentX = 0.0f;
    private float currentY = 0.0f;

    void Start()
    {
        // Mouse imlecini gizle ve ekrana kilitle
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Mouse hareketlerini al
        currentX += Input.GetAxis("Mouse X") * sensitivity;
        currentY -= Input.GetAxis("Mouse Y") * sensitivity;

        // Dikey açıyı sınırla (Tepetaklak olmamak için)
        currentY = Mathf.Clamp(currentY, yMinLimit, yMaxLimit);

        // Döndürme mantığı (Matematiksel Hesaplama - Quaternion - Madde 2)
        Vector3 dir = new Vector3(0, 0, -distance);
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        // Kameranın yeni pozisyonu: Karakter Pozisyonu + Dönüş Açısı * Mesafe
        // Vector3.up * 1.5f -> Karakterin ayaklarına değil kafasına bakmak için
        transform.position = target.position + (Vector3.up * 1.5f) + rotation * dir;
        
        // Kamerayı karaktere baktır
        transform.LookAt(target.position + (Vector3.up * 1.5f));
    }
}