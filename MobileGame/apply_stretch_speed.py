import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# 1. Add stretch logic into Update loop
old_code = """        // 加減速に慣性を加える（加速は鋭く、減速は余韻を残してゆっくりと）
        float lerpRate = (targetSpeedMultiplier > currentSpeedMultiplier) ? 8f : 2f;
        currentSpeedMultiplier = Mathf.Lerp(currentSpeedMultiplier, targetSpeedMultiplier, dt * lerpRate);

        // カラーを滑らかに補間
        currentColor = Color.Lerp(currentColor, targetColor, dt * 5f);

        // パーティクルの上昇移動処理（3層それぞれ異なるベーススピードで動くため、パララックスになります）
        foreach (var p in particles)
        {
            p.y += p.baseSpeed * currentSpeedMultiplier * dt;
            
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
        }"""

new_code = """        // 加減速に慣性を加える（加速は鋭く、減速は余韻を残してゆっくりと）
        float lerpRate = (targetSpeedMultiplier > currentSpeedMultiplier) ? 8f : 2f;
        currentSpeedMultiplier = Mathf.Lerp(currentSpeedMultiplier, targetSpeedMultiplier, dt * lerpRate);

        // スピードに応じて縦方向にストレッチ（モーションブラー効果）をかける
        // 通常(1.0x)からFever(3.5x)の速度変化を、縦方向スケール1.0倍〜1.8倍にマッピング
        float stretchFactor = Mathf.Lerp(1f, 1.8f, (currentSpeedMultiplier - 1f) / 2.5f);

        // カラーを滑らかに補間
        currentColor = Color.Lerp(currentColor, targetColor, dt * 5f);

        // パーティクルの上昇移動処理（3層それぞれ異なるベーススピードで動くため、パララックスになります）
        foreach (var p in particles)
        {
            p.y += p.baseSpeed * currentSpeedMultiplier * dt;
            
            // 画面上部に抜けたら下から再出現
            if (p.y > 1050f)
            {
                p.y = -1050f;
                p.x = Random.Range(-540f, 540f);
            }

            p.rect.anchoredPosition = new Vector2(p.x, p.y);
            
            // UI再構築を避けるため、sizeDeltaではなくlocalScaleを変更（超軽量）
            p.rect.localScale = new Vector3(1f, stretchFactor, 1f);

            // ベースの不透明度を活かしたまま、全体の色合いとFever時の明るさスケールを反映
            Color c = currentColor;
            c.a = p.baseAlpha * (currentColor.a / 0.05f);
            p.image.color = c;
        }"""

# Normalize windows line endings just in case
content_normalized = content.replace("\r\n", "\n")
old_code_normalized = old_code.replace("\r\n", "\n")
new_code_normalized = new_code.replace("\r\n", "\n")

if old_code_normalized in content_normalized:
    content_normalized = content_normalized.replace(old_code_normalized, new_code_normalized)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(content_normalized.replace("\n", "\r\n"))
    print("Motion blur stretch applied successfully")
else:
    print("Error: Could not find old Update loop code block in GameDirector.cs")
