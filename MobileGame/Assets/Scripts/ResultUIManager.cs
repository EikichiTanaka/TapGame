using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// リザルト画面における最終スコア、スタッツ、およびTOP 5リーダーボードの表示とイニシャル入力を管理するUIコントローラー
/// </summary>
public class ResultUIManager : MonoBehaviour
{
    private const string BackgroundPanelName = "BackgroundPanel";
    private const string LastScoreKey = "LastScore";
    private const string HighScoreKey = "HighScore";
    private const string TotalTapsKey = "TotalTaps";
    private const string SuccessfulTapsKey = "SuccessfulTaps";
    private const string SpawnedTargetsKey = "SpawnedTargets";
    private const string ScorePrefix = "SCORE: ";
    private const string HighScorePrefix = "HIGH SCORE: ";
    private const string StatsFormat = "TOTAL TAPS: {0}\nTHEORETICAL TAPS: {1}\nACCURACY: {2:F1}%";
    private const string LeaderboardTitle = "TOP 5 LEADERBOARD\n\n";
    private const string EntryFormat = "{0}. {1}\n    {2} pts  ({3})\n";
    private const string EmptyEntryFormat = "{0}. -----\n    0 pts  (--/--/--)\n";
    private const string DefaultPlayerName = "PLAYER";
    private const string GameSceneName = "Game";
    private const string TitleSceneName = "Title";
    
    private const int DefaultValue = 0;
    private const float DefaultAccuracy = 0f;
    private const float PercentageMultiplier = 100f;
    private const int LeaderboardMaxCount = 5;
    private const int MaxNameLength = 10;
    private const int ArrayOffset = 1;

    [SerializeField] 
    private TextMeshProUGUI scoreText = default;
    
    [SerializeField] 
    private TextMeshProUGUI highScoreText = default;
    
    [SerializeField] 
    private TextMeshProUGUI statsText = default;

    [Header("リーダーボード関連UI")]
    [SerializeField] 
    private TextMeshProUGUI leaderboardText = default;
    
    [SerializeField] 
    private GameObject nameInputPanel = default;
    
    [SerializeField] 
    private TMP_InputField nameInputField = default;
    
    [SerializeField] 
    private Button submitButton = default;

    [Header("遷移・ナビゲーションボタン")]
    [SerializeField] 
    private Button retryButton = default;
    
    [SerializeField] 
    private Button backButton = default;

    private int lastScore = DefaultValue;

    /// <summary>
    /// 初期化処理を行い、スコアやスタッツの表示、背景エフェクトの適用を行います
    /// </summary>
    private void Start()
    {
        // 背景パネルに花火エフェクトを動的に適用する
        GameObject bgPanelObj = GameObject.Find(BackgroundPanelName);
        if (bgPanelObj != null)
        {
            // 他のエフェクトが残っていれば削除してクリアする
            NeonConfettiShower oldConfetti = bgPanelObj.GetComponent<NeonConfettiShower>();
            if (oldConfetti != null) Destroy(oldConfetti);

            // 花火マネージャーを追加して適用する
            if (bgPanelObj.GetComponent<NeonFireworkManager>() == null)
            {
                bgPanelObj.AddComponent<NeonFireworkManager>();
            }
        }

        // 直前のゲームで保存されたスコアとハイスコア、スタッツの読み込み
        lastScore = PlayerPrefs.GetInt(LastScoreKey, DefaultValue);
        int highScore = PlayerPrefs.GetInt(HighScoreKey, DefaultValue);

        int totalTaps = PlayerPrefs.GetInt(TotalTapsKey, DefaultValue);
        int successfulTaps = PlayerPrefs.GetInt(SuccessfulTapsKey, DefaultValue);
        int spawnedTargets = PlayerPrefs.GetInt(SpawnedTargetsKey, DefaultValue);

        // スコアテキストの更新
        if (scoreText != null)
        {
            scoreText.text = ScorePrefix + lastScore;
        }

        // ハイスコアテキストの更新
        if (highScoreText != null)
        {
            highScoreText.text = HighScorePrefix + highScore;
        }

        // スタッツテキストの更新
        if (statsText != null)
        {
            float accuracy = DefaultAccuracy;
            if (totalTaps > DefaultValue)
            {
                // 正解率のパーセンテージを計算する
                accuracy = ((float)successfulTaps / totalTaps) * PercentageMultiplier;
            }
            statsText.text = string.Format(StatsFormat, totalTaps, spawnedTargets, accuracy);
        }

        // サブミットボタンのイベントを登録する
        if (submitButton != null)
        {
            submitButton.onClick.AddListener(OnClickSubmitName);
        }

        // 新たなハイスコアにランクインしているか確認し、UIの表示を切り替える
        if (LeaderboardManager.IsHighScore(lastScore))
        {
            if (nameInputPanel != null)
            {
                nameInputPanel.SetActive(true);
            }
            // 名前が確定するまでリトライや戻るボタンを無効化し、裏側の表示を隠す
            SetNavigationButtonsActive(false);
            SetStatsAndLeaderboardActive(false);
        }
        else
        {
            if (nameInputPanel != null)
            {
                nameInputPanel.SetActive(false);
            }
            SetNavigationButtonsActive(true);
            SetStatsAndLeaderboardActive(true);
        }

        UpdateLeaderboardUI();
    }

    /// <summary>
    /// スタッツとリーダーボードの表示・非表示を切り替えます
    /// </summary>
    /// <param name="active">表示するかどうか</param>
    private void SetStatsAndLeaderboardActive(bool active)
    {
        if (statsText != null) statsText.gameObject.SetActive(active);
        if (leaderboardText != null) leaderboardText.gameObject.SetActive(active);
    }

    /// <summary>
    /// シーン遷移用ナビゲーションボタンのインタラクト状態を切り替えます
    /// </summary>
    /// <param name="active">操作可能にするかどうか</param>
    private void SetNavigationButtonsActive(bool active)
    {
        if (retryButton != null) retryButton.interactable = active;
        if (backButton != null) backButton.interactable = active;
    }

    /// <summary>
    /// ローカルに保存されているランキングデータを読み込み、フォーマットを整えてUIに描画します
    /// </summary>
    private void UpdateLeaderboardUI()
    {
        if (leaderboardText != null)
        {
            var entries = LeaderboardManager.GetTopScores();
            string text = LeaderboardTitle;
            
            // 最大件数分ループしてテキストを構築する
            for (int i = DefaultValue; i < LeaderboardMaxCount; i++)
            {
                if (i < entries.Count)
                {
                    // ランキングに存在するデータの場合はその情報を表示する
                    text += string.Format(EntryFormat, i + ArrayOffset, entries[i].Name, entries[i].Score, entries[i].Date);
                }
                else
                {
                    // ランキングにデータが存在しない場合は空のフォーマットを表示する
                    text += string.Format(EmptyEntryFormat, i + ArrayOffset);
                }
            }
            leaderboardText.text = text;
        }
    }

    /// <summary>
    /// 入力されたイニシャルをハイスコアとして確定・保存します
    /// </summary>
    public void OnClickSubmitName()
    {
        string nameText = DefaultPlayerName;
        
        // 入力フィールドからテキストを取得し、長さを制限する
        if (nameInputField != null && !string.IsNullOrEmpty(nameInputField.text))
        {
            nameText = nameInputField.text.Trim();
            if (nameText.Length > MaxNameLength)
            {
                nameText = nameText.Substring(DefaultValue, MaxNameLength);
            }
        }

        // リーダーボードにスコアを追加する
        LeaderboardManager.AddScore(nameText, lastScore);

        if (nameInputPanel != null)
        {
            nameInputPanel.SetActive(false);
        }

        // ボタン入力と裏側の表示を復元し、リーダーボードをリフレッシュする
        SetNavigationButtonsActive(true);
        SetStatsAndLeaderboardActive(true);
        UpdateLeaderboardUI();

        // 決定フィードバック音の再生
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySe(TargetType.Gold);
        }
    }

    /// <summary>
    /// リトライボタン押下時にゲームシーンへ遷移します
    /// </summary>
    public void OnClickRetry()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadSceneWithFade(GameSceneName);
        }
    }

    /// <summary>
    /// タイトルに戻るボタン押下時にタイトルシーンへ遷移します
    /// </summary>
    public void OnClickBackToTitle()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadSceneWithFade(TitleSceneName);
        }
    }
}
