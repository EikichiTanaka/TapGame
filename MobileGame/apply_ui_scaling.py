import sys
import re

title_mgr_path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'
game_dir_path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'
result_mgr_path = r'D:\TapGame\MobileGame\Assets\Scripts\ResultUIManager.cs'

# 1. Modify TitleUIManager.cs
with open(title_mgr_path, 'r', encoding='utf-8') as f:
    title_content = f.read()

# Add ScaleSceneUI to Start
old_start = """    private void Start()
    {
        gameObject.AddComponent<TitleBackgroundManager>();
        UpdateLeaderboardUI();
    }"""

new_start = """    private void Start()
    {
        gameObject.AddComponent<TitleBackgroundManager>();
        UpdateLeaderboardUI();
        MobileUIScaler.ScaleSceneUI();
    }"""

title_content = title_content.replace(old_start, new_start)

# Append MobileUIScaler class to the end of TitleUIManager.cs
mobile_ui_scaler_class = """

/// <summary>
/// スマホ画面向けにUIテキストやボタンのサイズをプログラム実行時に自動的に微調整（1.15倍）するクラス
/// </summary>
public static class MobileUIScaler
{
    public static void ScaleSceneUI()
    {
        // 1. テキストサイズを1.15倍にする
        TMPro.TextMeshProUGUI[] texts = UnityEngine.Object.FindObjectsOfType<TMPro.TextMeshProUGUI>(true);
        foreach (var text in texts)
        {
            // 動的に生成されるFloatingTextなどは除外
            if (text.gameObject.name.Contains("Floating") || (text.transform.parent != null && text.transform.parent.name.Contains("Floating")))
            {
                continue;
            }
            // ボタンの子要素であるテキストは、ボタン自体のスケールアップ（1.15倍）で同時に拡大されるため除外
            if (text.GetComponentInParent<UnityEngine.UI.Button>() != null)
            {
                continue;
            }
            text.fontSize *= 1.15f;
        }

        // 2. ボタンの大きさを1.15倍にする（タップしやすくするため）
        UnityEngine.UI.Button[] buttons = UnityEngine.Object.FindObjectsOfType<UnityEngine.UI.Button>(true);
        foreach (var btn in buttons)
        {
            btn.transform.localScale *= 1.15f;
        }
    }
}
"""
title_content += mobile_ui_scaler_class

with open(title_mgr_path, 'w', encoding='utf-8') as f:
    f.write(title_content)

# 2. Modify GameDirector.cs
with open(game_dir_path, 'r', encoding='utf-8') as f:
    game_content = f.read()

# Insert Start method before Update
old_update = "    private void Update()"
new_start_and_update = """    private void Start()
    {
        MobileUIScaler.ScaleSceneUI();
    }

    private void Update()"""

game_content = game_content.replace(old_update, new_start_and_update)

with open(game_dir_path, 'w', encoding='utf-8') as f:
    f.write(game_content)

# 3. Modify ResultUIManager.cs
with open(result_mgr_path, 'r', encoding='utf-8') as f:
    result_content = f.read()

# Insert ScaleSceneUI in Start
old_result_start = """    private void Start()
    {
        // 直前のゲームで保存されたスコアとハイスコア、スタッツの読み込み"""

new_result_start = """    private void Start()
    {
        MobileUIScaler.ScaleSceneUI();
        // 直前のゲームで保存されたスコアとハイスコア、スタッツの読み込み"""

result_content = result_content.replace(old_result_start, new_result_start)

with open(result_mgr_path, 'w', encoding='utf-8') as f:
    f.write(result_content)

print("UI scaling applied successfully")
