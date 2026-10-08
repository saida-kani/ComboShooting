using UnityEngine;

// 敵側の最小限の受け口。敵オブジェクトに付けて使用する。
public class TestEnemy : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;
    [SerializeField] private ScoreUI scoreUI;

    public int CurrentHealth { get; private set; }

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || CurrentHealth <= 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        if (CurrentHealth == 0)
        {
            Destroy(gameObject);
            scoreUI.AddScore(100);
        }
    }
}
