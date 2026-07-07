using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
// メインゲーム中のスコア計算、コンボ管理、およびハイスコアの保存処理を行うクラス
public class ScoreManager : MonoBehaviour
{
    public int CurrentScore { get; private set; } = 0;
    public int CurrentCombo { get; private set; } = 0;
    
    [SerializeField] private TextMeshProUGUI scoreText = default;
    [SerializeField] private TextMeshProUGUI comboText = default;
    [SerializeField] private ScoreTextJuicer scoreTextJuicer = default;

    private const string HighScoreKey = "HighScore";
    private const string LastScoreKey = "LastScore";

    // 統計記録用のプロパティ
    public int TotalTaps { get; private set; } = 0;
    public int SuccessfulTaps { get; private set; } = 0;
    public int SpawnedTargets { get; private set; } = 0;

    // --- 設定値（マジックナンバー排除） ---
    private const int MissPenalty = 50;
    private const float ComboMultiplierStep = 0.1f; // 1コンボあたりの倍率上昇値
    private const int FeverMultiplier = 2;          // フィーバー中の獲得スコア倍率

    private void Start()
    {
        UpdateScoreUI(false);
        UpdateComboUI();

        // 画面外（背景パネル）タップ時にコンボを途切れさせる処理を登録
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            Transform bgPanel = canvas.transform.Find("BackgroundPanel");
            if (bgPanel != null)
            {
                EventTrigger trigger = bgPanel.gameObject.GetComponent<EventTrigger>();
                if (trigger == null) trigger = bgPanel.gameObject.AddComponent<EventTrigger>();
                
                EventTrigger.Entry entry = new EventTrigger.Entry();
                entry.eventID = EventTriggerType.PointerDown;
                entry.callback.AddListener((data) => { 
                    PointerEventData ped = data as PointerEventData;
                    if (ped != null) MissTap(ped.position);
                    else MissTap();
                });
                trigger.triggers.Add(entry);
            }
        }
    }
    // 的を叩いた際にスコアを加算します。コンボ倍率、フィーバー倍率がそれぞれ乗算されます。
    public void AddScore(int point, Vector2 sourcePos = default)
    {
        if (point < 0)
        {
            // ボムタップ時などのマイナススコアはミスとして扱いコンボをリセット
            if (ScreenCrackManager.Instance != null)
            {
                if (sourcePos == default) sourcePos = new Vector2(Screen.width / 2f, Screen.height / 2f);
                ScreenCrackManager.Instance.AddMissCrack(sourcePos);
            }
            CurrentCombo = 0;
            TotalTaps++;
            CurrentScore = Mathf.Max(0, CurrentScore + point);
            UpdateScoreUI(false);
            UpdateComboUI();
            return;
        }

        CurrentCombo++;
        
        // コンボ倍率の計算：基礎倍率 1.0 に、コンボ数に応じた上昇値を加算
        float comboMultiplier = 1.0f + CurrentCombo * ComboMultiplierStep;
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
    // 的がスポーンした際、理論タップ数算出のために出現数を加算します。
    public void IncrementSpawnedTargets()
    {
        SpawnedTargets++;
    }
    // 的以外の背景をタップした際、スコアを減算してコンボをリセットします。
    public void MissTap()
    {
        MissTap(new Vector2(Screen.width / 2f, Screen.height / 2f));
    }

    public void MissTap(Vector2 screenPos)
    {
        if (ScreenCrackManager.Instance != null)
        {
            ScreenCrackManager.Instance.AddMissCrack(screenPos);
        }

        TotalTaps++;
        CurrentCombo = 0;
        
        CurrentScore = Mathf.Max(0, CurrentScore - MissPenalty);
        
        UpdateScoreUI(false);
        UpdateComboUI();

        // ミスタップ時の警告ブザーと画面シェイクの実行
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBuzzer();
        }

        if (ScreenShaker.Instance != null)
        {
            ScreenShaker.Instance.TriggerShake(0.2f, 10f);
        }
    }
    // 的がタップされずに時間切れ（自然消滅）した際、コンボをリセットします。
    public void OnTargetExpired(TargetType type)
    {
        // ユーザーの要望により、的が時間切れで自然消滅した場合はコンボを継続（リセットしない）
    }
    // スコアUIテキスト表示を更新し、必要に応じてポップ拡縮アニメーションを実行します。
    private void UpdateScoreUI(bool triggerJuice)
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + CurrentScore;
        }

        if (triggerJuice && scoreTextJuicer != null)
        {
            scoreTextJuicer.TriggerJuice();
        }
    }
    // コンボUIテキスト表示を更新します。
    private void UpdateComboUI()
    {
        if (comboText != null)
        {
            if (CurrentCombo >= 2)
            {
                comboText.text = CurrentCombo + " COMBO!";
            }
            else
            {
                comboText.text = "";
            }
        }
    }
    // ゲーム終了時、リザルト画面表示用の一時データ、および累積統計をPlayerPrefsにセーブします。
    public void SaveScore()
    {
        PlayerPrefs.SetInt(LastScoreKey, CurrentScore);
        PlayerPrefs.SetInt("TotalTaps", TotalTaps);
        PlayerPrefs.SetInt("SuccessfulTaps", SuccessfulTaps);
        PlayerPrefs.SetInt("SpawnedTargets", SpawnedTargets);

        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (CurrentScore > highScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, CurrentScore);
        }
        PlayerPrefs.Save();
    }
}
