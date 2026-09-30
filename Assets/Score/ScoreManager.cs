using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ゲームのスコアとランキングを管理するクラス
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    /// <summary>
    /// 現在のスコア
    /// </summary>
    private int currentScore = 0;

    /// <summary>
    /// プレイヤー名とクリア時のスコアを保存するデータ
    /// </summary>
    [Serializable]
    public class ScoreData
    {
        public string playerName;
        public int score;

        public ScoreData(string playerName, int score)
        {
            this.playerName = playerName;
            this.score = score;
        }
    }

    /// <summary>
    /// ランキングデータ
    /// スコアの降順で管理する
    /// </summary>
    private List<ScoreData> scoreList = new List<ScoreData>();

    /// <summary>
    /// JsonUtilityでListを保存するためのクラス
    /// </summary>
    [Serializable]
    private class ScoreListData
    {
        public List<ScoreData> scores = new List<ScoreData>();
    }

    /// <summary>
    /// PlayerPrefsに保存するときに使用するキー
    /// </summary>
    private const string SCORE_SAVE_KEY = "ScoreRanking";

    private void Awake()
    {
        // ScoreManagerがすでに存在する場合は削除する
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーン遷移してもScoreManagerを維持する
        DontDestroyOnLoad(gameObject);

        // 保存されているランキングを読み込む
        LoadScoreList();
    }

    /// <summary>
    /// 現在のスコアを取得する
    /// </summary>
    /// <returns>現在のスコア</returns>
    public int GetCurrentScore()
    {
        return currentScore;
    }

    /// <summary>
    /// 現在のスコアに指定された値を加算する
    /// </summary>
    /// <param name="value">加算する値</param>
    /// <returns>加算後の現在スコア</returns>
    public int AddScore(int value)
    {
        currentScore += value;

        return currentScore;
    }


    // 現在のスコアをランキングに保存し、
    // 現在のスコアを0に戻す
    public void SaveCurrentScore(Player player)
    {
        if (player == null)
        {
            Debug.LogWarning("Playerが指定されていません。");
            return;
        }

        // Playerクラスからプレイヤー名を取得
        string playerName = player.getName();

        // 同じ名前のプレイヤーを検索
        ScoreData existingData =
            scoreList.Find(data => data.playerName == playerName);

        if (existingData != null)
        {
            // 現在スコアの方が高い場合のみ更新
            if (currentScore > existingData.score)
            {
                existingData.score = currentScore;
            }
        }
        else
        {
            // 登録されていないプレイヤーの場合は新しく追加
            scoreList.Add(new ScoreData(playerName, currentScore));
        }

        // スコアが高い順に並び替える
        scoreList.Sort((a, b) => b.score.CompareTo(a.score));

        // ランキングを保存
        SaveScoreList();

        // 現在スコアを初期化
        currentScore = 0;
    }

    /// ランキングデータを取得する
    /// 返り値：ランキングデータ
    public List<ScoreData> GetScoreList()
    {
        return scoreList;
    }

    /// ランキングデータをPlayerPrefsに保存する
    private void SaveScoreList()
    {
        ScoreListData data = new ScoreListData();
        data.scores = scoreList;

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(SCORE_SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    /// PlayerPrefsからランキングデータを読み込む
    private void LoadScoreList()
    {
        if (!PlayerPrefs.HasKey(SCORE_SAVE_KEY))
        {
            scoreList = new List<ScoreData>();
            return;
        }

        string json = PlayerPrefs.GetString(SCORE_SAVE_KEY);

        ScoreListData data =
            JsonUtility.FromJson<ScoreListData>(json);

        if (data != null && data.scores != null)
        {
            scoreList = data.scores;

            // 念のためスコアの降順に並び替える
            scoreList.Sort((a, b) => b.score.CompareTo(a.score));
        }
        else
        {
            scoreList = new List<ScoreData>();
        }
    }
}