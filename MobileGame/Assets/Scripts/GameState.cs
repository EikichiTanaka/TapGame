// メインゲームシーンの実行状態を表す列挙型
public enum GameState
{
    Countdown, // 開始カウントダウン中
    Playing,   // ゲームプレイ中
    Paused,    // 一時停止中
    Finished   // ゲーム終了状態
}
