using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// スポーンされる的（ターゲット）個別の動き、生存時間管理、アニメーション、タップ判定、およびエフェクト連携を行うクラス
/// </summary>
public class TapTarget : MonoBehaviour, IPointerDownHandler
{
    // --- 定数 ---
    private const string InnerRingObjectName = "InnerRing";
    private const string CenterDotObjectName = "CenterDot";
    private const string DustParticleObjectName = "DustParticle";
    private const string PlusSignText = "+";
    private const string PlusTwoSecondsText = "+2s";

    private const int DefaultScoreValue = 100;
    private const float DefaultLifetimeValue = 2f;
    private const float InitialAliveTimeValue = 0f;
    private const float InvalidCustomLifetime = -1f;

    private const int GoldScoreValue = 300;
    private const float GoldLifetimeMultiplier = 0.5f;
    private const float GoldLifetimeDefaultValue = 1.0f;
    private const float GoldScaleSize = 0.7f;
    private const float GoldColorRed = 1f;
    private const float GoldColorGreen = 0.85f;
    private const float GoldColorBlue = 0f;

    private const int BombScoreValue = -200;
    private const float BombLifetimeMultiplier = 1.25f;
    private const float BombLifetimeDefaultValue = 2.5f;
    private const float BombScaleSize = 1.0f;
    private const float BombOuterColorRed = 0.4f;
    private const float BombOuterColorGreen = 0.1f;
    private const float BombOuterColorBlue = 0.6f;
    private const float BombInnerColorGray = 0.15f;
    private const float BombCenterColorRed = 0.8f;
    private const float BombCenterColorGreen = 0f;
    private const float BombCenterColorBlue = 0.1f;

    private const int TimeScoreValue = 50;
    private const float TimeLifetimeMultiplier = 0.75f;
    private const float TimeLifetimeDefaultValue = 1.5f;
    private const float TimeScaleSize = 0.85f;
    private const float TimeColorRed = 0f;
    private const float TimeColorGreen = 0.7f;
    private const float TimeColorBlue = 1f;

    private const int NormalScoreValue = 100;
    private const float NormalLifetimeDefaultValue = 2.0f;
    private const float NormalScaleSize = 1.0f;
    private const float NormalColorRed = 1f;
    private const float NormalColorGreen = 0.2f;
    private const float NormalColorBlue = 0.2f;

    private const float MoveSpeedMinimum = 150f;
    private const float MoveSpeedMaximum = 300f;

    private const float SpawnAnimationDurationValue = 0.45f;
    private const float SpawnPhaseOneThreshold = 0.15f;
    private const float SpawnPhaseTwoThreshold = 0.30f;
    
    private const float ScaleMinimum = 0f;
    private const float SpawnPhaseOneScaleXValue = 1.3f;
    private const float SpawnPhaseOneScaleYValue = 0.7f;
    private const float SpawnPhaseTwoScaleXValue = 0.9f;
    private const float SpawnPhaseTwoScaleYValue = 1.2f;
    private const float ScaleNormal = 1.0f;

    private const float WarningRemainingTimeThreshold = 1.0f;
    private const float HeartbeatTimeMultiplier = 2.5f;
    private const float HeartbeatModuloValue = 1f;
    private const float HeartbeatPowerValue = 4f;
    private const float HeartbeatScaleBaseValue = 1f;
    private const float HeartbeatScaleMultiplierValue = 0.25f;

    private const float IdleRespirationSpeedValue = 5.0f;
    private const float IdleRespirationAmplitudeValue = 0.08f;

    private const float BlinkPowerValue = 3f;
    private const float BlinkColorLerpValue = 0.8f;
    private const float BlinkAlphaMultiplier = 0.3f;

    private const float HalfSizeDivisor = 2f;
    private const float TimeAdditionValue = 2.0f;

    private const float BombShakeDurationValue = 0.3f;
    private const float BombShakeMagnitudeValue = 15f;

    private const float BurstAnimationDuration = 0.12f;
    private const float BurstScaleXMultiplierValue = 1.5f;
    private const float BurstScaleYMultiplierValue = 0.4f;

    private const float GrayColorComponentValue = 0.3f;
    private const int DustParticleCountValue = 45;
    private const float DefaultRadiusValue = 50f;

    private const float DustGrayMinimum = 0.2f;
    private const float DustGrayMaximum = 0.5f;
    private const float DustRadiusMinimumMultiplier = 0.2f;
    private const float DustRadiusMaximumMultiplier = 0.9f;
    private const float DustSizeMinimum = 4f;
    private const float DustSizeMaximum = 10f;
    private const float AngleMinimum = 0f;
    private const float AngleMaximum = 360f;
    private const float DustSpeedMinimum = 20f;
    private const float DustSpeedMaximum = 120f;
    private const float DustVelocityXMultiplier = 0.5f;
    private const float DustVelocityYMultiplier = 0.5f;

    private const float VanishAnimationDuration = 0.8f;
    private const float BodySquashAnimationDuration = 0.2f;
    private const float BodySquashScaleXEndValue = 0.8f;
    private const float BodySquashScaleYEndValue = 0.2f;

    private const float GravityAccelerationValue = 700f;
    private const float AirResistanceBaseValue = 1f;
    private const float AirResistanceMultiplierValue = 3f;
    private const float SwaySpeedValue = 6f;
    private const float SwayMagnitudeValue = 40f;
    private const float DustRotationSpeedValue = 180f;

    private const float AlphaMaximum = 1f;
    private const float AlphaMinimum = 0f;
    
    private const float ValueZero = 0f;
    private const float ValueOne = 1f;
    private const float MathPiMultiplier = 2f;

    private ScoreManager scoreManager;
    private TimeManager timeManager;
    private GameDirector gameDirector;
    private TargetType type;

    private int scorePoints = DefaultScoreValue;
    private float lifetime = DefaultLifetimeValue;
    private float aliveTime = InitialAliveTimeValue;
    private bool isTapped = false;

    private bool isMoving = false;
    private float moveSpeed = ValueZero;
    private Vector3 moveDirection;

    private Vector3 baseScale = Vector3.one;

    private Image outerImage;
    private Image innerImage;
    private Image centerImage;

    // --- 案1追加：オリジナルカラー保持用 ---
    private Color originalOuterColor;
    private Color originalInnerColor;
    private Color originalCenterColor;

    /// <summary>
    /// 的の種類、動きの有無、生存時間などの設定を受け取り、個別パラメータを設定して初期化します。
    /// </summary>
    /// <param name="scoreManagerReference">スコア管理の参照</param>
    /// <param name="timeManagerReference">時間管理の参照</param>
    /// <param name="targetType">的の種類</param>
    /// <param name="isMovingTarget">動くかどうか</param>
    /// <param name="customLifetime">カスタムの生存時間（未設定時はデフォルト）</param>
    public void Initialize(ScoreManager scoreManagerReference, TimeManager timeManagerReference, TargetType targetType, bool isMovingTarget, float customLifetime = InvalidCustomLifetime)
    {
        // 意図：依存関係と初期パラメータを設定する
        scoreManager = scoreManagerReference;
        timeManager = timeManagerReference;
        type = targetType;
        isMoving = isMovingTarget;

        gameDirector = FindAnyObjectByType<GameDirector>();

        CacheImages();
        ConfigureTarget(customLifetime);

        Button buttonComponent = GetComponent<Button>();
        if (buttonComponent != null)
        {
            buttonComponent.onClick.AddListener(OnTap);
        }
    }

    /// <summary>
    /// レンダリング用の子階層Imageコンポーネントをキャッシュします
    /// </summary>
    private void CacheImages()
    {
        // 意図：子オブジェクトのImageコンポーネントを事前に取得してキャッシュする
        outerImage = GetComponent<Image>();

        Transform innerTransform = transform.Find(InnerRingObjectName);
        if (innerTransform != null)
        {
            innerImage = innerTransform.GetComponent<Image>();
        }

        Transform centerTransform = transform.Find(CenterDotObjectName);
        if (centerTransform != null)
        {
            centerImage = centerTransform.GetComponent<Image>();
        }
    }

    /// <summary>
    /// 的の種類（通常、金、ボム、時計）に応じてスコア、スケール、生存時間、配色をセットアップします
    /// </summary>
    /// <param name="customLifetime">カスタム設定された生存時間</param>
    private void ConfigureTarget(float customLifetime)
    {
        // 意図：種類ごとのパラメータ（スコア、寿命、色、スケール）を割り当てる
        switch (type)
        {
            case TargetType.Gold:
                scorePoints = GoldScoreValue;
                lifetime = (customLifetime > ValueZero) ? customLifetime * GoldLifetimeMultiplier : GoldLifetimeDefaultValue;
                baseScale = new Vector3(GoldScaleSize, GoldScaleSize, ValueOne);
                if (outerImage != null)
                {
                    outerImage.color = new Color(GoldColorRed, GoldColorGreen, GoldColorBlue, AlphaMaximum);
                }
                if (innerImage != null)
                {
                    innerImage.color = Color.white;
                }
                if (centerImage != null)
                {
                    centerImage.color = new Color(GoldColorRed, GoldColorGreen, GoldColorBlue, AlphaMaximum);
                }
                break;

            case TargetType.Bomb:
                scorePoints = BombScoreValue;
                lifetime = (customLifetime > ValueZero) ? customLifetime * BombLifetimeMultiplier : BombLifetimeDefaultValue;
                baseScale = new Vector3(BombScaleSize, BombScaleSize, ValueOne);
                if (outerImage != null)
                {
                    outerImage.color = new Color(BombOuterColorRed, BombOuterColorGreen, BombOuterColorBlue, AlphaMaximum);
                }
                if (innerImage != null)
                {
                    innerImage.color = new Color(BombInnerColorGray, BombInnerColorGray, BombInnerColorGray, AlphaMaximum);
                }
                if (centerImage != null)
                {
                    centerImage.color = new Color(BombCenterColorRed, BombCenterColorGreen, BombCenterColorBlue, AlphaMaximum);
                }
                break;

            case TargetType.Time:
                scorePoints = TimeScoreValue;
                lifetime = (customLifetime > ValueZero) ? customLifetime * TimeLifetimeMultiplier : TimeLifetimeDefaultValue;
                baseScale = new Vector3(TimeScaleSize, TimeScaleSize, ValueOne);
                if (outerImage != null)
                {
                    outerImage.color = new Color(TimeColorRed, TimeColorGreen, TimeColorBlue, AlphaMaximum);
                }
                if (innerImage != null)
                {
                    innerImage.color = Color.white;
                }
                if (centerImage != null)
                {
                    centerImage.color = new Color(TimeColorRed, TimeColorGreen, TimeColorBlue, AlphaMaximum);
                }
                break;

            case TargetType.Normal:
            default:
                scorePoints = NormalScoreValue;
                lifetime = (customLifetime > ValueZero) ? customLifetime : NormalLifetimeDefaultValue;
                baseScale = new Vector3(NormalScaleSize, NormalScaleSize, ValueOne);
                if (outerImage != null)
                {
                    outerImage.color = new Color(NormalColorRed, NormalColorGreen, NormalColorBlue, AlphaMaximum);
                }
                if (innerImage != null)
                {
                    innerImage.color = Color.white;
                }
                if (centerImage != null)
                {
                    centerImage.color = new Color(NormalColorRed, NormalColorGreen, NormalColorBlue, AlphaMaximum);
                }
                break;
        }

        // --- 案1追加：オリジナルカラーの保存 ---
        // 意図：警告演出などで色を変更した後、元の色に戻せるように初期色を保存しておく
        if (outerImage != null)
        {
            originalOuterColor = outerImage.color;
        }
        if (innerImage != null)
        {
            originalInnerColor = innerImage.color;
        }
        if (centerImage != null)
        {
            originalCenterColor = centerImage.color;
        }

        // スポーン時はスケール0にして、出現アニメーションで大きくする
        transform.localScale = Vector3.zero;

        if (isMoving)
        {
            // 意図：ランダムな移動速度と方向を決定する
            moveSpeed = Random.Range(MoveSpeedMinimum, MoveSpeedMaximum);
            moveDirection = Random.insideUnitCircle.normalized;
        }
    }

    /// <summary>
    /// 毎フレームの更新処理（時間経過、アニメーション、移動）
    /// </summary>
    private void Update()
    {
        // 意図：タップされて消滅演出中の場合は処理をスキップする
        if (isTapped)
        {
            return;
        }

        // カウントダウン中やポーズメニュー中は的の生存時間進行と動きを一時停止
        if (gameDirector == null || gameDirector.CurrentState != GameState.Playing)
        {
            return;
        }

        aliveTime += Time.deltaTime;

        // 意図：生存時間を超えた場合は自然消滅（タイムアウト）の処理へ移行する
        if (aliveTime >= lifetime && !isTapped)
        {
            isTapped = true; // 重複処理を防ぐ
            if (scoreManager != null)
            {
                scoreManager.OnTargetExpired(type);
            }
            StartCoroutine(ExpireAndVanishRoutine());
            return;
        }

        UpdateSpawnAnimation();
        UpdateIdleSquashAndStretch();
        UpdateWarningBlinks();

        if (isMoving)
        {
            UpdateMovement();
        }
    }

    /// <summary>
    /// 出現時のスプリング風ポップアップアニメーション演出（スライム風バウンス変形）
    /// </summary>
    private void UpdateSpawnAnimation()
    {
        // 意図：一定時間を過ぎたら出現アニメーションは終了とする
        if (aliveTime >= SpawnAnimationDurationValue)
        {
            return;
        }

        // 0.45秒間でビヨーンと伸縮するバウンス変形
        if (aliveTime < SpawnPhaseOneThreshold)
        {
            // 意図：縦に潰れて横に大きく広がる
            float timeProgress = aliveTime / SpawnPhaseOneThreshold;
            float scaleXValue = Mathf.Lerp(ScaleMinimum, SpawnPhaseOneScaleXValue, timeProgress);
            float scaleYValue = Mathf.Lerp(ScaleMinimum, SpawnPhaseOneScaleYValue, timeProgress);
            transform.localScale = new Vector3(baseScale.x * scaleXValue, baseScale.y * scaleYValue, baseScale.z);
        }
        else if (aliveTime < SpawnPhaseTwoThreshold)
        {
            // 意図：縦に伸びて横に縮む
            float timeProgress = (aliveTime - SpawnPhaseOneThreshold) / SpawnPhaseOneThreshold;
            float scaleXValue = Mathf.Lerp(SpawnPhaseOneScaleXValue, SpawnPhaseTwoScaleXValue, timeProgress);
            float scaleYValue = Mathf.Lerp(SpawnPhaseOneScaleYValue, SpawnPhaseTwoScaleYValue, timeProgress);
            transform.localScale = new Vector3(baseScale.x * scaleXValue, baseScale.y * scaleYValue, baseScale.z);
        }
        else // SpawnPhaseTwoThreshold から SpawnAnimationDurationValue まで
        {
            // 意図：本来のスケールに落ち着く
            float timeProgress = (aliveTime - SpawnPhaseTwoThreshold) / SpawnPhaseOneThreshold;
            float scaleXValue = Mathf.Lerp(SpawnPhaseTwoScaleXValue, ScaleNormal, timeProgress);
            float scaleYValue = Mathf.Lerp(SpawnPhaseTwoScaleYValue, ScaleNormal, timeProgress);
            transform.localScale = new Vector3(baseScale.x * scaleXValue, baseScale.y * scaleYValue, baseScale.z);
        }
    }

    /// <summary>
    /// アイドリング（待機中）の呼吸のような滑らかな Squash & Stretch 伸縮
    /// </summary>
    private void UpdateIdleSquashAndStretch()
    {
        // 意図：出現アニメーション中はアイドリングアニメーションをスキップする
        if (aliveTime < SpawnAnimationDurationValue)
        {
            return;
        }

        float remainingTimeValue = lifetime - aliveTime;
        
        // --- 案1追加：寿命が短い時のドクン、ドクンという鼓動（ハートビート） ---
        if (remainingTimeValue < WarningRemainingTimeThreshold && type != TargetType.Bomb)
        {
            // 意図：心拍のような鋭いパルス（剰余とPowを使って鋭く立ち上がる波形を作る）
            float beatProgressValue = (Time.time * HeartbeatTimeMultiplier) % HeartbeatModuloValue;
            float heartbeatValue = Mathf.Pow(ValueOne - beatProgressValue, HeartbeatPowerValue); // 1から0へ急激に減衰
            
            float scaleBaseValue = HeartbeatScaleBaseValue + heartbeatValue * HeartbeatScaleMultiplierValue; // 最大25%大きく
            transform.localScale = new Vector3(baseScale.x * scaleBaseValue, baseScale.y * scaleBaseValue, baseScale.z);
        }
        else
        {
            // 意図：通常のゆったりとした呼吸（アイドリング）
            float offsetValue = Mathf.Sin((aliveTime - SpawnAnimationDurationValue) * IdleRespirationSpeedValue);
            float scaleXValue = ValueOne + offsetValue * IdleRespirationAmplitudeValue;
            float scaleYValue = ValueOne - offsetValue * IdleRespirationAmplitudeValue;
            transform.localScale = new Vector3(baseScale.x * scaleXValue, baseScale.y * scaleYValue, baseScale.z);
        }
    }

    /// <summary>
    /// 生存時間が残り1秒を切った際、不透明度を往復させて明滅させる警告演出（ボムは除く）
    /// </summary>
    private void UpdateWarningBlinks()
    {
        float remainingTimeValue = lifetime - aliveTime;
        if (remainingTimeValue < WarningRemainingTimeThreshold && type != TargetType.Bomb)
        {
            // --- 案1追加：赤く激しく点滅して焦燥感を煽る ---
            // 意図：心拍と同じテンポで赤色を点滅させる
            float beatProgressValue = (Time.time * HeartbeatTimeMultiplier) % HeartbeatModuloValue;
            float heartbeatValue = Mathf.Pow(ValueOne - beatProgressValue, BlinkPowerValue);
            
            if (outerImage != null)
            {
                outerImage.color = Color.Lerp(originalOuterColor, Color.red, heartbeatValue * BlinkColorLerpValue);
            }
            if (innerImage != null)
            {
                innerImage.color = Color.Lerp(originalInnerColor, Color.red, heartbeatValue * BlinkColorLerpValue);
            }
            if (centerImage != null)
            {
                centerImage.color = Color.Lerp(originalCenterColor, Color.red, heartbeatValue * BlinkColorLerpValue);
            }
            
            // 意図：全体の不透明度も少し揺らす
            SetImagesAlpha(ValueOne - (heartbeatValue * BlinkAlphaMultiplier));
        }
    }

    /// <summary>
    /// 的を構成するImageすべてのアルファ値を変更します
    /// </summary>
    /// <param name="alphaValue">設定するアルファ値</param>
    private void SetImagesAlpha(float alphaValue)
    {
        // 意図：各構成要素のImageコンポーネントの透明度を一括で適用する
        if (outerImage != null)
        {
            Color colorValue = outerImage.color;
            colorValue.a = alphaValue;
            outerImage.color = colorValue;
        }
        if (innerImage != null)
        {
            Color colorValue = innerImage.color;
            colorValue.a = alphaValue;
            innerImage.color = colorValue;
        }
        if (centerImage != null)
        {
            Color colorValue = centerImage.color;
            colorValue.a = alphaValue;
            centerImage.color = colorValue;
        }
    }

    /// <summary>
    /// 的をランダム移動させ、生成エリア（SpawnArea）の境界線で弾性衝突（バウンド反射）させます
    /// </summary>
    private void UpdateMovement()
    {
        // 意図：現在設定されている方向へ移動させる
        transform.localPosition += moveDirection * moveSpeed * Time.deltaTime;

        RectTransform parentRectTransform = transform.parent as RectTransform;
        if (parentRectTransform != null)
        {
            // 意図：親領域の境界線でバウンドするように位置と移動方向を補正する
            RectTransform myRectTransform = transform as RectTransform;
            float halfWidthValue = myRectTransform.rect.width * transform.localScale.x / HalfSizeDivisor;
            float halfHeightValue = myRectTransform.rect.height * transform.localScale.y / HalfSizeDivisor;

            float minimumXValue = -parentRectTransform.rect.width / HalfSizeDivisor + halfWidthValue;
            float maximumXValue = parentRectTransform.rect.width / HalfSizeDivisor - halfWidthValue;
            float minimumYValue = -parentRectTransform.rect.height / HalfSizeDivisor + halfHeightValue;
            float maximumYValue = parentRectTransform.rect.height / HalfSizeDivisor - halfHeightValue;

            Vector3 localPositionVector = transform.localPosition;

            if (localPositionVector.x < minimumXValue)
            {
                localPositionVector.x = minimumXValue;
                moveDirection.x = Mathf.Abs(moveDirection.x);
            }
            else if (localPositionVector.x > maximumXValue)
            {
                localPositionVector.x = maximumXValue;
                moveDirection.x = -Mathf.Abs(moveDirection.x);
            }

            if (localPositionVector.y < minimumYValue)
            {
                localPositionVector.y = minimumYValue;
                moveDirection.y = Mathf.Abs(moveDirection.y);
            }
            else if (localPositionVector.y > maximumYValue)
            {
                localPositionVector.y = maximumYValue;
                moveDirection.y = -Mathf.Abs(moveDirection.y);
            }

            transform.localPosition = localPositionVector;
        }
    }

    /// <summary>
    /// Unity EventSystemコールバック: プレイヤーの指（またはマウス）が触れた瞬間に呼ばれます。
    /// ButtonコンポーネントのonClickは「離した瞬間」に判定されるため、移動する的では抜けが発生しやすいですが、これなら一瞬で反応します。
    /// </summary>
    /// <param name="eventData">ポインターイベントのデータ</param>
    public void OnPointerDown(PointerEventData eventData)
    {
        // 意図：ポインターが押された瞬間にタップ処理を呼び出す
        OnTap();
    }

    /// <summary>
    /// プレイヤーにタップされた時の処理を実行します（多重タップ防止・消滅演出の開始）
    /// </summary>
    private void OnTap()
    {
        // 意図：多重タップを防ぐためのチェック
        if (isTapped)
        {
            return;
        }
        isTapped = true;

        Button buttonComponent = GetComponent<Button>();
        if (buttonComponent != null)
        {
            // 多重タップとDisabled Colorによる色の上書きを防ぐため、ボタンコンポーネントを即座に破棄します
            Destroy(buttonComponent);
        }

        Collider2D colliderComponent = GetComponent<Collider2D>();
        if (colliderComponent != null)
        {
            // タップ直後のパーティクルが自分自身のコライダと衝突して一方向に押し出されるのを防ぐため、即座にコライダを破棄します
            Destroy(colliderComponent);
        }

        // 消滅演出中に背後の的へのタップを吸い込んでしまう現象（無反応バグ）を防ぐため、RaycastTargetを無効化します
        if (outerImage != null)
        {
            outerImage.raycastTarget = false;
        }
        if (innerImage != null)
        {
            innerImage.raycastTarget = false;
        }
        if (centerImage != null)
        {
            centerImage.raycastTarget = false;
        }

        if (scoreManager != null)
        {
            // 意図：スコアを加算する
            Vector2 screenPositionVector = RectTransformUtility.WorldToScreenPoint(null, transform.position);
            scoreManager.AddScore(scorePoints, screenPositionVector);
        }

        // 意図：時間的の場合は制限時間を加算する
        if (type == TargetType.Time && timeManager != null)
        {
            timeManager.AddTime(TimeAdditionValue);
        }

        // 意図：効果音を再生する
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySe(type);
        }

        // 意図：ボムを誤爆した際は画面シェイクを実行する
        if (type == TargetType.Bomb && ScreenShaker.Instance != null)
        {
            ScreenShaker.Instance.TriggerShake(BombShakeDurationValue, BombShakeMagnitudeValue);
        }

        SpawnFeedbackEffect();
        StartCoroutine(SquashAndBurstRoutine());
    }

    /// <summary>
    /// タップされた瞬間に横に潰れるバーストアニメーションを実行してからオブジェクトを破棄します
    /// </summary>
    /// <returns>コルーチンのIEnumerator</returns>
    private IEnumerator SquashAndBurstRoutine()
    {
        // 意図：消滅時の潰れるアニメーションを適用する
        float elapsedTimeValue = ValueZero;

        Vector3 startScaleVector = transform.localScale;
        // 横にグッと潰れて縦が極端に縮むターゲットスケール
        Vector3 targetScaleVector = new Vector3(baseScale.x * BurstScaleXMultiplierValue, baseScale.y * BurstScaleYMultiplierValue, baseScale.z);

        while (elapsedTimeValue < BurstAnimationDuration)
        {
            elapsedTimeValue += Time.deltaTime;
            float timeProgress = elapsedTimeValue / BurstAnimationDuration;
            transform.localScale = Vector3.Lerp(startScaleVector, targetScaleVector, timeProgress);
            
            // アルファ値（透明度）も急激に減少させて消滅を表現
            SetImagesAlpha(Mathf.Lerp(AlphaMaximum, AlphaMinimum, timeProgress));
            yield return null;
        }

        Destroy(gameObject);
    }

    /// <summary>
    /// 的が時間切れで自然消滅する際の、灰色化（石化）とサラサラと塵になって崩れるアニメーションを実行してから破棄します
    /// </summary>
    /// <returns>コルーチンのIEnumerator</returns>
    private IEnumerator ExpireAndVanishRoutine()
    {
        // 意図：1. 移動を完全に停止する
        isMoving = false;

        // 意図：2. 一瞬で灰色化（石化）する
        Color grayColorValue = new Color(GrayColorComponentValue, GrayColorComponentValue, GrayColorComponentValue, AlphaMaximum);
        if (outerImage != null)
        {
            outerImage.color = grayColorValue;
        }
        if (innerImage != null)
        {
            innerImage.color = grayColorValue;
        }
        if (centerImage != null)
        {
            centerImage.color = grayColorValue;
        }

        // 意図：3. 塵（グレーの細かなパーティクル）を大量に生成して「サラサラ感」を出す
        List<RectTransform> dustTransformList = new List<RectTransform>();
        List<Vector2> particleVelocities = new List<Vector2>();
        List<float> particleSwayOffsets = new List<float>();

        RectTransform myRectTransform = transform as RectTransform;
        float radiusValue = (myRectTransform != null) ? myRectTransform.rect.width / HalfSizeDivisor : DefaultRadiusValue;
        Vector2 centerPositionVector = (myRectTransform != null) ? myRectTransform.anchoredPosition : Vector2.zero;

        // 意図：親キャンバスにパーティクルを追加してUI上のローカル座標系で管理する
        for (int i = 0; i < DustParticleCountValue; i++)
        {
            GameObject dustGameObject = new GameObject(DustParticleObjectName);
            dustGameObject.transform.SetParent(transform.parent, false);

            RectTransform dustRectTransform = dustGameObject.AddComponent<RectTransform>();
            Image dustImageComponent = dustGameObject.AddComponent<Image>();
            dustImageComponent.raycastTarget = false;
            
            // さまざまな灰色のトーン（明るいグレー〜暗いグレー）
            float grayToneValue = Random.Range(DustGrayMinimum, DustGrayMaximum);
            dustImageComponent.color = new Color(grayToneValue, grayToneValue, grayToneValue, AlphaMaximum);

            // ターゲットの円形範囲内にランダム配置（中心寄りに多く）
            Vector2 randomOffsetVector = Random.insideUnitCircle * (radiusValue * Random.Range(DustRadiusMinimumMultiplier, DustRadiusMaximumMultiplier));
            dustRectTransform.anchoredPosition = centerPositionVector + randomOffsetVector;

            // 塵のサイズ（砂のように細かく）
            float sizeValue = Random.Range(DustSizeMinimum, DustSizeMaximum);
            dustRectTransform.sizeDelta = new Vector2(sizeValue, sizeValue);
            dustRectTransform.localRotation = Quaternion.Euler(ValueZero, ValueZero, Random.Range(AngleMinimum, AngleMaximum));

            dustTransformList.Add(dustRectTransform);

            // 初速は外側へ軽く弾け、その後重力で落ちる
            float angleValue = Random.Range(ValueZero, Mathf.PI * MathPiMultiplier);
            float speedValue = Random.Range(DustSpeedMinimum, DustSpeedMaximum);
            Vector2 velocityVector = new Vector2(Mathf.Cos(angleValue) * DustVelocityXMultiplier, Mathf.Sin(angleValue) * DustVelocityYMultiplier) * speedValue;
            particleVelocities.Add(velocityVector);

            // 落下時に左右に揺れる（サラサラと風に舞う）ためのランダムオフセット
            particleSwayOffsets.Add(Random.Range(ValueZero, Mathf.PI * MathPiMultiplier));
        }

        // 意図：4. アニメーション処理を進行させる
        float elapsedTimeValue = ValueZero;
        Vector3 startScaleVector = transform.localScale;

        while (elapsedTimeValue < VanishAnimationDuration)
        {
            elapsedTimeValue += Time.deltaTime;
            float timeProgress = elapsedTimeValue / VanishAnimationDuration;

            // 的本体は最初の設定時間で急激に「縦に潰れながら」フェードアウト（重力で崩壊する表現）
            float bodyTimeProgress = Mathf.Clamp01(elapsedTimeValue / BodySquashAnimationDuration);
            transform.localScale = new Vector3(
                startScaleVector.x * Mathf.Lerp(ValueOne, BodySquashScaleXEndValue, bodyTimeProgress),
                startScaleVector.y * Mathf.Lerp(ValueOne, BodySquashScaleYEndValue, bodyTimeProgress), // 縦にペシャンコになる
                startScaleVector.z
            );
            SetImagesAlpha(Mathf.Lerp(AlphaMaximum, AlphaMinimum, bodyTimeProgress));

            // 塵（パーティクル）の物理挙動
            for (int i = 0; i < dustTransformList.Count; i++)
            {
                if (dustTransformList[i] == null)
                {
                    continue;
                }

                Vector2 velocityVector = particleVelocities[i];
                // 重力による加速（下方向へ強く引かれる）
                velocityVector.y -= GravityAccelerationValue * Time.deltaTime; 
                // 空気抵抗で横方向の勢いを殺す
                velocityVector.x *= (AirResistanceBaseValue - AirResistanceMultiplierValue * Time.deltaTime); 
                particleVelocities[i] = velocityVector;

                // 左右への微細な揺れ（灰のように舞う）
                float swayValue = Mathf.Sin(Time.time * SwaySpeedValue + particleSwayOffsets[i]) * SwayMagnitudeValue * Time.deltaTime;

                dustTransformList[i].anchoredPosition += (velocityVector + new Vector2(swayValue, ValueZero)) * Time.deltaTime;

                // 塵も時間とともに徐々にフェードアウト
                float dustAlphaValue = AlphaMaximum - timeProgress; // なめらかに消える
                Image dustImageComponent = dustTransformList[i].GetComponent<Image>();
                if (dustImageComponent != null)
                {
                    Color colorValue = dustImageComponent.color;
                    colorValue.a = dustAlphaValue;
                    dustImageComponent.color = colorValue;
                }
                
                // 落下しながら回転
                dustTransformList[i].Rotate(ValueZero, ValueZero, DustRotationSpeedValue * Time.deltaTime);
            }

            yield return null;
        }

        // 意図：残った塵オブジェクトを破棄してクリーンアップする
        for (int i = 0; i < dustTransformList.Count; i++)
        {
            if (dustTransformList[i] != null)
            {
                Destroy(dustTransformList[i].gameObject);
            }
        }

        Destroy(gameObject);
    }

    /// <summary>
    /// タップされた瞬間のビジュアル演出（ポップアップ得点、および波紋エフェクト）を生成します
    /// </summary>
    private void SpawnFeedbackEffect()
    {
        // 意図：得点のフィードバック表示とエフェクトを生成する
        if (FeedbackManager.Instance != null)
        {
            string feedbackTextString = "";
            Color feedbackColorValue = Color.white;

            switch (type)
            {
                case TargetType.Gold:
                    feedbackTextString = PlusSignText + scorePoints;
                    feedbackColorValue = new Color(GoldColorRed, GoldColorGreen, GoldColorBlue);
                    break;
                case TargetType.Bomb:
                    feedbackTextString = scorePoints.ToString();
                    feedbackColorValue = Color.red;
                    break;
                case TargetType.Time:
                    feedbackTextString = PlusTwoSecondsText;
                    feedbackColorValue = new Color(TimeColorRed, TimeColorGreen, TimeColorBlue);
                    break;
                case TargetType.Normal:
                default:
                    feedbackTextString = PlusSignText + scorePoints;
                    feedbackColorValue = Color.green;
                    break;
            }

            FeedbackManager.Instance.SpawnFeedback(transform.position, feedbackTextString, feedbackColorValue);
            FeedbackManager.Instance.SpawnDestroyBurst(transform.position, feedbackColorValue);
        }
    }
}
