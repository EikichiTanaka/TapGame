import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Target replacement range: from "private void Start()" in TitleBackgroundManager (approx line 81) to line 166
old_start = """    private void Start()
    {
        // 既存のCanvasを取得（元のUIが消えないようにするため）
                TitleUIManager uiManager = GetComponent<TitleUIManager>();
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
        if (existingCanvas == null) return;

        // 既存の背景パネルを非表示にする（これをしないと新しく生成した動的背景が隠れてしまうため）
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
        bgContainer.transform.SetAsFirstSibling();

        // 1. ベースの背景色
        GameObject solidBg = new GameObject("SolidBackground");
        solidBg.transform.SetParent(bgContainer.transform, false);
        RectTransform bgRect = solidBg.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        UnityEngine.UI.Image bgImg = solidBg.AddComponent<UnityEngine.UI.Image>();
        bgImg.raycastTarget = false;
        // 少し紫がかったダークネイビー
        bgImg.color = new Color(0.04f, 0.02f, 0.12f, 1f);

        // 2. 浮遊するターゲット群の生成
        targets = new FloatingTarget[targetCount];
        for (int i = 0; i < targetCount; i++)
        {
            GameObject targetObj = new GameObject("FloatingTarget_" + i);
            targetObj.transform.SetParent(bgContainer.transform, false);
            RectTransform rect = targetObj.AddComponent<RectTransform>();
            
            // 大小さまざまなサイズ
            float size = Random.Range(60f, 350f);
            rect.sizeDelta = new Vector2(size, size);
            
            // 初期位置をランダムに
            rect.anchoredPosition = new Vector2(
                Random.Range(-600f, 600f),
                Random.Range(-1200f, 1200f)
            );
            
            // 初期角度をランダムに
            rect.localEulerAngles = new Vector3(0f, 0f, Random.Range(0f, 360f));
            
            UnityEngine.UI.Image img = targetObj.AddComponent<UnityEngine.UI.Image>();
            img.raycastTarget = false;
            // シアンとマゼンタの2色でサイバー・アーケード感を演出
            bool isCyan = Random.value > 0.5f;
            img.color = isCyan ? new Color(0f, 0.8f, 1f, 0.05f) : new Color(1f, 0f, 0.8f, 0.05f);

            targets[i] = new FloatingTarget
            {
                rect = rect,
                image = img,
                floatSpeed = Random.Range(30f, 120f),
                wobbleSpeed = Random.Range(0.3f, 1.5f),
                wobbleAmount = Random.Range(30f, 150f),
                rotationSpeed = Random.Range(-45f, 45f),
                timeOffset = Random.Range(0f, 100f)
            };
        }
    }"""

new_start = """    private void Start()
    {
        // 既存のCanvasを取得（元のUIが消えないようにするため）
        TitleUIManager uiManager = GetComponent<TitleUIManager>();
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
        if (existingCanvas == null) return;

        // 既存の背景パネル（名前に "Background" または "Bg" を含むもの）の後ろに描画されるよう、インデックスを調整する
        int insertIndex = 0;
        for (int i = 0; i < existingCanvas.transform.childCount; i++)
        {
            Transform child = existingCanvas.transform.GetChild(i);
            string nameLower = child.name.ToLower();
            if (nameLower.Contains("background") || nameLower.Contains("bg"))
            {
                // 元の背景パネルは表示したままにする（青い靄を消すため）
                child.gameObject.SetActive(true);
                insertIndex = i + 1; // 元の背景パネルのすぐ上（手前）に描画する
                break;
            }
        }

        // 背景用のコンテナを作成し、適切なインデックスに配置（元の背景とテキストの中間）
        GameObject bgContainer = new GameObject("BackgroundContainer");
        bgContainer.transform.SetParent(existingCanvas.transform, false);
        bgContainer.transform.SetSiblingIndex(insertIndex);

        // 浮遊するターゲット（様々な色の四角形）の生成
        targets = new FloatingTarget[targetCount];
        Color[] colors = new Color[] {
            new Color(0f, 0.8f, 1f, 0.05f),   // Cyan
            new Color(1f, 0.8f, 0f, 0.05f),   // Yellow
            new Color(0.2f, 1f, 0.5f, 0.05f), // Lime
            new Color(1f, 0.3f, 0.5f, 0.05f), // Pink
            new Color(1f, 0.5f, 0f, 0.05f),   // Orange
            new Color(0.6f, 0.2f, 1f, 0.05f)  // Purple
        };

        for (int i = 0; i < targetCount; i++)
        {
            GameObject targetObj = new GameObject("FloatingTarget_" + i);
            targetObj.transform.SetParent(bgContainer.transform, false);
            RectTransform rect = targetObj.AddComponent<RectTransform>();
            
            // 大小さまざまなサイズ
            float size = Random.Range(60f, 350f);
            rect.sizeDelta = new Vector2(size, size);
            
            // 初期位置をランダムに
            rect.anchoredPosition = new Vector2(
                Random.Range(-600f, 600f),
                Random.Range(-1200f, 1200f)
            );
            
            // 初期角度をランダムに
            rect.localEulerAngles = new Vector3(0f, 0f, Random.Range(0f, 360f));
            
            UnityEngine.UI.Image img = targetObj.AddComponent<UnityEngine.UI.Image>();
            img.raycastTarget = false;
            img.color = colors[Random.Range(0, colors.Length)];

            targets[i] = new FloatingTarget
            {
                rect = rect,
                image = img,
                floatSpeed = Random.Range(30f, 120f),
                wobbleSpeed = Random.Range(0.3f, 1.5f),
                wobbleAmount = Random.Range(30f, 150f),
                rotationSpeed = Random.Range(-45f, 45f),
                timeOffset = Random.Range(0f, 100f)
            };
        }
    }"""

# Normalize windows line endings just in case
content_normalized = content.replace("\r\n", "\n")
old_start_normalized = old_start.replace("\r\n", "\n")
new_start_normalized = new_start.replace("\r\n", "\n")

if old_start_normalized in content_normalized:
    content_normalized = content_normalized.replace(old_start_normalized, new_start_normalized)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(content_normalized.replace("\n", "\r\n"))
    print("Squares modification successful")
else:
    print("Error: Could not find old Start block in TitleUIManager.cs")
