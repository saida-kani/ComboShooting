using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ランキングの1人分の表示を管理する
/// </summary>
public class RankingItem : MonoBehaviour
{
    [SerializeField]
    private TMP_Text rankText;

    [SerializeField]
    private TMP_Text playerNameText;

    [SerializeField]
    private TMP_Text scoreText;

    [SerializeField]
    private Image backgroundImage;

    [SerializeField]
    private GameObject GoldMedal;

    [SerializeField]
    private GameObject SilverMedal;

    [SerializeField]
    private GameObject BronzeMedal;

    [Header("通常時の背景色")]
    [SerializeField]
    private Color normalColor = Color.white;

    [Header("最後にプレイしたプレイヤーの背景色")]
    [SerializeField]
    private Color currentPlayerColor = Color.cyan;

    [Header("上位3名の文字色")]
    [SerializeField]
    private Color firstPlaceColor =
        new Color(1.0f, 0.84f, 0.0f);

    [SerializeField]
    private Color secondPlaceColor =
        new Color(0.75f, 0.75f, 0.75f);

    [SerializeField]
    private Color thirdPlaceColor =
        new Color(0.80f, 0.50f, 0.20f);

    /// <summary>
    /// ランキング1件分を設定する
    /// </summary>
    public void Setup(
        int rank,
        string playerName,
        int score,
        bool isCurrentPlayer)
    {
        rankText.text = "RANK" + rank;
        playerNameText.text = playerName;
        scoreText.text = score.ToString("N0");

        // 自分の短冊だけ背景色を変更
        if (isCurrentPlayer)
        {
            backgroundImage.color = currentPlayerColor;
        }
        else
        {
            backgroundImage.color = normalColor;
        }

        // 順位に応じた装飾
        switch (rank)
        {
            case 1:
                rankText.color = firstPlaceColor;
                rankText.text = " RANK 1";
                GoldMedal.SetActive(true);
                break;

            case 2:
                rankText.color = secondPlaceColor;
                rankText.text = " RANK 2";
                SilverMedal.SetActive(true);
                break;

            case 3:
                rankText.color = thirdPlaceColor;
                rankText.text = " RANK 3";
                BronzeMedal.SetActive(true);
                break;

            default:
                rankText.color = Color.black;
                break;
        }
    }
}