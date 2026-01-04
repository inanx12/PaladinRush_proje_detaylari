using UnityEngine;
using System.Collections.Generic;

public class InfiniteMap : MonoBehaviour
{
    // ESKİSİ: public GameObject planePrefab;
    
    // YENİSİ: Array (Dizi) kullanıyoruz!
    // Unity'de buraya oluşturduğun 3-4 farklı zemin prefabını sürükleyeceksin.
    public GameObject[] planePrefabs; 

    public Transform player;
    public int tileSize = 50; // Senin prefab boyutun (50 yapmıştık galiba)
    
    // GÜNCELLEME: Görüş mesafesini artırıyoruz ki ufukta ağaçlar önceden hazır olsun.
    // 2 yerine 3 veya 4 yaparsan çok daha uzaktakiler görünür, aniden çıkmaz.
    public int viewRadius = 3; 

    private Dictionary<Vector2, GameObject> activeTiles = new Dictionary<Vector2, GameObject>();

    void Update()
    {
        int playerTileX = Mathf.RoundToInt(player.position.x / tileSize);
        int playerTileZ = Mathf.RoundToInt(player.position.z / tileSize);

        for (int x = -viewRadius; x <= viewRadius; x++)
        {
            for (int z = -viewRadius; z <= viewRadius; z++)
            {
                Vector2 tileCoord = new Vector2(playerTileX + x, playerTileZ + z);
                if (!activeTiles.ContainsKey(tileCoord))
                {
                    SpawnTile(tileCoord);
                }
            }
        }

        // Uzaktakileri silme kodu (Daha toleranslı hale getirdik)
        List<Vector2> tilesProjectKeys = new List<Vector2>(activeTiles.Keys);
        foreach (Vector2 key in tilesProjectKeys)
        {
            float distance = Vector2.Distance(key, new Vector2(playerTileX, playerTileZ));
            
            // GÜNCELLEME: viewRadius + 1 yerine + 2 yaptık.
            // Yani oyuncu harita parçasından iyice uzaklaşmadan silinmesin.
            // Bu sayede arkana baktığında hemen yok olan bir dünya görmezsin.
            if (distance > viewRadius + 2)
            {
                Destroy(activeTiles[key]);
                activeTiles.Remove(key);
            }
        }
    }

    void SpawnTile(Vector2 coord)
    {
        Vector3 pos = new Vector3(coord.x * tileSize, 0, coord.y * tileSize);

        // HOCANIN İSTEDİĞİ ARRAY KULLANIMI:
        // Listeden rastgele bir zemin seçiyoruz
        int randomIndex = Random.Range(0, planePrefabs.Length);
        
        // Hata önleyici: Eğer dizi boşsa işlem yapma
        if (planePrefabs.Length > 0)
        {
            GameObject selectedPrefab = planePrefabs[randomIndex];
            GameObject newTile = Instantiate(selectedPrefab, pos, Quaternion.identity);
            activeTiles.Add(coord, newTile);
        }
    }
}