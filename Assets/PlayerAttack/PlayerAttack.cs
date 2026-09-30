using UnityEngine;
using UnityEngine.InputSystem;

// 自機に付け、通常弾の生成と発射間隔を管理する。
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private PlayerBullet bulletPrefab;
    [SerializeField, Min(0.01f)] private float fireInterval = 0.2f;
    [SerializeField] private Vector2 fireDirection = Vector2.up;

    private float nextFireTime;

    // Zキー長押し中に連射する。発射間隔はゲーム時間基準で、スローの影響を受ける。
    private void Update()
    {
        // このプロジェクトは新しいInput Systemを使用している。
        if (Keyboard.current == null || !Keyboard.current.zKey.isPressed)
            return;

        if (Time.timeScale == 0f || Time.time < nextFireTime || bulletPrefab == null)
            return;

        if (fireDirection.sqrMagnitude == 0f)
            return;

        // 移動スクリプトを参照せず、自機の現在位置から発射する。
        PlayerBullet bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.Launch(fireDirection);
        nextFireTime = Time.time + Mathf.Max(0.01f, fireInterval);
    }
}
