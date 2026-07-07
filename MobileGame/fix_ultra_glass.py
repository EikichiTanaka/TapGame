import sys
import codecs

path = r'D:\TapGame\MobileGame\Assets\Scripts\SceneTransitionManager.cs'
with codecs.open(path, 'r', 'utf-8') as f:
    content = f.read()

# 1. Add DustParticle struct
old_struct = """    private class ShatterShard
    {
        public RectTransform transform;
        public TriangleImage triangleImage;
        public Vector2 velocity;
        public Vector3 angularVelocity3D;
    }"""
new_struct = """    private class ShatterShard
    {
        public RectTransform transform;
        public TriangleImage triangleImage;
        public Vector2 velocity;
        public Vector3 angularVelocity3D;
    }

    private class DustParticle
    {
        public RectTransform transform;
        public UnityEngine.UI.Image image;
        public Vector2 velocity;
        public float lifetime;
        public float maxLifetime;
    }"""
content = content.replace(old_struct, new_struct)

# 2. Add Dust creation and Outline
old_creation_start = """        System.Collections.Generic.List<ShatterShard> shards = new System.Collections.Generic.List<ShatterShard>();

        for (int r = 0; r < GridRows; r++)"""
new_creation_start = """        System.Collections.Generic.List<ShatterShard> shards = new System.Collections.Generic.List<ShatterShard>();
        System.Collections.Generic.List<DustParticle> dusts = new System.Collections.Generic.List<DustParticle>();

        // 粉塵パーティクルの生成
        int dustCount = 80;
        for (int i = 0; i < dustCount; i++)
        {
            GameObject dustObj = new GameObject("Dust", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            dustObj.transform.SetParent(shatterContainer.transform, false);
            RectTransform dustRect = dustObj.GetComponent<RectTransform>();
            dustRect.anchorMin = Vector2.zero;
            dustRect.anchorMax = Vector2.zero;
            dustRect.pivot = new Vector2(0.5f, 0.5f);
            
            Vector2 pos = screenCenter + new Vector2(Random.Range(-screenWidth*0.4f, screenWidth*0.4f), Random.Range(-screenHeight*0.4f, screenHeight*0.4f));
            dustRect.anchoredPosition = pos;
            
            float size = Random.Range(3f, 10f);
            dustRect.sizeDelta = new Vector2(size, size);

            UnityEngine.UI.Image img = dustObj.GetComponent<UnityEngine.UI.Image>();
            img.color = new Color(1f, 1f, 1f, 0f); // 初期は透明
            img.raycastTarget = false;

            Vector2 dir = (pos - screenCenter).normalized;
            Vector2 vel = dir * Random.Range(1000f, 3000f);
            vel.y += Random.Range(300f, 1000f);

            dusts.Add(new DustParticle
            {
                transform = dustRect,
                image = img,
                velocity = vel,
                lifetime = 0f,
                maxLifetime = Random.Range(0.4f, 0.9f)
            });
        }

        for (int r = 0; r < GridRows; r++)"""
content = content.replace(old_creation_start, new_creation_start)

old_outline = """                    TriangleImage graphic = shardObject.GetComponent<TriangleImage>();
                    graphic.texture = screenshotTexture;
                    graphic.raycastTarget = false;
                    for (int j = 0; j < 3; j++)"""
new_outline = """                    TriangleImage graphic = shardObject.GetComponent<TriangleImage>();
                    graphic.texture = screenshotTexture;
                    graphic.raycastTarget = false;
                    
                    // 厚み（断面）の追加
                    UnityEngine.UI.Outline outline = shardObject.AddComponent<UnityEngine.UI.Outline>();
                    outline.effectColor = new Color(0.6f, 0.9f, 1f, 0.5f);
                    outline.effectDistance = new Vector2(1.5f, -1.5f);
                    
                    for (int j = 0; j < 3; j++)"""
content = content.replace(old_outline, new_outline)

# 3. Update physics loop
old_loop = """            for (int i = 0; i < shards.Count; i++)
            {
                if (shards[i].transform != null)
                {
                    shards[i].transform.anchoredPosition += shards[i].velocity * dt;
                    shards[i].velocity.y -= Gravity * dt;
                    
                    // 3Dでランダムに回転（タンブル）させる
                    shards[i].transform.Rotate(shards[i].angularVelocity3D * dt);

                    // --- ガラスらしい質感と反射（スペキュラ）の計算 ---
                    // ベースカラー：少し青みがかった暗めの色（反射した時に本来の明るさに戻るように）
                    Color glassBaseColor = new Color(0.6f, 0.8f, 0.95f, 0.9f);
                    
                    // 破片の現在の3D角度から、光を反射しているか（カメラを向いているか）を疑似計算
                    Vector3 euler = shards[i].transform.localEulerAngles;
                    float specX = Mathf.Abs(Mathf.Sin(euler.x * Mathf.Deg2Rad));
                    float specY = Mathf.Abs(Mathf.Cos(euler.y * Mathf.Deg2Rad));
                    float specular = specX * specY;
                    
                    // ハイライトを鋭くする（8乗カーブ）
                    specular = Mathf.Pow(specular, 8f);

                    // ベース色と完全な白（光の反射）をブレンド
                    Color finalColor = Color.Lerp(glassBaseColor, Color.white, specular);
                    
                    // 時間経過でフェードアウト
                    finalColor.a = finalColor.a * (1f - progress);
                    shards[i].triangleImage.color = finalColor;
                }
            }"""
new_loop = """            // 破片のアップデート
            for (int i = 0; i < shards.Count; i++)
            {
                if (shards[i].transform != null)
                {
                    shards[i].transform.anchoredPosition += shards[i].velocity * dt;
                    shards[i].velocity.y -= Gravity * dt;
                    shards[i].transform.Rotate(shards[i].angularVelocity3D * dt);

                    Color glassBaseColor = new Color(0.6f, 0.8f, 0.95f, 0.9f);
                    
                    Vector3 euler = shards[i].transform.localEulerAngles;
                    float specX = Mathf.Abs(Mathf.Sin(euler.x * Mathf.Deg2Rad));
                    float specY = Mathf.Abs(Mathf.Cos(euler.y * Mathf.Deg2Rad));
                    float specular = specX * specY;
                    float highlight = Mathf.Pow(specular, 8f);

                    // プリズム効果（色収差）
                    Color prismColor = Color.white;
                    if (specular > 0.3f)
                    {
                        float prismPhase = Mathf.Sin(euler.x * 2f * Mathf.Deg2Rad + euler.y * Mathf.Deg2Rad);
                        prismColor.r = Mathf.Clamp01(1f + prismPhase * 0.5f);
                        prismColor.g = Mathf.Clamp01(1f - Mathf.Abs(prismPhase) * 0.2f);
                        prismColor.b = Mathf.Clamp01(1f - prismPhase * 0.5f);
                    }

                    Color finalColor = Color.Lerp(glassBaseColor, prismColor, highlight);
                    finalColor.a = finalColor.a * (1f - progress);
                    shards[i].triangleImage.color = finalColor;

                    UnityEngine.UI.Outline outline = shards[i].transform.GetComponent<UnityEngine.UI.Outline>();
                    if (outline != null)
                    {
                        Color outColor = Color.Lerp(new Color(0.3f, 0.6f, 0.8f, 0.5f), prismColor, highlight);
                        outColor.a = (1f - progress) * 0.8f;
                        outline.effectColor = outColor;
                    }
                }
            }

            // 粉塵のアップデート
            for (int i = 0; i < dusts.Count; i++)
            {
                if (dusts[i].transform != null)
                {
                    dusts[i].lifetime += dt;
                    dusts[i].transform.anchoredPosition += dusts[i].velocity * dt;
                    dusts[i].velocity.y -= Gravity * 0.6f * dt;

                    float lifeRatio = dusts[i].lifetime / dusts[i].maxLifetime;
                    if (lifeRatio < 1f)
                    {
                        // キラキラ点滅しながら消える
                        float alpha = (1f - lifeRatio) * Mathf.Abs(Mathf.Sin(dusts[i].lifetime * 40f));
                        dusts[i].image.color = new Color(1f, 1f, 1f, alpha);
                    }
                    else
                    {
                        dusts[i].image.color = Color.clear;
                    }
                }
            }"""
content = content.replace(old_loop, new_loop)

with codecs.open(path, 'w', 'utf-8') as f:
    f.write(content)

print('Ultra glass fix successful')
