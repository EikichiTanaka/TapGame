using System.Collections;
using UnityEngine;
// スコア加算の瞬間的な手応えを表現するため、スコアテキストを一瞬拡大（ポップアップ）させて滑らかに戻す演出クラス
public class ScoreTextJuicer : MonoBehaviour
{
    private RectTransform targetRect;
    private Vector3 originalScale;
    private Coroutine juiceCoroutine;
    private const float JuiceScaleMultiplier = 1.3f;
    private const float Duration = 0.2f;

    private void Awake()
    {
        targetRect = GetComponent<RectTransform>();
        if (targetRect != null)
        {
            originalScale = targetRect.localScale;
        }
    }
    // スコアテキストのポップアップ拡縮アニメーションをトリガーします。
    public void TriggerJuice()
    {
        if (targetRect == null) return;

        // 実行中の演出があれば初期スケールに戻してリスタート
        if (juiceCoroutine != null)
        {
            StopCoroutine(juiceCoroutine);
            targetRect.localScale = originalScale;
        }

        juiceCoroutine = StartCoroutine(JuiceCoroutine());
    }
    // サイン波のカーブに沿って滑らかにポップさせるコルーチン
    private IEnumerator JuiceCoroutine()
    {
        float elapsed = 0f;
        Vector3 peakScale = originalScale * JuiceScaleMultiplier;

        while (elapsed < Duration)
        {
            float t = elapsed / Duration;
            // 0度〜180度のサイン波（0 -> 1 -> 0）をスケール倍率に適用
            float currentScalePercent = Mathf.Sin(t * Mathf.PI);
            targetRect.localScale = Vector3.Lerp(originalScale, peakScale, currentScalePercent);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        targetRect.localScale = originalScale;
        juiceCoroutine = null;
    }
}
