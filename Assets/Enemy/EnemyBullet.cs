using UnityEngine;

// 敵通常弾の見た目、攻撃力、直進、画面外消滅を担当する。
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class EnemyBullet : MonoBehaviour
{
    // 自機のダメージ処理との接続時に、この値を参照する。
    public int Damage { get; private set; }

    private Rigidbody2D body;
    private Camera gameCamera;

    // 重力なしの物理移動とTrigger判定を設定し、画面外判定用のカメラを取得する。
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
            Debug.LogError("敵弾の画面外判定にはMainCameraタグのカメラが必要です。", this);
            Destroy(gameObject);
        }
    }

    // 引数で見た目・大きさ・攻撃力と速度・方向を設定し、Rigidbody2Dで直進させる。
    public void Launch(Vector2 size, Sprite appearance, int damage, float speed, Vector2 direction)
    {
        if (appearance == null || size.x <= 0f || size.y <= 0f || damage <= 0
            || speed <= 0f || direction.sqrMagnitude == 0f)
        {
            Destroy(gameObject);
            return;
        }

        Damage = damage;
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = appearance;
        transform.localScale = new Vector3(size.x, size.y, 1f);

        // 見た目を差し替えた際にも円形の当たり判定をSpriteの範囲に合わせる。
        CircleCollider2D hitbox = GetComponent<CircleCollider2D>();
        hitbox.offset = appearance.bounds.center;
        hitbox.radius = Mathf.Max(appearance.bounds.extents.x, appearance.bounds.extents.y);
        body.linearVelocity = direction.normalized * speed;
    }

    // 弾の中心が画面外、またはカメラの背後へ出たら消す。
    private void LateUpdate()
    {
        if (gameCamera == null)
            return;

        Vector3 position = gameCamera.WorldToViewportPoint(transform.position);
        if (position.z <= 0f || position.x < 0f || position.x > 1f
            || position.y < 0f || position.y > 1f)
            Destroy(gameObject);
    }
}
