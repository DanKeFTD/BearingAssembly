# -*- coding: utf-8 -*-
"""续：处理 LF 换行的文件 + B6 逻辑 + Form_DispensePara"""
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
    """整文件逐行加 // 保留原换行符（CRLF / LF / 混合都原样保留）"""
    raw = read(rel)
    parts = raw.split("\n")
    marker = "//===== 2026-12-19 修改：" + title + "（旧代码保留在下面注释里）====="
    out = [marker]
    for idx, part in enumerate(parts):
        is_last = idx == len(parts) - 1
        if is_last and part == "":
            break
        has_cr = part.endswith("\r")
        content = part[:-1] if has_cr else part
        if content.strip() != "":
            content = "//" + content
        out.append(content + ("\r" if has_cr else ""))
    text = "\n".join(out)
    write(rel, text)
    print("disabled file:", rel, len(parts), "parts")


disable_file(
    r"08—MainLogicMotion\AutoRunProcess\RotateStationAutoProcess\Dispense\Dispense_Define.cs",
    "工位点胶线数据 LinePos / DisLineList 已整套注释停用，点胶参数对象 DispensePara 不再使用，本文件不再参与编译",
)
disable_file(
    r"08—MainLogicMotion\AutoRunProcess\RotateStationAutoProcess\Dispense\MainProcess_Dispense.cs",
    "工位点胶线数据 LinePos / DisLineList 已整套注释停用，通用点胶状态机 Logic_Dispense 一并停用，本文件不再参与编译",
)
disable_file(
    r"11—Parameter\DispenseParaStore.cs",
    "工位点胶线数据 / 通用点胶状态机已整套注释停用，点胶工艺参数存取一并停用，本文件不再参与编译",
)


# ----------------------------------------------------------------------------
# B6 逻辑：Step20 / Step21 不再驱动逻辑点胶
# ----------------------------------------------------------------------------
def strip_code(line):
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


def patch_b6_logic():
    rel = r"08—MainLogicMotion\AutoRunProcess\RotateStationAutoProcess\BStationLogic\MainProcess_RotaryStation_LogicB6.cs"
    raw = read(rel)
    eol = "\r\n" if "\r\n" in raw else "\n"
    lines = raw.split(eol)

    def find_case(marker):
        for i, l in enumerate(lines):
            if l.strip().startswith(marker):
                return i
        raise AssertionError(marker)

    def body_range(start):
        assert lines[start + 1].strip() == "{", (start, lines[start + 1])
        depth = 0
        end_brace = None
        for k in range(start + 1, len(lines)):
            code = strip_code(lines[k])
            depth += code.count("{") - code.count("}")
            if depth == 0:
                end_brace = k
                break
        assert end_brace is not None
        assert lines[end_brace + 1].strip() == "break;", lines[end_brace + 1]
        return start + 2, end_brace - 1

    s20 = find_case("case AutoStationStep.Step20:")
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
    write(rel, eol.join(out))
    print("B6 logic bodies:", b20a + 1, "-", b20b + 1, "and", b21a + 1, "-", b21b + 1)


patch_b6_logic()


# ----------------------------------------------------------------------------
# Form_DispensePara.cs
# ----------------------------------------------------------------------------
def patch_form_dispense():
    rel = r"03—FormStation\DispensePara\Form_DispensePara.cs"
    s = read(rel)

    def rep(old, new):
        global s
        assert s.count(old) == 1, (old, s.count(old))
        s = s.replace(old, new)

    rep("        private DispenseTestPage _pageTest;",
        "        //===== 2026-12-19 修改：坐标系测试页（DispenseTestPage / DispenseParaStore）已随工位点胶线数据整套注释停用（旧代码保留在下面注释里）=====\r\n"
        "        //private DispenseTestPage _pageTest;")

    rep("                DispenseParaStore.EnsureLoaded();",
        "                //===== 2026-12-19 修改：DispenseParaStore 已停用，不再加载点胶工艺参数（旧代码保留在下面注释里）=====\r\n"
        "                //DispenseParaStore.EnsureLoaded();")

    rep('                _pageTest = new DispenseTestPage(tabPage_DispenseTest, "_T");',
        "                //===== 2026-12-19 修改：坐标系测试页已停用，不再创建逻辑对象（旧代码保留在下面注释里）=====\r\n"
        "                //_pageTest = new DispenseTestPage(tabPage_DispenseTest, \"_T\");")

    rep("        #region ================= 事件转发（坐标系测试页） =================",
        "        //===== 2026-12-19 修改：坐标系测试页已停用，以下事件处理方法保留空壳（窗体设计器仍绑定这些方法名，不能删），方法体里的 _pageTest 调用全部注释（旧代码保留在下面注释里）=====\r\n"
        "        #region ================= 事件转发（坐标系测试页） =================")

    lines = s.split("\r\n")
    out = []
    cnt = 0
    for l in lines:
        if l.strip().startswith("if (_pageTest != null"):
            out.append("//" + l)
            cnt += 1
        else:
            out.append(l)
    write(rel, "\r\n".join(out))
    print("Form_DispensePara handlers commented:", cnt)


patch_form_dispense()
