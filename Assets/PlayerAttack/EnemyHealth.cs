using UnityEngine;

// 敵に付けるダメージ受付用コンポーネント。体力を管理し、0になったら敵を消滅させる。
public class EnemyHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;

    public int CurrentHealth { get; private set; }

    // 現在体力を設定された最大体力で初期化する。
    protected virtual void Awake()
    {
        CurrentHealth = maxHealth;
    }

    // 正のダメージを受け付ける。体力0の相手への追加ダメージは無視する。
    public void TakeDamage(int damage)
    {
        if (damage <= 0 || CurrentHealth <= 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        if (CurrentHealth == 0)
            Die();
    }

    // 継承先で撃破時の処理を追加できるようにする。
    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    public int GetMaxHealth()
    {
        return this.maxHealth;
    }
}
