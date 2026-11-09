using UnityEngine;

// 高体力・大型の直進する敵。体力と大きさはPrefabで設定し、弾は発射しない。
public class TankEnemy : Enemy
{
    [SerializeField, Min(0f)] private float moveSpeed = 0.5f;

    // 生成側から指定された方向へ、ゲーム内時間に合わせて低速で進む。
    protected override Vector2 GetNextPosition(Vector2 currentPosition)
    {
        return currentPosition + MoveDirection.normalized * moveSpeed * Time.deltaTime;
    }
}
