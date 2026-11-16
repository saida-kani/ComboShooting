using UnityEngine;
using UnityEngine.UI;

public class PlayerHPBar : MonoBehaviour
{
    // HPを管理するスクリプト
    [SerializeField] private PlayerCollision playerCollision;

    // HPバー本体
    [SerializeField] private Image hpBarFill;

    // 最大HP
    [SerializeField] private int maxHp = 100;

    private void Update()
    {
        // 現在のHPを取得
        int currentHp = playerCollision.currentHp;

        // HPの割合を計算
        float hpRate = (float)currentHp / maxHp;

        // HPバーに反映（0～1の範囲に制限）
        hpBarFill.fillAmount = Mathf.Clamp01(hpRate);
    }
}