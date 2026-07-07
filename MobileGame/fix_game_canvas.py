import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

content_norm = content.replace("\r\n", "\n").replace("\r", "")

old_block = """    private void Start()
    {
        Canvas existingCanvas = FindObjectOfType<Canvas>();
        if (existingCanvas == null) return;"""

new_block = """    private void Start()
    {
        Canvas existingCanvas = null;
        foreach (Canvas c in FindObjectsOfType<Canvas>())
        {
            if (c.gameObject.scene.name != "DontDestroyOnLoad")
            {
                existingCanvas = c;
                break;
            }
        }
        if (existingCanvas == null) return;"""

if old_block in content_norm:
    content_norm = content_norm.replace(old_block, new_block)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(content_norm.replace("\n", "\r\n"))
    print("Fixed game canvas search successfully")
else:
    print("Error: Target block not found")
