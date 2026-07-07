import sys

feedback_mgr_path = r'D:\TapGame\MobileGame\Assets\Scripts\FeedbackManager.cs'
game_scene_path = r'D:\TapGame\MobileGame\Assets\Scenes\Game.unity'

# 1. Update FeedbackManager.cs
with open(feedback_mgr_path, 'r', encoding='utf-8') as f:
    code = f.read()

code_norm = code.replace("\r\n", "\n").replace("\r", "")

old_field = "[SerializeField] private RectTransform canvasTransform = default;"
new_field = "[SerializeField] private GameObject tapEffectPrefab = default;\n    [SerializeField] private RectTransform canvasTransform = default;"

code_norm = code_norm.replace(old_field, new_field)

old_spawn = """        // ユーザーの要望により、タップ時のパーティクルエフェクト（tapEffectPrefab）の生成は削除しました。"""
new_spawn = """        // タップ時のひし形パーティクルエフェクト（tapEffectPrefab）を生成する
        if (tapEffectPrefab != null && canvasTransform != null)
        {
            GameObject effectObj = Instantiate(tapEffectPrefab, canvasTransform);
            effectObj.transform.position = position;
            TapEffect te = effectObj.GetComponent<TapEffect>();
            if (te != null)
            {
                te.Initialize(color);
            }
        }"""

code_norm = code_norm.replace(old_spawn, new_spawn)

with open(feedback_mgr_path, 'w', encoding='utf-8') as f:
    f.write(code_norm)

# 2. Update Game.unity
with open(game_scene_path, 'r', encoding='utf-8') as f:
    scene = f.read()

scene_norm = scene.replace("\r\n", "\n").replace("\r", "")

old_yaml = """  floatingTextPrefab: {fileID: 2653101489880651685, guid: 84cf128f3ee6cf34a8be5dc0a371d302, type: 3}
  canvasTransform: {fileID: 1873937872}"""

new_yaml = """  floatingTextPrefab: {fileID: 2653101489880651685, guid: 84cf128f3ee6cf34a8be5dc0a371d302, type: 3}
  tapEffectPrefab: {fileID: 2792291640512002835, guid: b8d703e857484594383ffd9226e111b0, type: 3}
  canvasTransform: {fileID: 1873937872}"""

scene_norm = scene_norm.replace(old_yaml, new_yaml)

with open(game_scene_path, 'w', encoding='utf-8') as f:
    f.write(scene_norm)

print("Tap effect restored successfully!")
