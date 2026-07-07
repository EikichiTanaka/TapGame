import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace text.fontSize scale factor
content = content.replace("text.fontSize *= 1.15f;", "text.fontSize *= 1.25f;")

# Replace button scale factor
content = content.replace("btn.transform.localScale *= 1.15f;", "btn.transform.localScale *= 1.25f;")

# Replace class comment
content = content.replace("UIテキストやボタンのサイズをプログラム実行時に自動的に微調整（1.15倍）するクラス", "UIテキストやボタンのサイズをプログラム実行時に自動的に微調整（1.25倍）するクラス")

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)

print("Scale updated to 1.25")
