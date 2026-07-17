/// <summary>
/// メインゲームシーンの実行状態を表す列挙型
/// </summary>
public enum GameState
{
    /// <summary>
    /// 開始カウントダウン中
    /// </summary>
    Countdown,

    /// <summary>
    /// ゲームプレイ中
    /// </summary>
    Playing,

    /// <summary>
    /// 一時停止中
    /// </summary>
    Paused,

    /// <summary>
    /// ゲーム終了状態
    /// </summary>
    Finished
}
