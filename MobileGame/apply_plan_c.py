import sys
import os

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Remove everything after TitleUIManager class
split_marker = "\n/// <summary>\n/// タイトル画面の背景を動的に生成"
if split_marker in content:
    content = content.split(split_marker)[0]

# Now append the new Plan C TitleBackgroundManager
new_manager = """
/// <summary>
/// タイトル画面の背景を動的に生成し、「無限スクロールストライプ（案C）」の演出を行うクラス
/// 既存のUIを隠さないよう、既存Canvasの最背面に配置します。
/// </summary>
public class TitleBackgroundManager : MonoBehaviour
{
    private class Stripe
    {
        public RectTransform rect;
        public float speedX;
        public float totalWidth;
    }

    private System.Collections.Generic.List<Stripe> stripes = new System.Collections.Generic.List<Stripe>();

    private void Start()
    {
        // 既存のCanvasを取得（元のUIが消えないようにするため）
        Canvas existingCanvas = FindObjectOfType<Canvas>();
        if (existingCanvas == null) return;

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
        // ポップで王道な明るめのネイビーブルー
        bgImg.color = new Color(0.12f, 0.16f, 0.35f, 1f);

        // 2. 無限スクロールする斜めストライプの生成
        float screenCoverageX = 3500f; // 画面幅より十分に広い範囲
        float startBoundary = -1750f;
        
        // レイヤー1：奥をゆっくり流れる太めの暗いストライプ
        float spacing1 = 280f;
        int count1 = Mathf.CeilToInt(screenCoverageX / spacing1) + 1;
        float totalWidth1 = spacing1 * count1;
        for (int i = 0; i < count1; i++)
        {
            float startX = startBoundary + (i * spacing1);
            CreateStripe(bgContainer.transform, startX, 130f, new Color(0.08f, 0.11f, 0.28f, 0.6f), 45f, 60f, totalWidth1);
        }

        // レイヤー2：手前を少し速く逆向きに流れる細い明るいストライプ
        float spacing2 = 350f;
        int count2 = Mathf.CeilToInt(screenCoverageX / spacing2) + 1;
        float totalWidth2 = spacing2 * count2;
        for (int i = 0; i < count2; i++)
        {
            float startX = startBoundary + (i * spacing2);
            CreateStripe(bgContainer.transform, startX, 20f, new Color(0.3f, 0.4f, 0.8f, 0.3f), 45f, -140f, totalWidth2);
        }
    }

    private void CreateStripe(Transform parent, float startX, float width, Color color, float angle, float speedX, float totalWidth)
    {
        GameObject obj = new GameObject("Stripe");
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        
        // 画面を斜めに横切るため高さを非常に長くする
        rect.sizeDelta = new Vector2(width, 4500f);
        rect.anchoredPosition = new Vector2(startX, 0f);
        rect.localEulerAngles = new Vector3(0f, 0f, angle);
        
        UnityEngine.UI.Image img = obj.AddComponent<UnityEngine.UI.Image>();
        img.color = color;
        img.raycastTarget = false;

        stripes.Add(new Stripe
        {
            rect = rect,
            speedX = speedX,
            totalWidth = totalWidth
        });
    }

    private void Update()
    {
        if (stripes == null) return;

        float dt = Time.deltaTime;

        for (int i = 0; i < stripes.Count; i++)
        {
            var s = stripes[i];
            Vector2 pos = s.rect.anchoredPosition;
            pos.x += s.speedX * dt;

            // スピードの向きに応じて、画面端まで行ったら逆側へラップアラウンド（無限スクロール）
            if (s.speedX > 0 && pos.x > 1750f)
            {
                pos.x -= s.totalWidth;
            }
            else if (s.speedX < 0 && pos.x < -1750f)
            {
                pos.x += s.totalWidth;
            }

            s.rect.anchoredPosition = pos;
        }
    }
}
"""
content += new_manager

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print('Plan C apply successful')
