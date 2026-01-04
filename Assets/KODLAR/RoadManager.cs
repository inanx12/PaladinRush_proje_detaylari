using UnityEngine;
using System.Collections.Generic; // Listeleri kullanmak için gerekli

public class RoadManager : MonoBehaviour
{
    // 1. Prefab'ımızı buraya sürükleyeceğiz (Kalıp)
    public GameObject roadPrefab;

    // 2. Oyuncuyu takip etmemiz lazım (Nerede olduğunu bilmek için)
    public Transform playerTransform;

    // 3. Yolun bir parçasının uzunluğu (Unity'de Plane varsayılan 10 birimdir)
    private float roadLength = 10.0f; 

    // 4. Ekranda aynı anda kaç parça görünsün?
    private int numberOfTiles = 7; 

    // 5. Bir sonraki parçanın çıkacağı Z pozisyonu
    private float spawnZ = 0.0f; 

    // 6. Sahnedeki yolları tuttuğumuz liste (Arkada kalanı silmek için)
    private List<GameObject> activeRoads = new List<GameObject>();

    // 7. Oyuncunun güvenli alanı (Arkasındaki yol hemen silinmesin diye)
    // Bunu 15 yaptık, yani oyuncu 15 birim uzaklaşmadan yol silinmez.
    private float safeZone = 15.0f;

    void Start()
    {
        // Oyun başlar başlamaz ekrana 7 tane yol dizelim ki boşluk görünmesin
        for (int i = 0; i < numberOfTiles; i++)
        {
            SpawnTile();
        }
    }

    void Update()
    {
        // DÜZELTME BURADA YAPILDI:
        // Eskiden: if (playerTransform.position.z > spawnZ - (numberOfTiles * roadLength))
        // Şimdi: Sol tarafa "- safeZone" ekledik.
        
        // Mantık: Oyuncunun olduğu yer, güvenli alanı (15m) geçtiyse silme işlemine başla.
        if (playerTransform.position.z - safeZone > (spawnZ - numberOfTiles * roadLength))
        {
            SpawnTile();       // Öne yeni yol ekle
            DeleteTile();      // En arkadaki yolu sil
        }
    }

    // YENİ YOL EKLEME FONKSİYONU (Instantiate - Hocanın 4. Maddesi)
    void SpawnTile()
    {
        // Instantiate(Ne üretilecek, Nerede, Hangi açıda)
        // transform.forward * 0 -> Düz bir açı demek
        GameObject go = Instantiate(roadPrefab, Vector3.forward * spawnZ, Quaternion.identity);
        
        // Ürettiğimiz yolu listeye ekleyelim
        activeRoads.Add(go);

        // Bir sonraki yol 10 birim ileride çıksın
        spawnZ += roadLength;
    }

    // YOL SİLME FONKSİYONU (Destroy)
    void DeleteTile()
    {
        // Listenin en başındaki (en eski) yolu yok et
        Destroy(activeRoads[0]);
        
        // Listeden de kaydını sil
        activeRoads.RemoveAt(0);
    }
}