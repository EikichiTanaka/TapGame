import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

old_code = "Canvas existingCanvas = FindObjectOfType<Canvas>();"
new_code = "Canvas existingCanvas = GetComponentInParent<Canvas>();\n        if (existingCanvas == null) existingCanvas = FindObjectOfType<Canvas>();"

content = content.replace(old_code, new_code)

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print('Fixed canvas reference')
