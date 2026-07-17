using UnityEngine;
using TMPro;

/// <summary>
/// ゲーム制限時間のカウントダウン処理およびUI表示を管理するクラス
/// </summary>
public class TimeManager : MonoBehaviour
{
    private const float MaxTime = 30f;
    private const float ZeroTime = 0f;
    private const string TimePrefix = "TIME: ";
    private const string TimeFormat = "F1";

    /// <summary>
    /// 現在の残り時間
    /// </summary>
    public float RemainingTime { get; private set; }

    /// <summary>
    /// タイムアップしたかどうかを示すフラグ
    /// </summary>
    public bool IsTimeUp { get; private set; } = false;

    [SerializeField] private TextMeshProUGUI timeText = default;
    [SerializeField] private GameDirector gameDirector = default;

    // 画面割れ演出（前兆）を発生させる残り時間の閾値
    private readonly float[] timeCracksThresholds = { 15f, 10f, 5f, 3f, 1f };

    private float previousTime;

    /// <summary>
    /// 初期化処理。制限時間をリセットし、UIを更新します。
    /// </summary>
    private void Start()
    {
        // 初期時間を最大値に設定します
        RemainingTime = MaxTime;
        previousTime = MaxTime;

        UpdateTimeUI();
    }

    /// <summary>
    /// 毎フレームの更新処理。カウントダウンを実行します。
    /// </summary>
    private void Update()
    {
        // カウントダウン中やポーズメニュー中はタイマーの進行を停止するため処理を抜けます
        if (gameDirector == null || gameDirector.CurrentState != GameState.Playing) return;

        // タイムアップしていない場合のみカウントダウンを継続します
        if (!IsTimeUp)
        {
            RemainingTime -= Time.deltaTime;
            CheckTimeCracks(previousTime, RemainingTime);
            previousTime = RemainingTime;

            // 残り時間がゼロ以下になったらタイムアップとして処理します
            if (RemainingTime <= ZeroTime)
            {
                RemainingTime = ZeroTime;
                IsTimeUp = true;
            }

            UpdateTimeUI();
        }
    }

    /// <summary>
    /// 時計ターゲットタップによる制限時間の回復（加算）を行います。
    /// </summary>
    /// <param name="amount">回復する秒数</param>
    public void AddTime(float amount)
    {
        // ゲームプレイ中かつタイムアップ前のみ回復を受け付けます
        if (!IsTimeUp && (gameDirector != null && gameDirector.CurrentState == GameState.Playing))
        {
            // 最大時間を超えないように残り時間を加算します
            RemainingTime = Mathf.Min(MaxTime, RemainingTime + amount);
            previousTime = RemainingTime;
            UpdateTimeUI();
        }
    }

    /// <summary>
    /// 特定の時間閾値を跨いだ瞬間に画面割れエフェクト（前兆）を発生させます。
    /// </summary>
    /// <param name="previousTimeValue">前フレームの残り時間</param>
    /// <param name="currentTimeValue">現在の残り時間</param>
    private void CheckTimeCracks(float previousTimeValue, float currentTimeValue)
    {
        // 設定された全ての閾値に対してチェックを行います
        foreach (float thresholdTime in timeCracksThresholds)
        {
            // 前フレームでは閾値より大きく、今フレームで閾値以下になった場合にエフェクトを発動します
            if (previousTimeValue > thresholdTime && currentTimeValue <= thresholdTime)
            {
                if (ScreenCrackManager.Instance != null)
                {
                    ScreenCrackManager.Instance.AddTimeCrack(thresholdTime);
                }
            }
        }
    }

    /// <summary>
    /// 残り時間のUI表示をフォーマットに従って更新します。
    /// </summary>
    private void UpdateTimeUI()
    {
        // UIテキストコンポーネントが設定されている場合のみテキストを更新します
        if (timeText != null)
        {
            timeText.text = TimePrefix + RemainingTime.ToString(TimeFormat);
        }
    }
}
