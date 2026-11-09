using UnityEngine;
using UnityEngine.InputSystem;

// シーン内の1オブジェクトに付け、時間倍率とスロー用エネルギーの消費・回復を管理する。
[DisallowMultipleComponent]
public class SlowMode : MonoBehaviour
{
    [SerializeField, Range(0.05f, 1f)] private float slowTimeScale = 0.25f;
    [SerializeField, Min(1f)] private float maxEnergy = 5f;
    [SerializeField, Min(0f)] private float initialEnergy = 5f;
    [SerializeField, Min(0.01f)] private float energyPerSecond = 1f;
    [SerializeField, Min(0f)] private float recoveryPerSecond = 0.5f;
    [SerializeField] private Canvas slowTint;

    public float CurrentEnergy { get; private set; }
    public float MaxEnergy => maxEnergy;
    public bool IsSlowing { get; private set; }

    private float previousTimeScale;
    private float previousFixedDeltaTime;
    private float appliedTimeScale;

    // 初期エネルギーを0から上限の範囲に収めて設定する。
    private void Awake()
    {
        CurrentEnergy = Mathf.Clamp(initialEnergy, 0f, maxEnergy);
        if (slowTint != null)
            slowTint.enabled = false;
    }

    // Shift入力と残量から開始・継続・解除を判断し、消費または回復を進める。
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        bool holdingShift = keyboard != null
            && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);

        // 別の処理によるポーズ中は開始・消費・回復を行わない。
        if (Time.timeScale == 0f)
            return;

        if (!Application.isFocused)
        {
            StopSlow();
            return;
        }

        if (!holdingShift)
        {
            StopSlow();
            RecoverEnergy();
            return;
        }

        if (!IsSlowing)
        {
            if (CurrentEnergy < 1f)
            {
                RecoverEnergy();
                return;
            }

            previousTimeScale = Time.timeScale;
            previousFixedDeltaTime = Time.fixedDeltaTime;
            IsSlowing = true;
            if (slowTint != null)
                slowTint.enabled = true;
        }

        appliedTimeScale = previousTimeScale * slowTimeScale;
        Time.timeScale = appliedTimeScale;
        // スロー中も物理更新の実時間あたりの頻度を維持する。
        Time.fixedDeltaTime = previousFixedDeltaTime * slowTimeScale;

        // 開始後は1未満でも継続し、現実時間で消費して0で終了する。
        CurrentEnergy = Mathf.Max(0f, CurrentEnergy - energyPerSecond * Time.unscaledDeltaTime);
        if (CurrentEnergy <= 0f)
            StopSlow();
    }

    // 非スロー時に呼び出し、現実時間基準で上限まで回復する。
    private void RecoverEnergy()
    {
        // Shift長押し中も、開始に必要な残量に達するまでは回復する。
        CurrentEnergy = Mathf.Min(maxEnergy, CurrentEnergy + recoveryPerSecond * Time.unscaledDeltaTime);
    }

    // スローを解除し、変更した時間設定を復元する。通常状態では何もしない。
    private void StopSlow()
    {
        if (!IsSlowing)
            return;

        // 現在値が自分の設定した倍率と一致する場合だけ戻し、外部のポーズ等を保護する。
        if (Mathf.Approximately(Time.timeScale, appliedTimeScale))
            Time.timeScale = previousTimeScale;
        Time.fixedDeltaTime = previousFixedDeltaTime;
        IsSlowing = false;
        if (slowTint != null)
            slowTint.enabled = false;
    }

    // 無効化・破棄時に、ゲーム全体の時間設定がスローのまま残ることを防ぐ。
    private void OnDisable() => StopSlow();

    // フォーカスを失った時点でスローを解除する。
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            StopSlow();
    }

    // Editorでの設定変更時に値域と、初期エネルギーが上限以下であることを保証する。
    private void OnValidate()
    {
        slowTimeScale = Mathf.Clamp(slowTimeScale, 0.05f, 1f);
        maxEnergy = Mathf.Max(1f, maxEnergy);
        initialEnergy = Mathf.Clamp(initialEnergy, 0f, maxEnergy);
        energyPerSecond = Mathf.Max(0.01f, energyPerSecond);
        recoveryPerSecond = Mathf.Max(0f, recoveryPerSecond);
    }
}
