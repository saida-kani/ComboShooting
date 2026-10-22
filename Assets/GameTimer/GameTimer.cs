using System;
using System.Collections.Generic;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    // 経過時間
    private float elapsedTime = 0f;

    // タイマーの動作状態
    private bool isRunning = false;

    // 予約された処理
    private class ScheduledTask
    {
        public float nextTime;
        public float interval;
        public bool repeat;
        public Action action;
    }

    private List<ScheduledTask> tasks =
        new List<ScheduledTask>();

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
        tasks.Clear();
    }

    // 経過時間を取得
    public float GetTime()
    {
        return elapsedTime;
    }

    // 指定秒数後に1回だけ処理する
    public void ScheduleOnce(float seconds, Action action)
    {
        if (seconds < 0f || action == null)
        {
            return;
        }

        tasks.Add(new ScheduledTask
        {
            nextTime = elapsedTime + seconds,
            interval = 0f,
            repeat = false,
            action = action
        });
    }

    // 指定秒数ごとに処理を繰り返す
    public void ScheduleRepeating(float seconds, Action action)
    {
        if (seconds <= 0f || action == null)
        {
            return;
        }

        tasks.Add(new ScheduledTask
        {
            nextTime = elapsedTime + seconds,
            interval = seconds,
            repeat = true,
            action = action
        });
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        elapsedTime += Time.deltaTime;

        // 予約された処理を確認
        for (int i = tasks.Count - 1; i >= 0; i--)
        {
            ScheduledTask task = tasks[i];

            if (elapsedTime >= task.nextTime)
            {
                task.action.Invoke();

                if (task.repeat)
                {
                    task.nextTime += task.interval;
                }
                else
                {
                    tasks.RemoveAt(i);
                }
            }
        }
    }
}