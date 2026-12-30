# -*- coding: utf-8 -*-
# 2026-12-27 第二步：UpdateAutoRunLog 也迁到 Logger.GetInstance()（成功/信息 -> Info，出错/catch -> Error），
# 旧 UpdateAutoRunLog 方法和不再使用的 UpdateLogDelegate 委托整段注释保留。
import os, shutil, sys

BASE = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1227"
MC = os.path.join(BASE, "MainCode")
BAK = os.path.join(BASE, ".workbuddy", "tmp", "bak_autorunlog_1227")
DATE = "2026-12-27"
os.makedirs(BAK, exist_ok=True)


def load(path):
    raw = open(path, "rb").read()
    if raw.startswith(b"\xef\xbb\xbf"):
        return raw, "utf-8-sig"
    try:
        raw.decode("utf-8")
        return raw, "utf-8"
    except UnicodeDecodeError:
        return raw, "gbk"


def save(path, txt, enc):
    data = txt.encode("utf-8-sig") if enc == "utf-8-sig" else txt.encode(enc)
    open(path, "wb").write(data)


def backup(p, rel):
    b = os.path.join(BAK, rel.replace("\\", "__"))
    if not os.path.exists(b):
        shutil.copyfile(p, b)


def replace_line(lines, idx, lv):
    """idx 0-based; 旧行注释 + 新增 Logger.GetInstance() 行"""
    old = lines[idx]
    assert "UpdateAutoRunLog(" in old, old
    indent = old[:len(old) - len(old.lstrip(" "))]
    mark = indent + ("//===== %s 修改：日志统一改走 Logger.GetInstance()，旧 UpdateAutoRunLog 调用改为 "
                     "Logger.GetInstance().%s（旧代码保留在下面注释里）=====" % (DATE, lv))
    newl = old.replace("UpdateAutoRunLog(", "Logger.GetInstance().%s(" % lv)
    if "Form_Main.Instance()." in newl:
        newl = newl.replace("Form_Main.Instance().Logger.GetInstance()", "Logger.GetInstance()")
    lines[idx:idx + 1] = [mark, indent + "//" + old.lstrip(" "), newl]


def comment_block(lines, start, end, mark_text):
    """start/end 0-based inclusive；整段注释，base 缩进 8 空格，保留相对缩进"""
    base = "        "
    out = [base + "//===== %s 修改：%s（旧代码保留在下面注释里）=====" % (DATE, mark_text)]
    for l in lines[start:end + 1]:
        if l.strip() == "":
            out.append(l)
        elif l[len(base):len(base) + 2] == "//" if l.startswith(base) else l.lstrip().startswith("//"):
            # 原本就是注释的行：仍有 8 空格缩进时保持原样，否则也按 // 放在 8 列处
            out.append(l if l.startswith(base + "//") or l == l.rstrip() and l.startswith(base + "///") else (base + "//" + l[len(base):] if l.startswith(base) else base + "//" + l.lstrip()))
        else:
            out.append(base + "//" + l[len(base):])
    lines[start:end + 1] = out


def patch_form_main():
    rel = r"02—FormMain\Form_Main.cs"
    p = os.path.join(MC, rel)
    backup(p, rel)
    raw, enc = load(p)
    lines = raw.decode(enc).split("\r\n")

    # 先改后面的方法块（行号从大到小做）
    # 1) 找到 UpdateAutoRunLog 方法起始（含上方 //日志：自动运行提示日志（不保存） 注释行）到结束
    s = None
    for i, l in enumerate(lines):
        if l.strip() == "public void UpdateAutoRunLog(string sLog)":
            s = i
            break
    assert s is not None
    if lines[s - 1].strip() == "//日志：自动运行提示日志（不保存）":
        s -= 1
    e = None
    for j in range(s + 1, len(lines)):
        if lines[j] == "        }":
            e = j
            break
    assert e is not None
    comment_block(lines, s, e, "日志统一改走 Logger.GetInstance()（错误用 Error、信息用 Info），UpdateAutoRunLog 方法已停用，各调用处均已改为 Logger.GetInstance() 调用")

    # 2) UpdateLogDelegate 委托注释（原 173 行，方法块在其后面所以行号不受影响）
    di = None
    for i, l in enumerate(lines):
        if l.strip() == "public delegate void UpdateLogDelegate(string logContent);":
            di = i
            break
    assert di is not None
    doc = di - 1 if lines[di - 1].strip() == "/// <summary>更新日志委托</summary>" else None
    insert = ["        //===== %s 修改：UpdateProductLog / UpdateAutoRunLog 均已停用并改走 Logger.GetInstance()，"
              "UpdateLogDelegate 不再使用（旧代码保留在下面注释里）=====" % DATE]
    if doc is not None:
        insert.append("        // " + lines[doc].strip())
    insert.append("        // " + lines[di].strip())
    if doc is not None:
        lines[doc:di + 1] = insert
    else:
        lines[di:di + 1] = insert

    # 3) 两个调用点（在文件前半部，位置不受后面改动影响，按内容定位）
    for key, lv in [("天前的文件成功", "Info"), ("天前的图像成功", "Info")]:
        hits = [i for i, l in enumerate(lines) if "UpdateAutoRunLog(" in l and key in l]
        assert len(hits) == 1, (key, hits)
        replace_line(lines, hits[0], lv)

    save(p, "\r\n".join(lines), enc)
    print("OK", rel)


def patch_operate():
    rel = r"03—FormStation\DBTablePara\DBForm\Form_OperateRecond.cs"
    p = os.path.join(MC, rel)
    backup(p, rel)
    raw, enc = load(p)
    lines = raw.decode(enc).split("\r\n")
    hits = [i for i, l in enumerate(lines) if "UpdateAutoRunLog(" in l]
    assert len(hits) == 1, hits
    replace_line(lines, hits[0], "Error")
    save(p, "\r\n".join(lines), enc)
    print("OK", rel)


if __name__ == "__main__":
    patch_form_main()
    patch_operate()
