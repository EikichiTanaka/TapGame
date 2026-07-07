import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\SceneTransitionManager.cs'
with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# 1. Update ShatterShard
old_shard = """    private class ShatterShard
    {
        public RectTransform transform;
        public TriangleImage triangleImage;
        public Vector2 velocity;
        public float angularVelocity;
    }"""
new_shard = """    private class ShatterShard
    {
        public RectTransform transform;
        public TriangleImage triangleImage;
        public Vector2 velocity;
        public Vector3 angularVelocity3D;
    }"""
content = content.replace(old_shard, new_shard)

# 2. Update initialization
old_init = """                    float angularVel = Random.Range(-360f, 360f);

                    shards.Add(new ShatterShard
                    {
                        transform = shardRect,
                        triangleImage = graphic,
                        velocity = initialVelocity,
                        angularVelocity = angularVel
                    });"""
new_init = """                    Vector3 angularVel3D = new Vector3(
                        Random.Range(-500f, 500f),
                        Random.Range(-500f, 500f),
                        Random.Range(-360f, 360f)
                    );

                    shards.Add(new ShatterShard
                    {
                        transform = shardRect,
                        triangleImage = graphic,
                        velocity = initialVelocity,
                        angularVelocity3D = angularVel3D
                    });"""
content = content.replace(old_init, new_init)

# 3. Update physics loop and add specular highlight
old_physics = """            for (int i = 0; i < shards.Count; i++)
            {
                if (shards[i].transform != null)
                {
                    shards[i].transform.anchoredPosition += shards[i].velocity * dt;
                    shards[i].velocity.y -= Gravity * dt;
                    shards[i].transform.Rotate(0f, 0f, shards[i].angularVelocity * dt);

                    Color cColor = shards[i].triangleImage.color;
                    cColor.a = 1f - progress;
                    shards[i].triangleImage.color = cColor;
                }
            }"""
new_physics = """            for (int i = 0; i < shards.Count; i++)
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
content = content.replace(old_physics, new_physics)

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)

print('fix_glass successful')
