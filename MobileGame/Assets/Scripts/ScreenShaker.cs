using System.Collections;
using UnityEngine;
// ボム誤爆やミスタップ時の物理的フィードバックとして、指定されたRectTransform（ゲームエリアなど）を微振動（画面シェイク）させる演出クラス
public class ScreenShaker : MonoBehaviour
{
    public static ScreenShaker Instance { get; private set; }

    private RectTransform targetRect;
    private Vector2 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            targetRect = GetComponent<RectTransform>();
            if (targetRect != null)
            {
                originalPosition = targetRect.anchoredPosition;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // 画面シェイクエフェクトを開始します。
    public void TriggerShake(float duration, float magnitude)
    {
        if (targetRect == null) return;

        // 実行中のシェイクがあればリセットして停止
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            targetRect.anchoredPosition = originalPosition;
        }

        shakeCoroutine = StartCoroutine(ShakeCoroutine(duration, magnitude));
    }
    // ランダムオフセットによる揺れコルーチン
    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float xOffset = Random.Range(-1f, 1f) * magnitude;
            float yOffset = Random.Range(-1f, 1f) * magnitude;

            targetRect.anchoredPosition = originalPosition + new Vector2(xOffset, yOffset);

            // ポーズ時にも影響を受けないようにTime.unscaledDeltaTimeを使用
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        // 初期位置に戻す
        targetRect.anchoredPosition = originalPosition;
        shakeCoroutine = null;
    }
}
