using UnityEngine;

// 通常弾の直進、命中時のダメージ通知、命中・画面外での消滅を担当する。
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class PlayerBullet : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float speed = 10f;
    [SerializeField, Min(1)] private int damage = 1;

    private Rigidbody2D body;
    private Camera gameCamera;
    private bool hasHit;

    // 弾用の物理・Trigger設定を初期化し、画面外判定に使うカメラを取得する。
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0f;
        body.linearDamping = 0f;
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        GetComponent<CircleCollider2D>().isTrigger = true;
        gameCamera = Camera.main;

        if (gameCamera == null)
        {
            Debug.LogError("弾の画面外判定にはMainCameraタグのカメラが必要です。", this);
            Destroy(gameObject);
        }
    }

    // 指定方向へ速度を設定する。以降の移動はRigidbody2Dに任せる。
    public void Launch(Vector2 direction)
    {
        // 向きだけを使うことで、斜めに撃っても同じ速さになる。
        body.linearVelocity = direction.normalized * speed;
    }

    // 弾の中心がカメラの表示範囲外、またはカメラの背後に出たら消滅させる。
    private void LateUpdate()
    {
        if (gameCamera == null)
            return;

        // Sceneビューではなく、ゲーム用カメラを基準に判定する。
        Vector3 position = gameCamera.WorldToViewportPoint(transform.position);
        if (position.z < 0f || position.x < 0f || position.x > 1f
            || position.y < 0f || position.y > 1f)
        {
            Destroy(gameObject);
        }
    }

    // EnemyHealthを持つ相手に一度だけダメージを通知し、この弾を消滅させる。
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        // 敵の子オブジェクトに当たり判定が付いている場合も探す。
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy == null)
            return;

        // 同じフレームで複数のColliderに触れても二重にダメージを与えない。
        hasHit = true;
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}
