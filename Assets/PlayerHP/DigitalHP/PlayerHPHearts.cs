using UnityEngine;
using UnityEngine.UI;

public class PlayerHPHearts : MonoBehaviour
{
    // ハート10個を登録する
    [SerializeField] private Image[] hearts;

    // ハートの色
    [SerializeField] private Color activeColor = new Color(0f, 0.89f, 0.96f, 1f);
    [SerializeField] private Color inactiveColor = new Color(0.25f, 0.35f, 0.4f, 0.5f);

    // 現在のHPに応じてハートを更新
    public void UpdateHearts(int currentHp)
    {
        // HPから残りハート数を計算
        int heartCount = Mathf.CeilToInt(currentHp / 10f);

        // ハートの色を変更
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < heartCount)
            {
                hearts[i].color = activeColor;
            }
            else
            {
                hearts[i].color = inactiveColor;
            }
        }
    }
}
