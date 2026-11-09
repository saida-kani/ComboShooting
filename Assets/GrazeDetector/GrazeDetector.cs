using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GrazeDetector : MonoBehaviour
{
    // 現在かすり判定の中にいる敵
    private HashSet<GameObject> grazingEnemies = new HashSet<GameObject>();

    // 現在のかすり判定で被弾した敵
    private HashSet<GameObject> hitEnemies = new HashSet<GameObject>();

    // すでにかすり成立した敵
    private HashSet<GameObject> grazedEnemies = new HashSet<GameObject>();

    // かすり回数
    private int grazeCount = 0;

    // かすり回数を表示するText
    [SerializeField] private TextMeshProUGUI grazeText;


    private void Start()
    {
        grazeText.text = "Graze: 0";
    }


    // かすり判定に入った
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy"))
            return;

        // すでにかすった敵なら何もしない
        if (grazedEnemies.Contains(other.gameObject))
            return;

        // 新しくかすり判定に入ったので、
        // 前回の被弾記録をリセットする
        hitEnemies.Remove(other.gameObject);

        // かすり中として記録
        grazingEnemies.Add(other.gameObject);
    }


    // かすり判定から出た
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy"))
            return;

        // かすり中でなければ何もしない
        if (!grazingEnemies.Contains(other.gameObject))
            return;

        // かすり判定から出た
        grazingEnemies.Remove(other.gameObject);

        // この通過中に被弾していた場合はかすりにしない
        if (hitEnemies.Contains(other.gameObject))
        {
            return;
        }

        // かすり成立
        grazedEnemies.Add(other.gameObject);

        grazeCount++;

        grazeText.text = "Graze: " + grazeCount;

        ScoreUI.Instance.AddScore(30);　// かすり成功時にスコアを加算
        Debug.Log("かすり成立！ 回数：" + grazeCount);
    }


    // プレイヤーが敵に被弾したときに呼ぶ
    public void OnHit(GameObject enemy)
    {
        // 今回の通過では被弾したと記録
        hitEnemies.Add(enemy);

        Debug.Log("被弾しました。この通過ではかすり不成立です。");
    }
}