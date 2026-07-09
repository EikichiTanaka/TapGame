using UnityEngine;
using System.Collections;

/// <summary>
/// BGMと効果音の再生を統合管理するシングルトンクラス。
/// インスペクターからカスタム音源を登録でき、空欄の場合はシンセ音源を自動適用します。
/// </summary>
public class SoundManager : MonoBehaviour
{
    /// <summary>
    /// サウンドマネージャーのシングルトンインスタンスを取得します。
    /// </summary>
    public static SoundManager Instance { get; private set; }

    [Header("BGM用アセット（登録すると自動でフォールバック音源から差し替わります）")]
    [SerializeField] private AudioClip customTitleBgm;
    [SerializeField] private AudioClip customGameBgm;
    [SerializeField] private AudioClip customResultBgm;

    [Header("SE用アセット（登録すると自動でフォールバック音源から差し替わります）")]
    [SerializeField] private AudioClip customPopSe;
    [SerializeField] private AudioClip customShineSe;
    [SerializeField] private AudioClip customChimeSe;
    [SerializeField] private AudioClip customExplosionSe;
    [SerializeField] private AudioClip customBuzzerSe;
    [SerializeField] private AudioClip customCrackSe;

    private AudioSource backgroundMusicSource;
    private AudioSource soundEffectSource;

    private AudioClip activeTitleBackgroundMusic;
    private AudioClip activeGameBackgroundMusic;
    private AudioClip activeResultBackgroundMusic;

    private AudioClip activePopSoundEffect;
    private AudioClip activeShineSoundEffect;
    private AudioClip activeChimeSoundEffect;
    private AudioClip activeExplosionSoundEffect;
    private AudioClip activeBuzzerSoundEffect;
    private AudioClip activeCrackSoundEffect;
    private AudioClip activeTimeUpJingle;

    private Coroutine backgroundMusicFadeCoroutine;
    
    // --- 定数 ---
    private const float TargetVolume = 0.5f; 
    private const float SoundEffectVolume = 0.7f;
    private const float TapeStopDuration = 1.0f;
    private const float TimeUpJingleVolumeScale = 1.0f;
    private const float TapeStopEndPitch = 0.01f;
    private const float MinimumVolume = 0f;
    private const float DefaultPitch = 1.0f;
    private const float FadeDuration = 0.25f;
    private const float CrackSoundVolumeScale = 1.2f;
    private const float MaximumTimeRemaining = 30f;
    private const float MaximumPitch = 1.6f;
    private const float FeverPitchMultiplier = 1.25f;
    private const float PausedVolume = 0.15f;
    private const float MinimumTimeClamp = 0f;
    private const float MaximumTimeClamp = 1f;

    private const string TitleSceneName = "Title";
    private const string GameSceneName = "Game";
    private const string ResultSceneName = "Result";

    private bool isFeverBackgroundMusicActive = false;

    /// <summary>
    /// シングルトンを初期化し、シーン間でオーディオを保持します。
    /// </summary>
    private void Awake()
    {
        // シングルトン化してシーンを跨いでも音響を保持します
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioSources();
            InitializeClips();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// BGM用とSE用のオーディオソースを生成・設定します。
    /// </summary>
    private void InitializeAudioSources()
    {
        backgroundMusicSource = gameObject.AddComponent<AudioSource>();
        backgroundMusicSource.loop = true;
        backgroundMusicSource.playOnAwake = false;
        backgroundMusicSource.volume = TargetVolume;

        soundEffectSource = gameObject.AddComponent<AudioSource>();
        soundEffectSource.loop = false;
        soundEffectSource.playOnAwake = false;
        soundEffectSource.volume = SoundEffectVolume;
    }

    /// <summary>
    /// インスペクターで設定された音源を確認し、設定がない場合はシンセ自動生成音源をバインドします。
    /// </summary>
    private void InitializeClips()
    {
        // BGMの設定
        activeTitleBackgroundMusic = customTitleBgm != null ? customTitleBgm : AudioSynth.CreateFutureFunkBgm();
        activeGameBackgroundMusic = customGameBgm != null ? customGameBgm : AudioSynth.CreateSalmonRunStyleBgm();
        activeResultBackgroundMusic = customResultBgm != null ? customResultBgm : AudioSynth.CreateLoFiBgm();

        // SEの設定
        activePopSoundEffect = customPopSe != null ? customPopSe : AudioSynth.CreatePopSound();
        activeShineSoundEffect = customShineSe != null ? customShineSe : AudioSynth.CreateShineSound();
        activeChimeSoundEffect = customChimeSe != null ? customChimeSe : AudioSynth.CreateChimeSound();
        activeExplosionSoundEffect = customExplosionSe != null ? customExplosionSe : AudioSynth.CreateExplosionSound();
        activeBuzzerSoundEffect = customBuzzerSe != null ? customBuzzerSe : AudioSynth.CreateBuzzerSound();
        activeCrackSoundEffect = customCrackSe != null ? customCrackSe : AudioSynth.CreateCrackSound();
        activeTimeUpJingle = AudioSynth.CreateTimeUpJingle();
    }
    
    /// <summary>
    /// ゲーム終了時にタイムアップジングルを鳴らし、BGMをテープストップ（急ブレーキ）で停止させます。
    /// </summary>
    public void PlayTimeUpJingleAndStopBgm()
    {
        if (backgroundMusicFadeCoroutine != null)
        {
            StopCoroutine(backgroundMusicFadeCoroutine);
        }
        backgroundMusicFadeCoroutine = StartCoroutine(TimeUpTapeStopCoroutine());
    }

    /// <summary>
    /// テープストップ効果のコルーチンです。
    /// </summary>
    private IEnumerator TimeUpTapeStopCoroutine()
    {
        // タイムアップジングル（ホイッスル＋爆発）を再生します
        if (activeTimeUpJingle != null)
        {
            soundEffectSource.PlayOneShot(activeTimeUpJingle, TimeUpJingleVolumeScale);
        }

        // BGMを約1秒かけてピッチと音量を急激に落として停止させます（テープストップ演出）
        float startPitch = backgroundMusicSource.pitch;
        float startVolume = backgroundMusicSource.volume;
        float elapsedTime = MinimumVolume;

        while (elapsedTime < TapeStopDuration)
        {
            elapsedTime += Time.deltaTime;
            float timeRatio = elapsedTime / TapeStopDuration;
            
            // 2乗カーブで急激にピッチを落とします
            backgroundMusicSource.pitch = Mathf.Lerp(startPitch, TapeStopEndPitch, timeRatio * timeRatio);
            backgroundMusicSource.volume = Mathf.Lerp(startVolume, MinimumVolume, timeRatio);
            yield return null;
        }

        backgroundMusicSource.Stop();
        backgroundMusicSource.pitch = DefaultPitch;
        backgroundMusicSource.volume = TargetVolume;
        backgroundMusicFadeCoroutine = null;
    }

    /// <summary>
    /// シーンに応じてBGMを切り替え、再生します。
    /// </summary>
    public void PlayBgmForScene(string sceneName)
    {
        AudioClip nextBackgroundMusic = null;

        if (sceneName == TitleSceneName)
        {
            nextBackgroundMusic = activeTitleBackgroundMusic;
        }
        else if (sceneName == GameSceneName)
        {
            nextBackgroundMusic = activeGameBackgroundMusic;
        }
        else if (sceneName == ResultSceneName)
        {
            nextBackgroundMusic = activeResultBackgroundMusic;
        }

        if (nextBackgroundMusic != null && backgroundMusicSource.clip != nextBackgroundMusic)
        {
            if (backgroundMusicFadeCoroutine != null)
            {
                StopCoroutine(backgroundMusicFadeCoroutine);
            }
            backgroundMusicFadeCoroutine = StartCoroutine(FadeBackgroundMusicCoroutine(nextBackgroundMusic));
        }
    }

    /// <summary>
    /// BGMを滑らかにフェードアウト・フェードインして切り替えるコルーチンです。
    /// </summary>
    private IEnumerator FadeBackgroundMusicCoroutine(AudioClip nextClip)
    {
        float elapsedTime = MinimumVolume;
        float startVolume = backgroundMusicSource.volume;

        // 現在再生中のBGMをフェードアウトします
        if (backgroundMusicSource.isPlaying)
        {
            while (elapsedTime < FadeDuration)
            {
                elapsedTime += Time.deltaTime;
                backgroundMusicSource.volume = Mathf.Lerp(startVolume, MinimumVolume, elapsedTime / FadeDuration);
                yield return null;
            }
            backgroundMusicSource.Stop();
        }

        backgroundMusicSource.clip = nextClip;
        
        // 切り替え時にピッチをリセットします
        backgroundMusicSource.pitch = DefaultPitch; 
        backgroundMusicSource.Play();

        // 新しいBGMをフェードインします
        elapsedTime = MinimumVolume;
        while (elapsedTime < FadeDuration)
        {
            elapsedTime += Time.deltaTime;
            backgroundMusicSource.volume = Mathf.Lerp(MinimumVolume, TargetVolume, elapsedTime / FadeDuration);
            yield return null;
        }
        backgroundMusicSource.volume = TargetVolume;
        backgroundMusicFadeCoroutine = null;
    }

    /// <summary>
    /// 的の種類に応じたタップ効果音を再生します。
    /// </summary>
    public void PlaySe(TargetType type)
    {
        AudioClip clipToPlay = null;

        switch (type)
        {
            case TargetType.Normal:
                clipToPlay = activePopSoundEffect;
                break;
            case TargetType.Gold:
                clipToPlay = activeShineSoundEffect;
                break;
            case TargetType.Bomb:
                clipToPlay = activeExplosionSoundEffect;
                break;
            case TargetType.Time:
                clipToPlay = activeChimeSoundEffect;
                break;
        }

        if (clipToPlay != null)
        {
            soundEffectSource.PlayOneShot(clipToPlay);
        }
    }

    /// <summary>
    /// ミスタップ時のブザー警告音を再生します。
    /// </summary>
    public void PlayBuzzer()
    {
        if (activeBuzzerSoundEffect != null)
        {
            soundEffectSource.PlayOneShot(activeBuzzerSoundEffect);
        }
    }

    /// <summary>
    /// 画面にヒビが入った際の音を再生します。
    /// </summary>
    public void PlayCrackSound()
    {
        if (activeCrackSoundEffect != null)
        {
            soundEffectSource.PlayOneShot(activeCrackSoundEffect, CrackSoundVolumeScale);
        }
    }

    /// <summary>
    /// フィーバー時のBGM再生速度（ピッチ）とテンポを加速・リセットします。
    /// </summary>
    public void SetBgmFeverState(bool isActive)
    {
        isFeverBackgroundMusicActive = isActive;
        UpdateBackgroundMusicPitch();
    }

    /// <summary>
    /// ゲーム状態に基づいて、毎フレームBGMのピッチを更新します。
    /// </summary>
    private void Update()
    {
        UpdateBackgroundMusicPitch();
    }

    /// <summary>
    /// ゲーム残り時間とフィーバー状態に基づいてBGMのピッチを更新します。
    /// </summary>
    private void UpdateBackgroundMusicPitch()
    {
        if (backgroundMusicSource == null) return;

        // ゲームシーンかつゲーム用BGMが再生されている場合のみ、時間に応じてリアルタイムに加速させます
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == GameSceneName && backgroundMusicSource.clip == activeGameBackgroundMusic)
        {
            GameDirector gameDirector = FindObjectOfType<GameDirector>();
            
            // 開始カウントダウン中やポーズ中などは加速させず、等倍（Playing中のみ加速）にします
            if (gameDirector != null && gameDirector.CurrentState == GameState.Playing)
            {
                TimeManager timeManager = FindObjectOfType<TimeManager>();
                if (timeManager != null && !timeManager.IsTimeUp)
                {
                    // 残り30秒でピッチ1.0、0秒に近づくほどピッチ1.6まで滑らかに加速させます
                    float timeRatio = Mathf.Clamp((MaximumTimeRemaining - timeManager.RemainingTime) / MaximumTimeRemaining, MinimumTimeClamp, MaximumTimeClamp);
                    float basePitch = Mathf.Lerp(DefaultPitch, MaximumPitch, timeRatio);
                    
                    backgroundMusicSource.pitch = isFeverBackgroundMusicActive ? basePitch * FeverPitchMultiplier : basePitch;
                }
                else
                {
                    backgroundMusicSource.pitch = DefaultPitch;
                }
            }
            else
            {
                backgroundMusicSource.pitch = DefaultPitch;
            }
        }
        else
        {
            if (backgroundMusicSource.pitch != DefaultPitch)
            {
                backgroundMusicSource.pitch = DefaultPitch;
            }
        }
    }

    /// <summary>
    /// ポーズ中にBGMのボリュームを減衰・復元します（ポーズ演出用）。
    /// </summary>
    public void SetBgmPausedState(bool isPaused)
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.volume = isPaused ? PausedVolume : TargetVolume;
        }
    }
}
