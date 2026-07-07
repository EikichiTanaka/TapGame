import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace multiplier line
content = content.replace('(sceneName == "Title") ? 1.45f : 1.25f;', '(sceneName == "Title") ? 1.6f : 1.35f;')

# Replace class comment reference
content = content.replace("自動的に微調整（1.25倍）するクラス", "自動的に微調整（1.60倍 / 1.35倍）するクラス")

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)

print("Scale updated: Title 1.6, Other 1.35")
