using UnityEngine;
using TMPro;
using UnityEngine.UI;
// リザルト画面における最終スコア、スタッツ、およびTOP 5リーダーボードの表示とイニシャル入力を管理するUIコントローラー
public class ResultUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText = default;
    [SerializeField] private TextMeshProUGUI highScoreText = default;
    [SerializeField] private TextMeshProUGUI statsText = default;

    [Header("リーダーボード関連UI")]
    [SerializeField] private TextMeshProUGUI leaderboardText = default;
    [SerializeField] private GameObject nameInputPanel = default;
    [SerializeField] private TMP_InputField nameInputField = default;
    [SerializeField] private Button submitButton = default;

    [Header("遷移・ナビゲーションボタン")]
    [SerializeField] private Button retryButton = default;
    [SerializeField] private Button backButton = default;

    private int lastScore = 0;

    private void Start()
    {
        // --- 新案3：成績連動型のデジタル花火の動的適用 ---
        GameObject bgPanelObj = GameObject.Find("BackgroundPanel");
        if (bgPanelObj != null)
        {
            // 他のエフェクト（紙吹雪など）が残っていれば削除
            NeonConfettiShower oldConfetti = bgPanelObj.GetComponent<NeonConfettiShower>();
            if (oldConfetti != null) Destroy(oldConfetti);

            // 花火マネージャーを追加
            if (bgPanelObj.GetComponent<NeonFireworkManager>() == null)
            {
                bgPanelObj.AddComponent<NeonFireworkManager>();
            }
        }

        // 直前のゲームで保存されたスコアとハイスコア、スタッツの読み込み
        lastScore = PlayerPrefs.GetInt("LastScore", 0);
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        int totalTaps = PlayerPrefs.GetInt("TotalTaps", 0);
        int successfulTaps = PlayerPrefs.GetInt("SuccessfulTaps", 0);
        int spawnedTargets = PlayerPrefs.GetInt("SpawnedTargets", 0);

        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + lastScore;
        }

        if (highScoreText != null)
        {
            highScoreText.text = "HIGH SCORE: " + highScore;
        }

        if (statsText != null)
        {
            float accuracy = 0f;
            if (totalTaps > 0)
            {
                accuracy = ((float)successfulTaps / totalTaps) * 100f;
            }
            statsText.text = string.Format(
                "TOTAL TAPS: {0}\nTHEORETICAL TAPS: {1}\nACCURACY: {2:F1}%",
                totalTaps, spawnedTargets, accuracy
            );
        }

        if (submitButton != null)
        {
            submitButton.onClick.AddListener(OnClickSubmitName);
        }

        // 新たなハイスコア（TOP 5）にランクインしているか確認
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
    // スタッツとリーダーボードの表示/非表示を切り替えます
    private void SetStatsAndLeaderboardActive(bool active)
    {
        if (statsText != null) statsText.gameObject.SetActive(active);
        if (leaderboardText != null) leaderboardText.gameObject.SetActive(active);
    }
    // シーン遷移用ナビゲーションボタンのインタラクト状態を切り替えます
    private void SetNavigationButtonsActive(bool active)
    {
        if (retryButton != null) retryButton.interactable = active;
        if (backButton != null) backButton.interactable = active;
    }
    // ローカルに保存されているTOP 5ランキングデータを読み込み、フォーマットを整えてUIに描画します
    private void UpdateLeaderboardUI()
    {
        if (leaderboardText != null)
        {
            var entries = LeaderboardManager.GetTopScores();
            string text = "TOP 5 LEADERBOARD\n\n";
            for (int i = 0; i < 5; i++)
            {
                if (i < entries.Count)
                {
                    // 名前が長くなっても改行崩れしないように、無駄な文字を省いたコンパクトな2行構成にする
                    text += string.Format("{0}. {1}\n    {2} pts  ({3})\n", i + 1, entries[i].name, entries[i].score, entries[i].date);
                }
                else
                {
                    text += string.Format("{0}. -----\n    0 pts  (--/--/--)\n", i + 1);
                }
            }
            leaderboardText.text = text;
        }
    }
    // 入力されたイニシャル（3文字）をハイスコアとして確定・保存します
    public void OnClickSubmitName()
    {
        string nameText = "PLAYER";
        if (nameInputField != null && !string.IsNullOrEmpty(nameInputField.text))
        {
            nameText = nameInputField.text.Trim();
            if (nameText.Length > 10)
            {
                nameText = nameText.Substring(0, 10);
            }
        }

        LeaderboardManager.AddScore(nameText, lastScore);

        if (nameInputPanel != null)
        {
            nameInputPanel.SetActive(false);
        }

        // ボタン入力と裏側の表示を復元し、リーダーボードをリフレッシュ
        SetNavigationButtonsActive(true);
        SetStatsAndLeaderboardActive(true);
        UpdateLeaderboardUI();

        // 決定フィードバック音の再生
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySe(TargetType.Gold);
        }
    }
    // リトライボタン押下時にゲームシーンへ遷移します
    public void OnClickRetry()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadSceneWithFade("Game");
        }
    }
    // タイトルに戻るボタン押下時にタイトルシーンへ遷移します
    public void OnClickBackToTitle()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadSceneWithFade("Title");
        }
    }
}
