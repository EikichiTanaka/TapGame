import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace the ScaleSceneUI method
old_method = """    public static void ScaleSceneUI()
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
            text.fontSize *= 1.25f;
        }

        // 2. ボタンの大きさを1.15倍にする（タップしやすくするため）
        UnityEngine.UI.Button[] buttons = UnityEngine.Object.FindObjectsOfType<UnityEngine.UI.Button>(true);
        foreach (var btn in buttons)
        {
            btn.transform.localScale *= 1.25f;
        }
    }"""

new_method = """    public static void ScaleSceneUI()
    {
        // タイトル画面とそれ以外のシーンで拡大率を変更する（タイトル画面はより大きく目立たせるため1.45倍）
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        float multiplier = (sceneName == "Title") ? 1.45f : 1.25f;

        // 1. テキストサイズを拡大する
        TMPro.TextMeshProUGUI[] texts = UnityEngine.Object.FindObjectsOfType<TMPro.TextMeshProUGUI>(true);
        foreach (var text in texts)
        {
            // 動的に生成されるFloatingTextなどは除外
            if (text.gameObject.name.Contains("Floating") || (text.transform.parent != null && text.transform.parent.name.Contains("Floating")))
            {
                continue;
            }
            // ボタンの子要素であるテキストは、ボタン自体のスケールアップで同時に拡大されるため除外
            if (text.GetComponentInParent<UnityEngine.UI.Button>() != null)
            {
                continue;
            }
            text.fontSize *= multiplier;
        }

        // 2. ボタンの大きさを拡大する（タップしやすくするため）
        UnityEngine.UI.Button[] buttons = UnityEngine.Object.FindObjectsOfType<UnityEngine.UI.Button>(true);
        foreach (var btn in buttons)
        {
            btn.transform.localScale *= multiplier;
        }
    }"""

# Normalize windows line endings just in case
content_normalized = content.replace("\r\n", "\n")
old_method_normalized = old_method.replace("\r\n", "\n")
new_method_normalized = new_method.replace("\r\n", "\n")

if old_method_normalized in content_normalized:
    content_normalized = content_normalized.replace(old_method_normalized, new_method_normalized)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(content_normalized.replace("\n", "\r\n"))
    print("Title UI scale updated to 1.45 successfully")
else:
    print("Error: Could not find old ScaleSceneUI block in TitleUIManager.cs")
