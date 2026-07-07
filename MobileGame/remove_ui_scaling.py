import sys

title_mgr_path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'
game_dir_path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'
result_mgr_path = r'D:\TapGame\MobileGame\Assets\Scripts\ResultUIManager.cs'

# 1. Modify TitleUIManager.cs
with open(title_mgr_path, 'r', encoding='utf-8') as f:
    title_content = f.read()

# Remove ScaleSceneUI call from Start
title_content = title_content.replace("\n        MobileUIScaler.ScaleSceneUI();", "")

# Remove MobileUIScaler class definition (everything from the XML comment to the end of the class)
split_marker = "\n/// <summary>\n/// スマホ画面向けにUIテキストやボタンのサイズ"
if split_marker in title_content:
    title_content = title_content.split(split_marker)[0]
else:
    # Try another possible comment variation
    split_marker_simple = "public static class MobileUIScaler"
    if split_marker_simple in title_content:
        # Find index of the comment above it
        idx = title_content.rfind("///", 0, title_content.find(split_marker_simple))
        if idx != -1:
            title_content = title_content[:idx]
        else:
            idx_class = title_content.find(split_marker_simple)
            title_content = title_content[:idx_class]

# Also ensure double braces closing are correct
# The file should end with the closing brace of the namespace or class
# Let's count braces to verify TitleUIManager is closed properly
open_braces = title_content.count('{')
close_braces = title_content.count('}')
if open_braces > close_braces:
    title_content += '}' * (open_braces - close_braces)

with open(title_mgr_path, 'w', encoding='utf-8') as f:
    f.write(title_content)

# 2. Modify GameDirector.cs
with open(game_dir_path, 'r', encoding='utf-8') as f:
    game_content = f.read()

# Remove Start method
old_start_method = """    private void Start()
    {
        MobileUIScaler.ScaleSceneUI();
    }"""

# Try both line ending variations
game_content = game_content.replace(old_start_method, "")
game_content = game_content.replace(old_start_method.replace("\n", "\r\n"), "")

# Clean up double newlines that might be left
game_content = game_content.replace("\n\n\n    private void Update()", "\n\n    private void Update()")

with open(game_dir_path, 'w', encoding='utf-8') as f:
    f.write(game_content)

# 3. Modify ResultUIManager.cs
with open(result_mgr_path, 'r', encoding='utf-8') as f:
    result_content = f.read()

# Remove ScaleSceneUI call from Start
result_content = result_content.replace("\n        MobileUIScaler.ScaleSceneUI();", "")
result_content = result_content.replace("        MobileUIScaler.ScaleSceneUI();\n", "")

with open(result_mgr_path, 'w', encoding='utf-8') as f:
    f.write(result_content)

print("UI scaling removed successfully")
