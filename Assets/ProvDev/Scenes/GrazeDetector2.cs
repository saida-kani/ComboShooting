using System.Collections.Generic;
using UnityEngine;

public class GrazeDetector2 : MonoBehaviour
{
    [SerializeField] private ScoreUI scoreUI;

    // すでにかすった敵を記録する
    private HashSet<GameObject> grazedEnemies = new HashSet<GameObject>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Enemyタグを持っているか確認
        if (!other.CompareTag("Enemy"))
            return;

        // すでにかすった敵なら何もしない
        if (grazedEnemies.Contains(other.gameObject))
            return;

        // かすった敵として記録
        grazedEnemies.Add(other.gameObject);
        scoreUI.AddScore(30);
        Debug.Log("敵をかすりました！");
    }
}