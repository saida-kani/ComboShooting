using UnityEngine;

public class HPTestCollision : MonoBehaviour
{
    // プレイヤーの初期体力
    public int currentHp = 100;
    [SerializeField] private PlayerHPHearts playerHPHearts;

    // プレイヤーと"Enemy"タグがついたオブジェクトが接触したとき
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            HPTestDamage enemyDamage = other.GetComponent<HPTestDamage>();

            if (enemyDamage != null)
            {
                TakeDamage(enemyDamage.attackPower);
            }
        }
    }

    public void TakeDamage(int attackPower)
    {
        // （現在体力）ー（敵の攻撃力）
        currentHp -= attackPower;

        // ハートの表示を更新
        playerHPHearts.UpdateHearts(currentHp);
        
        // 現在体力の表示（デバッグ用）
        Debug.Log("ダメージを受けました！ 現在の体力：" + currentHp);

    }

    private void Start()
    {
        //ハートを表示
        playerHPHearts.UpdateHearts(currentHp);
    }
}