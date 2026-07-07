import sys
import re

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

new_code = """        Canvas existingCanvas = null;
        foreach (Canvas c in FindObjectsOfType<Canvas>())
        {
            if (c.gameObject.scene.name != "DontDestroyOnLoad")
            {
                existingCanvas = c;
                break;
            }
        }
        if (existingCanvas == null) return;"""

content = re.sub(r'Canvas existingCanvas = GetComponentInParent<Canvas>\(\);\s*if \(existingCanvas == null\) existingCanvas = FindObjectOfType<Canvas>\(\);\s*if \(existingCanvas == null\) return;', new_code, content)

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print('Patched Canvas logic v2')
