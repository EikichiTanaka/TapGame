import sys
import os

title_mgr_path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleUIManager.cs'
bg_mgr_path = r'D:\TapGame\MobileGame\Assets\Scripts\TitleBackgroundManager.cs'

with open(title_mgr_path, 'r', encoding='utf-8') as f:
    title_mgr = f.read()

with open(bg_mgr_path, 'r', encoding='utf-8') as f:
    bg_mgr = f.read()

# Add UnityEngine.UI if not there
if 'using UnityEngine.UI;' not in title_mgr:
    title_mgr = 'using UnityEngine.UI;\n' + title_mgr

# Strip out the 'using' from bg_mgr so we don't have duplicates in the middle of the file
bg_mgr = bg_mgr.replace('using UnityEngine;\n', '').replace('using UnityEngine.UI;\n', '')

# Append
title_mgr += '\n' + bg_mgr

with open(title_mgr_path, 'w', encoding='utf-8') as f:
    f.write(title_mgr)

# Delete the standalone file
os.remove(bg_mgr_path)
print('Merge successful')
