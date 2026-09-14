using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// BGM・SEを管理するシングルトンクラス
/// </summary>
public class AudioManager : MonoBehaviour
{
    // Singleton
    public static AudioManager Instance { get; private set; }

    // 音源データ
    [Serializable]
    public class AudioData
    {
        public string title;
        public AudioClip clip;
    }

    [Header("BGM一覧")]
    [SerializeField]
    private List<AudioData> bgmAudioList = new List<AudioData>();

    [Header("SE一覧")]
    [SerializeField]
    private List<AudioData> seAudioList = new List<AudioData>();


    // Dictionary

    ///パラメータ
    /// BGM辞書
    /// Key   : 曲名
    /// Value : AudioClip
    protected Dictionary<string, AudioClip> BGMList
        = new Dictionary<string, AudioClip>();

    /// SE辞書
    /// Key   : 効果音名
    /// Value : AudioClip
    protected Dictionary<string, AudioClip> SEList
        = new Dictionary<string, AudioClip>();


    // AudioSource

    /// 現在再生されているBGMを管理
    /// Key   : BGMタイトル
    /// Value : AudioSource
    private Dictionary<string, AudioSource> playingBGM
        = new Dictionary<string, AudioSource>();

    /// SE再生用AudioSource
    private AudioSource seAudioSource;

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーン遷移しても削除しない
        DontDestroyOnLoad(gameObject);

        // Dictionaryを作成
        CreateAudioDictionary();

        // SE再生用AudioSourceを作成
        seAudioSource = gameObject.AddComponent<AudioSource>();
        seAudioSource.playOnAwake = false;
    }


    // Dictionary作成
    private void CreateAudioDictionary()
    {
        BGMList.Clear();
        SEList.Clear();

        // BGM
        foreach (AudioData data in bgmAudioList)
        {
            if (data.clip == null)
                continue;

            if (!BGMList.ContainsKey(data.title))
            {
                BGMList.Add(data.title, data.clip);
            }
            else
            {
                Debug.LogWarning(
                    $"BGM「{data.title}」が重複しています。"
                );
            }
        }

        // SE
        foreach (AudioData data in seAudioList)
        {
            if (data.clip == null)
                continue;

            if (!SEList.ContainsKey(data.title))
            {
                SEList.Add(data.title, data.clip);
            }
            else
            {
                Debug.LogWarning(
                    $"SE「{data.title}」が重複しています。"
                );
            }
        }
    }


    // BGM

    /// BGMを再生する
    /// <param name="title">
    /// 再生するBGMタイトル
    /// <param name="volume">
    /// 音量 0.0 ～ 1.0
    public void PlayBGM(string title, float volume = 1.0f)
    {
        // BGMが登録されているか確認
        if (!BGMList.TryGetValue(title, out AudioClip clip))
        {
            Debug.LogWarning(
                $"BGM「{title}」が登録されていません。"
            );

            return;
        }

        // すでに再生中の場合
        if (playingBGM.TryGetValue(title, out AudioSource currentSource))
        {
            if (currentSource.isPlaying)
            {
                currentSource.volume = Mathf.Clamp01(volume);
                return;
            }
        }

        // AudioSource生成
        AudioSource source = gameObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = Mathf.Clamp01(volume);

        // BGM終了後にループ
        source.loop = true;

        source.playOnAwake = false;

        // 再生
        source.Play();

        // 再生中リストへ登録
        playingBGM[title] = source;
    }


    /// 指定したBGMを完全停止する
    /// <param name="title">
    /// 停止するBGMタイトル
    public void StopBGM(string title)
    {
        if (!playingBGM.TryGetValue(title, out AudioSource source))
        {
            return;
        }

        // 完全停止
        source.Stop();

        // AudioSource削除
        Destroy(source);

        // Dictionaryから削除
        playingBGM.Remove(title);
    }


    /// 現在再生されているすべてのBGMを完全停止する
    public void StopAllBGM()
    {
        foreach (AudioSource source in playingBGM.Values)
        {
            if (source == null)
                continue;

            source.Stop();
            Destroy(source);
        }

        playingBGM.Clear();
    }


    // SE

    /// SEを1度だけ再生する
    /// <param name="title">
    /// 再生するSEタイトル
    /// <param name="volume">
    /// 音量 0.0 ～ 1.0
    public void PlaySE(string title, float volume = 1.0f)
    {
        if (!SEList.TryGetValue(title, out AudioClip clip))
        {
            Debug.LogWarning(
                $"SE「{title}」が登録されていません。"
            );

            return;
        }

        // SEを1回だけ再生
        seAudioSource.PlayOneShot(
            clip,
            Mathf.Clamp01(volume)
        );
    }
}