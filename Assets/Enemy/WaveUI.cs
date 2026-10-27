using TMPro;
using UnityEngine;

// Waveの進捗とクリア表示だけを更新する。
public class WaveUI : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text clearText;

    // 未設定の表示先を警告し、CLEAR表示を初期状態で隠す。
    private void Awake()
    {
        if (waveManager == null)
            Debug.LogError("WaveManagerを設定してください。", this);
        if (progressText == null)
            Debug.LogError("Progress Textを設定してください。", this);
        if (clearText == null)
            Debug.LogError("Clear Textを設定してください。", this);

        if (clearText != null)
            clearText.gameObject.SetActive(false);
    }

    // WaveManagerの状態を画面へ反映する。
    private void LateUpdate()
    {
        if (waveManager == null)
            return;

        if (progressText != null)
        {
            progressText.text = "Wave " + waveManager.CurrentWaveNumber + "/" + waveManager.WaveCount
                + "  " + waveManager.ClearedEnemyCount + "/" + waveManager.TotalEnemyCount;
        }

        if (clearText != null)
        {
            clearText.text = "Wave CLEAR";
            clearText.gameObject.SetActive(waveManager.IsWaveClearVisible);
        }
    }
}
