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

    // 最後にプレイしたプレイヤー名とスコア
    private string lastPlayerName = "";
    private int lastPlayerScore = 0;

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
    private const string LAST_PLAYER_NAME_KEY = "LastPlayerName";
    private const string LAST_PLAYER_SCORE_KEY = "LastPlayerScore";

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




        AddTestScoreData(); ///////////////////////////////////////////////////////////////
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

        // 初期化する前に今回のスコアを保存しておく
        int finalScore = currentScore;

        // 最後に遊んだプレイヤーの情報を更新
        lastPlayerName = playerName;
        lastPlayerScore = finalScore;
        SaveLastPlayerData();

        // 同じ名前のプレイヤーを検索
        ScoreData existingData =
            scoreList.Find(data => data.playerName == playerName);

        if (existingData != null)
        {
            // 現在スコアの方が高い場合のみ更新
            if (finalScore > existingData.score)
            {
                existingData.score = finalScore;
            }
        }
        else
        {
            // 登録されていないプレイヤーの場合は新しく追加
            scoreList.Add(new ScoreData(playerName, finalScore));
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
    /// <summary>
    /// 最後にプレイしたプレイヤー名を取得する
    /// </summary>
    public string GetLastPlayerName()
    {
        return lastPlayerName;
    }

    /// <summary>
    /// 最後にプレイしたときのスコアを取得する
    /// </summary>
    public int GetLastPlayerScore()
    {
        return lastPlayerScore;
    }

    /// <summary>
    /// 最後にプレイしたプレイヤーのランキング順位を取得する
    /// </summary>
    public int GetLastPlayerRank()
    {
        for (int i = 0; i < scoreList.Count; i++)
        {
            if (scoreList[i].playerName == lastPlayerName)
            {
                return i + 1;
            }
        }

        return -1;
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
    /// <summary>
    /// 最後にプレイしたプレイヤー情報を保存する
    /// </summary>
    private void SaveLastPlayerData()
    {
        PlayerPrefs.SetString(
            LAST_PLAYER_NAME_KEY,
            lastPlayerName
        );

        PlayerPrefs.SetInt(
            LAST_PLAYER_SCORE_KEY,
            lastPlayerScore
        );

        PlayerPrefs.Save();
    }

    /// <summary>
    /// 最後にプレイしたプレイヤー情報を読み込む
    /// </summary>
    private void LoadLastPlayerData()
    {
        lastPlayerName =
            PlayerPrefs.GetString(
                LAST_PLAYER_NAME_KEY,
                ""
            );

        lastPlayerScore =
            PlayerPrefs.GetInt(
                LAST_PLAYER_SCORE_KEY,
                0
            );
    }


    /// <summary>
    /// ランキング表示確認用のテストデータを追加する
    /// </summary>
    public void AddTestScoreData()
    {
        scoreList.Clear();

        scoreList.Add(new ScoreData("Alice", 15000));
        scoreList.Add(new ScoreData("Bob", 12500));
        scoreList.Add(new ScoreData("Charlie", 10000));
        scoreList.Add(new ScoreData("David", 8500));
        scoreList.Add(new ScoreData("Emma", 7000));
        scoreList.Add(new ScoreData("Frank", 5500));
        scoreList.Add(new ScoreData("Grace", 4000));
        scoreList.Add(new ScoreData("Henry", 3000));
        scoreList.Add(new ScoreData("Ivy", 2000));
        scoreList.Add(new ScoreData("Jack", 1000));

        // スコアの降順に並び替える
        scoreList.Sort(
            (a, b) => b.score.CompareTo(a.score)
        );

        // 最後にプレイしたプレイヤーもテスト用に設定
        lastPlayerName = "David";
        lastPlayerScore = 8500;
    }
}