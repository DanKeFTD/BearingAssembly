# -*- coding: utf-8 -*-
# 2026-12-28 删除 A6GreasePos / B6GreasePos 里无用的旧单点测高字段 MeasureX/Y/Z
#   - 字段声明、WritePara 写 ini、ReadPara 读 ini 全部注释保留
#   - 模板 StationPara.ini（GBK 无 BOM + CRLF）删除对应 9 个旧键
import io, re, os

root = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1228"
cs = os.path.join(root, r"MainCode\03—FormStation\MovePara\FormABStationPara\ABStationPara.cs")

raw = open(cs, 'rb').read()
assert raw[:3] == b'\xef\xbb\xbf', "expect UTF-8 BOM"
text = raw.decode('utf-8-sig')
lines = text.split('\r\n')
assert len(lines) > 1200

def find_line(lines, start, end, pattern):
    for i in range(start, end):
        if re.search(pattern, lines[i]):
            return i
    return -1

classes = [
    ("A6GreasePos", "public class A6GreasePos", "public class AToBMovePos"),
    ("B6GreasePos", "public class B6GreasePos", "public class B8FilpPos"),
]

MARK_DECL = "//===== 2026-12-28 修改：删除测高位置字段 MeasureX/Y/Z（测高已改为 HighMeasureList 多点表格，这组旧单点字段全项目无引用；旧代码保留在下面注释里）====="
MARK_WRITE = "//===== 2026-12-28 修改：不再写 MeasureX/Y/Z（字段已删，旧代码保留在下面注释里）====="
MARK_READ = "//===== 2026-12-28 修改：不再读 MeasureX/Y/Z（字段已删，旧代码保留在下面注释里）====="

# 从后往前处理，避免行号偏移；但 B6 在后先处理
for name, start_pat, end_pat in reversed(classes):
    s = find_line(lines, 0, len(lines), r'^\s*' + re.escape(start_pat))
    e = find_line(lines, s, len(lines), r'^\s*' + re.escape(end_pat))
    assert s >= 0 and e > s, name

    def comment_group(idx_list, mark):
        # 按行号从大到小插入，保持原行加 // 前缀
        for i in sorted(idx_list, reverse=True):
            lines[i] = '//' + lines[i]
        lines.insert(min(idx_list), mark)

    # 1) 字段声明
    idx = [find_line(lines, s, e, r'^\s*public double MeasureX \{ get; set; \} = 0;\s*//测高位置$')]
    assert idx[0] >= 0, name + ' decl X'
    idx.append(idx[0] + 1)
    idx.append(idx[0] + 2)
    assert re.match(r'^\s*public double MeasureY \{ get; set; \} = 0;\s*$', lines[idx[1]]), name + ' decl Y'
    assert re.match(r'^\s*public double MeasureZ \{ get; set; \} = 0;\s*$', lines[idx[2]]), name + ' decl Z'
    comment_group(idx, MARK_DECL)
    e += 4

    # 2) WritePara
    s2 = find_line(lines, s, e, r'^\s*public bool WritePara\(string strPath2\)')
    idx = [find_line(lines, s2, e, r'^\s*IniOperate\.Write\(strSection, "MeasureX", MeasureX\.ToString\(\), strPath\);$')]
    assert idx[0] >= 0, name + ' write X'
    idx.append(idx[0] + 1)
    idx.append(idx[0] + 2)
    assert '"MeasureY"' in lines[idx[1]] and '"MeasureZ"' in lines[idx[2]]
    comment_group(idx, MARK_WRITE)
    e += 4

    # 3) ReadPara
    s3 = find_line(lines, s, e, r'^\s*public bool ReadPara\(string strPath2\)')
    idx = [find_line(lines, s3, e, r'^\s*MeasureX = IniOperate\.Read_double\(strSection, "MeasureX", strPath\);$')]
    assert idx[0] >= 0, name + ' read X'
    idx.append(idx[0] + 1)
    idx.append(idx[0] + 2)
    assert '"MeasureY"' in lines[idx[1]] and '"MeasureZ"' in lines[idx[2]]
    comment_group(idx, MARK_READ)
    print(name, 'done')

out = '\r\n'.join(lines)
open(cs, 'wb').write(b'\xef\xbb\xbf' + out.encode('utf-8'))

# ---- 模板 StationPara.ini：删 A6GreasePos / B6GreasePos / A3GluePos 下的 MeasureX/Y/Z ----
ini = os.path.join(root, r"x64\Debug\ProductParameter\模板\StationPara.ini")
raw = open(ini, 'rb').read()
assert raw[:3] != b'\xef\xbb\xbf'
itxt = raw.decode('gbk')
ilines = itxt.split('\r\n')
sec = ''
removed = []
res = []
for ln in ilines:
    st = ln.strip()
    if st.startswith('[') and st.endswith(']'):
        sec = st[1:-1]
    if sec in ('A6GreasePos', 'B6GreasePos', 'A3GluePos') and re.match(r'^Measure[XYZ]=', st):
        removed.append(sec + '.' + st)
        continue
    res.append(ln)
open(ini, 'wb').write('\r\n'.join(res).encode('gbk'))
print('ini removed:', removed)
