using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// メインゲーム中のスコア計算、コンボ管理、およびハイスコアの保存処理を行うクラス
/// </summary>
public class ScoreManager : MonoBehaviour
{
    /// <summary>
    /// 現在のスコアを取得します。
    /// </summary>
    public int CurrentScore { get; private set; } = 0;

    /// <summary>
    /// 現在のコンボ数を取得します。
    /// </summary>
    public int CurrentCombo { get; private set; } = 0;
    
    [SerializeField] private TextMeshProUGUI scoreText = default;
    [SerializeField] private TextMeshProUGUI comboText = default;
    [SerializeField] private ScoreTextJuicer scoreTextJuicer = default;

    private const string HighScoreKey = "HighScore";
    private const string LastScoreKey = "LastScore";
    private const string TotalTapsKey = "TotalTaps";
    private const string SuccessfulTapsKey = "SuccessfulTaps";
    private const string SpawnedTargetsKey = "SpawnedTargets";
    private const string BackgroundPanelName = "BackgroundPanel";
    private const string ScorePrefix = "SCORE: ";
    private const string ComboSuffix = " COMBO!";
    private const string EmptyString = "";

    /// <summary>
    /// 合計タップ数を取得します。
    /// </summary>
    public int TotalTaps { get; private set; } = 0;

    /// <summary>
    /// 成功したタップの合計数を取得します。
    /// </summary>
    public int SuccessfulTaps { get; private set; } = 0;

    /// <summary>
    /// スポーンした的の合計数を取得します。
    /// </summary>
    public int SpawnedTargets { get; private set; } = 0;

    // --- 設定値（マジックナンバー排除） ---
    private const int MissPenalty = 50;
    private const float ComboMultiplierStep = 0.1f; 
    private const int FeverMultiplier = 2;          
    private const float BaseMultiplier = 1.0f;
    private const int MinimumComboDisplayThreshold = 2;
    private const int DefaultScore = 0;
    private const float CenterScreenDivisor = 2f;
    private const float ShakeDuration = 0.2f;
    private const float ShakeMagnitude = 10f;

    /// <summary>
    /// スコアマネージャーを初期化し、UIと入力トリガーを設定します。
    /// </summary>
    private void Start()
    {
        UpdateScoreUI(false);
        UpdateComboUI();

        // 画面外（背景パネル）タップ時にコンボを途切れさせる処理を登録
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Transform backgroundPanel = canvas.transform.Find(BackgroundPanelName);
            if (backgroundPanel != null)
            {
                EventTrigger trigger = backgroundPanel.gameObject.GetComponent<EventTrigger>();
                if (trigger == null) 
                {
                    trigger = backgroundPanel.gameObject.AddComponent<EventTrigger>();
                }
                
                EventTrigger.Entry entry = new EventTrigger.Entry();
                entry.eventID = EventTriggerType.PointerDown;
                entry.callback.AddListener((data) => { 
                    PointerEventData pointerEventData = data as PointerEventData;
                    if (pointerEventData != null) 
                    {
                        MissTap(pointerEventData.position);
                    }
                    else 
                    {
                        MissTap();
                    }
                });
                trigger.triggers.Add(entry);
            }
        }
    }

    /// <summary>
    /// 的を叩いた際にスコアを加算します。コンボ倍率、フィーバー倍率がそれぞれ乗算されます。
    /// </summary>
    public void AddScore(int point, Vector2 sourcePosition = default)
    {
        if (point < DefaultScore)
        {
            // ボムタップ時などのマイナススコアはミスとして扱いコンボをリセット
            if (ScreenCrackManager.Instance != null)
            {
                if (sourcePosition == default) 
                {
                    sourcePosition = new Vector2(Screen.width / CenterScreenDivisor, Screen.height / CenterScreenDivisor);
                }
                ScreenCrackManager.Instance.AddMissCrack(sourcePosition);
            }
            CurrentCombo = DefaultScore;
            TotalTaps++;
            CurrentScore = Mathf.Max(DefaultScore, CurrentScore + point);
            UpdateScoreUI(false);
            UpdateComboUI();
            return;
        }

        CurrentCombo++;
        
        // コンボ倍率の計算：基礎倍率 1.0 に、コンボ数に応じた上昇値を加算
        float comboMultiplier = BaseMultiplier + CurrentCombo * ComboMultiplierStep;
        int finalPoint = Mathf.RoundToInt(point * comboMultiplier);

        // フィーバーモード中は獲得スコアを指定倍率に増加
        if (FeverManager.Instance != null && FeverManager.Instance.IsFeverActive)
        {
            finalPoint *= FeverMultiplier;
        }

        CurrentScore += finalPoint;
        SuccessfulTaps++;
        TotalTaps++;

        UpdateScoreUI(true);
        UpdateComboUI();

        // コンボ数がフィーバー閾値に達しているかチェック
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.CheckFever(CurrentCombo);
        }
    }

    /// <summary>
    /// 的がスポーンした際、理論タップ数算出のために出現数を加算します。
    /// </summary>
    public void IncrementSpawnedTargets()
    {
        SpawnedTargets++;
    }

    /// <summary>
    /// 的以外の背景をタップした際、スコアを減算してコンボをリセットします。
    /// </summary>
    public void MissTap()
    {
        MissTap(new Vector2(Screen.width / CenterScreenDivisor, Screen.height / CenterScreenDivisor));
    }

    /// <summary>
    /// 指定された画面位置でのミスタップ処理を行います。
    /// </summary>
    public void MissTap(Vector2 screenPosition)
    {
        if (ScreenCrackManager.Instance != null)
        {
            ScreenCrackManager.Instance.AddMissCrack(screenPosition);
        }

        TotalTaps++;
        CurrentCombo = DefaultScore;
        
        CurrentScore = Mathf.Max(DefaultScore, CurrentScore - MissPenalty);
        
        UpdateScoreUI(false);
        UpdateComboUI();

        // ミスタップ時の警告ブザーと画面シェイクの実行
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBuzzer();
        }

        if (ScreenShaker.Instance != null)
        {
            ScreenShaker.Instance.TriggerShake(ShakeDuration, ShakeMagnitude);
        }
    }

    /// <summary>
    /// 的がタップされずに時間切れ（自然消滅）した際の処理を行います。
    /// </summary>
    public void OnTargetExpired(TargetType type)
    {
        // ユーザーの要望により、的が時間切れで自然消滅した場合はコンボを継続（リセットしない）
    }

    /// <summary>
    /// スコアUIテキスト表示を更新し、必要に応じてポップ拡縮アニメーションを実行します。
    /// </summary>
    private void UpdateScoreUI(bool triggerJuice)
    {
        if (scoreText != null)
        {
            scoreText.text = ScorePrefix + CurrentScore;
        }

        if (triggerJuice && scoreTextJuicer != null)
        {
            scoreTextJuicer.TriggerJuice();
        }
    }

    /// <summary>
    /// コンボUIテキスト表示を更新します。
    /// </summary>
    private void UpdateComboUI()
    {
        if (comboText != null)
        {
            if (CurrentCombo >= MinimumComboDisplayThreshold)
            {
                comboText.text = CurrentCombo + ComboSuffix;
            }
            else
            {
                comboText.text = EmptyString;
            }
        }
    }

    /// <summary>
    /// ゲーム終了時、リザルト画面表示用の一時データ、および累積統計をPlayerPrefsにセーブします。
    /// </summary>
    public void SaveScore()
    {
        PlayerPrefs.SetInt(LastScoreKey, CurrentScore);
        PlayerPrefs.SetInt(TotalTapsKey, TotalTaps);
        PlayerPrefs.SetInt(SuccessfulTapsKey, SuccessfulTaps);
        PlayerPrefs.SetInt(SpawnedTargetsKey, SpawnedTargets);

        int highScore = PlayerPrefs.GetInt(HighScoreKey, DefaultScore);
        if (CurrentScore > highScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, CurrentScore);
        }
        PlayerPrefs.Save();
    }
}
