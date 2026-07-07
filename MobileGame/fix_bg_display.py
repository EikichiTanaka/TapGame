import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Add the public Canvas property to TitleUIManager
old_leaderboard = "[SerializeField] private TextMeshProUGUI leaderboardText = default;"
new_leaderboard = "[SerializeField] private TextMeshProUGUI leaderboardText = default;\n\n    public Canvas Canvas => leaderboardText != null ? leaderboardText.canvas : null;"

content = content.replace(old_leaderboard, new_leaderboard)

# Replace the Canvas search in TitleBackgroundManager
old_canvas_search = """        Canvas existingCanvas = null;
        foreach (Canvas c in FindObjectsOfType<Canvas>())
        {
            if (c.gameObject.scene.name != "DontDestroyOnLoad")
            {
                existingCanvas = c;
                break;
            }
        }
        if (existingCanvas == null) return;"""

new_canvas_search = """        TitleUIManager uiManager = GetComponent<TitleUIManager>();
        Canvas existingCanvas = uiManager != null ? uiManager.Canvas : null;
        if (existingCanvas == null)
        {
            foreach (Canvas c in FindObjectsOfType<Canvas>())
            {
                if (c.gameObject.scene.name != "DontDestroyOnLoad")
                {
                    existingCanvas = c;
                    break;
                }
            }
        }
        if (existingCanvas == null) return;"""

content = content.replace(old_canvas_search, new_canvas_search)

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print('Successfully fixed background display logic')
