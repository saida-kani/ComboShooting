using UnityEngine;

public class Player : MonoBehaviour
{
    /// <summary>
    /// テスト用のPlayerクラス。　ScoreManagerでPlayerクラスのgetNameメソッドを呼び出すことを想定しているため仮で作成
    /// </summary>
    System.String playerName = "defaultName";

    private void Start()
    {
        playerName = PlayerNameManager.GetName();
    }
    public string getName()
    {
        return this.playerName;
    }
}
