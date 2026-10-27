using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Waveごとの敵生成、クリア判定、最終スコア保存を管理する。
public class WaveManager : MonoBehaviour
{
    // 同じ敵Prefabを、指定した開始時刻と間隔で生成する設定。
    [Serializable]
    public class EnemyGroup
    {
        public Enemy enemyPrefab;
        [Min(1)] public int count = 1;
        [Min(0f)] public float startTime;
        [Min(0f)] public float interval;
    }

    // 1つのWaveで出現する敵グループをまとめる。
    [Serializable]
    public class Wave
    {
        public List<EnemyGroup> groups = new List<EnemyGroup>();
    }

    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private Player player;
    [SerializeField, Min(0f)] private float clearDisplaySeconds = 1f;
    [SerializeField] private UnityEvent onCompleted = new UnityEvent();
    [SerializeField] private List<Wave> waves = new List<Wave>
    {
        new Wave(), new Wave(), new Wave(), new Wave(), new Wave()
    };

    private readonly List<Enemy> spawnedEnemies = new List<Enemy>();
    private int[] spawnedCountByGroup;
    private int currentWaveIndex;
    private float waveElapsedTime;
    private float clearVisibleTime;
    private bool isRunning;
    private bool finalClearPending;

    public int CurrentWaveNumber => waves == null || waves.Count == 0
        ? 0 : Mathf.Min(currentWaveIndex + 1, waves.Count);
    public int WaveCount => waves == null ? 0 : waves.Count;
    public int TotalEnemyCount => GetCurrentWaveEnemyCount();
    public int ClearedEnemyCount => CountDestroyedEnemies();
    public bool IsWaveClearVisible { get; private set; }
    public bool IsCompleted { get; private set; }

    // 参照とWave設定を確認してから最初のWaveを開始する。
    private void Start()
    {
        if (!ValidateSetup())
            return;

        clearDisplaySeconds = Mathf.Max(0f, clearDisplaySeconds);
        BeginWave(0);
        isRunning = true;
    }

    // ゲーム時間で生成を進め、敵が全滅したWaveを判定する。
    private void Update()
    {
        if (!isRunning || IsCompleted || Time.timeScale <= 0f)
            return;

        UpdateClearDisplay();
        if (finalClearPending)
        {
            if (clearVisibleTime <= 0f)
                CompleteGame();
            return;
        }

        waveElapsedTime += Time.deltaTime;
        Wave wave = waves[currentWaveIndex];
        for (int groupIndex = 0; groupIndex < wave.groups.Count; groupIndex++)
        {
            EnemyGroup group = wave.groups[groupIndex];
            while (spawnedCountByGroup[groupIndex] < group.count
                && waveElapsedTime >= group.startTime + spawnedCountByGroup[groupIndex] * group.interval)
            {
                Enemy spawnedEnemy = enemyManager.SpawnEnemy(group.enemyPrefab);
                if (spawnedEnemy == null)
                {
                    StopWithError("敵を生成できませんでした。EnemyManagerとシーン設定を確認してください。");
                    return;
                }

                spawnedEnemies.Add(spawnedEnemy);
                spawnedCountByGroup[groupIndex]++;
            }
        }

        if (AllEnemiesScheduled() && CountDestroyedEnemies() == spawnedEnemies.Count)
            ClearCurrentWave();
    }

    // 全Waveの参照と生成条件を検査し、不正な設定なら開始しない。
    private bool ValidateSetup()
    {
        if (enemyManager == null)
            return StopWithError("EnemyManagerを設定してください。");
        if (player == null)
            return StopWithError("Playerを設定してください。");
        if (ScoreManager.Instance == null)
            return StopWithError("ScoreManager.Instanceが見つかりません。");
        if (waves == null || waves.Count == 0)
            return StopWithError("Waveを1つ以上設定してください。");

        for (int waveIndex = 0; waveIndex < waves.Count; waveIndex++)
        {
            Wave wave = waves[waveIndex];
            if (wave == null || wave.groups == null || wave.groups.Count == 0)
                return StopWithError("Wave " + (waveIndex + 1) + " に敵グループを1つ以上設定してください。");

            for (int groupIndex = 0; groupIndex < wave.groups.Count; groupIndex++)
            {
                EnemyGroup group = wave.groups[groupIndex];
                if (group == null || group.enemyPrefab == null)
                    return StopWithError("Wave " + (waveIndex + 1) + " の敵グループ " + (groupIndex + 1) + " にEnemy Prefabを設定してください。");
                if (group.count <= 0)
                    return StopWithError("Wave " + (waveIndex + 1) + " の敵数は1以上にしてください。");
                if (!IsFiniteNonNegative(group.startTime) || !IsFiniteNonNegative(group.interval))
                    return StopWithError("Wave " + (waveIndex + 1) + " の開始時間と生成間隔は0以上の有限値にしてください。");
            }
        }

        return true;
    }

    // 指定Waveの生成状態を初期化する。
    private void BeginWave(int waveIndex)
    {
        currentWaveIndex = waveIndex;
        waveElapsedTime = 0f;
        spawnedEnemies.Clear();
        spawnedCountByGroup = new int[waves[waveIndex].groups.Count];
    }

    // 予約分をすべて生成し、生成済みの敵が全滅したときWaveをクリアする。
    private void ClearCurrentWave()
    {
        IsWaveClearVisible = true;
        clearVisibleTime = clearDisplaySeconds;

        if (currentWaveIndex + 1 < waves.Count)
        {
            BeginWave(currentWaveIndex + 1);
            return;
        }

        finalClearPending = true;
        if (clearVisibleTime <= 0f)
            CompleteGame();
    }

    // CLEAR表示を実時間で減らす。ポーズ中はUpdate側で停止する。
    private void UpdateClearDisplay()
    {
        if (!IsWaveClearVisible)
            return;

        clearVisibleTime = Mathf.Max(0f, clearVisibleTime - Time.unscaledDeltaTime);
        if (clearVisibleTime <= 0f && !finalClearPending)
            IsWaveClearVisible = false;
    }

    // 最終スコアを一度だけ保存して完了イベントを通知する。
    private void CompleteGame()
    {
        if (IsCompleted)
            return;

        IsCompleted = true;
        IsWaveClearVisible = true;
        isRunning = false;
        ScoreManager.Instance.SaveCurrentScore(player);
        onCompleted?.Invoke();
    }

    // 現在Waveの予約分がすべて生成済みかを返す。
    private bool AllEnemiesScheduled()
    {
        for (int i = 0; i < spawnedCountByGroup.Length; i++)
        {
            if (spawnedCountByGroup[i] < waves[currentWaveIndex].groups[i].count)
                return false;
        }

        return true;
    }

    // Destroy済みになったEnemy参照の数を返す。
    private int CountDestroyedEnemies()
    {
        int destroyedCount = 0;
        for (int i = 0; i < spawnedEnemies.Count; i++)
        {
            if (spawnedEnemies[i] == null)
                destroyedCount++;
        }

        return destroyedCount;
    }

    // 現在Waveの全グループに設定された敵数を返す。
    private int GetCurrentWaveEnemyCount()
    {
        if (waves == null || waves.Count == 0 || currentWaveIndex >= waves.Count
            || waves[currentWaveIndex] == null || waves[currentWaveIndex].groups == null)
            return 0;

        int total = 0;
        foreach (EnemyGroup group in waves[currentWaveIndex].groups)
        {
            if (group != null)
                total += Mathf.Max(0, group.count);
        }

        return total;
    }

    // 開始時刻と生成間隔が有限かつ0以上かを返す。
    private static bool IsFiniteNonNegative(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value) && value >= 0f;
    }

    // 設定エラーを記録してWave進行を停止する。
    private bool StopWithError(string message)
    {
        Debug.LogError(message, this);
        isRunning = false;
        enabled = false;
        return false;
    }

    // InspectorでCLEAR表示時間を0以上に保つ。
    private void OnValidate()
    {
        clearDisplaySeconds = Mathf.Max(0f, clearDisplaySeconds);
    }
}
