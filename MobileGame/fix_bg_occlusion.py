import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

old_block = """        // 背景用のコンテナを作成し、Canvasの一番奥（最初の子）に配置
        GameObject bgContainer = new GameObject("BackgroundContainer");
        bgContainer.transform.SetParent(existingCanvas.transform, false);
        bgContainer.transform.SetAsFirstSibling();"""

new_block = """        // 既存の背景パネルを非表示にする（これをしないと新しく生成した動的背景が隠れてしまうため）
        for (int i = 0; i < existingCanvas.transform.childCount; i++)
        {
            Transform child = existingCanvas.transform.GetChild(i);
            string nameLower = child.name.ToLower();
            if (nameLower.Contains("background") || nameLower.Contains("bg"))
            {
                child.gameObject.SetActive(false);
            }
        }

        // 背景用のコンテナを作成し、Canvasの一番奥（最初の子）に配置
        GameObject bgContainer = new GameObject("BackgroundContainer");
        bgContainer.transform.SetParent(existingCanvas.transform, false);
        bgContainer.transform.SetAsFirstSibling();"""

content = content.replace(old_block, new_block)

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print("Occlusion fix applied successfully")
