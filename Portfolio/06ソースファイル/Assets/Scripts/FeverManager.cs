using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fever モードの状態、持続時間、背景の視覚的フィードバックを管理するクラス
/// </summary>
public class FeverManager : MonoBehaviour
{
    /// <summary>
    /// シングルトンインスタンス
    /// </summary>
    public static FeverManager Instance { get; private set; }

    /// <summary>
    /// Fever モードがアクティブかどうか
    /// </summary>
    public bool IsFeverActive { get; private set; } = false;

    [SerializeField] private Image backgroundImage = default;
    
    private float feverTimer = 0f;
    private const float FeverDuration = 5f;
    private const int FeverComboThreshold = 10;
    private const float PulseSpeedMultiplier = 2f;
    private const float PulseAmplitude = 0.2f;
    private const float ColorLerpFactor = 0.5f;
    private const float ScreenCenterDivisor = 2f;
    private const float FeverTextRed = 1f;
    private const float FeverTextGreen = 0.85f;
    private const float FeverTextBlue = 0f;
    
    private Color originalBackgroundColor;
    private readonly Color feverBackgroundColor = new Color(0.25f, 0.08f, 0.35f, 1f);

    /// <summary>
    /// 初期化処理
    /// </summary>
    private void Awake()
    {
        // 既存のインスタンスが存在しない場合のみ自身を登録
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 開始処理
    /// </summary>
    private void Start()
    {
        // 背景画像の元の色を保持
        if (backgroundImage != null)
        {
            originalBackgroundColor = backgroundImage.color;
        }
    }

    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        // Fever モード実行中の処理
        if (IsFeverActive)
        {
            feverTimer -= Time.deltaTime;
            
            // 背景色を脈動させる視覚的演出
            if (backgroundImage != null)
            {
                float pulse = Mathf.PingPong(Time.time * PulseSpeedMultiplier, PulseAmplitude);
                backgroundImage.color = Color.Lerp(feverBackgroundColor, new Color(feverBackgroundColor.r + pulse, feverBackgroundColor.g, feverBackgroundColor.b + pulse), ColorLerpFactor);
            }

            // タイマーがゼロになったら Fever モード終了
            if (feverTimer <= 0f)
            {
                EndFever();
            }
        }
    }

    /// <summary>
    /// プレイヤーのコンボ数が Fever モード開始のしきい値を満たしているか確認します
    /// </summary>
    public void CheckFever(int currentCombo)
    {
        if (!IsFeverActive && currentCombo >= FeverComboThreshold)
        {
            StartFever();
        }
    }

    /// <summary>
    /// Fever モードを開始します
    /// </summary>
    private void StartFever()
    {
        IsFeverActive = true;
        feverTimer = FeverDuration;
        
        // Fever 開始をテキストで表示
        if (FeedbackManager.Instance != null)
        {
            Vector3 centerPosition = new Vector3(Screen.width / ScreenCenterDivisor, Screen.height / ScreenCenterDivisor, 0f);
            FeedbackManager.Instance.SpawnFeedback(centerPosition, "FEVER TIME!!!", new Color(FeverTextRed, FeverTextGreen, FeverTextBlue));
        }
    }

    /// <summary>
    /// Fever モードを終了します
    /// </summary>
    private void EndFever()
    {
        IsFeverActive = false;
        
        // 背景色を元に戻す
        if (backgroundImage != null)
        {
            backgroundImage.color = originalBackgroundColor;
        }
    }

    /// <summary>
    /// ゲームリセット時または停止時に Fever モードをリセットします
    /// </summary>
    public void ResetFever()
    {
        if (IsFeverActive)
        {
            EndFever();
        }
    }
}
