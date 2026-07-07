import sys
import os

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Remove everything after TitleUIManager class
split_marker = "\n/// <summary>\n/// タイトル画面の背景を動的に生成"
if split_marker in content:
    content = content.split(split_marker)[0]

# Now append the new Plan B TitleBackgroundManager
new_manager = """
/// <summary>
/// タイトル画面の背景を動的に生成し、「幾何学図形（案B）」の演出を行うクラス
/// 既存のUIを隠さないよう、既存Canvasの最背面に配置します。
/// </summary>
public class TitleBackgroundManager : MonoBehaviour
{
    private class GeometricParticle
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float speedY;
        public float speedX;
        public float rotationSpeed;
    }

    private GeometricParticle[] particles;
    private int particleCount = 30;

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
        // 爽やかでモダンなダークブルーグレー
        bgImg.color = new Color(0.08f, 0.12f, 0.18f, 1f);

        // 2. 幾何学図形の生成
        particles = new GeometricParticle[particleCount];
        for (int i = 0; i < particleCount; i++)
        {
            GameObject pObj = new GameObject("Particle_" + i);
            pObj.transform.SetParent(bgContainer.transform, false);
            RectTransform rect = pObj.AddComponent<RectTransform>();
            
            // 図形の形をランダムに決定（0: 正方形, 1: 長方形, 2: ダイヤ）
            int shapeType = Random.Range(0, 3);
            float baseSize = Random.Range(40f, 250f);
            
            if (shapeType == 1) // 長方形
            {
                rect.sizeDelta = new Vector2(baseSize * 0.2f, baseSize * 1.5f);
            }
            else
            {
                rect.sizeDelta = new Vector2(baseSize, baseSize);
            }

            rect.anchoredPosition = new Vector2(
                Random.Range(-800f, 800f),
                Random.Range(-1200f, 1200f)
            );
            
            if (shapeType == 2) // ダイヤ
            {
                rect.localEulerAngles = new Vector3(0f, 0f, 45f);
            }
            else
            {
                rect.localEulerAngles = new Vector3(0f, 0f, Random.Range(0f, 90f));
            }
            
            UnityEngine.UI.Image img = pObj.AddComponent<UnityEngine.UI.Image>();
            // カラフルで爽やかな半透明色
            Color[] colors = new Color[] {
                new Color(0f, 0.8f, 1f, 0.05f),   // Cyan
                new Color(1f, 0.8f, 0f, 0.05f),   // Yellow
                new Color(0.2f, 1f, 0.5f, 0.05f), // Lime
                new Color(1f, 0.3f, 0.5f, 0.05f), // Pink
                new Color(1f, 1f, 1f, 0.03f)      // White
            };
            img.color = colors[Random.Range(0, colors.Length)];

            particles[i] = new GeometricParticle
            {
                rect = rect,
                image = img,
                speedY = Random.Range(20f, 100f),
                speedX = Random.Range(-15f, 15f),
                rotationSpeed = Random.Range(-30f, 30f)
            };
        }
    }

    private void Update()
    {
        if (particles == null) return;

        float dt = Time.deltaTime;

        for (int i = 0; i < particles.Length; i++)
        {
            var p = particles[i];
            
            Vector2 pos = p.rect.anchoredPosition;
            pos.y += p.speedY * dt;
            pos.x += p.speedX * dt;

            // 画面上部へ抜けたら下から再出現
            if (pos.y > 1500f)
            {
                pos.y = -1500f;
                pos.x = Random.Range(-800f, 800f);
            }
            // 左右のループ
            if (pos.x > 1000f) pos.x = -1000f;
            if (pos.x < -1000f) pos.x = 1000f;

            p.rect.anchoredPosition = pos;
            p.rect.Rotate(0f, 0f, p.rotationSpeed * dt);
        }
    }
}
"""
content += new_manager

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print('Plan B apply successful')
