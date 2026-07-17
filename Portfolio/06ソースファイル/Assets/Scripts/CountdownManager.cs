using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// ゲームシーン読み込み直後に行われる「3, 2, 1, GO!」カウントダウン演出を制御するクラス
/// </summary>
public class CountdownManager : MonoBehaviour
{
    private const float WaitBeforeStart = 0.5f;
    private const float MaxScale = 1.5f;
    private const float ScaleDuration = 0.8f;
    private const float WaitBetweenCounts = 0.2f;

    [SerializeField] private TextMeshProUGUI countdownText = default;
    [SerializeField] private GameDirector gameDirector = default;

    /// <summary>
    /// コンポーネントの初期化とカウントダウン演出の開始を行う
    /// </summary>
    private void Start()
    {
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
        }
        StartCoroutine(CountdownCoroutine());
    }

    /// <summary>
    /// カウントダウンの文字切り替え、スケール演出、音響再生を行うコルーチン
    /// </summary>
    /// <returns>コルーチンのIEnumerator</returns>
    private IEnumerator CountdownCoroutine()
    {
        // ロード後のフェードイン演出が完了するまで待機する
        yield return new WaitForSeconds(WaitBeforeStart);

        string[] stages = { "3", "2", "1", "GO!" };

        for (int i = 0; i < stages.Length; i++)
        {
            if (countdownText != null)
            {
                countdownText.text = stages[i];
                // テキストサイズを一瞬大きくしてポップな演出を行う
                countdownText.transform.localScale = Vector3.one * MaxScale;
            }

            // タイミングに合わせて効果音を再生する
            if (SoundManager.Instance != null)
            {
                if (i < stages.Length - 1)
                {
                    // カウントの数字の時は、時計のチャイム音で緊張感を出す
                    SoundManager.Instance.PlaySe(TargetType.Time);
                }
                else
                {
                    // 「GO!」の時は、開始を告げる派手なきらめき音を鳴らす
                    SoundManager.Instance.PlaySe(TargetType.Gold);
                }
            }

            // テキストを通常サイズへアニメーションさせながら縮小する
            float elapsed = 0f;
            while (elapsed < ScaleDuration)
            {
                if (countdownText != null)
                {
                    countdownText.transform.localScale = Vector3.Lerp(Vector3.one * MaxScale, Vector3.one, elapsed / ScaleDuration);
                }
                elapsed += Time.deltaTime;
                yield return null;
            }

            // 次のカウントへ移る前に少しだけ間を空ける
            yield return new WaitForSeconds(WaitBetweenCounts);
        }

        if (countdownText != null)
        {
            // カウントダウン演出が終了したためテキストを非表示にする
            countdownText.gameObject.SetActive(false);
        }

        // 演出が完了したため、ゲームディレクターに本編の開始を指示する
        if (gameDirector != null)
        {
            gameDirector.StartGame();
        }
    }
}
