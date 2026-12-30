import re
p = r"MainCode/03—FormStation/Control_QuickOpe.Designer.cs"
raw = open(p, 'rb').read()
print('BOM', raw[:3] == b'\xef\xbb\xbf', 'CRLF', raw.count(b'\r\n') == raw.count(b'\n'), 'lines', raw.count(b'\n'))
t = raw[3:].decode('utf-8')
s = re.sub(r'@"(?:[^"]|"")*"', '""', t, flags=re.S)
s = re.sub(r'"((?:\\.|[^"\\])*)"', '""', s)
s = re.sub(r"//[^\n]*", '', s)
s = re.sub(r'/\*.*?\*/', '', s, flags=re.S)
print('braces', s.count('{'), s.count('}'), 'parens', s.count('('), s.count(')'))
print('bad FromArgb remaining:', len(re.findall(r'\(byte\)\(\d+,', t)))
i_decl = t.find('private DevComponents.DotNetBar.TabControl tabControl_Quick;')
i_disp = t.find('protected override void Dispose')
print('fields before Dispose:', 0 < i_decl < i_disp)
# 颜色写法统计
from collections import Counter
forms = re.findall(r'System\.Drawing\.Color\.FromArgb\([^;\n]*\);', t)
c = Counter(re.sub(r'\d+', 'N', f) for f in forms)
for k, v in c.items():
    print('  ', v, k[:120])
