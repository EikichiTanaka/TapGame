/// <summary>
/// ゲーム内に登場する的（ターゲット）の種類を表す列挙型
/// </summary>
public enum TargetType
{
    /// <summary>
    /// 通常の的（赤）
    /// </summary>
    Normal, 

    /// <summary>
    /// ボーナス的（金/動く）
    /// </summary>
    Gold,   

    /// <summary>
    /// トラップ的（紫）
    /// </summary>
    Bomb,   

    /// <summary>
    /// 制限時間回復的（青）
    /// </summary>
    Time    
}
