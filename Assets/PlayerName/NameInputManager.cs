using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NameInputManager : MonoBehaviour
{
    [Header("名前入力")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TMP_Text messageText;

    [Header("登録済み確認パネル")]
    [SerializeField] private GameObject confirmationPanel;

    [Header("シーン名")]
    [SerializeField] private string mainSceneName = "MainScene";

    private string pendingName = "";

    private void Start()
    {
        confirmationPanel.SetActive(false);
        messageText.text = "";
    }

    // 名前入力画面の決定ボタンから呼び出す
    public void SubmitName()
    {
        string inputName = nameInputField.text.Trim();

        if (string.IsNullOrWhiteSpace(inputName))
        {
            messageText.text = "Please enter a name between 1 and 20 characters.";
            return;
        }

        if (inputName.Length > 20)
        {
            messageText.text =
                "Please enter a name between 1 and 20 characters.";
            return;
        }

        pendingName = inputName;

        // 名前管理システムだけで登録状況を確認する
        if (PlayerNameManager.IsNameRegistered(pendingName))
        {
            messageText.text = "";
            confirmationPanel.SetActive(true);
        }
        else
        {
            // 未登録なら新しい名前として登録する
            bool registered =
                PlayerNameManager.RegisterNewName(pendingName);

            if (registered)
            {
                LoadMainScene();
            }
            else
            {
                messageText.text =
                    "Failed to set player name.";
            }
        }
    }

    // 確認画面で「はい」を押したとき
    public void ConfirmReturningPlayer()
    {
        PlayerNameManager.SetName(pendingName);
        LoadMainScene();
    }

    // 確認画面で「いいえ」を押したとき
    public void ConfirmNewPlayer()
    {
        confirmationPanel.SetActive(false);
        pendingName = "";
        nameInputField.text = "";

        messageText.text =
            "This name is already used by multiple players. " +
            "Please enter a different name.";
    }

    private void LoadMainScene()
    {
        SceneManager.LoadScene("BattleScene");
    }
}