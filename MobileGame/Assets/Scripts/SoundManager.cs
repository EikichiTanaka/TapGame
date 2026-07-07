using UnityEngine;
// BGMと効果音の再生を統合管理するシングルトンクラス。インスペクターからカスタム音源を登録でき、空欄の場合はシンセ音源を自動適用します。
public class SoundManager : MonoBehaviour
{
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

    private AudioSource bgmSource;
    private AudioSource seSource;

    private AudioClip activeTitleBgm;
    private AudioClip activeGameBgm;
    private AudioClip activeResultBgm;

    private AudioClip activePopSe;
    private AudioClip activeShineSe;
    private AudioClip activeChimeSe;
    private AudioClip activeExplosionSe;
    private AudioClip activeBuzzerSe;
    private AudioClip activeCrackSe;
    private AudioClip activeTimeUpJingle;

    private Coroutine bgmFadeCoroutine;
    private const float TargetVolume = 0.5f; // デフォルトBGM音量

    private void Awake()
    {
        // シングルトン化してシーンを跨いでも音響を保持する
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
    // BGM用とSE用のオーディオソースを生成・設定する
    private void InitializeAudioSources()
    {
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = TargetVolume;

        seSource = gameObject.AddComponent<AudioSource>();
        seSource.loop = false;
        seSource.playOnAwake = false;
        seSource.volume = 0.7f;
    }
    // インスペクターで設定された音源を確認し、設定がない場合はシンセ自動生成音源をバインドする
    private void InitializeClips()
    {
        // BGMの設定
        activeTitleBgm = customTitleBgm != null ? customTitleBgm : AudioSynth.CreateFutureFunkBgm();
        activeGameBgm = customGameBgm != null ? customGameBgm : AudioSynth.CreateSalmonRunStyleBgm();
        activeResultBgm = customResultBgm != null ? customResultBgm : AudioSynth.CreateLoFiBgm();

        // SEの設定
        activePopSe = customPopSe != null ? customPopSe : AudioSynth.CreatePopSound();
        activeShineSe = customShineSe != null ? customShineSe : AudioSynth.CreateShineSound();
        activeChimeSe = customChimeSe != null ? customChimeSe : AudioSynth.CreateChimeSound();
        activeExplosionSe = customExplosionSe != null ? customExplosionSe : AudioSynth.CreateExplosionSound();
        activeBuzzerSe = customBuzzerSe != null ? customBuzzerSe : AudioSynth.CreateBuzzerSound();
        activeCrackSe = customCrackSe != null ? customCrackSe : AudioSynth.CreateCrackSound();
        activeTimeUpJingle = AudioSynth.CreateTimeUpJingle();
    }
    
    // ゲーム終了時にタイムアップジングルを鳴らし、BGMをテープストップ（急ブレーキ）で停止させる
    public void PlayTimeUpJingleAndStopBgm()
    {
        if (bgmFadeCoroutine != null)
        {
            StopCoroutine(bgmFadeCoroutine);
        }
        bgmFadeCoroutine = StartCoroutine(TimeUpTapeStopCoroutine());
    }

    private System.Collections.IEnumerator TimeUpTapeStopCoroutine()
    {
        // タイムアップジングル（ホイッスル＋爆発）を再生
        if (activeTimeUpJingle != null)
        {
            seSource.PlayOneShot(activeTimeUpJingle, 1.0f);
        }

        // BGMを約1秒かけてギュイーンとピッチと音量を落として停止させる（テープストップ演出）
        float duration = 1.0f;
        float startPitch = bgmSource.pitch;
        float startVol = bgmSource.volume;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            // 2乗カーブで急激にピッチを落とす
            bgmSource.pitch = Mathf.Lerp(startPitch, 0.01f, t * t);
            bgmSource.volume = Mathf.Lerp(startVol, 0f, t);
            yield return null;
        }

        bgmSource.Stop();
        bgmSource.pitch = 1.0f;
        bgmSource.volume = TargetVolume;
        bgmFadeCoroutine = null;
    }
    // シーンに応じてBGMを切り替え、再生する
    public void PlayBgmForScene(string sceneName)
    {
        AudioClip nextBgm = null;

        if (sceneName == "Title")
        {
            nextBgm = activeTitleBgm;
        }
        else if (sceneName == "Game")
        {
            nextBgm = activeGameBgm;
        }
        else if (sceneName == "Result")
        {
            nextBgm = activeResultBgm;
        }

        if (nextBgm != null && bgmSource.clip != nextBgm)
        {
            if (bgmFadeCoroutine != null)
            {
                StopCoroutine(bgmFadeCoroutine);
            }
            bgmFadeCoroutine = StartCoroutine(FadeBgmCoroutine(nextBgm));
        }
    }

    // BGMを滑らかにフェードアウト・フェードインして切り替えるコルーチン
    private System.Collections.IEnumerator FadeBgmCoroutine(AudioClip nextClip)
    {
        float fadeDuration = 0.25f; // 暗転演出と同期させる時間
        float elapsedTime = 0f;
        float startVol = bgmSource.volume;

        // 現在再生中のBGMをフェードアウト
        if (bgmSource.isPlaying)
        {
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                bgmSource.volume = Mathf.Lerp(startVol, 0f, elapsedTime / fadeDuration);
                yield return null;
            }
            bgmSource.Stop();
        }

        bgmSource.clip = nextClip;
        bgmSource.pitch = 1.0f; // 切り替え時にピッチをリセット
        bgmSource.Play();

        // 新しいBGMをフェードイン
        elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(0f, TargetVolume, elapsedTime / fadeDuration);
            yield return null;
        }
        bgmSource.volume = TargetVolume;
        bgmFadeCoroutine = null;
    }
    // 的の種類に応じたタップ効果音を再生する
    public void PlaySe(TargetType type)
    {
        AudioClip clipToPlay = null;

        switch (type)
        {
            case TargetType.Normal:
                clipToPlay = activePopSe;
                break;
            case TargetType.Gold:
                clipToPlay = activeShineSe;
                break;
            case TargetType.Bomb:
                clipToPlay = activeExplosionSe;
                break;
            case TargetType.Time:
                clipToPlay = activeChimeSe;
                break;
        }

        if (clipToPlay != null)
        {
            seSource.PlayOneShot(clipToPlay);
        }
    }
    // ミスタップ時のブザー警告音を再生する
    public void PlayBuzzer()
    {
        if (activeBuzzerSe != null)
        {
            seSource.PlayOneShot(activeBuzzerSe);
        }
    }
    // 画面にヒビが入った際の音を再生する
    public void PlayCrackSound()
    {
        if (activeCrackSe != null)
        {
            seSource.PlayOneShot(activeCrackSe, 1.2f);
        }
    }
    private bool isFeverBgmActive = false;

    // フィーバー時のBGM再生速度（ピッチ）とテンポを加速・リセットする
    public void SetBgmFeverState(bool active)
    {
        isFeverBgmActive = active;
        UpdateBgmPitch();
    }

    private void Update()
    {
        UpdateBgmPitch();
    }

    // ゲーム残り時間とフィーバー状態に基づいてBGMのピッチを更新します
    private void UpdateBgmPitch()
    {
        if (bgmSource == null) return;

        // ゲームシーンかつゲーム用BGMが再生されている場合のみ、時間に応じてリアルタイムに加速
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Game" && bgmSource.clip == activeGameBgm)
        {
            GameDirector gameDirector = FindObjectOfType<GameDirector>();
            // 開始カウントダウン中やポーズ中などは加速させず、等倍（Playing中のみ加速）
            if (gameDirector != null && gameDirector.CurrentState == GameState.Playing)
            {
                TimeManager timeManager = FindObjectOfType<TimeManager>();
                if (timeManager != null && !timeManager.IsTimeUp)
                {
                    // 残り30秒でピッチ1.0、0秒に近づくほどピッチ1.6まで滑らかに加速
                    float t = Mathf.Clamp01((30f - timeManager.RemainingTime) / 30f);
                    float basePitch = Mathf.Lerp(1.0f, 1.6f, t);
                    
                    bgmSource.pitch = isFeverBgmActive ? basePitch * 1.25f : basePitch;
                }
                else
                {
                    bgmSource.pitch = 1.0f;
                }
            }
            else
            {
                bgmSource.pitch = 1.0f;
            }
        }
        else
        {
            if (bgmSource.pitch != 1.0f)
            {
                bgmSource.pitch = 1.0f;
            }
        }
    }

    // ポーズ中にBGMのボリュームを減衰・復元する（ポーズ演出用）
    public void SetBgmPausedState(bool paused)
    {
        if (bgmSource != null)
        {
            bgmSource.volume = paused ? 0.15f : TargetVolume;
        }
    }
}
