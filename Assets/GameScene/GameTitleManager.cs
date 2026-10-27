using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTitleManager : MonoBehaviour
{
    //バトルステージのシーンを呼び出す関数
    public void StartGame()
    {
        SceneManager.LoadScene("BattleScene");
    }

   //タイトルのシーンを呼び出す関数
    public void BackTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }

    //ランキングのシーンを呼び出す関数
    public void ShowRanking()
    {
        SceneManager.LoadScene("RankingScene");
    }

    //名前入力のシーンを呼び出す関数
    public void InputName()
    {
        SceneManager.LoadScene("PlayerName");
    }
    //リザルトのシーンを呼び出す関数
    public void ShowResult()
    {
        SceneManager.LoadScene("ResultScene");
    }

    //EnemyDamage(仮のバトルシーン)を呼び出す関数
    public void StartTest()
    {
        SceneManager.LoadScene("EnemyDamage");
    }    
}