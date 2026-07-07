import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\GameDirector.cs'

with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

# Normalize completely to \n first
text = text.replace('\r\n', '\n').replace('\r', '\n')

# Split into lines
lines = text.split('\n')

# Filter out extra blank lines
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

with open(path, 'w', encoding='utf-8') as f:
    f.write(clean_text)

print("Sanitization successful")
