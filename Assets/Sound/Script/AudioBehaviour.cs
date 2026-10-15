using UnityEngine;

// AudioManagerを簡単に利用するための基底クラス
public class AudioBehaviour : MonoBehaviour
{
    protected void PlayBGM(string title, float volume = 1.0f)
    {
        AudioManager.Instance?.PlayBGM(title, volume);
    }

    protected void StopBGM(string title)
    {
        AudioManager.Instance?.StopBGM(title);
    }

    protected void StopAllBGM()
    {
        AudioManager.Instance?.StopAllBGM();
    }

    protected void PlaySE(string title, float volume = 1.0f)
    {
        AudioManager.Instance?.PlaySE(title, volume);
    }
}