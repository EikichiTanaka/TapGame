using System.Collections;
using UnityEngine;

/// <summary>
/// スコア加算の瞬間的な手応えを表現するため、スコアテキストを一瞬拡大（ポップアップ）させて滑らかに戻す演出クラス
/// </summary>
public class ScoreTextJuicer : MonoBehaviour
{
    private RectTransform targetRectTransform;
    private Vector3 originalScale;
    private Coroutine juiceCoroutine;
    
    private const float JuiceScaleMultiplier = 1.3f;
    private const float Duration = 0.2f;
    private const float InitialElapsedTime = 0f;

    /// <summary>
    /// 参照を初期化し、テキストの元のスケールを保存します。
    /// </summary>
    private void Awake()
    {
        targetRectTransform = GetComponent<RectTransform>();
        if (targetRectTransform != null)
        {
            originalScale = targetRectTransform.localScale;
        }
    }

    /// <summary>
    /// スコアテキストのポップアップ拡縮アニメーションをトリガーします。
    /// </summary>
    public void TriggerJuice()
    {
        if (targetRectTransform == null) return;

        // 実行中の演出があれば初期スケールに戻してリスタート
        if (juiceCoroutine != null)
        {
            StopCoroutine(juiceCoroutine);
            targetRectTransform.localScale = originalScale;
        }

        juiceCoroutine = StartCoroutine(JuiceCoroutine());
    }

    /// <summary>
    /// サイン波のカーブに沿って滑らかにポップさせるコルーチン
    /// </summary>
    private IEnumerator JuiceCoroutine()
    {
        float elapsedTime = InitialElapsedTime;
        Vector3 peakScale = originalScale * JuiceScaleMultiplier;

        while (elapsedTime < Duration)
        {
            float timeRatio = elapsedTime / Duration;
            
            // 0度〜180度のサイン波（0 -> 1 -> 0）をスケール倍率に適用
            float currentScalePercentage = Mathf.Sin(timeRatio * Mathf.PI);
            targetRectTransform.localScale = Vector3.Lerp(originalScale, peakScale, currentScalePercentage);

            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }

        targetRectTransform.localScale = originalScale;
        juiceCoroutine = null;
    }
}
