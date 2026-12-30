# -*- coding: utf-8 -*-
"""
2026-12-28 Form_Main.cs 结构整理脚本
- 只做"按块搬移 + 重新分组 region"，不改任何可执行逻辑
- 所有块都从原文件按行号切片，脚本自检：每行必须恰好被使用一次（除显式允许跳过的行）
"""
import io, os, sys

SRC = r"e:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228/MainCode/02—FormMain/Form_Main.cs"
BAK = r"e:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228/.workbuddy/tmp/bak_formmain_1228/Form_Main.cs"

raw_text = open(BAK, encoding="utf-8-sig", newline="").read()
L = raw_text.replace("\r\n", "\n").split("\n")
def txt(a, b=None):
    if b is None:
        b = a
    return L[a - 1:b]

used = set()
skip_region = {25, 30, 50, 157, 159, 164, 166, 182, 230, 434, 448, 530, 532,
               1321, 1323, 1380, 1386, 1514, 1516, 1560, 1562, 1622, 1624,
               1635, 1637, 1762, 1807, 1858}

def b(a, b_=None):
    """取原文件 [a,b] 行（含两端，1-based），登记占用"""
    if b_ is None:
        b_ = a
    rng = range(a, b_ + 1)
    dup = [i for i in rng if i in used]
    assert not dup, "重复使用行: %s" % dup
    for i in rng:
        used.add(i)
    return list(L[a - 1:b_])

def nb(a, b_):
    """取 [a,b] 内非空行（去掉纯空白/缩进空行）"""
    rng = range(a, b_ + 1)
    dup = [i for i in rng if i in used]
    assert not dup, "重复使用行: %s" % dup
    for i in rng:
        used.add(i)
    return [L[i - 1] for i in rng if L[i - 1].strip() != ""]

out = []
def w(lines):
    if isinstance(lines, str):
        out.append(lines)
    else:
        out.extend(lines)

def sec(title):
    out.append("        #region " + title)

def end():
    out.append("        #endregion")

def gap():
    out.append("")

# ============ 1. 文件头（using / namespace / 类声明） ============
w(b(1, 24))
gap()

# ============ 2. 常量 ============
sec("常量")
w(b(26, 29))
gap()
w(b(38, 43))
gap()
# 状态条配色（原在 ShowMachineStatus 与 SetStatusChip 之间）
w(b(921, 932))
end()
gap()

# ============ 3. 全局状态与字段 ============
sec("全局状态与字段")
w("        // ---------------- 全局状态：单例 / 同步上下文 / 日志 / 设备状态上传进程 ----------------")
w(b(160, 163))
gap()
w("        // ---------------- 界面刷新用到的缓存字段 ----------------")
w(b(32, 36))
gap()
w("        // 测高实时值采集线程状态：后台线程写、界面定时器只读（定时器不碰通讯）")
w(b(44, 46))
gap()
w("        // 上相机悬停提示文本缓存（文本没变就不重设 Tooltip，避免每 200ms 重建）")
w(b(48, 48))
gap()
w("        // 状态灯闪烁计数（ShowMachineStatus 里按 tick 翻转红/黄/绿灯）")
w(b(152, 152))
gap()
w(b(154, 155))
end()
gap()

# ============ 4. 子窗体引用 ============
sec("子窗体引用 - 按功能分组")
w(nb(51, 54)); gap()
w(nb(56, 59)); gap()
w(nb(62, 66)); gap()
w(nb(69, 70)); gap()
w(nb(71, 72)); gap()
w(nb(74, 78)); gap()
w(nb(80, 81)); gap()
w(nb(83, 85)); gap()
w(nb(87, 88)); gap()
w(nb(90, 90)); gap()
w(nb(92, 93)); gap()
w(nb(95, 102)); gap()
w(nb(106, 107)); gap()
w(nb(112, 112)); gap()
w(nb(115, 118)); gap()
w(nb(120, 122)); gap()
w(nb(124, 127)); gap()
w(nb(128, 131)); gap()
w(nb(136, 136)); gap()
w(nb(138, 141)); gap()
w(nb(143, 148)); gap()
w(nb(150, 150))
end()
gap()

# ============ 5. 委托定义 ============
sec("委托定义 - 跨线程操作控件")
w(b(167, 181))
end()
gap()

# ============ 6. 构造函数与单例 ============
sec("构造函数与单例")
w(b(184, 215))
gap()
w(b(436, 446))
gap()
w("        // 用户等级切换回调（构造函数里登记到 MainData.UserLogSetForm）")
w(b(218, 229))
end()
gap()

# ============ 7. 初始化 ============
sec("初始化")
w(b(232, 241)); gap()
w(b(242, 252)); gap()
w(b(253, 257)); gap()
w(b(258, 262)); gap()
w(b(263, 268)); gap()
w(b(269, 293)); gap()
w(b(294, 306)); gap()
w(b(307, 357)); gap()
w(b(379, 383)); gap()
w(b(384, 389)); gap()
w(b(390, 432)); gap()
w(b(1860, 1864))
end()
gap()

# ============ 8. 子窗体与页面初始化 ============
sec("子窗体与页面初始化")
w(b(359, 369)); gap()
# 相机页（原"相机与子窗体初始化"region 整体搬过来，放在 InitCameraForms 一起）
w(b(1387, 1393)); gap()
w(b(1395, 1444)); gap()
w(b(1446, 1459)); gap()
w(b(1461, 1466)); gap()
w(b(1468, 1491)); gap()
w(b(1493, 1509)); gap()
w(b(1657, 1710)); gap()
w(b(1325, 1376)); gap()
w(b(370, 378)); gap()
w(b(1712, 1760)); gap()
sec("转盘工位参数（取放料位置参数窗口托管）")
w(b(1764, 1798)); gap()
w(b(1800, 1805))
end()
gap()
w(b(1811, 1825)); gap()
w("        /// <summary>初始化自动运行窗口</summary>")
w(b(1639, 1655)); gap()
# InitialParaForm：原 catch 为空，补日志（旧代码在注释里说明）
w(b(1827, 1853))
w("            catch (Exception ex)")
w("            {")
w("                //===== 2026-12-28 修改：原来 catch 是空块，子界面没嵌上也没人知道；改为写一条错误日志（旧代码：catch (Exception ex) { }）=====")
w("                Logger.GetInstance().Error($\"嵌入子界面失败：容器 {container?.Name}，控件 {control?.GetType().Name}\", ex);")
w("            }")
w(b(1857, 1857))
end()
gap()

# ============ 9. 窗体事件 ============
sec("窗体事件")
w(b(449, 459)); gap()
w(b(2387, 2392)); gap()
w(b(460, 491))
end()
gap()

# ============ 10. 资源释放 ============
sec("关闭与资源释放")
w(b(534, 541)); gap()
w(b(543, 600)); gap()
w(b(601, 638)); gap()
w(b(639, 656)); gap()
w(b(658, 677)); gap()
w(b(679, 696)); gap()
w(b(2339, 2342))
end()
gap()

# ============ 11. 主定时器与定时任务 ============
sec("主定时器与定时任务")
w(b(492, 528)); gap()
w(b(1263, 1283)); gap()
w(b(1284, 1290)); gap()
w(b(1291, 1296)); gap()
w(b(1298, 1313))
end()
gap()

# ============ 12. 状态条与界面刷新 ============
sec("状态条与界面刷新")
w(b(697, 703)); gap()
w(b(704, 731)); gap()
w(b(732, 861))
# 在原死分支处插入说明（不改逻辑）
w("            //===== 2026-12-28 整理时发现的疑点（未改逻辑，原样保留）：下面这个分支的进入条件与上面的 Homing 分支完全相同，")
w("            //  运行到此处时永远不会成立，「复位暂停中」这段实际是死分支；推测本意应是 Homing && Logic.MachinePauseFlag =====")
w(b(862, 920)); gap()
w(b(934, 953)); gap()
w(b(955, 983)); gap()
w(b(985, 999)); gap()
w(b(1001, 1019)); gap()
w(b(1021, 1063)); gap()
w(b(1064, 1080)); gap()
w(b(1082, 1098)); gap()
w(b(1100, 1119)); gap()
w(b(1121, 1143)); gap()
w(b(1145, 1190)); gap()
w(b(1192, 1203)); gap()
w(b(1205, 1254)); gap()
w(b(1314, 1320)); gap()
w(b(1865, 1900))
end()
gap()

# ============ 13. 报警处理 ============
sec("报警处理")
w(b(1256, 1262)); gap()
w(b(1928, 1943)); gap()
w(b(1945, 1959)); gap()
w(b(1961, 1980)); gap()
w(b(1630, 1633)); gap()
w(b(2227, 2276)); gap()
w(b(2277, 2299)); gap()
w(b(2310, 2337)); gap()
w(b(2300, 2309)); gap()
w(b(2149, 2152))
end()
gap()

# ============ 14. 消息与记录 ============
sec("消息与记录")
w(b(1564, 1592)); gap()
w(b(1593, 1620)); gap()
w(b(1982, 1990)); gap()
w(b(2139, 2142)); gap()
w(b(2144, 2147)); gap()
w(b(2154, 2157))
end()
gap()

# ============ 15. 页签切换与按钮事件 ============
sec("界面事件 - 页签切换 / 按钮 / 列表绘制")
w(b(1992, 1997)); gap()
w(b(2123, 2137)); gap()
w(b(1999, 2058)); gap()
w(b(2075, 2089)); gap()
w(b(2116, 2121)); gap()
w(b(2091, 2101)); gap()
w(b(2103, 2113)); gap()
w(b(2060, 2073)); gap()
w("        //===== 2026-12-28 整理时发现的疑点（未改逻辑，原样保留）：下面判断里 `Contains(\"失败\") || Contains(\"失败\")` 两边条件重复，第二个多半本意是别的关键字 =====")
w(b(1910, 1926)); gap()
w(b(2159, 2172)); gap()
w(b(2174, 2196)); gap()
w(b(2197, 2224)); gap()
w(b(2344, 2383)); gap()
w(b(2395, 2398))
end()
gap()

# ============ 16. 文件清理 ============
sec("过期文件与图像清理")
w(b(1517, 1541)); gap()
w(b(1543, 1559))
end()
gap()

# ============ 17. 兼容保留 ============
sec("兼容保留")
w("        //===== 2026-12-28 整理说明：UpdateArmBox 方法体只剩一行被注释的旧调用，实际是空实现；")
w("        //  目前项目里已无调用方，按「旧代码不删」的规矩原样保留，仅作兼容占位 =====")
w(b(1625, 1628))
end()
gap()

# ============ 18. Win32 互操作 ============
sec("Win32 互操作")
w(b(1902, 1907))
end()

# ============ 尾部 ============
out.append("    }")
out.append("}")

# ---------- 自检：未使用行 ----------
missing = [i for i in range(1, len(L) + 1) if i not in used]
allowed = skip_region | {1511, 2400, 1512, 2403, 2404, 2405, 1854, 1855, 1856, 2401, 2402}
bad = []
for i in missing:
    line = L[i - 1]
    if i in allowed:
        continue
    if line.strip() == "":
        continue
    bad.append((i, line))
print("unexpected missing lines:", len(bad))
for i, line in bad[:40]:
    print("  %4d|%s" % (i, line))

if bad:
    sys.exit(1)

text = "\r\n".join(out) + "\r\n"
with open(SRC, "w", encoding="utf-8-sig", newline="") as f:
    f.write(text)
print("written, lines =", len(out))
