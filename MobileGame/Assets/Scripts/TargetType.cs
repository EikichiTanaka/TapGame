// ゲーム内に登場する的（ターゲット）の種類を表す列挙型
public enum TargetType
{
    Normal, // 通常の的（赤）
    Gold,   // ボーナス的（金/動く）
    Bomb,   // トラップ的（紫）
    Time    // 制限時間回復的（青）
}
