using UnityEngine;
using TMPro;

public class GameOverTestTime : MonoBehaviour
{
    // 経過時間
    private float elapsedTime = 0f;

    // タイマーの動作状態
    private bool isRunning = false;

    // 生存時間表示用UI
    [SerializeField] private TextMeshProUGUI survivalTimeText;

    // タイマー開始
    public void StartTimer()
    {
        isRunning = true;
    }

    // タイマー停止
    public void StopTimer()
    {
        isRunning = false;
    }

    // タイマーリセット
    public void ResetTimer()
    {
        isRunning = false;
        elapsedTime = 0f;
    }

    // 経過時間を取得
    public float GetTime()
    {
        return elapsedTime;
    }

    private void Start()
    {
        ResetTimer();
        StartTimer();
    }

    private void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    // ゲームオーバー
    public void GameOver()
    {
        StopTimer();

        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        survivalTimeText.text =
            string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}