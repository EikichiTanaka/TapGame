using UnityEngine;

/// <summary>
/// ゲーム進行中の難易度自動上昇、確率ベースのターゲット切り替え、およびフィーバー中の特殊湧き挙動を制御するスポナークラス
/// </summary>
public class TapTargetSpawner : MonoBehaviour
{
    private const float BaseSpawnInterval = 0.8f;
    private const float MinSpawnInterval = 0.4f;
    private const float MaxGameDuration = 30f;
    private const float FeverSpawnIntervalMultiplier = 0.5f;
    private const float SpawnAreaPadding = 100f;
    private const float HalfDivisor = 2f;
    private const float ZeroZPosition = 0f;
    private const float MovementProbability = 0.15f;
    private const float MaxTargetLifetime = 2.0f;
    private const float MinTargetLifetime = 1.2f;
    private const float MaxRandomProbability = 100f;
    private const float FeverNormalProbabilityThreshold = 50f;
    private const float NormalProbabilityThreshold = 70f;
    private const float GoldProbabilityThreshold = 80f;
    private const float TimeProbabilityThreshold = 90f;
    private const float InitialTimerValue = 0f;

    [SerializeField] private GameObject targetPrefab = default;
    [SerializeField] private ScoreManager scoreManager = default;
    [SerializeField] private TimeManager timeManager = default;
    [SerializeField] private GameDirector gameDirector = default;
    [SerializeField] private RectTransform spawnArea = default;

    private float timer = InitialTimerValue;

    /// <summary>
    /// 毎フレームの更新処理。スポーン間隔を計算してターゲットを生成します。
    /// </summary>
    private void Update()
    {
        // ゲームプレイ中かつタイマー進行中のみスポーンロジックを回す
        if (gameDirector == null || gameDirector.CurrentState != GameState.Playing) return;
        if (timeManager == null || timeManager.IsTimeUp) return;

        timer += Time.deltaTime;

        // 試合経過時間（0.0 〜 1.0）を算出し、難易度の進行度として使用します
        float progress = (MaxGameDuration - timeManager.RemainingTime) / MaxGameDuration;
        progress = Mathf.Clamp01(progress);

        // 経過時間に応じてスポーン速度を徐々に上昇させ、難易度を上げます
        float currentInterval = Mathf.Lerp(BaseSpawnInterval, MinSpawnInterval, progress);

        // フィーバーモード中はスポーン間隔を短縮してターゲットを大量発生させます
        if (FeverManager.Instance != null && FeverManager.Instance.IsFeverActive)
        {
            currentInterval *= FeverSpawnIntervalMultiplier;
        }

        // スポーン間隔に達したためターゲットを生成します
        if (timer >= currentInterval)
        {
            SpawnTarget(progress);
            timer = InitialTimerValue;
        }
    }

    /// <summary>
    /// ランダムな位置にターゲットを生成し、種類と動きを割り当てます
    /// </summary>
    /// <param name="progress">ゲームの進行度合い（0.0〜1.0）</param>
    private void SpawnTarget(float progress)
    {
        // 必要な参照が設定されていない場合は処理を中断します
        if (targetPrefab == null || spawnArea == null) return;

        float width = spawnArea.rect.width;
        float height = spawnArea.rect.height;
        
        // スポーンエリア内に収まるようにランダムな座標を計算します
        float randomX = Random.Range(-width / HalfDivisor + SpawnAreaPadding, width / HalfDivisor - SpawnAreaPadding);
        float randomY = Random.Range(-height / HalfDivisor + SpawnAreaPadding, height / HalfDivisor - SpawnAreaPadding);

        Vector3 spawnPosition = new Vector3(randomX, randomY, ZeroZPosition);

        // ターゲットのプレハブをインスタンス化して配置します
        GameObject targetObj = Instantiate(targetPrefab, spawnArea);
        RectTransform targetRect = targetObj.GetComponent<RectTransform>();
        if (targetRect != null)
        {
            targetRect.anchoredPosition = spawnPosition;
        }
        
        TapTarget tapTarget = targetObj.GetComponent<TapTarget>();
        if (tapTarget != null)
        {
            TargetType chosenType = ChooseTargetType();
            
            // ゴールド的は常に移動し、それ以外は一定確率で移動するように設定します
            bool moves = (chosenType == TargetType.Gold);
            if (chosenType != TargetType.Gold && Random.value < MovementProbability)
            {
                moves = true;
            }

            // ゲーム終盤ほど的が早く消えるように生存時間を短縮します
            float currentLifetime = Mathf.Lerp(MaxTargetLifetime, MinTargetLifetime, progress);

            tapTarget.Initialize(scoreManager, timeManager, chosenType, moves, currentLifetime);

            // スコアカウント対象ターゲット（ボム以外）のみ理論タップ数をインクリメントします
            if (scoreManager != null && chosenType != TargetType.Bomb)
            {
                scoreManager.IncrementSpawnedTargets();
            }
        }
    }

    /// <summary>
    /// 確率比率に基づいて出現ターゲットを決定します。フィーバー中は比率が変化します。
    /// </summary>
    /// <returns>決定されたターゲットの種類</returns>
    private TargetType ChooseTargetType()
    {
        float randomProbability = Random.value * MaxRandomProbability;

        // フィーバー中は通常的とゴールド的のみが出現するように比率を変更します
        if (FeverManager.Instance != null && FeverManager.Instance.IsFeverActive)
        {
            return (randomProbability < FeverNormalProbabilityThreshold) ? TargetType.Normal : TargetType.Gold;
        }

        // 通常時は確率に基づいて4種類の的から抽選を行います
        if (randomProbability < NormalProbabilityThreshold)
        {
            return TargetType.Normal;
        }
        else if (randomProbability < GoldProbabilityThreshold)
        {
            return TargetType.Gold;
        }
        else if (randomProbability < TimeProbabilityThreshold)
        {
            return TargetType.Time;
        }
        else
        {
            return TargetType.Bomb;
        }
    }
}
