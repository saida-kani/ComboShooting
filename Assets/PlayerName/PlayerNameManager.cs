using System;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerNameManager
{
    // 現在プレイしている人の名前を保存するキー
    private const string NameKey = "PlayerName";

    // 登録済みの名前一覧を保存するキー
    private const string RegisteredNamesKey = "RegisteredPlayerNames";

    // 名前一覧をJSON形式で保存するためのクラス
    [Serializable]
    private class NameList
    {
        public List<string> names = new List<string>();
    }

    // 登録済みの名前一覧を取得する
    public static List<string> GetRegisteredNames()
    {
        string json = PlayerPrefs.GetString(
            RegisteredNamesKey, ""
        );

        if (string.IsNullOrEmpty(json))
        {
            return new List<string>();
        }

        NameList data = JsonUtility.FromJson<NameList>(json);

        if (data == null || data.names == null)
        {
            return new List<string>();
        }

        return data.names;
    }

    // 名前がすでに登録されているか確認する
    // 大文字と小文字は区別する
    public static bool IsNameRegistered(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        name = name.Trim();

        return GetRegisteredNames().Exists(
            registeredName =>
                string.Equals(
                    registeredName,
                    name,
                    StringComparison.Ordinal
                )
        );
    }

    // 新しい名前を登録する
    // すでに登録されている名前は登録しない
    public static bool RegisterNewName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        name = name.Trim();

        if (IsNameRegistered(name))
        {
            return false;
        }

        List<string> names = GetRegisteredNames();
        names.Add(name);

        NameList data = new NameList();
        data.names = names;

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(RegisteredNamesKey, json);

        // 登録した人を現在のプレイヤーに設定する
        SetName(name);

        PlayerPrefs.Save();

        return true;
    }

    // 現在プレイしている人の名前を設定する
    public static void SetName(string name)
    {
        PlayerPrefs.SetString(NameKey, name.Trim());
        PlayerPrefs.Save();
    }

    // 現在プレイしている人の名前を取得する
    public static string GetName()
    {
        return PlayerPrefs.GetString(NameKey, "");
    }

    // 登録されている名前をすべてコンソールに表示する(確認用)
    public static void DebugPrintRegisteredNames()
    {
        List<string> names = GetRegisteredNames();

        if (names.Count == 0)
        {
            Debug.Log("登録されているプレイヤー名はありません。");
            return;
        }

        Debug.Log("===== 登録済みプレイヤー一覧 =====");

        for (int i = 0; i < names.Count; i++)
        {
            Debug.Log($"{i + 1}. {names[i]}");
        }

        Debug.Log($"登録人数：{names.Count}");
        Debug.Log("================================");
    }

}
