using UnityEngine;
using UnityEngine.UI;

// Sliderに付け、SlowModeのエネルギー残量を表示する。消費・回復の計算は行わない。
[RequireComponent(typeof(Slider))]
[DisallowMultipleComponent]
public class SlowEnergyUI : MonoBehaviour
{
    [SerializeField] private SlowMode slowMode;

    private Slider energySlider;

    // 表示専用のゲージとして初期化する。値は残量の割合（0～1）で扱う。
    private void Awake()
    {
        energySlider = GetComponent<Slider>();
        energySlider.interactable = false;
        energySlider.navigation = new Navigation { mode = Navigation.Mode.None };
        energySlider.minValue = 0f;
        energySlider.maxValue = 1f;
        energySlider.wholeNumbers = false;
        energySlider.SetValueWithoutNotify(0f);
    }

    // SlowMode.Update後の残量を反映する。参照未設定・対象消滅時は空で表示する。
    private void LateUpdate()
    {
        float ratio = slowMode != null && slowMode.MaxEnergy > 0f
            ? Mathf.Clamp01(slowMode.CurrentEnergy / slowMode.MaxEnergy)
            : 0f;

        energySlider.SetValueWithoutNotify(ratio);
    }
}
