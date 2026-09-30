using UnityEngine;

// 動作確認用の直進する敵。移動・発射の設定はInspectorから変更できる。
public class StraightEnemy : Enemy
{
    // 移動方向と1秒あたりの速さ。方向が(1, 0)なら右、(0, -1)なら下へ進む。
    [SerializeField] private Vector2 moveDirection = Vector2.right;
    [SerializeField, Min(0f)] private float moveSpeed = 1f;
    [SerializeField] private Vector2 fireDirection = Vector2.down;
    [SerializeField, Min(0.01f)] private float fireInterval = 1f;
    [SerializeField] private Vector2 bulletSize = new Vector2(0.25f, 0.25f);
    [SerializeField] private Sprite bulletAppearance;
    [SerializeField, Min(1)] private int bulletDamage = 1;
    [SerializeField, Min(0.01f)] private float bulletSpeed = 3f;

    private float fireTimer;

    // 現在位置に「方向×速度×経過時間」を足して次の位置を返す。スローの影響も受ける。
    protected override Vector2 GetNextPosition(Vector2 currentPosition)
    {
        return currentPosition + moveDirection.normalized * moveSpeed * Time.deltaTime;
    }

    // 共通の移動処理を実行し、設定したゲーム内時間の間隔で弾を発射する。
    protected override void Update()
    {
        base.Update();
        if (CurrentHealth <= 0 || Time.timeScale == 0f)
            return;

        fireTimer += Time.deltaTime;
        if (fireTimer < fireInterval)
            return;

        fireTimer = 0f;
        FireNormalBullet(bulletSize, bulletAppearance, bulletDamage, bulletSpeed, fireDirection);
    }
}
