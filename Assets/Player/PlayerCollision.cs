using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField]
    private Player player;

    //プレイヤーの初期体力
    public int currentHp = 100;
    
    public GameObject gameOverPanel;

    //プレイヤーと"Enemy"タグがついたオブジェクトが接触したときに関数 TakeDamage を呼び出す
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyDamage enemyDamage = other.GetComponent<EnemyDamage>();

            if (enemyDamage != null)
            {
                TakeDamage(enemyDamage.attackPower);
            }
        }
    }

    public void TakeDamage(int attackPower)
    {
        //（現在体力）ー（敵の攻撃力）
        currentHp -= attackPower;

        //現在体力の表示（デバッグ用）
        Debug.Log("ダメージを受けました！ 現在の体力：" + currentHp);

        //現在体力が０を下回った際に関数 Die を呼び出す
        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        ScoreManager.Instance.SaveCurrentScore(player);
        //ゲームオーバー時のUIを表示        
        gameOverPanel.SetActive(true);
    }
}