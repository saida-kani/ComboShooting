
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class PlayerNameTestDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text currentNameText;
    [SerializeField] private TMP_Text registeredNamesText;

    private void Start()
    {
        // 現在のプレイヤー名を取得して表示する
        string currentName = PlayerNameManager.GetName();

        if (string.IsNullOrEmpty(currentName))
        {
            currentNameText.text = "currentName:";
        }
        else
        {
            currentNameText.text =
                "currentName:" + currentName;
        }

        // 登録済みの名前をすべて取得する
        List<string> names =
            PlayerNameManager.GetRegisteredNames();

        StringBuilder builder = new StringBuilder();
        builder.AppendLine("RegisteredNames");

        if (names.Count == 0)
        {
            builder.AppendLine("No registration");
        }
        else
        {
            for (int i = 0; i < names.Count; i++)
            {
                builder.AppendLine($"{i + 1}. {names[i]}");
            }
        }

        registeredNamesText.text = builder.ToString();
    }
}