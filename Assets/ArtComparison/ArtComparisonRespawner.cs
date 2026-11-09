using UnityEngine;

// 1レーンに1体を保ち、撃破・画面外消滅の後に同じ種類の敵を再登場させる。
public class ArtComparisonRespawner : MonoBehaviour
{
    [SerializeField] private Enemy[] enemyPrefabs;
    [SerializeField] private Enemy[] initialEnemies;
    [SerializeField, Min(0.1f)] private float respawnDelay = 1.5f;

    private Enemy[] activeEnemies;
    private float[] remaining;
    private Camera gameCamera;

    private void Awake()
    {
        gameCamera = Camera.main;
        activeEnemies = new Enemy[enemyPrefabs.Length];
        remaining = new float[enemyPrefabs.Length];
        for (int i = 0; i < activeEnemies.Length; i++)
            if (initialEnemies != null && i < initialEnemies.Length) activeEnemies[i] = initialEnemies[i];
    }

    private void Update()
    {
        if (gameCamera == null || Time.timeScale == 0f) return;
        for (int i = 0; i < activeEnemies.Length; i++)
        {
            if (activeEnemies[i] != null)
            {
                remaining[i] = respawnDelay;
                continue;
            }
            remaining[i] -= Time.deltaTime;
            if (remaining[i] > 0f || enemyPrefabs[i] == null) continue;
            float depth = gameCamera.WorldToViewportPoint(enemyPrefabs[i].transform.position).z;
            Vector3 position = gameCamera.ViewportToWorldPoint(new Vector3(0.12f, 0.5f, depth));
            position.y = 2.7f - i * 1.8f;
            activeEnemies[i] = Instantiate(enemyPrefabs[i], position, enemyPrefabs[i].transform.rotation);
        }
    }
}
