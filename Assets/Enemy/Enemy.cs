using UnityEngine;
using UnityEngine.Events;

// 各種敵の共通処理。HP管理はEnemyHealthを利用し、移動方法は継承先で決める。
[DisallowMultipleComponent]
public abstract class Enemy : EnemyHealth
{
    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField] private UnityEvent onDefeated = new UnityEvent();

    // 生成時に設定する移動方向。Inspectorで指定した方向も同じ値を使う。
    [SerializeField] private Vector2 moveDirection = Vector2.right;
    protected Vector2 MoveDirection => moveDirection;

    private Camera gameCamera;
    private bool hasEnteredScreen;

    // HPを初期化し、画面外判定に使うカメラと、画面内にいるかを確認する。
    protected override void Awake()
    {
        base.Awake();
        gameCamera = Camera.main;
        if (gameCamera == null)
        {
            Debug.LogError("敵の画面外判定にはMainCameraタグのカメラが必要です。", this);
            enabled = false;
            return;
        }

        hasEnteredScreen = IsInsideScreen();
    }

    // 毎フレーム、継承先が計算した次の位置へ敵を移動する。
    protected virtual void Update()
    {
        if (CurrentHealth <= 0 || Time.timeScale == 0f)
            return;

        Vector2 nextPosition = GetNextPosition(transform.position);
        transform.position = new Vector3(nextPosition.x, nextPosition.y, transform.position.z);
    }

    // 生成側から初期の移動方向を指定する。速さは各敵の設定を使う。
    public void SetMoveDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0f)
            moveDirection = direction.normalized;
    }

    // 現在位置を受け取り、次のフレームの位置を返す。移動量ではない。
    protected abstract Vector2 GetNextPosition(Vector2 currentPosition);

    // 敵の現在位置から、大きさ・見た目・攻撃力・速度・方向を指定して弾を発射する。
    // 大きさはSpriteの元サイズに対する倍率。発射方向は正規化して使う。
    public void FireNormalBullet(Vector2 size, Sprite appearance, int damage, float speed,
        Vector2 direction)
    {
        if (CurrentHealth <= 0 || bulletPrefab == null || appearance == null
            || size.x <= 0f || size.y <= 0f || damage <= 0 || speed <= 0f
            || direction.sqrMagnitude == 0f)
            return;

        EnemyBullet bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.Launch(size, appearance, damage, speed, direction);
    }

    // 移動後に画面外かを確認し、一度入場した敵が外へ出たら撃破扱いにせず消す。
    private void LateUpdate()
    {
        if (gameCamera == null || CurrentHealth <= 0)
            return;

        bool isInside = IsInsideScreen();
        // 左端や少し画面外から生成されても、入場前には消さない。
        if (isInside)
            hasEnteredScreen = true;
        else if (hasEnteredScreen)
            Destroy(gameObject);
    }

    // 敵の中心がゲーム用カメラの表示範囲内にあればtrueを返す。
    private bool IsInsideScreen()
    {
        Vector3 position = gameCamera.WorldToViewportPoint(transform.position);
        return position.z > 0f && position.x >= 0f && position.x <= 1f
            && position.y >= 0f && position.y <= 1f;
    }

    // HPが0になったら撃破イベントを通知して消す。スコア管理などを接続するための処理。
    // 画面外消滅では呼ばない。
    protected override void Die()
    {
        onDefeated.Invoke();
        base.Die();
    }
}
