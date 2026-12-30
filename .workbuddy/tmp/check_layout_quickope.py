import re
p = r"MainCode/03—FormStation/Control_QuickOpe.Designer.cs"
t = open(p, 'rb').read()[3:].decode('utf-8')
# 抓取每个控件的 Location/Size
loc = {m.group(1): tuple(map(int, m.group(2).split(', '))) for m in re.finditer(r'this\.(\w+)\.Location = new System\.Drawing\.Point\(([^)]+)\)', t)}
size = {m.group(1): tuple(map(int, m.group(2).split(', '))) for m in re.finditer(r'this\.(\w+)\.Size = new System\.Drawing\.Size\(([^)]+)\)', t)}
font = {m.group(1): m.group(2) for m in re.finditer(r'this\.(\w+)\.Font = new System\.Drawing\.Font\("([^"]+)"', t)}
# 卡片内的子控件
bad = []
for m in re.finditer(r'this\.(p[LR](?:Photo\d|Wait\d|TrayPhoto))\.Controls\.Add\(this\.(\w+)\);', t):
    panel, child = m.group(1), m.group(2)
    pw, ph = size[panel]
    cx, cy = loc[child]; cw, ch = size.get(child, (0, 0))
    if cx + cw > pw - 2 or cy + ch > ph - 2:
        bad.append((panel, child, (cx, cy, cw, ch), (pw, ph)))
print('子控件越界:', bad if bad else '无')
# 页面内纵向排布
for side in ('Left', 'Right'):
    g1 = loc['lblGroupPhoto' + side]; f1 = loc['flowPhoto' + side]; f1s = size['flowPhoto' + side]
    g2 = loc['lblGroupWait' + side]; f2 = loc['flowWait' + side]; f2s = size['flowWait' + side]
    st = loc['lblStatus' + side]
    print(side, '标题1 y=%d, flowPhoto %d..%d, 标题2 y=%d, flowWait %d..%d, 状态 y=%d' % (g1[1], f1[1], f1[1]+f1s[1], g2[1], f2[1], f2[1]+f2s[1], st[1]))
    assert g1[1] < f1[1] < g2[1] < f2[1] and f2[1] + f2s[1] < st[1], side + ' 纵向重叠'
# 卡片高度是否一致、Flow 是否够两行
cards = sorted(k for k in size if re.match(r'p[LR](Photo\d|Wait\d|TrayPhoto)$', k))
print('卡片尺寸:', sorted(set(size[c] for c in cards)))
print('flowWait 一行高:', 132 + 14, '两行:', 2*(132+14), '容器高:', size['flowWaitLeft'][1])
print('flowPhoto 一行高:', 132 + 14, '容器高:', size['flowPhotoLeft'][1])
# 字体档位
from collections import Counter
print('字体档位:', Counter(font.values()))
print('字号清单示例:', {k: v for k, v in list(font.items())[:6]})
