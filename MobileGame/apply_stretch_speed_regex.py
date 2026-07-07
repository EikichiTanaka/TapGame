import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Simple replacements
old_chunk1 = "currentColor = Color.Lerp(currentColor, targetColor, dt * 5f);"
new_chunk1 = "currentColor = Color.Lerp(currentColor, targetColor, dt * 5f);\n        float stretchFactor = Mathf.Lerp(1f, 1.8f, (currentSpeedMultiplier - 1f) / 2.5f);"

old_chunk2 = "p.rect.anchoredPosition = new Vector2(p.x, p.y);"
new_chunk2 = "p.rect.anchoredPosition = new Vector2(p.x, p.y);\n            p.rect.localScale = new Vector3(1f, stretchFactor, 1f);"

content_norm = content.replace("\r\n", "\n")
if old_chunk1 in content_norm and old_chunk2 in content_norm:
    content_norm = content_norm.replace(old_chunk1, new_chunk1)
    content_norm = content_norm.replace(old_chunk2, new_chunk2)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(content_norm.replace("\n", "\r\n"))
    print("Motion blur stretch applied successfully")
else:
    print("Error: Chunks not found!")
