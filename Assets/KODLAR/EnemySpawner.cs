using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // TEK VE NET: Sadece tek bir düşman prefabı istiyoruz.
    // Oraya hazırladığın sağlam "Zombi" prefabını sürükle.
    public GameObject enemyPrefab; 

    public Transform player;        
    
    public float spawnRate = 4.0f;  // Biraz yavaş doğsunlar, ortalık karışmasın
    
    public float maxSpawnRadius = 20.0f; 
    public float minSpawnRadius = 8.0f;  // Biraz daha uzakta doğsunlar

    private float nextSpawnTime = 0f;

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnEnemy()
    {
        if (player == null || enemyPrefab == null) return;

        // 1. Rastgele Konum
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        float randomDistance = Random.Range(minSpawnRadius, maxSpawnRadius);
        Vector2 spawnPoint = randomDirection * randomDistance;
        
        // 2. Yükseklik Ayarı (Yere batmaması için 0.5f yukarıdan başlatıyoruz)
        Vector3 spawnPos = new Vector3(player.position.x + spawnPoint.x, 0.5f, player.position.z + spawnPoint.y);

        // 3. Yaratma
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}