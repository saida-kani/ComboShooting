using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameTimer gameTimer;

    // ゲームオーバー画面の生存時間表示
    [SerializeField] private TMP_Text survivalTimeText;


    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        // タイマーを初期化
        gameTimer.ResetTimer();

        // 5秒ごとにスコアを加算
        //gameTimer.ScheduleRepeating(5f, AddTimeScore);

        // ゲーム開始10秒後に敵を出現させる
        //gameTimer.ScheduleOnce(10f, SpawnEnemy);

        // ゲーム開始30秒後にボスを出現させる
        //gameTimer.ScheduleOnce(30f, SpawnBoss);

        // 最後にタイマーを開始
        gameTimer.StartTimer();
    }

    private void AddTimeScore()
    {
        //Debug.Log("時間経過によるスコア加算");

        // 実際のスコア加算関数をここで呼び出す
    }

    private void SpawnEnemy()
    {
        //Debug.Log("敵を出現させる");

        // 敵の出現処理をここで呼び出す
    }

    private void SpawnBoss()
    {
        //Debug.Log("ボスを出現させる");

        // ボスの出現処理をここで呼び出す
    }

    public void GameOver()
    {
        // タイマー停止
        gameTimer.StopTimer();

        // 生存時間を取得
        float survivalTime = gameTimer.GetTime();

        // 分と秒に変換
        int minutes = (int)survivalTime / 60;
        int seconds = (int)survivalTime % 60;

        // ゲームオーバー画面に表示
        survivalTimeText.text =
            $"{minutes:00}:{seconds:00}";

        Debug.Log($"生存時間: {survivalTime:F2}秒");
    }
}