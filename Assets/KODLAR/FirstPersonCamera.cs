using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    public Transform playerBody; // Karakterin kendisini (Paladin) buraya sürükle
    public float mouseSensitivity = 100f; // Mouse hızı

    float xRotation = 0f;

    void Start()
    {
        // Mouse imlecini ekrana kilitler ve gizler
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Mouse hareketlerini al
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Yukarı/Aşağı bakış hesaplaması
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Kafayı 360 derece döndürüp kırmasın diye sınır

        // 1. Kamerayı yukarı/aşağı oynat (Sadece kamera döner)
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 2. Gövdeyi sağa/sola çevir (Komple karakter döner)
        playerBody.Rotate(Vector3.up * mouseX);
    }
}