using UnityEngine;
using UnityEngine.InputSystem;

// 自機に付け、通常弾の生成と発射間隔を管理する。
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private PlayerBullet bulletPrefab;
    [SerializeField, Min(0.01f)] private float fireInterval = 0.2f;

    private float nextFireTime;

    // 左クリックでカーソル方向へ撃つ。発射間隔はゲーム時間基準で、スローの影響を受ける。
    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            return;

        if (Time.timeScale == 0f || Time.time < nextFireTime || bulletPrefab == null)
            return;

        Camera gameCamera = Camera.main;
        if (gameCamera == null)
            return;

        Vector3 firePosition = transform.position;
        // カメラからカーソルへ伸びるレイを、自機と同じXY平面に投影する。
        Ray cursorRay = gameCamera.ScreenPointToRay(mouse.position.ReadValue());
        Plane firePlane = new Plane(Vector3.forward, firePosition);
        if (!firePlane.Raycast(cursorRay, out float distance))
            return;

        Vector2 fireDirection = cursorRay.GetPoint(distance) - firePosition;
        if (fireDirection.sqrMagnitude <= 0.000001f)
            return;

        PlayerBullet bullet = Instantiate(bulletPrefab, firePosition, Quaternion.identity);
        bullet.Launch(fireDirection);
        nextFireTime = Time.time + Mathf.Max(0.01f, fireInterval);
    }
}
