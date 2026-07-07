import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

old_code = """    private void Update()
    {
        if (targets == null) return;

        float dt = Time.deltaTime;"""

new_code = """    private void Update()
    {
        if (targets == null || targets.Length == 0) return;
        
        // 画面遷移などでCanvas（とTargetのRectTransform）が破棄された直後のアクセスを防ぐ
        if (targets[0] == null || targets[0].rect == null) return;

        float dt = Time.deltaTime;"""

content = content.replace(old_code, new_code)

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)
print('Fixed MissingReferenceException in Update')
