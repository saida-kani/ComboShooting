using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class TestPlayerAttack : MonoBehaviour
{
    [SerializeField] private PlayerBullet bulletPrefab;
    [SerializeField, Min(0.01f)] private float fireInterval = 0.2f;
    [SerializeField] private Vector2 fireDirection = Vector2.up;
    [SerializeField] private ScoreUI scoreUI;

    private float nextFireTime;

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

        scoreUI.AddScore(100);

    }
}
