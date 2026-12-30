# -*- coding: utf-8 -*-
"""
2026-12-19 停用工位点胶线数据（LinePos / DisLineList）及通用点胶状态机（Logic_Dispense）。
按项目约定：旧代码一律用 // 注释保留，不直接删除。
"""
import io
import os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程/MainCode"


def p(rel):
    return os.path.join(ROOT, rel)


def read(rel):
    return io.open(p(rel), "r", encoding="utf-8-sig", newline="").read()


def write(rel, s):
    io.open(p(rel), "w", encoding="utf-8-sig", newline="").write(s)


def disable_file(rel, title):
    s = read(rel)
    lines = s.split("\r\n")
    marker = "//===== 2026-12-19 修改：" + title + "（旧代码保留在下面注释里）====="
    out = [marker]
    for ln in lines:
        if ln.strip() == "":
            out.append("")
        else:
            out.append("//" + ln)
    write(rel, "\r\n".join(out))
    print("disabled file:", rel, len(lines), "lines")


# ----------------------------------------------------------------------------
# 1. 整文件注释停用
# ----------------------------------------------------------------------------
disable_file(
    r"03—FormStation\MovePara\FormABStationPara\LinePosGridBinder.cs",
    "工位点胶线数据 LinePos / DisLineList 已整套注释停用，点胶线表格绑定器不再需要，本文件不再参与编译",
)
disable_file(
    r"08—MainLogicMotion\AutoRunProcess\RotateStationAutoProcess\Dispense\Dispense_Define.cs",
    "工位点胶线数据 LinePos / DisLineList 已整套注释停用，点胶参数对象 DispensePara 不再使用，本文件不再参与编译",
)
disable_file(
    r"08—MainLogicMotion\AutoRunProcess\RotateStationAutoProcess\Dispense\MainProcess_Dispense.cs",
    "工位点胶线数据 LinePos / DisLineList 已整套注释停用，通用点胶状态机 Logic_Dispense 一并停用，本文件不再参与编译",
)
disable_file(
    r"03—FormStation\DispensePara\DispenseTestPage.cs",
    "工位点胶线数据 / 通用点胶状态机已整套注释停用，坐标系测试页逻辑一并停用，本文件不再参与编译",
)
disable_file(
    r"11—Parameter\DispenseParaStore.cs",
    "工位点胶线数据 / 通用点胶状态机已整套注释停用，点胶工艺参数存取一并停用，本文件不再参与编译",
)


# ----------------------------------------------------------------------------
# 2. ABStationPara.cs：3 处 DisLineList 及其构造填充 / ini 读写 + LinePos 类
# ----------------------------------------------------------------------------
def strip_code(line):
    """粗略去掉字符串和行注释，用于括号配平"""
    out = []
    instr = False
    i = 0
    n = len(line)
    while i < n:
        c = line[i]
        if instr:
            if c == "\\":
                i += 2
                continue
            if c == '"':
                instr = False
            i += 1
            continue
        if c == '"':
            instr = True
            i += 1
            continue
        if c == "/" and i + 1 < n and line[i + 1] == "/":
            break
        out.append(c)
        i += 1
    return "".join(out)


def comment_ab_station_para():
    rel = r"03—FormStation\MovePara\FormABStationPara\ABStationPara.cs"
    lines = read(rel).split("\r\n")
    n = len(lines)
    comment = set()
    marker_before = {}

    # 2.1 LinePos 类整类注释
    cls_start = None
    for i, l in enumerate(lines):
        if l.strip() == "public class LinePos":
            cls_start = i
            break
    assert cls_start is not None
    depth = 0
    cls_end = None
    for i in range(cls_start, n):
        code = strip_code(lines[i])
        depth += code.count("{") - code.count("}")
        if depth == 0 and i > cls_start:
            cls_end = i
            break
    assert cls_end is not None
    indent = len(lines[cls_start]) - len(lines[cls_start].lstrip(" "))
    marker_before[cls_start] = " " * indent + "//===== 2026-12-19 修改：LinePos 点胶线参数类已整套注释停用（点胶参数统一在点胶示教里），DisLineList 一并去掉（旧代码保留在下面注释里）====="
    for i in range(cls_start, cls_end + 1):
        comment.add(i)
    print("LinePos class lines:", cls_start + 1, "-", cls_end + 1)

    # 2.2 三处 DisLineList 字段 + 构造填充循环 + ini 读写循环
    for i, l in enumerate(lines):
        if i in comment:
            continue
        st = l.strip()
        if st == "public List<LinePos> DisLineList = new List<LinePos>();":
            ind = " " * (len(l) - len(l.lstrip(" ")))
            marker_before[i] = ind + "//===== 2026-12-19 修改：DisLineList 点胶线列表已整套注释停用（点胶参数统一在点胶示教里）（旧代码保留在下面注释里）====="
            comment.add(i)
        elif st == "LinePos TempLienPos = new LinePos();" and i + 1 < n and "DisLineList.Add(TempLienPos);" in lines[i + 1]:
            # for / { / LinePos... / Add / }
            a, b = i - 2, i + 2
            marker_before[a] = " " * (len(lines[a]) - len(lines[a].lstrip(" "))) + "//===== 2026-12-19 修改：DisLineList 的构造填充已去掉（旧代码保留在下面注释里）====="
            for k in range(a, b + 1):
                comment.add(k)
        elif st == "for (int i = 0; i < DisLineList.Count; i++)":
            # 往下找同缩进的结束 }（for / { / body / }）
            a = i
            ind = lines[a][:len(lines[a]) - len(lines[a].lstrip(" "))]
            b = None
            for k in range(a + 1, n):
                if lines[k].startswith(ind + "}") and lines[k].strip() == "}":
                    b = k
                    break
            assert b is not None and b - a <= 4, (i, b)
            kind = "写出" if "WritePara" in lines[a + 2] else "读入"
            marker_before[a] = ind + "//===== 2026-12-19 修改：DisLineList 的 ini %s循环已去掉（旧代码保留在下面注释里）=====" % kind
            for k in range(a, b + 1):
                comment.add(k)

    out = []
    for i, l in enumerate(lines):
        if i in marker_before:
            out.append(marker_before[i])
        if i in comment:
            if l.strip() == "":
                out.append(l)
            else:
                out.append("//" + l)
        else:
            out.append(l)
    write(rel, "\r\n".join(out))
    print("ABStationPara.cs commented lines:", len(comment))


comment_ab_station_para()


# ----------------------------------------------------------------------------
# 3. MainProcess.Step.AutoRun.cs：急停/清料里点胶 A3/A6/B6 复位块
# ----------------------------------------------------------------------------
def comment_autorun():
    rel = r"08—MainLogicMotion\AutoRunProcess\MainProcess.Step.AutoRun.cs"
    lines = read(rel).split("\r\n")
    a = b = None
    for i, l in enumerate(lines):
        if "点胶 A3 / A6 / B6" in l and l.strip().startswith("//"):
            a = i
            break
    assert a is not None
    for k in range(a, len(lines)):
        if lines[k].strip() == "g_B6DispenseStep.Reset();":
            b = k
            break
    assert b is not None
    ind = " " * (len(lines[a]) - len(lines[a].lstrip(" ")))
    marker = ind + "//===== 2026-12-19 修改：点胶步骤对象/参数对象（g_A3/A6/B6DispenseStep、X6DispensePara）已随工位点胶线数据整套注释停用，此处复位段一并注释（旧代码保留在下面注释里）====="
    out = []
    for i, l in enumerate(lines):
        if i == a:
            out.append(marker)
        if a <= i <= b:
            out.append("//" + l)
        else:
            out.append(l)
    write(rel, "\r\n".join(out))
    print("AutoRun commented lines:", b - a + 1)


comment_autorun()


# ----------------------------------------------------------------------------
# 4. MainProcess_RotaryStation_LogicB6.cs：Step20 / Step21 不再驱动逻辑点胶
# ----------------------------------------------------------------------------
def patch_b6_logic():
    rel = r"08—MainLogicMotion\AutoRunProcess\RotateStationAutoProcess\BStationLogic\MainProcess_RotaryStation_LogicB6.cs"
    s = read(rel)
    lines = s.split("\r\n")

    def find_case(marker):
        for i, l in enumerate(lines):
            if l.strip().startswith(marker):
                return i
        raise AssertionError(marker)

    s20 = find_case("case AutoStationStep.Step20:")
    # Step20 的 break 行
    def body_range(start):
        # start: case 行; start+1: '{'; 找到该块的 break
        assert lines[start + 1].strip() == "{", (start, lines[start + 1])
        brk = None
        for k in range(start + 1, len(lines)):
            if lines[k].strip() == "break;":
                brk = k
                break
        assert brk is not None
        assert lines[brk - 1].strip() == "}", (brk - 1, lines[brk - 1])
        return start + 2, brk - 2

    b20a, b20b = body_range(s20)
    s21 = find_case("case AutoStationStep.Step21:")
    b21a, b21b = body_range(s21)

    ind = " " * 24
    m20 = ind + "//===== 2026-12-19 修改：工位点胶线数据（LinePos / DisLineList）与通用点胶状态机（Logic_Dispense）已整套注释停用，这里不再启动/轮询涂胶，只按原状态链往下走（旧代码保留在下面注释里）====="
    m21 = ind + "//===== 2026-12-19 修改：同上，Step21 不再轮询 Logic_Dispense，直接进入 Step23（旧代码保留在下面注释里）====="

    out = []
    for i, l in enumerate(lines):
        if i == b20a:
            out.append(m20)
            out.append(ind + "g_AutoB6GreaseStep = AutoStationStep.Step21;")
        if i == b21a:
            out.append(m21)
            out.append(ind + "g_AutoB6GreaseStep = AutoStationStep.Step23;")
        if (b20a <= i <= b20b) or (b21a <= i <= b21b):
            out.append(("//" + l) if l.strip() != "" else l)
        else:
            out.append(l)
    write(rel, "\r\n".join(out))
    print("B6 logic: Step20 body", b20a + 1, "-", b20b + 1, " Step21 body", b21a + 1, "-", b21b + 1)


patch_b6_logic()


# ----------------------------------------------------------------------------
# 5. Form_DispensePara.cs：测试页/工艺参数存取停用，事件处理保留空壳（设计器仍绑定这些方法）
# ----------------------------------------------------------------------------
def patch_form_dispense():
    rel = r"03—FormStation\DispensePara\Form_DispensePara.cs"
    s = read(rel)
    reps = []

    old = "        private DispenseTestPage _pageTest;"
    new = ("        //===== 2026-12-19 修改：坐标系测试页（DispenseTestPage / DispenseParaStore）已随工位点胶线数据整套注释停用（旧代码保留在下面注释里）=====\r\n"
           "        //private DispenseTestPage _pageTest;")
    assert s.count(old) == 1
    s = s.replace(old, new)

    old = "                DispenseParaStore.EnsureLoaded();"
    new = ("                //===== 2026-12-19 修改：DispenseParaStore 已停用，不再加载点胶工艺参数（旧代码保留在下面注释里）=====\r\n"
           "                //DispenseParaStore.EnsureLoaded();")
    assert s.count(old) == 1
    s = s.replace(old, new)

    old = '                _pageTest = new DispenseTestPage(tabPage_DispenseTest, "_T");'
    new = ("                //===== 2026-12-19 修改：坐标系测试页已停用，不再创建逻辑对象（旧代码保留在下面注释里）=====\r\n"
           "                //_pageTest = new DispenseTestPage(tabPage_DispenseTest, \"_T\");")
    assert s.count(old) == 1
    s = s.replace(old, new)

    old = "        #region ================= 事件转发（坐标系测试页） ================="
    new = ("        //===== 2026-12-19 修改：坐标系测试页已停用，以下事件处理方法保留空壳（窗体设计器仍绑定这些方法名，不能删），方法体里的 _pageTest 调用全部注释（旧代码保留在下面注释里）=====\r\n"
           "        #region ================= 事件转发（坐标系测试页） =================")
    assert s.count(old) == 1
    s = s.replace(old, new)

    # 注释所有 _pageTest 有效调用行（if (_pageTest != null ...) ...）
    lines = s.split("\r\n")
    out = []
    cnt = 0
    for l in lines:
        st = l.strip()
        if st.startswith("if (_pageTest != null"):
            out.append("//" + l)
            cnt += 1
        else:
            out.append(l)
    write(rel, "\r\n".join(out))
    print("Form_DispensePara handlers commented:", cnt)


patch_form_dispense()
