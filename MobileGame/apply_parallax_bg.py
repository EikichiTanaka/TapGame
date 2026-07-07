import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Remove the old GameBackgroundManager class from GameDirector.cs
split_marker = "\n/// <summary>\n/// ゲーム画面の動的かつインタラクティブな背景演出を管理するクラス"
if split_marker in content:
    content = content.split(split_marker)[0]

new_manager = """
/// <summary>
/// ゲーム画面の動的かつインタラクティブな背景演出を管理するクラス
/// タップに反応する波紋（ダイヤ型）や、3層のパララックス（多重スクロール）によるスピードラインパーティクルを生成します。
/// </summary>
public class GameBackgroundManager : MonoBehaviour
{
    private class ParticleLine
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float baseSpeed;
        public float baseAlpha;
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
    private Color currentColor = new Color(0f, 0.8f, 1f, 0.05f); // 初期カラーのベース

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

        // 3層のパララックス（多重スクロール）で計45本のパーティクルを生成します。
        
        // 1. 奥のレイヤー（15本：細い、短い、遅い、暗い）
        for (int i = 0; i < 15; i++)
        {
            CreateParticle(bgContainer.transform, 
                           width: Random.Range(1f, 2.5f), 
                           height: Random.Range(20f, 60f), 
                           speed: Random.Range(60f, 150f), 
                           alpha: 0.02f);
        }

        // 2. 中間のレイヤー（20本：普通、普通、中速、普通）
        for (int i = 0; i < 20; i++)
        {
            CreateParticle(bgContainer.transform, 
                           width: Random.Range(3f, 5f), 
                           height: Random.Range(70f, 150f), 
                           speed: Random.Range(180f, 320f), 
                           alpha: 0.05f);
        }

        // 3. 手前のレイヤー（10本：太い、長い、高速、明るい）
        for (int i = 0; i < 10; i++)
        {
            CreateParticle(bgContainer.transform, 
                           width: Random.Range(6f, 9f), 
                           height: Random.Range(180f, 280f), 
                           speed: Random.Range(380f, 550f), 
                           alpha: 0.08f);
        }
    }

    private void CreateParticle(Transform parent, float width, float height, float speed, float alpha)
    {
        GameObject pObj = new GameObject("ParticleLine");
        pObj.transform.SetParent(parent, false);
        RectTransform rect = pObj.AddComponent<RectTransform>();
        
        rect.sizeDelta = new Vector2(width, height);
        
        float startX = Random.Range(-540f, 540f);
        float startY = Random.Range(-1050f, 1050f);
        rect.anchoredPosition = new Vector2(startX, startY);

        UnityEngine.UI.Image img = pObj.AddComponent<UnityEngine.UI.Image>();
        img.raycastTarget = false;

        Color initColor = currentColor;
        initColor.a = alpha;
        img.color = initColor;

        particles.Add(new ParticleLine
        {
            rect = rect,
            image = img,
            baseSpeed = speed,
            baseAlpha = alpha,
            x = startX,
            y = startY
        });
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
            targetColor = new Color(1f, 0.5f, 0f, 0.12f); // Fever: ゴールド
        }
        else if (combo >= 15)
        {
            speedMultiplier = 2.2f;
            targetColor = new Color(1f, 0f, 0.6f, 0.08f); // 15コンボ以上: マゼンタ
        }
        else if (combo >= 5)
        {
            speedMultiplier = 1.5f;
            targetColor = new Color(0.6f, 0f, 1f, 0.06f); // 5-14コンボ: パープル
        }

        // カラーを滑らかに補間
        currentColor = Color.Lerp(currentColor, targetColor, dt * 5f);

        // パーティクルの上昇移動処理（3層それぞれ異なるベーススピードで動くため、パララックスになります）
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

            // ベースの不透明度を活かしたまま、全体の色合いとFever時の明るさスケールを反映
            Color c = currentColor;
            c.a = p.baseAlpha * (currentColor.a / 0.05f);
            p.image.color = c;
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

content += new_manager

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)

print("Parallax background applied successfully")
