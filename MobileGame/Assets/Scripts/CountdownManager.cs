using System.Collections;
using UnityEngine;
using TMPro;
// ゲームシーン読み込み直後に行われる「3, 2, 1, GO!」カウントダウン演出を制御するクラス
public class CountdownManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText = default;
    [SerializeField] private GameDirector gameDirector = default;

    private void Start()
    {
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
        }
        StartCoroutine(CountdownCoroutine());
    }
    // カウントダウンの文字切り替え、スケール演出、音響発音を行うコルーチン
    private IEnumerator CountdownCoroutine()
    {
        // ロード後のフェードイン演出が完了するのを少し待つ
        yield return new WaitForSeconds(0.5f);

        string[] stages = { "3", "2", "1", "GO!" };

        for (int i = 0; i < stages.Length; i++)
        {
            if (countdownText != null)
            {
                countdownText.text = stages[i];
                // テキストサイズを一瞬大きくする
                countdownText.transform.localScale = Vector3.one * 1.5f;
            }

            // 音響効果音を再生
            if (SoundManager.Instance != null)
            {
                if (i < stages.Length - 1)
                {
                    // カウント数字の時は時計チャイム音
                    SoundManager.Instance.PlaySe(TargetType.Time);
                }
                else
                {
                    // GO!の時は金色ターゲットきらめき音
                    SoundManager.Instance.PlaySe(TargetType.Gold);
                }
            }

            // 1カウントの時間（約1秒）をかけてテキストを通常サイズへ縮小する
            float elapsed = 0f;
            while (elapsed < 0.8f)
            {
                if (countdownText != null)
                {
                    countdownText.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, elapsed / 0.8f);
                }
                elapsed += Time.deltaTime;
                yield return null;
            }

            yield return new WaitForSeconds(0.2f);
        }

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }

        // ゲームディレクターにゲーム開始を指示
        if (gameDirector != null)
        {
            gameDirector.StartGame();
        }
    }
}
