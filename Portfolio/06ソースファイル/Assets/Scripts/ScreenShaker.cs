using System.Collections;
using UnityEngine;

/// <summary>
/// ボム誤爆やミスタップ時の物理的フィードバックとして、指定されたRectTransform（ゲームエリアなど）を微振動（画面シェイク）させる演出クラス
/// </summary>
public class ScreenShaker : MonoBehaviour
{
    /// <summary>
    /// 画面シェイカーのシングルトンインスタンスを取得します。
    /// </summary>
    public static ScreenShaker Instance { get; private set; }

    private RectTransform targetRectTransform;
    private Vector2 originalPosition;
    private Coroutine shakeCoroutine;

    private const float MinimumShakeOffsetMultiplier = -1f;
    private const float MaximumShakeOffsetMultiplier = 1f;
    private const float InitialElapsedTime = 0f;

    /// <summary>
    /// シングルトンインスタンスを初期化し、元の位置を保存します。
    /// </summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            targetRectTransform = GetComponent<RectTransform>();
            if (targetRectTransform != null)
            {
                originalPosition = targetRectTransform.anchoredPosition;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 画面シェイクエフェクトを開始します。
    /// </summary>
    public void TriggerShake(float duration, float magnitude)
    {
        if (targetRectTransform == null) return;

        // 実行中のシェイクがあればリセットして停止します
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            targetRectTransform.anchoredPosition = originalPosition;
        }

        shakeCoroutine = StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    /// <summary>
    /// ランダムオフセットを適用して揺れをシミュレートするコルーチンです。
    /// </summary>
    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsedTime = InitialElapsedTime;

        while (elapsedTime < duration)
        {
            float horizontalOffset = Random.Range(MinimumShakeOffsetMultiplier, MaximumShakeOffsetMultiplier) * magnitude;
            float verticalOffset = Random.Range(MinimumShakeOffsetMultiplier, MaximumShakeOffsetMultiplier) * magnitude;

            targetRectTransform.anchoredPosition = originalPosition + new Vector2(horizontalOffset, verticalOffset);

            // ポーズ時にも影響を受けないようにTime.unscaledDeltaTimeを使用します
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }

        // 初期位置に戻します
        targetRectTransform.anchoredPosition = originalPosition;
        shakeCoroutine = null;
    }
}
