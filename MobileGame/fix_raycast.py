import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace bgImg to set raycastTarget
old_bg = "UnityEngine.UI.Image bgImg = solidBg.AddComponent<UnityEngine.UI.Image>();\n        // 少し紫がかったダークネイビー"
new_bg = "UnityEngine.UI.Image bgImg = solidBg.AddComponent<UnityEngine.UI.Image>();\n        bgImg.raycastTarget = false;\n        // 少し紫がかったダークネイビー"

# Replace img to set raycastTarget
old_img = "UnityEngine.UI.Image img = targetObj.AddComponent<UnityEngine.UI.Image>();\n            // シアンとマゼンタ"
new_img = "UnityEngine.UI.Image img = targetObj.AddComponent<UnityEngine.UI.Image>();\n            img.raycastTarget = false;\n            // シアンとマゼンタ"

content = content.replace(old_bg, new_bg).replace(old_img, new_img)

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print('Fixed raycastTarget')
