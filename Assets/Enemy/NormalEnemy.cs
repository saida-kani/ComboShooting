using UnityEngine;

// 低体力・高速の直進する敵。体力はPrefabで設定し、弾は発射しない。
public class NormalEnemy : Enemy
{
    [SerializeField, Min(0f)] private float moveSpeed = 1f;

    // 生成側から指定された方向へ、ゲーム内時間に合わせて進む。
    protected override Vector2 GetNextPosition(Vector2 currentPosition)
    {
        return currentPosition + MoveDirection.normalized * moveSpeed * Time.deltaTime;
    }
}
