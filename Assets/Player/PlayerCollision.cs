using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public int currentHp = 100;
    
    public GameObject gameOverPanel;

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
        currentHp -= attackPower;

        Debug.Log("ダメージを受けました！ 現在の体力：" + currentHp);

        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("自機が死亡しました！");
        
        gameOverPanel.SetActive(true);
    }
}