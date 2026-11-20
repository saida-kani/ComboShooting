using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// 現在スコアの表示と加算演出を管理するクラス
/// </summary>
public class ScoreUI : MonoBehaviour
{
    // シングルトン化し、他クラスからも参照できるように
    public static ScoreUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    [Header("UI")]
    [SerializeField]
    private TMP_Text scoreText;

    [SerializeField]
    private TMP_Text resultScoreText;

    [SerializeField]
    private TMP_Text addScoreText;

    [Header("スコアアニメーション")]
    [SerializeField]
    private float animationDuration = 0.5f;

    [SerializeField]
    private float rouletteSpeed = 30.0f;

    [Header("スコアカラー")]
    [SerializeField]
    private Gradient scoreGradient;

    [SerializeField]
    private int maxColorScore = 10000;

    // 現在画面に表示しているスコア
    private int displayedScore = 0;

    // アニメーションの最終目標スコア
    private int targetScore = 0;

    // 加算演出中か
    private bool isAnimating = false;

    // 現在実行しているアニメーション
    private Coroutine scoreAnimation;

    private int pendingAddScore = 0;
    private Coroutine hideAddScoreCoroutine;

    private void Start()
    {
        displayedScore = ScoreManager.Instance.GetCurrentScore();
        targetScore = displayedScore;

        UpdateScoreText(displayedScore);

        if (addScoreText != null)
        {
            addScoreText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// スコアを加算し、UI上で加算演出を行う
    /// </summary>
    /// <param name="value">加算するスコア</param>
    public void AddScore(int value)
    {
        // ScoreManager上の実際のスコアを更新
        int newScore = ScoreManager.Instance.AddScore(value);

        targetScore = newScore;

        // 加算値を表示
        ShowAddScore(value);

        // すでにアニメーション中なら、
        // 現在の表示値から新しい目標値へ変更する
        if (scoreAnimation != null)
        {
            StopCoroutine(scoreAnimation);
        }

        scoreAnimation = StartCoroutine(
            AnimateScore(displayedScore, targetScore)
        );
    }

    /// <summary>
    /// スコアが増えていくアニメーション
    /// </summary>
    private IEnumerator AnimateScore(int startScore, int endScore)
    {
        isAnimating = true;

        float elapsedTime = 0.0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsedTime / animationDuration);

            // 進捗率からスコアを計算するため、
            // 加算値が大きくても処理回数は増加しない
            int baseScore = Mathf.RoundToInt(
                Mathf.Lerp(startScore, endScore, progress)
            );

            // 下位桁をルーレットのように変化させる
            int rouletteValue =
                Mathf.FloorToInt(elapsedTime * rouletteSpeed);

            int rouletteOffset =
                (rouletteValue * 37) % 100;

            // アニメーション途中だけ下2桁を変化させる
            if (progress < 0.9f)
            {
                displayedScore =
                    (baseScore / 100) * 100
                    + rouletteOffset;
            }
            else
            {
                // 終盤では正しい値に近づける
                displayedScore = baseScore;
            }

            // 目標値を超えないようにする
            if (endScore >= startScore)
            {
                displayedScore =  Mathf.Min(displayedScore, endScore);
            }

            UpdateScoreText(displayedScore);

            yield return null;
        }

        // 最後は必ず実際のスコアと一致させる
        displayedScore = endScore;

        UpdateScoreText(displayedScore);

        isAnimating = false;
        scoreAnimation = null;
    }

    /// <summary>
    /// 「+100」などの加算値を表示する
    /// </summary>
    private void ShowAddScore(int value)
    {
        if (addScoreText == null)
        {
            return;
        }

        // 演出中に追加されたスコアを合算
        pendingAddScore += value;

        addScoreText.gameObject.SetActive(true);

        if (pendingAddScore >= 0)
        {
            addScoreText.text =  "+" + pendingAddScore.ToString("N0");
        }
        else
        {
            addScoreText.text =
                pendingAddScore.ToString("N0");
        }

        // 以前の非表示処理をキャンセル
        if (hideAddScoreCoroutine != null)
        {
            StopCoroutine(hideAddScoreCoroutine);
        }

        hideAddScoreCoroutine =
            StartCoroutine(HideAddScore());
    }
    /// <summary>
    /// 一定時間後に加算値表示を消す
    /// </summary>
    private IEnumerator HideAddScore()
    {
        yield return new WaitForSeconds(animationDuration);

        addScoreText.gameObject.SetActive(false);

        pendingAddScore = 0;
        hideAddScoreCoroutine = null;
    }

    /// <summary>
    /// 現在スコアの表示を更新する
    /// </summary>
    private void UpdateScoreText(int score)
    {
        if (scoreText == null)
        {
            return;
        }

        scoreText.text = score.ToString("N0");

        UpdateScoreColor(score);
    }

    /// <summary>
    /// スコアに応じて文字色を変更する
    /// </summary>
    private void UpdateScoreColor(int score)
    {
        float rate = Mathf.Clamp01((float)score / maxColorScore);

        scoreText.color = scoreGradient.Evaluate(rate);
    }

    /// <summary>
    /// 加算値非表示用Coroutineを安全に処理する
    /// </summary>
    private void StopCoroutineSafe()
    {
        // 加算値表示については、
        // 新しい加算が発生した場合も表示を維持するため、
        // GameObjectが無効な場合のみ処理しない
        if (!gameObject.activeInHierarchy)
        {
            return;
        }
    }

    /// <summary>
    /// 死亡時に最終スコアを表示する
    /// </summary>
    public void ShowResultScore()
    {
        if (resultScoreText == null)
        {
            Debug.LogWarning("resultScoreTextが設定されていません");
            return;
        }

        // ScoreManagerから実際の最終スコアを取得
        int finalScore = ScoreManager.Instance.GetCurrentScore();

        // 最終スコアを表示
        resultScoreText.text = finalScore.ToString("N0");
    }
}