using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// ターゲットバーストアニメーション効果を使用して、スムーズなシーン遷移を管理します。
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    /// <summary>
    /// SceneTransitionManagerのシングルトンインスタンス。
    /// </summary>
    public static SceneTransitionManager Instance { get; private set; }

    [SerializeField] private RectTransform canvasTransform = default;
    [SerializeField] private CanvasGroup fadeCanvasGroup = default;
    [SerializeField] private Image fullScreenOverlayImage = default;

    // --- 定数 ---
    private const float OutDuration = 0.4f;
    private const float InDuration = 0.4f;
    private const float MaxTargetScale = 45f;
    private const float BurstParticleDuration = 0.5f;
    
    private const int ThemeIndexNormal = 0;
    private const int ThemeIndexTime = 1;
    private const int ThemeIndexBomb = 2;
    private const int ThemeIndexGold = 3;

    private const float ThemeRedR = 1f;
    private const float ThemeRedG = 0.2f;
    private const float ThemeRedB = 0.2f;
    private const float ThemeGreenR = 0.2f;
    private const float ThemeGreenG = 0.8f;
    private const float ThemeGreenB = 0.2f;
    private const float ThemeBlueR = 0.2f;
    private const float ThemeBlueG = 0.2f;
    private const float ThemeBlueB = 1f;
    private const float ThemeGoldR = 1f;
    private const float ThemeGoldG = 0.8f;
    private const float ThemeGoldB = 0f;
    private const float ColorAlphaFull = 1f;

    private const float BaseEasePower = 3f;
    private const float BounceProgressThreshold = 0.8f;
    private const float BounceMaxScaleFactor = 1.1f;
    private const float BounceMinScaleFactor = 1.0f;
    private const float BounceDurationFactor = 0.2f;
    private const float SpinAngle = -180f;

    private const float ShockwaveSize = 100f;
    private const float ShockwaveStartScale = 0.1f;
    private const float ShockwaveAlpha = 0.8f;
    private const float ShakeDuration = 0.2f;
    private const float ShakeMagHeavy = 15f;
    private const float ShakeMagNormal = 8f;

    private const int IncreasedParticleCount = 24;
    private const float MinParticleSize = 15f;
    private const float MaxParticleSize = 60f;
    private const float MinParticleBrightness = 0.8f;
    private const float MaxParticleBrightness = 1.2f;
    private const float FullCircleDegrees = 360f;
    private const float AngleJitter = 10f;
    private const float MinParticleSpeed = 600f;
    private const float MaxParticleSpeed = 1500f;
    private const float ParticleGravity = 900f;
    private const float ShockwaveExpansionDuration = 0.15f;
    private const float ShockwaveMaxScale = 8f;
    private const float ParticleSpeedPower = 4f;

    private const int CircleSpriteSize = 128;
    private const float CircleRadiusMargin = 2f;
    private const float CircleAlphaOffset = 0.5f;

    private const float TargetContainerSize = 150f;
    private const float InnerRingAnchorMin = 0.15f;
    private const float InnerRingAnchorMax = 0.85f;
    private const float CenterDotAnchorMin = 0.4f;
    private const float CenterDotAnchorMax = 0.6f;
    private const int CanvasSortingOrder = 999;

    private const int GridColumns = 14;
    private const int GridRows = 24;
    private const float GridJitterRatio = 0.48f;
    private const float SplitProbabilityThreshold = 0.5f;
    private const int TriangleHalves = 2;

    private const int TriangleVerticesInt = 3;
    private const float TriangleVerticesCount = 3f;

    private const float ForceDistanceMultiplier = 0.4f;
    private const float ForceMinClamp = 0.2f;
    private const float ForceMaxClamp = 1f;
    private const float MinExplosionForce = 500f;
    private const float MaxExplosionForce = 1500f;
    private const float MinUpwardBounce = 300f;
    private const float MaxUpwardBounce = 700f;
    private const float MinAngularVel = -500f;
    private const float MaxAngularVel = 500f;
    private const float MinAngularVelZ = -360f;
    private const float MaxAngularVelZ = 360f;

    private const float ShatterCrackDuration = 0.8f;
    private const float CrackChancePower = 3f;
    private const float BaseCrackChanceMultiplier = 0.5f;
    private const float CrackScaleThreshold = 0.99f;
    private const float CrackDistDivisor = 0.5f;
    private const float CrackProgressMultiplier = 0.8f;
    private const float CrackedScaleValue = 0.98f;
    private const float ShatterFreezeDuration = 0.1f;

    private const float GravityShatter = 2500f;
    private const float FallDuration = 1.3f;
    private const float SlowMoDuration = 0.2f;
    private const float SlowMoTimeScale = 0.05f;
    private const float FastDropTimeScale = 2.5f;

    private const float GlassBaseColorR = 0.6f;
    private const float GlassBaseColorG = 0.8f;
    private const float GlassBaseColorB = 0.95f;
    private const float GlassBaseColorA = 0.9f;
    private const float SpecularPower = 8f;

    private const float FloatZero = 0f;
    private const float FloatOne = 1f;
    private const int IntZero = 0;

    // --- プロパティ ---

    /// <summary>
    /// 遷移に使用されるテーマカラーの配列を取得します。
    /// </summary>
    private static Color[] ThemeColors { get; } = new Color[]
    {
        new Color(ThemeRedR, ThemeRedG, ThemeRedB, ColorAlphaFull),
        new Color(ThemeGreenR, ThemeGreenG, ThemeGreenB, ColorAlphaFull),
        new Color(ThemeBlueR, ThemeBlueG, ThemeBlueB, ColorAlphaFull),
        new Color(ThemeGoldR, ThemeGoldG, ThemeGoldB, ColorAlphaFull)
    };

    private Sprite circleSprite;
    private bool isTransitioning = false;

    /// <summary>
    /// 遷移バーストパーティクルの情報を保持します。
    /// </summary>
    private struct TransitionParticle
    {
        /// <summary>
        /// パーティクルのRectTransform。
        /// </summary>
        public RectTransform RectTransform { get; set; }

        /// <summary>
        /// パーティクルのImageコンポーネント。
        /// </summary>
        public Image ParticleImage { get; set; }

        /// <summary>
        /// パーティクルの現在の速度。
        /// </summary>
        public Vector2 Velocity { get; set; }

        /// <summary>
        /// パーティクルの基本速度。
        /// </summary>
        public float BaseSpeed { get; set; }
    }

    /// <summary>
    /// ガラスの破片（シャード）の情報を保持します。
    /// </summary>
    private class ShatterShard
    {
        /// <summary>
        /// 破片のRectTransform。
        /// </summary>
        public RectTransform RectTransform { get; set; }

        /// <summary>
        /// 破片のTriangleImageコンポーネント。
        /// </summary>
        public TriangleImage TriangleImage { get; set; }

        /// <summary>
        /// 破片の現在の速度。
        /// </summary>
        public Vector2 Velocity { get; set; }

        /// <summary>
        /// 3D空間における角速度。
        /// </summary>
        public Vector3 AngularVelocity3D { get; set; }

        /// <summary>
        /// 最も近いひび割れのポイント。
        /// </summary>
        public Vector2 NearestCrack { get; set; }

        /// <summary>
        /// 最も近いひび割れポイントまでの距離。
        /// </summary>
        public float DistToCrack { get; set; }
    }

    /// <summary>
    /// シーンがロードされる前に、SceneTransitionManagerを自動的に初期化します。
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitialize()
    {
        // どのエントリポイントからでも遷移がスムーズに動作するように、存在しない場合はシングルトンインスタンスをセットアップします
        if (Instance == null)
        {
            GameObject managerObject = new GameObject("SceneTransitionManager");
            Instance = managerObject.AddComponent<SceneTransitionManager>();
            DontDestroyOnLoad(managerObject);
        }
    }

    /// <summary>
    /// スクリプトインスタンスがロードされるときに呼び出されます。
    /// </summary>
    private void Awake()
    {
        // シーンのロード間で重複を避けるためにシングルトンパターンを強制します
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 遷移のビジュアルに必要な動的な円のグラフィックを初期化します
        if (circleSprite == null)
        {
            circleSprite = CreateCircleSprite();
        }

        // 参照の欠落を避けるため、動的にUIキャンバスを準備します
        EnsureFadeCanvasExists();
    }

    /// <summary>
    /// 最初のフレーム更新の前に呼び出されます。
    /// </summary>
    private void Start()
    {
        // 開始時に初期シーンに適切なBGMを再生します
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(SceneManager.GetActiveScene().name);
        }
    }

    /// <summary>
    /// MonoBehaviourが破棄されるときに呼び出されます。
    /// </summary>
    private void OnDestroy()
    {
        // エンジンでのメモリリークを防ぐため、動的に作成されたアセットをクリーンアップします
        if (circleSprite != null)
        {
            if (circleSprite.texture != null)
            {
                Destroy(circleSprite.texture);
            }
            Destroy(circleSprite);
        }
    }

    /// <summary>
    /// 指定されたシーンへのフェード遷移を開始します。
    /// </summary>
    /// <param name="sceneName">ロードするシーンの名前。</param>
    public void LoadSceneWithFade(string sceneName)
    {
        // 遷移が既に進行中の場合、重複する遷移を防止します
        if (isTransitioning) return;
        
        StartCoroutine(FadeAndLoadCoroutine(sceneName));
    }

    /// <summary>
    /// 指定されたシーンへのガラスが割れる遷移を開始します。
    /// </summary>
    /// <param name="sceneName">ロードするシーンの名前。</param>
    public void LoadSceneWithShatter(string sceneName)
    {
        // 信頼性の高いロジックを確保するため、重複する遷移を防止します
        if (isTransitioning) return;
        
        StartCoroutine(ShatterAndLoadCoroutine(sceneName));
    }

    /// <summary>
    /// フェードアウトとロードのプロセスを処理するコルーチン。
    /// </summary>
    /// <param name="sceneName">ロードするシーンの名前。</param>
    /// <returns>コルーチンの列挙子。</returns>
    private IEnumerator FadeAndLoadCoroutine(string sceneName)
    {
        isTransitioning = true;
        
        // 偶発的な入力を避けるため、遷移中のユーザー操作をブロックします
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.blocksRaycasts = true;
        }

        // 画面中央の遷移グラフィックの開始点を定義します
        Vector2 centerPosition = Vector2.zero;

        // 遷移を新鮮に保つため、ランダムなテーマカラーを選択します
        Color themeColor = ThemeColors[Random.Range(ThemeIndexNormal, ThemeColors.Length)];

        // ターゲットUIグラフィックを動的に生成します
        GameObject transitionTarget = CreateTargetUI(centerPosition, themeColor);
        RectTransform targetRect = transitionTarget.GetComponent<RectTransform>();

        // フェーズ1：ターゲットUIが画面を覆うように外側に広がるアニメーション
        float elapsedTime = FloatZero;
        while (elapsedTime < OutDuration)
        {
            float progress = elapsedTime / OutDuration;
            
            // スムーズな爆発効果のためのイージングを計算します
            float easeOutValue = FloatOne - Mathf.Pow(FloatOne - progress, BaseEasePower);
            
            float scaleFactor;
            // ダイナミックなインパクトを与えるため、拡張の終わりにバウンス効果を適用します
            if (progress < BounceProgressThreshold)
            {
                scaleFactor = Mathf.Lerp(FloatZero, BounceMaxScaleFactor, progress / BounceProgressThreshold);
            }
            else
            {
                scaleFactor = Mathf.Lerp(BounceMaxScaleFactor, BounceMinScaleFactor, (progress - BounceProgressThreshold) / BounceDurationFactor);
            }
            
            float currentScale = scaleFactor * MaxTargetScale;
            targetRect.localScale = new Vector3(currentScale, currentScale, FloatOne);

            // ダイナミックな感覚を強調するためにスピンアニメーションを適用します
            targetRect.localRotation = Quaternion.Euler(FloatZero, FloatZero, easeOutValue * SpinAngle);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        // 最終的なスケールと回転が完璧に設定されていることを確認します
        targetRect.localScale = new Vector3(MaxTargetScale, MaxTargetScale, FloatOne);
        targetRect.localRotation = Quaternion.identity;

        // ターゲットが完全に拡張したらフルスクリーンオーバーレイを有効にしてロードを隠します
        if (fullScreenOverlayImage != null)
        {
            fullScreenOverlayImage.color = themeColor;
            fadeCanvasGroup.alpha = FloatOne;
        }

        // オーバーレイがカバーを処理するようになったため、動的な遷移グラフィックを削除します
        Destroy(transitionTarget);

        // 単色の画面の背後で新しいシーンをロードします
        SceneManager.LoadScene(sceneName);

        // 新しいシーンのBGMを更新します
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(sceneName);
        }

        // シーンのロードが落ち着き、オブジェクトがインスタンス化されるまで1フレーム待ちます
        yield return null;

        // 爆発をシミュレートするために、新しいシーンでバーストアニメーションを開始します
        StartCoroutine(BurstParticlesCoroutine(centerPosition, themeColor));

        // フェーズ2：オーバーレイをスムーズにフェードアウトしてシーンを表示します
        elapsedTime = FloatZero;
        while (elapsedTime < InDuration)
        {
            float progress = elapsedTime / InDuration;
            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = FloatOne - progress;
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // UIの状態をクリーンアップし、操作を復元します
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = FloatZero;
            fadeCanvasGroup.blocksRaycasts = false;
        }
        
        if (fullScreenOverlayImage != null)
        {
            fullScreenOverlayImage.color = Color.clear;
        }

        isTransitioning = false;
    }

    /// <summary>
    /// シーンのロード時にパーティクルバーストアニメーションを処理するコルーチン。
    /// </summary>
    /// <param name="burstPosition">バーストの発生元の位置。</param>
    /// <param name="burstColor">パーティクルの色。</param>
    /// <returns>コルーチンの列挙子。</returns>
    private IEnumerator BurstParticlesCoroutine(Vector2 burstPosition, Color burstColor)
    {
        // 衝撃波エフェクトの視覚表現を作成します
        GameObject shockwaveObject = new GameObject("TransitionShockwave", typeof(RectTransform), typeof(Image));
        shockwaveObject.transform.SetParent(canvasTransform, false);
        
        RectTransform shockwaveRect = shockwaveObject.GetComponent<RectTransform>();
        shockwaveRect.anchoredPosition = burstPosition;
        shockwaveRect.sizeDelta = new Vector2(ShockwaveSize, ShockwaveSize);
        shockwaveRect.localScale = new Vector3(ShockwaveStartScale, ShockwaveStartScale, FloatOne);

        Image shockwaveImage = shockwaveObject.GetComponent<Image>();
        shockwaveImage.sprite = circleSprite;
        shockwaveImage.color = new Color(FloatOne, FloatOne, FloatOne, ShockwaveAlpha);
        shockwaveImage.raycastTarget = false;

        // ゲームのアクションに合わせて、カラーテーマに基づいた適切な効果音を再生します
        if (SoundManager.Instance != null)
        {
            if (burstColor == ThemeColors[ThemeIndexNormal]) SoundManager.Instance.PlaySe(TargetType.Normal);
            else if (burstColor == ThemeColors[ThemeIndexTime]) SoundManager.Instance.PlaySe(TargetType.Time);
            else if (burstColor == ThemeColors[ThemeIndexBomb]) SoundManager.Instance.PlaySe(TargetType.Bomb);
            else if (burstColor == ThemeColors[ThemeIndexGold]) SoundManager.Instance.PlaySe(TargetType.Gold);
        }

        // インパクトを強調するために画面の揺れを適用します
        if (ScreenShaker.Instance != null)
        {
            float shakeMagnitude = (burstColor == ThemeColors[ThemeIndexBomb]) ? ShakeMagHeavy : ShakeMagNormal;
            ScreenShaker.Instance.TriggerShake(ShakeDuration, shakeMagnitude);
        }

        // 個別のバーストパーティクルを生成します
        TransitionParticle[] particles = new TransitionParticle[IncreasedParticleCount];

        for (int index = IntZero; index < IncreasedParticleCount; index++)
        {
            GameObject particleObject = new GameObject("TransitionParticle", typeof(RectTransform), typeof(Image));
            particleObject.transform.SetParent(canvasTransform, false);

            RectTransform particleRect = particleObject.GetComponent<RectTransform>();
            particleRect.anchoredPosition = burstPosition;
            
            float particleSize = Random.Range(MinParticleSize, MaxParticleSize);
            particleRect.sizeDelta = new Vector2(particleSize, particleSize);

            Image particleImage = particleObject.GetComponent<Image>();
            particleImage.sprite = circleSprite;
            
            float brightness = Random.Range(MinParticleBrightness, MaxParticleBrightness);
            Color particleColor = new Color(burstColor.r * brightness, burstColor.g * brightness, burstColor.b * brightness, FloatOne);
            particleImage.color = particleColor;
            particleImage.raycastTarget = false;

            float angle = index * (FullCircleDegrees / IncreasedParticleCount) + Random.Range(-AngleJitter, AngleJitter);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            float speed = Random.Range(MinParticleSpeed, MaxParticleSpeed);

            particles[index] = new TransitionParticle
            {
                RectTransform = particleRect,
                ParticleImage = particleImage,
                Velocity = direction,
                BaseSpeed = speed
            };
        }

        float elapsedTime = FloatZero;
        
        // パーティクルを外側へアニメーションさせ、フェードさせます
        while (elapsedTime < BurstParticleDuration)
        {
            float progress = elapsedTime / BurstParticleDuration;

            // 衝撃波を素早く拡大してフェードさせます
            if (shockwaveObject != null)
            {
                float shockwaveProgress = elapsedTime / ShockwaveExpansionDuration;
                if (shockwaveProgress < FloatOne)
                {
                    float shockwaveScale = Mathf.Lerp(ShockwaveStartScale, ShockwaveMaxScale, shockwaveProgress);
                    shockwaveRect.localScale = new Vector3(shockwaveScale, shockwaveScale, FloatOne);
                    
                    Color currentShockwaveColor = shockwaveImage.color;
                    currentShockwaveColor.a = Mathf.Lerp(ShockwaveAlpha, FloatZero, shockwaveProgress);
                    shockwaveImage.color = currentShockwaveColor;
                }
                else
                {
                    Destroy(shockwaveObject);
                }
            }

            // 爆発シミュレーションのために急速な減速カーブを適用します
            float speedFactor = Mathf.Pow(FloatOne - progress, ParticleSpeedPower);

            // 個々のパーティクルの位置とビジュアルを更新します
            for (int index = IntZero; index < IncreasedParticleCount; index++)
            {
                if (particles[index].RectTransform != null)
                {
                    Vector2 movement = particles[index].Velocity * (particles[index].BaseSpeed * speedFactor * Time.deltaTime);
                    movement.y -= ParticleGravity * progress * Time.deltaTime;
                    particles[index].RectTransform.anchoredPosition += movement;
                    
                    float currentScale = FloatOne - progress;
                    particles[index].RectTransform.localScale = new Vector3(currentScale, currentScale, FloatOne);

                    Color currentParticleColor = particles[index].ParticleImage.color;
                    currentParticleColor.a = FloatOne - progress;
                    particles[index].ParticleImage.color = currentParticleColor;
                }
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 一時的なビジュアルインスタンスをクリーンアップします
        if (shockwaveObject != null)
        {
            Destroy(shockwaveObject);
        }
        for (int index = IntZero; index < IncreasedParticleCount; index++)
        {
            if (particles[index].RectTransform != null)
            {
                Destroy(particles[index].RectTransform.gameObject);
            }
        }
    }

    /// <summary>
    /// ピクセル操作を使用して、滑らかでアンチエイリアス処理された円のスプライトを動的に作成します。
    /// </summary>
    /// <returns>円のグラフィックを含むスプライト。</returns>
    private Sprite CreateCircleSprite()
    {
        Texture2D texture = new Texture2D(CircleSpriteSize, CircleSpriteSize, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[CircleSpriteSize * CircleSpriteSize];
        float centerPosition = CircleSpriteSize / CircleRadiusMargin;
        float circleRadius = (CircleSpriteSize / CircleRadiusMargin) - CircleRadiusMargin;

        // 距離に基づいた適切なアンチエイリアスを使用して、円のピクセルデータを生成します
        for (int yPosition = IntZero; yPosition < CircleSpriteSize; yPosition++)
        {
            for (int xPosition = IntZero; xPosition < CircleSpriteSize; xPosition++)
            {
                float deltaX = xPosition - centerPosition;
                float deltaY = yPosition - centerPosition;
                float distance = Mathf.Sqrt(deltaX * deltaX + deltaY * deltaY);
                
                if (distance <= circleRadius)
                {
                    float alphaValue = Mathf.Clamp01(circleRadius - distance + CircleAlphaOffset);
                    pixels[yPosition * CircleSpriteSize + xPosition] = new Color(FloatOne, FloatOne, FloatOne, alphaValue);
                }
                else
                {
                    pixels[yPosition * CircleSpriteSize + xPosition] = Color.clear;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(FloatZero, FloatZero, CircleSpriteSize, CircleSpriteSize), new Vector2(CircleAlphaOffset, CircleAlphaOffset));
    }

    /// <summary>
    /// 遷移で使用される複数リングのターゲットUIオブジェクトを作成します。
    /// </summary>
    /// <param name="position">ターゲットを配置する位置。</param>
    /// <param name="color">ターゲットのカラーテーマ。</param>
    /// <returns>生成されたターゲットUIのGameObject。</returns>
    private GameObject CreateTargetUI(Vector2 position, Color color)
    {
        // ターゲット要素のルートコンテナをセットアップします
        GameObject targetContainer = new GameObject("TransitionTarget", typeof(RectTransform));
        targetContainer.transform.SetParent(canvasTransform, false);
        
        RectTransform containerRect = targetContainer.GetComponent<RectTransform>();
        containerRect.anchoredPosition = position;
        containerRect.sizeDelta = new Vector2(TargetContainerSize, TargetContainerSize);
        targetContainer.transform.localScale = Vector3.zero;

        // 外側のリングを構築します
        GameObject outerRing = new GameObject("OuterRing", typeof(RectTransform), typeof(Image));
        outerRing.transform.SetParent(targetContainer.transform, false);
        RectTransform outerRect = outerRing.GetComponent<RectTransform>();
        outerRect.anchorMin = Vector2.zero;
        outerRect.anchorMax = Vector2.one;
        outerRect.sizeDelta = Vector2.zero;
        
        Image outerImage = outerRing.GetComponent<Image>();
        outerImage.sprite = circleSprite;
        outerImage.color = color;
        outerImage.raycastTarget = false;

        // 白いコントラストを持つ内側のリングを構築します
        GameObject innerRing = new GameObject("InnerRing", typeof(RectTransform), typeof(Image));
        innerRing.transform.SetParent(targetContainer.transform, false);
        RectTransform innerRect = innerRing.GetComponent<RectTransform>();
        innerRect.anchorMin = new Vector2(InnerRingAnchorMin, InnerRingAnchorMin);
        innerRect.anchorMax = new Vector2(InnerRingAnchorMax, InnerRingAnchorMax);
        innerRect.sizeDelta = Vector2.zero;
        
        Image innerImage = innerRing.GetComponent<Image>();
        innerImage.sprite = circleSprite;
        innerImage.color = Color.white;
        innerImage.raycastTarget = false;

        // 中央のドットを構築します
        GameObject centerDot = new GameObject("CenterDot", typeof(RectTransform), typeof(Image));
        centerDot.transform.SetParent(targetContainer.transform, false);
        RectTransform centerRect = centerDot.GetComponent<RectTransform>();
        centerRect.anchorMin = new Vector2(CenterDotAnchorMin, CenterDotAnchorMin);
        centerRect.anchorMax = new Vector2(CenterDotAnchorMax, CenterDotAnchorMax);
        centerRect.sizeDelta = Vector2.zero;
        
        Image centerImage = centerDot.GetComponent<Image>();
        centerImage.sprite = circleSprite;
        centerImage.color = color;
        centerImage.raycastTarget = false;

        return targetContainer;
    }

    /// <summary>
    /// 遷移中のUI操作に必要なCanvasおよびCanvasGroupが存在することを確認します。
    /// </summary>
    private void EnsureFadeCanvasExists()
    {
        // 依存関係が既に存在する場合はセットアップをスキップします
        if (canvasTransform != null) return;

        // 遷移オーバーレイ用に特別に最前面のキャンバスを作成します
        GameObject canvasObject = new GameObject("FadeCanvas");
        canvasObject.transform.SetParent(transform);
        
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = CanvasSortingOrder;
        
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();
        canvasTransform = canvasObject.GetComponent<RectTransform>();

        // 要素を隠すレンダリングを支援するため、永続的なフルスクリーン画像ブロックを構築します
        GameObject imageObject = new GameObject("FadeImage");
        imageObject.transform.SetParent(canvasTransform, false);
        
        fullScreenOverlayImage = imageObject.AddComponent<Image>();
        fullScreenOverlayImage.color = Color.clear;

        RectTransform rectTransform = fullScreenOverlayImage.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.sizeDelta = Vector2.zero;

        // すべてのレイヤーを優雅にフェードし、操作をキャプチャするためにCanvasGroupをアタッチします
        fadeCanvasGroup = imageObject.AddComponent<CanvasGroup>();
        fadeCanvasGroup.alpha = FloatZero;
        fadeCanvasGroup.blocksRaycasts = false;
    }

    /// <summary>
    /// 破砕（シャッター）遷移エフェクトを実行するコルーチン。
    /// </summary>
    /// <param name="sceneName">ロードするシーンの名前。</param>
    /// <returns>コルーチンの列挙子。</returns>
    private IEnumerator ShatterAndLoadCoroutine(string sceneName)
    {
        isTransitioning = true;
        
        // 中断を避けるため、破砕のセットアップ中の物理的な操作を防止します
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.blocksRaycasts = true;
        }

        // テクスチャを正常に取得するため、画面出力が完全にレンダリングされるまで遅延させます
        yield return new WaitForEndOfFrame();
        Texture2D screenshotTexture = ScreenCapture.CaptureScreenshotAsTexture();
        
        yield return null;

        // スクリーンショットのキャプチャに失敗した場合のフォールバックの仕組み
        if (screenshotTexture == null)
        {
            SceneManager.LoadScene(sceneName);
            if (fadeCanvasGroup != null) fadeCanvasGroup.blocksRaycasts = false;
            isTransitioning = false;
            yield break;
        }

        // 落下するすべての破片をホストするためのコアオブジェクト構造を確立します
        GameObject shatterContainer = new GameObject("ShatterContainer", typeof(RectTransform));
        shatterContainer.transform.SetParent(canvasTransform, false);
        RectTransform containerRect = shatterContainer.GetComponent<RectTransform>();
        containerRect.anchorMin = Vector2.zero;
        containerRect.anchorMax = Vector2.one;
        containerRect.sizeDelta = Vector2.zero;

        float screenWidth = canvasTransform.rect.width;
        float screenHeight = canvasTransform.rect.height;
        Vector2 screenCenter = new Vector2(screenWidth / CircleRadiusMargin, screenHeight / CircleRadiusMargin);

        float cellWidth = screenWidth / GridColumns;
        float cellHeight = screenHeight / GridRows;

        // 背景要素全体でガラスが割れる際の光のフラッシュをエミュレートします
        GameObject flashContainer = new GameObject("FlashContainer", typeof(RectTransform), typeof(Image));
        flashContainer.transform.SetParent(shatterContainer.transform, false);
        RectTransform flashRect = flashContainer.GetComponent<RectTransform>();
        flashRect.anchorMin = Vector2.zero;
        flashRect.anchorMax = Vector2.one;
        flashRect.sizeDelta = Vector2.zero;
        Image flashImage = flashContainer.GetComponent<Image>();
        flashImage.color = Color.white;

        // 多様なひび割れのビジュアルを生み出す、ある程度ランダム化されたグリッドマトリックスを生成します
        Vector2[,] gridPoints = new Vector2[GridColumns + 1, GridRows + 1];
        Vector2[,] uvPoints = new Vector2[GridColumns + 1, GridRows + 1];
        for (int row = IntZero; row <= GridRows; row++)
        {
            for (int column = IntZero; column <= GridColumns; column++)
            {
                float positionX = column * cellWidth;
                float positionY = row * cellHeight;
                if (column > IntZero && column < GridColumns && row > IntZero && row < GridRows)
                {
                    positionX += Random.Range(-cellWidth * GridJitterRatio, cellWidth * GridJitterRatio);
                    positionY += Random.Range(-cellHeight * GridJitterRatio, cellHeight * GridJitterRatio);
                }
                gridPoints[column, row] = new Vector2(positionX, positionY);
                uvPoints[column, row] = new Vector2(positionX / screenWidth, positionY / screenHeight);
            }
        }

        List<ShatterShard> shards = new List<ShatterShard>();

        // ランダム化されたグリッドから個々の三角形のUIエンティティを構築します
        for (int row = IntZero; row < GridRows; row++)
        {
            for (int column = IntZero; column < GridColumns; column++)
            {
                Vector2 bottomLeft = gridPoints[column, row];
                Vector2 bottomRight = gridPoints[column + 1, row];
                Vector2 topLeft = gridPoints[column, row + 1];
                Vector2 topRight = gridPoints[column + 1, row + 1];

                Vector2 uvBottomLeft = uvPoints[column, row];
                Vector2 uvBottomRight = uvPoints[column + 1, row];
                Vector2 uvTopLeft = uvPoints[column, row + 1];
                Vector2 uvTopRight = uvPoints[column + 1, row + 1];

                bool splitRight = Random.value > SplitProbabilityThreshold;

                Vector2[][] triangleVertices = new Vector2[TriangleHalves][];
                Vector2[][] triangleUvs = new Vector2[TriangleHalves][];

                if (splitRight)
                {
                    triangleVertices[IntZero] = new Vector2[] { bottomLeft, bottomRight, topLeft };
                    triangleUvs[IntZero] = new Vector2[] { uvBottomLeft, uvBottomRight, uvTopLeft };
                    triangleVertices[1] = new Vector2[] { bottomRight, topRight, topLeft };
                    triangleUvs[1] = new Vector2[] { uvBottomRight, uvTopRight, uvTopLeft };
                }
                else
                {
                    triangleVertices[IntZero] = new Vector2[] { bottomLeft, topRight, topLeft };
                    triangleUvs[IntZero] = new Vector2[] { uvBottomLeft, uvTopRight, uvTopLeft };
                    triangleVertices[1] = new Vector2[] { bottomLeft, bottomRight, topRight };
                    triangleUvs[1] = new Vector2[] { uvBottomLeft, uvBottomRight, uvTopRight };
                }

                // 砕かれた各セル要素の個別の半分を組み立てます
                for (int index = IntZero; index < TriangleHalves; index++)
                {
                    Vector2 centroid = (triangleVertices[index][0] + triangleVertices[index][1] + triangleVertices[index][2]) / TriangleVerticesCount;

                    GameObject shardObject = new GameObject("ShatterShard", typeof(RectTransform), typeof(TriangleImage));
                    shardObject.transform.SetParent(shatterContainer.transform, false);

                    RectTransform shardRect = shardObject.GetComponent<RectTransform>();
                    shardRect.anchorMin = Vector2.zero;
                    shardRect.anchorMax = Vector2.zero;
                    shardRect.pivot = new Vector2(CircleAlphaOffset, CircleAlphaOffset);
                    shardRect.anchoredPosition = centroid;
                    shardRect.sizeDelta = new Vector2(screenWidth, screenHeight);

                    TriangleImage graphic = shardObject.GetComponent<TriangleImage>();
                    graphic.texture = screenshotTexture;
                    graphic.raycastTarget = false;
                    
                    for (int vertexIndex = IntZero; vertexIndex < TriangleVerticesInt; vertexIndex++)
                    {
                        graphic.CustomVertices[vertexIndex] = triangleVertices[index][vertexIndex] - centroid;
                        graphic.CustomUvs[vertexIndex] = triangleUvs[index][vertexIndex];
                    }
                    graphic.SetAllDirty();

                    shardRect.localScale = Vector3.one;

                    // 画面のひび割れがある場合は、それに基づいて主要な衝撃領域を特定します
                    Vector2 closestCrack = screenCenter;
                    float minimumDistance = float.MaxValue;

                    if (ScreenCrackManager.Instance != null && ScreenCrackManager.Instance.CrackPoints.Count > IntZero)
                    {
                        foreach (Vector2 crackPoint in ScreenCrackManager.Instance.CrackPoints)
                        {
                            Vector2 crackScreenPos = crackPoint + screenCenter;
                            float distance = Vector2.Distance(centroid, crackScreenPos);
                            if (distance < minimumDistance)
                            {
                                minimumDistance = distance;
                                closestCrack = crackScreenPos;
                            }
                        }
                    }
                    else
                    {
                        minimumDistance = Vector2.Distance(centroid, screenCenter);
                    }

                    // 破壊の震源地から発散する力のベクトルを公式化します
                    Vector2 direction = (centroid - closestCrack).normalized;
                    if (direction == Vector2.zero) direction = UnityEngine.Random.insideUnitCircle.normalized;
                    
                    float force = Mathf.Clamp(FloatOne - (minimumDistance / (screenWidth * ForceDistanceMultiplier)), ForceMinClamp, ForceMaxClamp) * UnityEngine.Random.Range(MinExplosionForce, MaxExplosionForce);
                    
                    Vector2 initialVelocity = direction * force;
                    initialVelocity.y += UnityEngine.Random.Range(MinUpwardBounce, MaxUpwardBounce);

                    Vector3 angularVelocity3D = new Vector3(
                        UnityEngine.Random.Range(MinAngularVel, MaxAngularVel),
                        UnityEngine.Random.Range(MinAngularVel, MaxAngularVel),
                        UnityEngine.Random.Range(MinAngularVelZ, MaxAngularVelZ)
                    );

                    shards.Add(new ShatterShard
                    {
                        RectTransform = shardRect,
                        TriangleImage = graphic,
                        Velocity = initialVelocity,
                        AngularVelocity3D = angularVelocity3D,
                        NearestCrack = closestCrack,
                        DistToCrack = minimumDistance
                    });
                }
            }
        }

        float crackElapsed = FloatZero;

        // 完全な崩壊に先立って、張力によるひび割れを徐々に表示します
        while (crackElapsed < ShatterCrackDuration)
        {
            crackElapsed += Time.deltaTime;
            float progress = crackElapsed / ShatterCrackDuration;
            
            float baseCrackChance = Mathf.Pow(progress, CrackChancePower) * BaseCrackChanceMultiplier;

            for (int index = IntZero; index < shards.Count; index++)
            {
                if (shards[index].RectTransform.localScale.x > CrackScaleThreshold)
                {
                    float distFactor = Mathf.Clamp01(FloatOne - (shards[index].DistToCrack / (screenWidth * CrackDistDivisor)));
                    float crackChance = baseCrackChance + (distFactor * progress * CrackProgressMultiplier);

                    if (UnityEngine.Random.value < crackChance)
                    {
                        shards[index].RectTransform.localScale = new Vector3(CrackedScaleValue, CrackedScaleValue, FloatOne);
                    }
                }
            }
            yield return null;
        }

        // すべての破片に小さなオフセットを確保することで、構造の脆弱性を最終決定します
        for (int index = IntZero; index < shards.Count; index++)
        {
            shards[index].RectTransform.localScale = new Vector3(CrackedScaleValue, CrackedScaleValue, FloatOne);
        }

        // 物理演算が関与する直前の短いドラマチックな一時停止
        float freezeTimer = ShatterFreezeDuration;
        while (freezeTimer > FloatZero)
        {
            freezeTimer -= Time.deltaTime;
            yield return null;
        }

        if (flashContainer != null)
        {
            Destroy(flashContainer);
        }

        // ひび割れの視覚効果のために適用された一時的な縮小を元に戻します
        for (int index = IntZero; index < shards.Count; index++)
        {
            if (shards[index].RectTransform != null)
            {
                shards[index].RectTransform.localScale = Vector3.one;
            }
        }

        // 落下する破片の下でバックエンドのロード操作を開始します
        SceneManager.LoadScene(sceneName);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(sceneName);
        }

        yield return null;
        yield return null;

        float elapsedTime = FloatZero;

        // 破片の位置と向きを時間の経過とともに直接調整する疑似物理エンジンのプロパティを適用します
        while (elapsedTime < FallDuration)
        {
            float timeMultiplier = (elapsedTime < SlowMoDuration) 
                ? SlowMoTimeScale 
                : Mathf.Lerp(SlowMoTimeScale, FastDropTimeScale, (elapsedTime - SlowMoDuration) / (FallDuration - SlowMoDuration));
            
            float deltaTime = Time.deltaTime * timeMultiplier;
            float progress = elapsedTime / FallDuration;
            
            for (int index = IntZero; index < shards.Count; index++)
            {
                if (shards[index].RectTransform != null)
                {
                    // 一定の重力による空間的な移動を操作します
                    shards[index].RectTransform.anchoredPosition += shards[index].Velocity * deltaTime;
                    shards[index].Velocity = new Vector2(shards[index].Velocity.x, shards[index].Velocity.y - GravityShatter * deltaTime);
                    
                    // ローカル回転軸をねじります
                    shards[index].RectTransform.Rotate(shards[index].AngularVelocity3D * deltaTime);

                    // 鏡面反射を模倣した表面の相互作用を再構築します 
                    Color glassBaseColor = new Color(GlassBaseColorR, GlassBaseColorG, GlassBaseColorB, GlassBaseColorA);
                    
                    Vector3 euler = shards[index].RectTransform.localEulerAngles;
                    float specularX = Mathf.Abs(Mathf.Sin(euler.x * Mathf.Deg2Rad));
                    float specularY = Mathf.Abs(Mathf.Cos(euler.y * Mathf.Deg2Rad));
                    float specular = specularX * specularY;
                    
                    specular = Mathf.Pow(specular, SpecularPower);

                    Color finalColor = Color.Lerp(glassBaseColor, Color.white, specular);
                    finalColor.a = finalColor.a * (FloatOne - progress);
                    shards[index].TriangleImage.color = finalColor;
                }
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 破砕の視覚化フレームワークを表す割り当てられたメモリをクリーンアップします
        Destroy(shatterContainer);
        Destroy(screenshotTexture);

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.blocksRaycasts = false;
        }
        isTransitioning = false;
    }
}

/// <summary>
/// 単一のUI三角形をレンダリングするように設計されたカスタムRawImageコンポーネント。
/// </summary>
public class TriangleImage : UnityEngine.UI.RawImage
{
    private const int TriangleVertexCount = 3;
    private const int VertexIndex0 = 0;
    private const int VertexIndex1 = 1;
    private const int VertexIndex2 = 2;

    /// <summary>
    /// 三角形のカスタム頂点位置を取得または設定します。
    /// </summary>
    public Vector2[] CustomVertices { get; set; } = new Vector2[TriangleVertexCount];

    /// <summary>
    /// 三角形のカスタムUV座標を取得または設定します。
    /// </summary>
    public Vector2[] CustomUvs { get; set; } = new Vector2[TriangleVertexCount];

    /// <summary>
    /// 単一のカスタム三角形でメッシュレイアウトに入力します。
    /// </summary>
    /// <param name="vertexHelper">メッシュの構築に使用されるVertexHelper。</param>
    protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vertexHelper)
    {
        vertexHelper.Clear();
        UIVertex uiVertex = UIVertex.simpleVert;
        uiVertex.color = this.color;

        for (int vertexIndex = VertexIndex0; vertexIndex < TriangleVertexCount; vertexIndex++)
        {
            uiVertex.position = CustomVertices[vertexIndex];
            uiVertex.uv0 = CustomUvs[vertexIndex];
            vertexHelper.AddVert(uiVertex);
        }

        vertexHelper.AddTriangle(VertexIndex0, VertexIndex2, VertexIndex1);
        vertexHelper.AddTriangle(VertexIndex0, VertexIndex1, VertexIndex2);
    }
}
