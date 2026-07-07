using UnityEngine;
using TMPro;
// ゲーム制限時間（30秒）のカウントダウン処理およびUI表示を管理するクラス
public class TimeManager : MonoBehaviour
{
    private const float MaxTime = 30f;
    public float RemainingTime { get; private set; }
    public bool IsTimeUp { get; private set; } = false;

    [SerializeField] private TextMeshProUGUI timeText = default;
    [SerializeField] private GameDirector gameDirector = default;

    // --- 設定値（マジックナンバー排除） ---
    // 画面割れ演出（前兆）を発生させる残り時間の閾値
    private readonly float[] TimeCracksThresholds = { 15f, 10f, 5f, 3f, 1f };

    private float previousTime;

    private void Start()
    {
        RemainingTime = MaxTime;
        previousTime = MaxTime;

        UpdateTimeUI();
    }

    private void Update()
    {
        // カウントダウン中やポーズメニュー中はタイマーの進行を停止
        if (gameDirector == null || gameDirector.CurrentState != GameState.Playing) return;

        if (!IsTimeUp)
        {
            RemainingTime -= Time.deltaTime;
            CheckTimeCracks(previousTime, RemainingTime);
            previousTime = RemainingTime;

            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
                IsTimeUp = true;
            }

            UpdateTimeUI();
        }
    }
    // 時計ターゲットタップによる制限時間の回復（加算）を行います。
    public void AddTime(float amount)
    {
        // ゲームプレイ中かつタイムアップ前のみ受付
        if (!IsTimeUp && (gameDirector != null && gameDirector.CurrentState == GameState.Playing))
        {
            RemainingTime = Mathf.Min(MaxTime, RemainingTime + amount);
            previousTime = RemainingTime;
            UpdateTimeUI();
        }
    }
    // 特定の時間閾値を跨いだ瞬間に画面割れエフェクト（前兆）を発生させます。
    private void CheckTimeCracks(float prev, float current)
    {
        foreach (float t in TimeCracksThresholds)
        {
            if (prev > t && current <= t)
            {
                if (ScreenCrackManager.Instance != null)
                {
                    ScreenCrackManager.Instance.AddTimeCrack(t);
                }
            }
        }
    }
    // 残り時間のUI表示をF1フォーマットで更新します。
    private void UpdateTimeUI()
    {
        if (timeText != null)
        {
            timeText.text = "TIME: " + RemainingTime.ToString("F1");
        }
    }
}
