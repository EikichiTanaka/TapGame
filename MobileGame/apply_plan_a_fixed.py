import sys
import os

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Remove everything after TitleUIManager class
split_marker = "\n/// <summary>\n/// タイトル画面の背景を動的に生成"
if split_marker in content:
    content = content.split(split_marker)[0]

# Now append the new Plan A TitleBackgroundManager (Fixed UI overlay)
new_manager = """
/// <summary>
/// タイトル画面の背景を動的に生成し、アーケードライクな「浮遊するターゲット（案A）」の演出を行うクラス
/// 既存のUIを隠さないよう、既存Canvasの最背面に配置します。
/// </summary>
public class TitleBackgroundManager : MonoBehaviour
{
    private class FloatingTarget
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float floatSpeed;
        public float wobbleSpeed;
        public float wobbleAmount;
        public float rotationSpeed;
        public float timeOffset;
    }

    private FloatingTarget[] targets;
    private int targetCount = 20;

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
    }

    private void Update()
    {
        if (targets == null) return;

        float dt = Time.deltaTime;
        float time = Time.time;

        for (int i = 0; i < targets.Length; i++)
        {
            var t = targets[i];
            
            // 上方向への移動
            Vector2 pos = t.rect.anchoredPosition;
            pos.y += t.floatSpeed * dt;
            
            // X軸方向のゆらぎ（サイン波）
            float wobble = Mathf.Sin((time + t.timeOffset) * t.wobbleSpeed) * t.wobbleAmount * dt;
            pos.x += wobble;

            // 画面上部へ抜けたら下から再出現
            if (pos.y > 1500f)
            {
                pos.y = -1500f;
                pos.x = Random.Range(-600f, 600f);
            }

            t.rect.anchoredPosition = pos;

            // ゆっくり回転させる（スクエア画像がダイヤ型に見えたりする）
            t.rect.Rotate(0f, 0f, t.rotationSpeed * dt);
            
            // アルファ値（透明度）をゆっくり明滅させてホログラム感を出す
            float alpha = 0.02f + Mathf.Abs(Mathf.Sin((time + t.timeOffset) * 0.5f)) * 0.06f;
            Color c = t.image.color;
            c.a = alpha;
            t.image.color = c;
        }
    }
}
"""
content += new_manager

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print('Plan A fixed apply successful')
