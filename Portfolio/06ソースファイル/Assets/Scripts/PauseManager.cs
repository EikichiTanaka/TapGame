using UnityEngine;

/// <summary>
/// ゲームシーンでの一時停止（ポーズ）状態の管理、ポーズメニューUIの表示切替を行うクラス
/// </summary>
public class PauseManager : MonoBehaviour
{
    private const string TitleSceneName = "Title";

    [SerializeField] 
    private GameObject pausePanel = default;
    
    [SerializeField] 
    private GameDirector gameDirector = default;

    /// <summary>
    /// 初期化処理を行い、ポーズパネルを非表示にします
    /// </summary>
    private void Start()
    {
        if (pausePanel != null)
        {
            // 最初はポーズパネルを非表示にする
            pausePanel.SetActive(false);
        }
    }

    /// <summary>
    /// ゲームを一時停止状態にし、ポーズメニュー画面を表示します
    /// </summary>
    public void PauseGame()
    {
        if (gameDirector == null || gameDirector.CurrentState != GameState.Playing) return;

        // ゲーム状態をポーズに変更する
        gameDirector.SetState(GameState.Paused);

        if (pausePanel != null)
        {
            // ポーズパネルを表示する
            pausePanel.SetActive(true);
        }

        // ボタン入力フィードバック音の再生
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySe(TargetType.Normal);
        }
    }

    /// <summary>
    /// ゲームを再開状態に戻し、ポーズメニューを非表示にします
    /// </summary>
    public void ResumeGame()
    {
        if (gameDirector == null || gameDirector.CurrentState != GameState.Paused) return;

        // ゲーム状態をプレイ中に戻す
        gameDirector.SetState(GameState.Playing);

        if (pausePanel != null)
        {
            // ポーズパネルを非表示にする
            pausePanel.SetActive(false);
        }

        // ボタン入力フィードバック音の再生
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySe(TargetType.Normal);
        }
    }

    /// <summary>
    /// ゲームシーンを終了し、タイトルシーンへ戻ります
    /// </summary>
    public void QuitGame()
    {
        // 状態を終了状態にする
        if (gameDirector != null)
        {
            gameDirector.SetState(GameState.Finished);
        }

        // タイトルシーンへのフェード演出遷移を行う
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadSceneWithFade(TitleSceneName);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(TitleSceneName);
        }
    }
}
