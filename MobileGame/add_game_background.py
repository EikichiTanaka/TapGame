import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Add Start method inside GameDirector class
# Let's locate the opening brace of GameDirector class (line 6/7)
class_start_idx = content.find("public class GameDirector : MonoBehaviour\n{")
if class_start_idx == -1:
    class_start_idx = content.find("public class GameDirector : MonoBehaviour\r\n{")

insert_pos = class_start_idx + len("public class GameDirector : MonoBehaviour\n{") if class_start_idx != -1 else -1
if insert_pos == -1:
    class_start_idx = content.find("public class GameDirector : MonoBehaviour")
    brace_idx = content.find("{", class_start_idx)
    insert_pos = brace_idx + 1

# Insert Start method right at the beginning of the class
start_method = """
    private void Start()
    {
        gameObject.AddComponent<GameBackgroundManager>();
    }
"""

content = content[:insert_pos] + start_method + content[insert_pos:]

# Now append GameBackgroundManager class at the very end of the file
background_manager_class = """

/// <summary>
/// ゲーム画面の動的かつインタラクティブな背景演出を管理するクラス
/// タップに反応する波紋（ダイヤ型）や、コンボ・Feverに連動するスピードラインパーティクルを生成します。
/// </summary>
public class GameBackgroundManager : MonoBehaviour
{
    private class ParticleLine
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float baseSpeed;
        public float y;
        public float x;
    }

    private class TapRipple
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float timer;
        public float duration;
        public float targetScale;
    }

    private System.Collections.Generic.List<ParticleLine> particles = new System.Collections.Generic.List<ParticleLine>();
    private System.Collections.Generic.List<TapRipple> ripples = new System.Collections.Generic.List<TapRipple>();

    private ScoreManager scoreManager;
    private RectTransform containerRect;
    private int particleCount = 35;
    private Color currentColor = new Color(0f, 0.8f, 1f, 0.05f); // 初期はクールなシアン

    private void Start()
    {
        Canvas existingCanvas = FindObjectOfType<Canvas>();
        if (existingCanvas == null) return;

        scoreManager = FindObjectOfType<ScoreManager>();

        // BackgroundPanelの描画順（インデックス）を取得し、その手前に差し込む
        int insertIndex = 0;
        for (int i = 0; i < existingCanvas.transform.childCount; i++)
        {
            Transform child = existingCanvas.transform.GetChild(i);
            if (child.name.Contains("BackgroundPanel"))
            {
                insertIndex = i + 1;
                break;
            }
        }

        // 背景用のコンテナを作成し、Canvasの背景パネル直上に配置
        GameObject bgContainer = new GameObject("GameBackgroundContainer");
        bgContainer.transform.SetParent(existingCanvas.transform, false);
        bgContainer.transform.SetSiblingIndex(insertIndex);
        containerRect = bgContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = Vector2.zero;
        containerRect.anchorMax = Vector2.one;
        containerRect.offsetMin = Vector2.zero;
        containerRect.offsetMax = Vector2.zero;

        // パーティクル（スピードライン）の生成
        for (int i = 0; i < particleCount; i++)
        {
            GameObject pObj = new GameObject("ParticleLine");
            pObj.transform.SetParent(bgContainer.transform, false);
            RectTransform rect = pObj.AddComponent<RectTransform>();
            
            float width = Random.Range(2f, 5f);
            float height = Random.Range(40f, 150f);
            rect.sizeDelta = new Vector2(width, height);
            
            float startX = Random.Range(-540f, 540f);
            float startY = Random.Range(-1000f, 1000f);
            rect.anchoredPosition = new Vector2(startX, startY);

            UnityEngine.UI.Image img = pObj.AddComponent<UnityEngine.UI.Image>();
            img.raycastTarget = false;
            img.color = currentColor;

            particles.Add(new ParticleLine
            {
                rect = rect,
                image = img,
                baseSpeed = Random.Range(150f, 400f),
                x = startX,
                y = startY
            });
        }
    }

    private void Update()
    {
        if (containerRect == null) return;

        float dt = Time.deltaTime;

        // コンボ数やFever状態に応じて背景のスピードとカラーを動的に変化させる
        float speedMultiplier = 1f;
        Color targetColor = new Color(0f, 0.8f, 1f, 0.05f); // 0-4コンボ: シアン

        bool isFever = FeverManager.Instance != null && FeverManager.Instance.IsFeverActive;
        int combo = scoreManager != null ? scoreManager.CurrentCombo : 0;

        if (isFever)
        {
            speedMultiplier = 3.5f;
            targetColor = new Color(1f, 0.5f, 0f, 0.12f); // Fever: 激しく流れるゴールド
        }
        else if (combo >= 15)
        {
            speedMultiplier = 2.2f;
            targetColor = new Color(1f, 0f, 0.6f, 0.08f); // 15コンボ以上: 高速マゼンタ
        }
        else if (combo >= 5)
        {
            speedMultiplier = 1.5f;
            targetColor = new Color(0.6f, 0f, 1f, 0.06f); // 5-14コンボ: 中速パープル
        }

        // カラーを滑らかに補間
        currentColor = Color.Lerp(currentColor, targetColor, dt * 5f);

        // パーティクルの上昇移動処理
        foreach (var p in particles)
        {
            p.y += p.baseSpeed * speedMultiplier * dt;
            
            // 画面上部に抜けたら下から再出現
            if (p.y > 1050f)
            {
                p.y = -1050f;
                p.x = Random.Range(-540f, 540f);
            }

            p.rect.anchoredPosition = new Vector2(p.x, p.y);
            p.image.color = currentColor;
        }

        // タップ時の背景波紋（インタラクション）
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 localPos;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(containerRect, Input.mousePosition, null, out localPos))
            {
                SpawnTapRipple(localPos);
            }
        }

        // 波紋のアニメーションとフェードアウト
        for (int i = ripples.Count - 1; i >= 0; i--)
        {
            var r = ripples[i];
            r.timer += dt;
            float progress = r.timer / r.duration;

            if (progress >= 1f)
            {
                Destroy(r.rect.gameObject);
                ripples.RemoveAt(i);
            }
            else
            {
                float scale = Mathf.Lerp(0.1f, r.targetScale, progress);
                r.rect.localScale = new Vector3(scale, scale, 1f);

                Color c = r.image.color;
                c.a = Mathf.Lerp(0.15f, 0f, progress);
                r.image.color = c;
            }
        }
    }

    private void SpawnTapRipple(Vector2 pos)
    {
        GameObject rObj = new GameObject("TapRipple");
        rObj.transform.SetParent(containerRect, false);
        RectTransform rect = rObj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(120f, 120f);
        rect.localEulerAngles = new Vector3(0f, 0f, 45f); // 45度傾けて綺麗なダイヤ型にする

        UnityEngine.UI.Image img = rObj.AddComponent<UnityEngine.UI.Image>();
        img.raycastTarget = false;

        // タップされた瞬間の背景色に合わせたフェードダイヤ
        Color rippleColor = currentColor;
        rippleColor.a = 0.15f;
        img.color = rippleColor;

        ripples.Add(new TapRipple
        {
            rect = rect,
            image = img,
            timer = 0f,
            duration = 0.4f,
            targetScale = Random.Range(3f, 4.5f)
        });
    }
}
"""

content += background_manager_class

# Write back
with open(path, 'w', encoding='utf-8') as f:
    f.write(content)

print("Game Background Manager added successfully")
