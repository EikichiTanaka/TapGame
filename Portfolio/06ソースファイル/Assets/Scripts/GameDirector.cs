using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// ゲーム全体の進行状況（ステート）の管理と、各マネージャークラスの統合的な制御を行うクラス
/// </summary>
public class GameDirector : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager = default;
    [SerializeField] private ScoreManager scoreManager = default;
    [SerializeField] private TapTargetSpawner targetSpawner = default;

    /// <summary>
    /// 現在のゲームステート
    /// </summary>
    public GameState CurrentState { get; private set; } = GameState.Countdown;

    private const string DontDestroyOnLoadSceneName = "DontDestroyOnLoad";
    private const string ScreenCrackManagerName = "ScreenCrackManager";
    private const string ResultSceneName = "Result";

    /// <summary>
    /// 開始処理
    /// </summary>
    private void Start()
    {
        gameObject.AddComponent<GameBackgroundManager>();

        // 画面割れ演出用マネージャーが存在しない場合は生成
        if (ScreenCrackManager.Instance == null)
        {
            Canvas targetCanvas = null;
            foreach (Canvas canvasInstance in FindObjectsOfType<Canvas>())
            {
                if (canvasInstance.gameObject.scene.name != DontDestroyOnLoadSceneName)
                {
                    targetCanvas = canvasInstance;
                    break;
                }
            }

            if (targetCanvas != null)
            {
                GameObject crackManagerObject = new GameObject(ScreenCrackManagerName, typeof(RectTransform));
                crackManagerObject.transform.SetParent(targetCanvas.transform, false);
                
                // 画面全体に広げる
                RectTransform rectTransform = crackManagerObject.GetComponent<RectTransform>();
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.sizeDelta = Vector2.zero;
                rectTransform.anchoredPosition = Vector2.zero;
                
                crackManagerObject.AddComponent<ScreenCrackManager>();
            }
        }
    }

    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        // 試合中にタイムアップになった瞬間に終了処理をトリガー
        if (CurrentState == GameState.Playing && timeManager != null && timeManager.IsTimeUp)
        {
            FinishGame();
        }
    }

    /// <summary>
    /// ゲームの進行ステートを変更し、ポーズ時はBGMにダッキング指示を送ります
    /// </summary>
    public void SetState(GameState newState)
    {
        CurrentState = newState;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetBgmPausedState(newState == GameState.Paused);
        }
    }

    /// <summary>
    /// 開始カウントダウン終了時にゲーム開始を宣言します
    /// </summary>
    public void StartGame()
    {
        SetState(GameState.Playing);
    }

    /// <summary>
    /// タイムアップ時の終了処理。スコアをセーブしてリザルト画面に遷移します
    /// </summary>
    private void FinishGame()
    {
        SetState(GameState.Finished);

        if (targetSpawner != null)
        {
            targetSpawner.enabled = false;
        }

        if (scoreManager != null)
        {
            scoreManager.SaveScore();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayTimeUpJingleAndStopBgm();
        }

        // トランジション演出遷移
        if (SceneTransitionManager.Instance != null)
        {
            // ゲーム終了時は、爽快感と緊迫感を両立する「画面割れ（グラスクラッシュ）」トランジションを使用します
            SceneTransitionManager.Instance.LoadSceneWithShatter(ResultSceneName);
        }
        else
        {
            SceneManager.LoadScene(ResultSceneName);
        }
    }
}

/// <summary>
/// ゲーム画面の動的かつインタラクティブな背景演出を管理するクラス
/// タップに反応する波紋（ダイヤ型）や、3層のパララックス（多重スクロール）によるスピードラインパーティクルを生成します。
/// </summary>
public class GameBackgroundManager : MonoBehaviour
{
    /// <summary>
    /// パーティクルラインのデータを保持するクラス
    /// </summary>
    private class ParticleLine
    {
        public RectTransform Rect;
        public Image ImageComponent;
        public float BaseSpeed;
        public float BaseAlpha;
        public float YPosition;
        public float XPosition;
    }

    /// <summary>
    /// タップ時の波紋データを保持するクラス
    /// </summary>
    private class TapRipple
    {
        public RectTransform Rect;
        public Image ImageComponent;
        public float Timer;
        public float Duration;
        public float TargetScale;
    }

    /// <summary>
    /// タップ時の火花データを保持するクラス
    /// </summary>
    private class TapSpark
    {
        public RectTransform Rect;
        public Image ImageComponent;
        public Vector2 Velocity;
        public float Timer;
        public float Duration;
        public float BaseAlpha;
    }

    private List<ParticleLine> particles = new List<ParticleLine>();
    private List<TapRipple> ripples = new List<TapRipple>();
    private List<TapSpark> sparks = new List<TapSpark>();

    private ScoreManager scoreManager;
    private RectTransform containerRectTransform;
    private Canvas mainCanvas;
    private Color currentBackgroundColor = new Color(0f, 0.8f, 1f, 0.05f); 
    private float currentSpeedMultiplier = 1f;

    private const string DontDestroyOnLoadSceneName = "DontDestroyOnLoad";
    private const string BackgroundPanelName = "BackgroundPanel";
    private const string GameBackgroundContainerName = "GameBackgroundContainer";
    private const string ParticleLineName = "ParticleLine";
    private const string TapRippleName = "TapRipple";
    private const string TapSparkName = "TapSpark";

    private const int BackLayerParticleCount = 15;
    private const int MiddleLayerParticleCount = 20;
    private const int FrontLayerParticleCount = 10;
    
    private const float BackLayerMinWidth = 1f;
    private const float BackLayerMaxWidth = 2.5f;
    private const float BackLayerMinHeight = 20f;
    private const float BackLayerMaxHeight = 60f;
    private const float BackLayerMinSpeed = 60f;
    private const float BackLayerMaxSpeed = 150f;
    private const float BackLayerAlpha = 0.02f;
    
    private const float MiddleLayerMinWidth = 3f;
    private const float MiddleLayerMaxWidth = 5f;
    private const float MiddleLayerMinHeight = 70f;
    private const float MiddleLayerMaxHeight = 150f;
    private const float MiddleLayerMinSpeed = 180f;
    private const float MiddleLayerMaxSpeed = 320f;
    private const float MiddleLayerAlpha = 0.05f;

    private const float FrontLayerMinWidth = 6f;
    private const float FrontLayerMaxWidth = 9f;
    private const float FrontLayerMinHeight = 180f;
    private const float FrontLayerMaxHeight = 280f;
    private const float FrontLayerMinSpeed = 380f;
    private const float FrontLayerMaxSpeed = 550f;
    private const float FrontLayerAlpha = 0.08f;

    private const float SpawnPositionLimitX = 540f;
    private const float SpawnPositionLimitY = 1050f;
    
    private const float FeverSpeedMultiplier = 3.5f;
    private const float ComboHighSpeedMultiplier = 2.2f;
    private const float ComboMidSpeedMultiplier = 1.5f;
    private const float NormalSpeedMultiplier = 1f;

    private const int ComboHighThreshold = 15;
    private const int ComboMidThreshold = 5;

    private const float AccelerationLerpRate = 8f;
    private const float DecelerationLerpRate = 2f;
    private const float SpeedToStretchDivisor = 2.5f;
    private const float StretchMinFactor = 1f;
    private const float StretchMaxFactor = 1.8f;
    private const float ColorLerpRate = 5f;

    private const float RippleSize = 120f;
    private const float RippleRotation = 45f;
    private const float RippleAlpha = 0.15f;
    private const float RippleDuration = 0.4f;
    private const float RippleMinTargetScale = 3f;
    private const float RippleMaxTargetScale = 4.5f;
    private const float RippleMinScale = 0.1f;
    
    private const int SparkCount = 6;
    private const float SparkMinSize = 6f;
    private const float SparkMaxSize = 12f;
    private const float SparkMaxRotation = 90f;
    private const float SparkAlpha = 0.25f;
    private const float SparkMinSpeed = 100f;
    private const float SparkMaxSpeed = 300f;
    private const float SparkMinDuration = 0.25f;
    private const float SparkMaxDuration = 0.4f;
    private const float SparkEndScale = 0.1f;
    private const float BaseColorAlpha = 0.05f;

    private readonly Color colorCyan = new Color(0f, 0.8f, 1f, 0.05f);
    private readonly Color colorGold = new Color(1f, 0.5f, 0f, 0.12f);
    private readonly Color colorMagenta = new Color(1f, 0f, 0.6f, 0.08f);
    private readonly Color colorPurple = new Color(0.6f, 0f, 1f, 0.06f);

    /// <summary>
    /// 開始処理
    /// </summary>
    private void Start()
    {
        foreach (Canvas canvasInstance in FindObjectsOfType<Canvas>())
        {
            if (canvasInstance.gameObject.scene.name != DontDestroyOnLoadSceneName)
            {
                mainCanvas = canvasInstance;
                break;
            }
        }
        if (mainCanvas == null)
        {
            return;
        }

        scoreManager = FindObjectOfType<ScoreManager>();

        // BackgroundPanelの描画順（インデックス）を取得し、その手前に差し込む
        int insertIndex = 0;
        for (int i = 0; i < mainCanvas.transform.childCount; i++)
        {
            Transform child = mainCanvas.transform.GetChild(i);
            if (child.name.Contains(BackgroundPanelName))
            {
                insertIndex = i + 1;
                break;
            }
        }

        // 背景用のコンテナを作成し、Canvasの背景パネル直上に配置
        GameObject backgroundContainer = new GameObject(GameBackgroundContainerName);
        backgroundContainer.transform.SetParent(mainCanvas.transform, false);
        backgroundContainer.transform.SetSiblingIndex(insertIndex);
        containerRectTransform = backgroundContainer.AddComponent<RectTransform>();
        containerRectTransform.anchorMin = Vector2.zero;
        containerRectTransform.anchorMax = Vector2.one;
        containerRectTransform.offsetMin = Vector2.zero;
        containerRectTransform.offsetMax = Vector2.zero;

        // 奥のレイヤー（細い、短い、遅い、暗い）
        for (int i = 0; i < BackLayerParticleCount; i++)
        {
            CreateParticle(backgroundContainer.transform, Random.Range(BackLayerMinWidth, BackLayerMaxWidth), Random.Range(BackLayerMinHeight, BackLayerMaxHeight), Random.Range(BackLayerMinSpeed, BackLayerMaxSpeed), BackLayerAlpha);
        }
        // 中間のレイヤー（普通、普通、中速、普通）
        for (int i = 0; i < MiddleLayerParticleCount; i++)
        {
            CreateParticle(backgroundContainer.transform, Random.Range(MiddleLayerMinWidth, MiddleLayerMaxWidth), Random.Range(MiddleLayerMinHeight, MiddleLayerMaxHeight), Random.Range(MiddleLayerMinSpeed, MiddleLayerMaxSpeed), MiddleLayerAlpha);
        }
        // 手前のレイヤー（太い、長い、高速、明るい）
        for (int i = 0; i < FrontLayerParticleCount; i++)
        {
            CreateParticle(backgroundContainer.transform, Random.Range(FrontLayerMinWidth, FrontLayerMaxWidth), Random.Range(FrontLayerMinHeight, FrontLayerMaxHeight), Random.Range(FrontLayerMinSpeed, FrontLayerMaxSpeed), FrontLayerAlpha);
        }
    }

    /// <summary>
    /// パーティクルを生成します
    /// </summary>
    private void CreateParticle(Transform parent, float width, float height, float speed, float alpha)
    {
        GameObject particleObject = new GameObject(ParticleLineName);
        particleObject.transform.SetParent(parent, false);
        RectTransform rectTransform = particleObject.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(width, height);

        float startX = Random.Range(-SpawnPositionLimitX, SpawnPositionLimitX);
        float startY = Random.Range(-SpawnPositionLimitY, SpawnPositionLimitY);
        rectTransform.anchoredPosition = new Vector2(startX, startY);

        Image imageComponent = particleObject.AddComponent<Image>();
        imageComponent.raycastTarget = false;

        Color initialColor = currentBackgroundColor;
        initialColor.a = alpha;
        imageComponent.color = initialColor;

        particles.Add(new ParticleLine
        {
            Rect = rectTransform,
            ImageComponent = imageComponent,
            BaseSpeed = speed,
            BaseAlpha = alpha,
            XPosition = startX,
            YPosition = startY
        });
    }

    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        if (containerRectTransform == null)
        {
            return;
        }

        float deltaTime = Time.deltaTime;

        // コンボ数やFever状態に応じて背景のスピードとカラーを動的に変化させる
        float targetSpeedMultiplier = NormalSpeedMultiplier;
        Color targetColor = colorCyan;

        bool isFeverActive = FeverManager.Instance != null && FeverManager.Instance.IsFeverActive;
        int currentCombo = scoreManager != null ? scoreManager.CurrentCombo : 0;

        if (isFeverActive)
        {
            targetSpeedMultiplier = FeverSpeedMultiplier;
            targetColor = colorGold;
        }
        else if (currentCombo >= ComboHighThreshold)
        {
            targetSpeedMultiplier = ComboHighSpeedMultiplier;
            targetColor = colorMagenta;
        }
        else if (currentCombo >= ComboMidThreshold)
        {
            targetSpeedMultiplier = ComboMidSpeedMultiplier;
            targetColor = colorPurple;
        }

        // 加減速に慣性を加える（加速は鋭く、減速は余韻を残してゆっくりと）
        float lerpRate = (targetSpeedMultiplier > currentSpeedMultiplier) ? AccelerationLerpRate : DecelerationLerpRate;
        currentSpeedMultiplier = Mathf.Lerp(currentSpeedMultiplier, targetSpeedMultiplier, deltaTime * lerpRate);

        // スピードに応じて縦方向にストレッチ（モーションブラー効果）をかける
        float stretchFactor = Mathf.Lerp(StretchMinFactor, StretchMaxFactor, (currentSpeedMultiplier - NormalSpeedMultiplier) / SpeedToStretchDivisor);

        // カラーを滑らかに補間
        currentBackgroundColor = Color.Lerp(currentBackgroundColor, targetColor, deltaTime * ColorLerpRate);

        // パーティクルの上昇移動処理
        foreach (ParticleLine particle in particles)
        {
            particle.YPosition += particle.BaseSpeed * currentSpeedMultiplier * deltaTime;
            if (particle.YPosition > SpawnPositionLimitY)
            {
                particle.YPosition = -SpawnPositionLimitY;
                particle.XPosition = Random.Range(-SpawnPositionLimitX, SpawnPositionLimitX);
            }
            particle.Rect.anchoredPosition = new Vector2(particle.XPosition, particle.YPosition);
            
            // UI再構築を避けるため、sizeDeltaではなくlocalScaleを変更
            particle.Rect.localScale = new Vector3(1f, stretchFactor, 1f);

            // ベースの不透明度を活かしたまま、全体の色合いとFever時の明るさスケールを反映
            Color adjustedColor = currentBackgroundColor;
            adjustedColor.a = particle.BaseAlpha * (currentBackgroundColor.a / BaseColorAlpha);
            particle.ImageComponent.color = adjustedColor;
        }

        // タップ時の背景波紋（インタラクション）
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 localPosition;
            Camera mainCamera = mainCanvas != null ? mainCanvas.worldCamera : null;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(containerRectTransform, Input.mousePosition, mainCamera, out localPosition))
            {
                SpawnTapRipple(localPosition);
            }
        }

        // 波紋のアニメーションとフェードアウト
        for (int i = ripples.Count - 1; i >= 0; i--)
        {
            TapRipple ripple = ripples[i];
            ripple.Timer += deltaTime;
            float progress = ripple.Timer / ripple.Duration;

            if (progress >= 1f)
            {
                Destroy(ripple.Rect.gameObject);
                ripples.RemoveAt(i);
            }
            else
            {
                float scale = Mathf.Lerp(RippleMinScale, ripple.TargetScale, progress);
                ripple.Rect.localScale = new Vector3(scale, scale, 1f);

                Color fadeColor = ripple.ImageComponent.color;
                fadeColor.a = Mathf.Lerp(RippleAlpha, 0f, progress);
                ripple.ImageComponent.color = fadeColor;
            }
        }

        // 火花（スパーク）のアニメーションと移動
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            TapSpark spark = sparks[i];
            spark.Timer += deltaTime;
            float progress = spark.Timer / spark.Duration;

            if (progress >= 1f)
            {
                Destroy(spark.Rect.gameObject);
                sparks.RemoveAt(i);
            }
            else
            {
                // 放射移動
                spark.Rect.anchoredPosition += spark.Velocity * deltaTime;
                
                // 収縮
                float scale = Mathf.Lerp(1.0f, SparkEndScale, progress);
                spark.Rect.localScale = new Vector3(scale, scale, 1f);

                // 急速フェード
                Color fadeColor = spark.ImageComponent.color;
                fadeColor.a = Mathf.Lerp(spark.BaseAlpha, 0f, progress);
                spark.ImageComponent.color = fadeColor;
            }
        }
    }

    /// <summary>
    /// タップ時の波紋と火花を生成します
    /// </summary>
    private void SpawnTapRipple(Vector2 position)
    {
        GameObject rippleObject = new GameObject(TapRippleName);
        rippleObject.transform.SetParent(containerRectTransform, false);
        RectTransform rippleRectTransform = rippleObject.AddComponent<RectTransform>();
        rippleRectTransform.anchoredPosition = position;
        rippleRectTransform.sizeDelta = new Vector2(RippleSize, RippleSize);
        // 45度傾けて綺麗なダイヤ型にする
        rippleRectTransform.localEulerAngles = new Vector3(0f, 0f, RippleRotation); 

        Image rippleImage = rippleObject.AddComponent<Image>();
        rippleImage.raycastTarget = false;

        // タップされた瞬間の背景色に合わせたフェードダイヤ
        Color rippleColor = currentBackgroundColor;
        rippleColor.a = RippleAlpha;
        rippleImage.color = rippleColor;

        ripples.Add(new TapRipple
        {
            Rect = rippleRectTransform,
            ImageComponent = rippleImage,
            Timer = 0f,
            Duration = RippleDuration,
            TargetScale = Random.Range(RippleMinTargetScale, RippleMaxTargetScale)
        });

        // タップ位置から6個の極小スパークを射出して飛び散らせる
        for (int i = 0; i < SparkCount; i++)
        {
            GameObject sparkObject = new GameObject(TapSparkName);
            sparkObject.transform.SetParent(containerRectTransform, false);
            RectTransform sparkRectTransform = sparkObject.AddComponent<RectTransform>();
            sparkRectTransform.anchoredPosition = position;
            
            float size = Random.Range(SparkMinSize, SparkMaxSize);
            sparkRectTransform.sizeDelta = new Vector2(size, size);
            sparkRectTransform.localEulerAngles = new Vector3(0f, 0f, Random.Range(0f, SparkMaxRotation));

            Image sparkImage = sparkObject.AddComponent<Image>();
            sparkImage.raycastTarget = false;
            
            Color sparkColor = currentBackgroundColor;
            // 少しクッキリ表示
            sparkColor.a = SparkAlpha; 
            sparkImage.color = sparkColor;

            // 放射状の方向と速度を設定
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(SparkMinSpeed, SparkMaxSpeed);
            Vector2 sparkVelocity = new Vector2(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed);

            sparks.Add(new TapSpark
            {
                Rect = sparkRectTransform,
                ImageComponent = sparkImage,
                Velocity = sparkVelocity,
                Timer = 0f,
                Duration = Random.Range(SparkMinDuration, SparkMaxDuration),
                BaseAlpha = SparkAlpha
            });
        }
    }
}

