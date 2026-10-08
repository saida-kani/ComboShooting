using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// ランキング画面を生成するクラス
/// </summary>
public class ScoreRanking : MonoBehaviour
{
    [Header("ランキング")]
    [SerializeField]
    private Transform rankingContent;

    [SerializeField]
    private RankingItem rankingItemPrefab;

    [Header("最後にプレイしたプレイヤー")]
    [SerializeField]
    private TMP_Text myRankText;

    [SerializeField]
    private TMP_Text myNameText;

    [SerializeField]
    private TMP_Text myScoreText;

    private void Start()
    {
        CreateRanking();
        UpdateMyScore();
    }

    /// <summary>
    /// ScoreManagerのデータからランキングを生成する
    /// </summary>
    private void CreateRanking()
    {
        List<ScoreManager.ScoreData> scoreList =
            ScoreManager.Instance.GetScoreList();

        string lastPlayerName =
            ScoreManager.Instance.GetLastPlayerName();

        Debug.Log(scoreList);
        Debug.Log(lastPlayerName);
        Debug.Log(scoreList.Count);
        for (int i = 0; i < scoreList.Count; i++)
        {
            ScoreManager.ScoreData data = scoreList[i];

            RankingItem item =
                Instantiate(
                    rankingItemPrefab,
                    rankingContent
                );

            Debug.Log(i);
            int rank = i + 1;

            bool isCurrentPlayer =
                data.playerName == lastPlayerName;

            item.Setup(
                rank,
                data.playerName,
                data.score,
                isCurrentPlayer
            );
        }
    }

    /// <summary>
    /// 最後にプレイしたプレイヤーの情報を表示する
    /// </summary>
    private void UpdateMyScore()
    {
        string playerName =
            ScoreManager.Instance.GetLastPlayerName();

        int score =
            ScoreManager.Instance.GetLastPlayerScore();

        int rank =
            ScoreManager.Instance.GetLastPlayerRank();

        myNameText.text = playerName;
        myScoreText.text = score.ToString("N0");

        if (rank > 0)
        {
            myRankText.text = "RANK  " + rank;
        }
        else
        {
            myRankText.text = "-";
        }
    }
}