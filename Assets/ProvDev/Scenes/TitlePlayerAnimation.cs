using System.Collections;
using UnityEngine;

public class TitlePlayerAnimation : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float moveSpeed = 300f;
    [SerializeField] private float interval = 5f;

    [Header("移動範囲")]
    [SerializeField] private float startX = -600f;
    [SerializeField] private float endX = 600f;

    [SerializeField] private float moveY = 0f;

    private RectTransform rectTransform;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        // 最初は画面左側に配置
        rectTransform.anchoredPosition =
            new Vector2(startX, moveY);

        StartCoroutine(FlyLoop());
    }

    private IEnumerator FlyLoop()
    {
        while (true)
        {
            // 左端に戻す
            rectTransform.anchoredPosition =
                new Vector2(startX, moveY);

            // 左から右へ移動
            while (rectTransform.anchoredPosition.x < endX)
            {
                rectTransform.anchoredPosition +=
                    Vector2.right * moveSpeed * Time.deltaTime;

                yield return null;
            }

            // 次の飛行まで待機
            yield return new WaitForSeconds(interval);
        }
    }
}