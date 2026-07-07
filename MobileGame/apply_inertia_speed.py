import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# 1. Add currentSpeedMultiplier field
old_fields = """    private ScoreManager scoreManager;
    private RectTransform containerRect;
    private Color currentColor = new Color(0f, 0.8f, 1f, 0.05f); // 初期カラーのベース"""

new_fields = """    private ScoreManager scoreManager;
    private RectTransform containerRect;
    private Color currentColor = new Color(0f, 0.8f, 1f, 0.05f); // 初期カラーのベース
    private float currentSpeedMultiplier = 1f; // 現在の慣性スピード倍率"""

content = content.replace(old_fields, new_fields)

# 2. Update Update method with Lerp speed multiplier
old_update_speed = """        // コンボ数やFever状態に応じて背景のスピードとカラーを動的に変化させる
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
            p.y += p.baseSpeed * speedMultiplier * dt;"""

new_update_speed = """        // コンボ数やFever状態に応じて背景のスピードとカラーを動的に変化させる
        float targetSpeedMultiplier = 1f;
        Color targetColor = new Color(0f, 0.8f, 1f, 0.05f); // 0-4コンボ: シアン

        bool isFever = FeverManager.Instance != null && FeverManager.Instance.IsFeverActive;
        int combo = scoreManager != null ? scoreManager.CurrentCombo : 0;

        if (isFever)
        {
            targetSpeedMultiplier = 3.5f;
            targetColor = new Color(1f, 0.5f, 0f, 0.12f); // Fever: ゴールド
        }
        else if (combo >= 15)
        {
            targetSpeedMultiplier = 2.2f;
            targetColor = new Color(1f, 0f, 0.6f, 0.08f); // 15コンボ以上: マゼンタ
        }
        else if (combo >= 5)
        {
            targetSpeedMultiplier = 1.5f;
            targetColor = new Color(0.6f, 0f, 1f, 0.06f); // 5-14コンボ: パープル
        }

        // 加減速に慣性を加える（加速は鋭く、減速は余韻を残してゆっくりと）
        float lerpRate = (targetSpeedMultiplier > currentSpeedMultiplier) ? 8f : 2f;
        currentSpeedMultiplier = Mathf.Lerp(currentSpeedMultiplier, targetSpeedMultiplier, dt * lerpRate);

        // カラーを滑らかに補間
        currentColor = Color.Lerp(currentColor, targetColor, dt * 5f);

        // パーティクルの上昇移動処理（3層それぞれ異なるベーススピードで動くため、パララックスになります）
        foreach (var p in particles)
        {
            p.y += p.baseSpeed * currentSpeedMultiplier * dt;"""

# Normalize windows line endings just in case
content_normalized = content.replace("\r\n", "\n")
old_update_speed_normalized = old_update_speed.replace("\r\n", "\n")
new_update_speed_normalized = new_update_speed.replace("\r\n", "\n")

if old_update_speed_normalized in content_normalized:
    content_normalized = content_normalized.replace(old_update_speed_normalized, new_update_speed_normalized)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(content_normalized.replace("\n", "\r\n"))
    print("Inertia speed scaling applied successfully")
else:
    print("Error: Could not find old Update speed block in GameDirector.cs")
