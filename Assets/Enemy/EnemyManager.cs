using System.Collections.Generic;
using UnityEngine;

// 指定した敵を、UI用の余白を除いた画面端から生成して初期の移動方向を設定する。
public class EnemyManager : MonoBehaviour
{
    [System.Flags]
    public enum SpawnEdges
    {
        None = 0,
        Top = 1,
        Right = 2,
        Bottom = 4,
        Left = 8,
        All = Top | Right | Bottom | Left
    }

    public enum TargetMode
    {
        Center,
        PlayerPosition
    }

    // 生成する敵と、再生開始時に1体生成するかを設定する。
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private bool spawnOnStart = true;

    // 出現する辺を選ぶ。余白は画面の幅・高さに対する割合で、0.15なら15%。
    [SerializeField] private SpawnEdges spawnEdges = SpawnEdges.All;
    [SerializeField, Range(0f, 0.49f)] private float topMargin = 0.15f;
    [SerializeField, Range(0f, 0.49f)] private float bottomMargin = 0.02f;
    [SerializeField, Range(0f, 0.49f)] private float leftMargin = 0.02f;
    [SerializeField, Range(0f, 0.49f)] private float rightMargin = 0.02f;

    // 進行先は中央か、生成時に取得したプレイヤーの位置。
    [SerializeField] private TargetMode targetMode = TargetMode.Center;
    [SerializeField] private Transform player;
    // 狙う位置のばらつき。画面の幅・高さに対する割合で、0ならばらつきなし。
    [SerializeField] private Vector2 targetSpread = new Vector2(0.15f, 0.1f);

    // 設定が有効なら、再生開始時に1体だけ生成する。
    private void Start()
    {
        if (spawnOnStart)
            SpawnConfiguredEnemy();
    }

    // コンポーネントのメニューやUnityEventから、Inspectorで指定した敵を1体生成する。
    [ContextMenu("Spawn Enemy (Play Mode)")]
    public void SpawnConfiguredEnemy()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("敵の生成は再生中に実行してください。", this);
            return;
        }

        SpawnEnemy(enemyPrefab);
    }

    // 種類を引数で指定して生成する。設定不足なら生成せずnullを返す。
    public Enemy SpawnEnemy(Enemy prefab)
    {
        Camera gameCamera = Camera.main;
        if (prefab == null || gameCamera == null)
        {
            Debug.LogWarning("敵の生成には敵PrefabとMainCameraが必要です。", this);
            return null;
        }

        if (targetMode == TargetMode.PlayerPosition && player == null)
        {
            Debug.LogWarning("Player Positionを選んだ場合はPlayerを指定してください。", this);
            return null;
        }

        List<SpawnEdges> edges = new List<SpawnEdges>(4);
        foreach (SpawnEdges edge in new[] { SpawnEdges.Top, SpawnEdges.Right,
            SpawnEdges.Bottom, SpawnEdges.Left })
        {
            if ((spawnEdges & edge) != 0)
                edges.Add(edge);
        }

        if (edges.Count == 0)
        {
            Debug.LogWarning("敵を生成する辺を1つ以上選んでください。", this);
            return null;
        }

        float depth = gameCamera.WorldToViewportPoint(prefab.transform.position).z;
        if (depth <= 0f)
        {
            Debug.LogWarning("敵PrefabのZ座標をカメラの前方に設定してください。", this);
            return null;
        }

        Rect bounds = Rect.MinMaxRect(
            Mathf.Clamp(leftMargin, 0f, 0.49f), Mathf.Clamp(bottomMargin, 0f, 0.49f),
            1f - Mathf.Clamp(rightMargin, 0f, 0.49f), 1f - Mathf.Clamp(topMargin, 0f, 0.49f));

        Vector2 spawnPosition = new Vector2(
            Random.Range(bounds.xMin, bounds.xMax), Random.Range(bounds.yMin, bounds.yMax));
        switch (edges[Random.Range(0, edges.Count)])
        {
            case SpawnEdges.Top:
                spawnPosition.y = bounds.yMax;
                break;
            case SpawnEdges.Right:
                spawnPosition.x = bounds.xMax;
                break;
            case SpawnEdges.Bottom:
                spawnPosition.y = bounds.yMin;
                break;
            case SpawnEdges.Left:
                spawnPosition.x = bounds.xMin;
                break;
        }

        Vector2 targetPosition = targetMode == TargetMode.PlayerPosition
            ? (Vector2)gameCamera.WorldToViewportPoint(player.position)
            : new Vector2(0.5f, 0.5f);
        targetPosition += new Vector2(
            Random.Range(-Mathf.Abs(targetSpread.x), Mathf.Abs(targetSpread.x)),
            Random.Range(-Mathf.Abs(targetSpread.y), Mathf.Abs(targetSpread.y)));

        // 大きなばらつきを指定しても、画面内へ向かう方向になるよう狙う位置を内側に収める。
        targetPosition.x = Mathf.Clamp(targetPosition.x, bounds.xMin + 0.001f, bounds.xMax - 0.001f);
        targetPosition.y = Mathf.Clamp(targetPosition.y, bounds.yMin + 0.001f, bounds.yMax - 0.001f);

        Vector3 spawnWorld = gameCamera.ViewportToWorldPoint(
            new Vector3(spawnPosition.x, spawnPosition.y, depth));
        Vector3 targetWorld = gameCamera.ViewportToWorldPoint(
            new Vector3(targetPosition.x, targetPosition.y, depth));
        Enemy enemy = Instantiate(prefab, spawnWorld, prefab.transform.rotation);
        enemy.SetMoveDirection((Vector2)(targetWorld - spawnWorld));
        return enemy;
    }
}
