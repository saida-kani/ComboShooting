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

    [SerializeField] private ParticleSystem grazeEffectPrefab;

    private Collider2D playerCollider;


    private void Awake()
    {
        if (transform.parent != null)
            playerCollider = transform.parent.GetComponent<Collider2D>();
    }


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

        PlayGrazeEffect(other);

        grazeCount++;

        grazeText.text = "Graze: " + grazeCount;

        ScoreUI.Instance.AddScore(30);　// かすり成功時にスコアを加算
        Debug.Log("かすり成立！ 回数：" + grazeCount);
    }


    private void PlayGrazeEffect(Collider2D enemy)
    {
        if (grazeEffectPrefab == null)
            return;

        Vector3 playerPosition = playerCollider != null
            ? playerCollider.bounds.center
            : transform.position;
        Vector2 direction = (Vector2)(enemy.bounds.center - playerPosition);
        if (direction.sqrMagnitude < 0.000001f)
            direction = Vector2.up;

        // 敵が通過した側の自機表面から、外向きに火花を散らす。
        Vector3 effectPosition = playerCollider != null
            ? (Vector3)playerCollider.ClosestPoint(enemy.bounds.center)
            : playerPosition;
        effectPosition.z = playerPosition.z;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 親の拡大率や移動を引き継がず、その場で消える。
        Instantiate(grazeEffectPrefab, effectPosition, Quaternion.Euler(0f, 0f, angle));
    }


    // プレイヤーが敵に被弾したときに呼ぶ
    public void OnHit(GameObject enemy)
    {
        // 今回の通過では被弾したと記録
        hitEnemies.Add(enemy);

        Debug.Log("被弾しました。この通過ではかすり不成立です。");
    }
}
