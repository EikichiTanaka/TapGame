using UnityEngine;
// ゲーム進行中の難易度自動上昇、確率ベースのターゲット切り替え、およびフィーバー中の特殊湧き挙動を制御するスポナークラス
public class TapTargetSpawner : MonoBehaviour
{
    [SerializeField] private GameObject targetPrefab = default;
    [SerializeField] private ScoreManager scoreManager = default;
    [SerializeField] private TimeManager timeManager = default;
    [SerializeField] private GameDirector gameDirector = default;
    [SerializeField] private RectTransform spawnArea = default;
    
    private const float BaseSpawnInterval = 0.8f;
    private const float MinSpawnInterval = 0.4f;
    private const float MaxGameDuration = 30f;

    private float timer = 0f;

    private void Update()
    {
        // ゲームプレイ中かつタイマー進行中のみスポーンロジックを回す
        if (gameDirector == null || gameDirector.CurrentState != GameState.Playing) return;
        if (timeManager == null || timeManager.IsTimeUp) return;

        timer += Time.deltaTime;

        // 試合経過時間（0.0 〜 1.0）を算出
        float progress = (MaxGameDuration - timeManager.RemainingTime) / MaxGameDuration;
        progress = Mathf.Clamp01(progress);

        // 経過時間に応じてスポーン速度を徐々に上昇（難易度の上昇）
        float currentInterval = Mathf.Lerp(BaseSpawnInterval, MinSpawnInterval, progress);

        // フィーバーモード中はスポーン間隔を半分にする（湧きを倍速にする）
        if (FeverManager.Instance != null && FeverManager.Instance.IsFeverActive)
        {
            currentInterval *= 0.5f;
        }

        if (timer >= currentInterval)
        {
            SpawnTarget(progress);
            timer = 0f;
        }
    }
    // ランダムな位置にターゲットを生成し、種類と動きを割り当てます
    private void SpawnTarget(float progress)
    {
        if (targetPrefab == null || spawnArea == null) return;

        float width = spawnArea.rect.width;
        float height = spawnArea.rect.height;
        
        float padding = 100f;
        float randomX = Random.Range(-width / 2f + padding, width / 2f - padding);
        float randomY = Random.Range(-height / 2f + padding, height / 2f - padding);

        Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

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
            
            // ゴールド的は常に移動し、それ以外は15%の確率で移動する
            bool moves = (chosenType == TargetType.Gold);
            if (chosenType != TargetType.Gold && Random.value < 0.15f)
            {
                moves = true;
            }

            // ゲーム終盤ほど的が早く消える（生存時間の短縮）
            float currentLifetime = Mathf.Lerp(2.0f, 1.2f, progress);

            tapTarget.Initialize(scoreManager, timeManager, chosenType, moves, currentLifetime);

            // スコアカウント対象ターゲット（ボム以外）のみ理論タップ数をインクリメント
            if (scoreManager != null && chosenType != TargetType.Bomb)
            {
                scoreManager.IncrementSpawnedTargets();
            }
        }
    }
    // 確率比率に基づいて出現ターゲットを決定します。フィーバー中は比率が変化します。
    private TargetType ChooseTargetType()
    {
        float rand = Random.value * 100f;

        // フィーバー中の比率：通常的 50% / ゴールド的 50% （トラップのボムは一切出ない）
        if (FeverManager.Instance != null && FeverManager.Instance.IsFeverActive)
        {
            return (rand < 50f) ? TargetType.Normal : TargetType.Gold;
        }

        // 通常時の比率：通常的 70% / ゴールド的 10% / 時間的 10% / ボム的 10%
        if (rand < 70f)
        {
            return TargetType.Normal;
        }
        else if (rand < 80f)
        {
            return TargetType.Gold;
        }
        else if (rand < 90f)
        {
            return TargetType.Time;
        }
        else
        {
            return TargetType.Bomb;
        }
    }
}
