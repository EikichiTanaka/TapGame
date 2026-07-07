import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Normalize windows line endings just in case
content_norm = content.replace("\r\n", "\n")

# 1. Add TapSpark struct after TapRipple struct
old_struct = """    private class TapRipple
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float timer;
        public float duration;
        public float targetScale;
    }"""

new_struct = """    private class TapRipple
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float timer;
        public float duration;
        public float targetScale;
    }

    private class TapSpark
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public Vector2 velocity;
        public float timer;
        public float duration;
        public float baseAlpha;
    }"""

# 2. Add sparks list field
old_fields = "private System.Collections.Generic.List<TapRipple> ripples = new System.Collections.Generic.List<TapRipple>();"
new_fields = "private System.Collections.Generic.List<TapRipple> ripples = new System.Collections.Generic.List<TapRipple>();\n    private System.Collections.Generic.List<TapSpark> sparks = new System.Collections.Generic.List<TapSpark>();"

# 3. Add spark update loop inside Update method (right after ripple update loop)
old_ripple_update = """        // 波紋のアニメーションとフェードアウト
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
        }"""

new_ripple_update = """        // 波紋のアニメーションとフェードアウト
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

        // 火花（スパーク）のアニメーションと移動
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            var s = sparks[i];
            s.timer += dt;
            float progress = s.timer / s.duration;

            if (progress >= 1f)
            {
                Destroy(s.rect.gameObject);
                sparks.RemoveAt(i);
            }
            else
            {
                // 放射移動
                s.rect.anchoredPosition += s.velocity * dt;
                
                // 収縮
                float scale = Mathf.Lerp(1.0f, 0.1f, progress);
                s.rect.localScale = new Vector3(scale, scale, 1f);

                // 急速フェード
                Color c = s.image.color;
                c.a = Mathf.Lerp(s.baseAlpha, 0f, progress);
                s.image.color = c;
            }
        }"""

# 4. Spawn sparks in SpawnTapRipple
old_spawn_ripple = """        ripples.Add(new TapRipple
        {
            rect = rect,
            image = img,
            timer = 0f,
            duration = 0.4f,
            targetScale = Random.Range(3f, 4.5f)
        });"""

new_spawn_ripple = """        ripples.Add(new TapRipple
        {
            rect = rect,
            image = img,
            timer = 0f,
            duration = 0.4f,
            targetScale = Random.Range(3f, 4.5f)
        });

        // タップ位置から6個の極小スパークを射出して飛び散らせる
        for (int i = 0; i < 6; i++)
        {
            GameObject sObj = new GameObject("TapSpark");
            sObj.transform.SetParent(containerRect, false);
            RectTransform sRect = sObj.AddComponent<RectTransform>();
            sRect.anchoredPosition = pos;
            
            float size = Random.Range(6f, 12f);
            sRect.sizeDelta = new Vector2(size, size);
            sRect.localEulerAngles = new Vector3(0f, 0f, Random.Range(0f, 90f));

            UnityEngine.UI.Image sImg = sObj.AddComponent<UnityEngine.UI.Image>();
            sImg.raycastTarget = false;
            
            Color sparkColor = currentColor;
            sparkColor.a = 0.25f; // 少しクッキリ表示
            sImg.color = sparkColor;

            // 放射状の方向と速度を設定
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(100f, 300f);
            Vector2 velocity = new Vector2(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed);

            sparks.Add(new TapSpark
            {
                rect = sRect,
                image = sImg,
                velocity = velocity,
                timer = 0f,
                duration = Random.Range(0.25f, 0.4f),
                baseAlpha = 0.25f
            });
        }"""

# Apply substitutions in normalized content
if old_struct.replace("\r\n", "\n") in content_norm:
    content_norm = content_norm.replace(old_struct.replace("\r\n", "\n"), new_struct.replace("\r\n", "\n"))
else:
    print("Error: struct not found")

if old_fields.replace("\r\n", "\n") in content_norm:
    content_norm = content_norm.replace(old_fields.replace("\r\n", "\n"), new_fields.replace("\r\n", "\n"))
else:
    print("Error: fields not found")

if old_ripple_update.replace("\r\n", "\n") in content_norm:
    content_norm = content_norm.replace(old_ripple_update.replace("\r\n", "\n"), new_ripple_update.replace("\r\n", "\n"))
else:
    print("Error: ripple update not found")

if old_spawn_ripple.replace("\r\n", "\n") in content_norm:
    content_norm = content_norm.replace(old_spawn_ripple.replace("\r\n", "\n"), new_spawn_ripple.replace("\r\n", "\n"))
else:
    print("Error: spawn ripple not found")

with open(path, 'w', encoding='utf-8') as f:
    f.write(content_norm.replace("\n", "\r\n"))

print("Tap sparks applied successfully")
