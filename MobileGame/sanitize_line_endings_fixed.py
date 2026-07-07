import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

# Replace \r\n with \n, and then remove ALL remaining \r (instead of converting them to \n)
text = text.replace('\r\n', '\n').replace('\r', '')

# Now clean up consecutive blank lines (allow at most one blank line in a row)
lines = text.split('\n')
clean_lines = []
last_was_blank = False
for line in lines:
    is_blank = (line.strip() == "")
    if is_blank:
        if not last_was_blank:
            clean_lines.append("")
            last_was_blank = True
    else:
        clean_lines.append(line)
        last_was_blank = False

clean_text = '\n'.join(clean_lines)

# Write it out
with open(path, 'w', encoding='utf-8') as f:
    f.write(clean_text)

print("Sanitization fixed successfully")
