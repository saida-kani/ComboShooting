using UnityEngine;

// 進行方向に対して左右へ蛇行する敵。弾は発射しない。
public class SnakeEnemy : Enemy
{
    [SerializeField, Min(0f)] private float moveSpeed = 1.2f;
    [SerializeField, Min(0f), Tooltip("直進する軸から左右へ離れる最大距離。")]
    private float waveAmplitude = 0.5f;
    [SerializeField, Min(0.01f), Tooltip("蛇行が1往復するゲーム内時間（秒）。")]
    private float wavePeriod = 2f;

    private float wavePhase;
    private float previousWaveOffset;

    // 直進にsin波の横変位の差分を加える。スロー中は直進と蛇行の両方が遅くなる。
    protected override Vector2 GetNextPosition(Vector2 currentPosition)
    {
        Vector2 forward = MoveDirection.normalized;
        Vector2 sideways = new Vector2(-forward.y, forward.x);
        wavePhase = Mathf.Repeat(wavePhase + 2f * Mathf.PI * Time.deltaTime
            / Mathf.Max(0.01f, wavePeriod), 2f * Mathf.PI);
        float waveOffset = Mathf.Sin(wavePhase) * waveAmplitude;
        Vector2 nextPosition = currentPosition + forward * moveSpeed * Time.deltaTime
            + sideways * (waveOffset - previousWaveOffset);
        previousWaveOffset = waveOffset;
        return nextPosition;
    }
}
