# -*- coding: utf-8 -*-
# 2026-12-27：把旧 Form_Main.UpdateProductLog 的调用统一改成 Logger.GetInstance().Error/Info，
# 并把 Form_Main 里的旧 UpdateProductLog 方法整段注释停用（旧代码保留在注释里，不删除）。
# 1) dup      : 同一位置已有 Logger.GetInstance().Error/Info 输出同一日志 -> 旧 UpdateProductLog 行注释掉，不再新增 Logger 行
# 2) replace  : 没有 Logger 日志 -> 旧行注释掉，下面新增 Logger.GetInstance().Error/Info 行
# 3) method   : Form_Main.cs 里 UpdateProductLog 方法（1911~1960）整段注释
import os, shutil, sys

BASE = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1227"
MC = os.path.join(BASE, "MainCode")
BAK = os.path.join(BASE, ".workbuddy", "tmp", "bak_logger_1227")
DATE = "2026-12-27"

# file, [(lineno, mode, level)]   lineno 为修改前 1-based 行号
PLAN = {
    r"02—FormMain\Form_Main.cs": [
        (1797, "replace", "Error"),
    ],
    r"05—FormCalibration\RotateCenter\Form_RotateCenter.cs": [
        (898, "replace", "Info"),
        (1254, "replace", "Info"),
        (1862, "replace_multi", "Info"),
    ],
    r"06—FormLogin\Form_Product.cs": [
        (99, "dup", "Error"),
        (110, "dup", "Info"),
    ],
    r"06—FormLogin\UserLoginForm.cs": [
        (50, "replace", "Info"),
        (61, "replace", "Error"),
        (67, "replace", "Error"),
        (87, "replace", "Info"),
        (95, "replace", "Error"),
        (101, "replace", "Error"),
        (121, "replace", "Info"),
        (129, "replace", "Error"),
        (135, "replace", "Error"),
        (155, "replace", "Info"),
        (163, "replace", "Error"),
        (169, "replace", "Error"),
        (175, "replace", "Info"),
        (213, "replace", "Info"),
        (233, "replace", "Info"),
        (253, "replace", "Info"),
        (273, "replace", "Info"),
    ],
    r"09—MainData\MainData.cs": [
        (191, "replace", "Error"),
        (200, "replace", "Error"),
        (328, "replace", "Error"),
    ],
    r"09—MainData\MainData.Object.Cam.cs": [
        (101, "dup", "Error"),
        (109, "dup", "Error"),
        (186, "replace", "Error"),
    ],
    r"09—MainData\MainData_Object.HighMeasure.cs": [
        (61, "dup", "Error"),
        (68, "dup", "Error"),
    ],
    r"09—MainData\MainData_Object.Scanner.cs": [
        (180, "dup", "Error"),
        (186, "dup", "Error"),
        (193, "dup", "Error"),
    ],
    r"09—MainData\MainDataObject\MainData.Object.Axsis.cs": [
        (946, "dup", "Error"),
        (959, "dup", "Info"),
        (966, "dup", "Error"),
    ],
    r"11—Parameter\MachinePara.Methods.cs": [
        (122, "dup", "Error"),
    ],
    r"11—Parameter\Para_Motion.cs": [
        (172, "replace", "Error"),
        (181, "replace", "Error"),
    ],
    r"12—HardWare\Camera\HK\CameraHK.cs": [
        (1033, "dup", "Error"),
        (1041, "dup", "Error"),
        (1079, "dup", "Error"),
        (1086, "dup", "Error"),
        (1154, "replace", "Error"),
        (1187, "replace", "Error"),
    ],
}

MARK = {
    "dup": "//===== {d} 修改：已有 Logger.GetInstance().{lv} 输出同一日志，旧 UpdateProductLog 调用注释停用（旧代码保留在下面注释里）=====",
    "replace": "//===== {d} 修改：日志统一改走 Logger.GetInstance()，旧 UpdateProductLog 调用改为 Logger.GetInstance().{lv}（旧代码保留在下面注释里）=====",
    "replace_multi": "//===== {d} 修改：日志统一改走 Logger.GetInstance()，旧 UpdateProductLog 调用改为 Logger.GetInstance().{lv}（旧代码保留在下面注释里）=====",
}

METHOD_MARK = ("        //===== {d} 修改：日志统一改走 Logger.GetInstance()（错误用 Error、信息用 Info），"
               "UpdateProductLog 方法已停用，各调用处均已改为 Logger.GetInstance() 调用（旧代码保留在下面注释里）=====")


def load(path):
    raw = open(path, "rb").read()
    if raw.startswith(b"\xef\xbb\xbf"):
        return raw, "utf-8-sig"
    try:
        raw.decode("utf-8")
        return raw, "utf-8"
    except UnicodeDecodeError:
        return raw, "gbk"


def main():
    for rel, edits in PLAN.items():
        p = os.path.join(MC, rel)
        raw, enc = load(p)
        text = raw.decode(enc)
        nl = "\r\n" if "\r\n" in text else "\n"
        lines = text.split(nl)
        bak = os.path.join(BAK, rel.replace("\\", "__"))
        if not os.path.exists(bak):
            shutil.copyfile(p, bak)
        # 自下而上改，保证行号不漂移
        for lineno, mode, lv in sorted(edits, key=lambda x: -x[0]):
            idx = lineno - 1
            old = lines[idx]
            if "UpdateProductLog(" not in old:
                print("ERR 未找到 UpdateProductLog:", rel, lineno, old)
                sys.exit(1)
            indent = old[:len(old) - len(old.lstrip(" "))]
            mark = indent + MARK[mode].format(d=DATE, lv=lv)
            if mode == "dup":
                new = [mark, indent + "//" + old.lstrip(" ")]
            elif mode == "replace":
                newl = old.replace("Form_Main.Instance().UpdateProductLog(",
                                   "Logger.GetInstance().%s(" % lv)
                if "Logger.GetInstance()" not in newl:
                    # Form_Main 内部调用（没有 Form_Main.Instance() 前缀）
                    newl = old.replace("UpdateProductLog(", "Logger.GetInstance().%s(" % lv)
                if "Logger.GetInstance()" not in newl:
                    print("ERR 替换失败:", rel, lineno, old)
                    sys.exit(1)
                new = [mark, indent + "//" + old.lstrip(" "), newl]
            elif mode == "replace_multi":
                # 两行调用：本行 Form_Main.Instance().UpdateProductLog(  下一行 $"..."...);
                nxt = lines[idx + 1]
                inner = nxt.strip()
                if inner.endswith(");"):
                    inner = inner[:-2] + ");"
                newl = indent + "Logger.GetInstance().%s(%s" % (lv, inner)
                new = [mark, indent + "//" + old.lstrip(" "), indent + "//" + nxt.strip(), newl]
                lines[idx + 1] = None  # 标记下一行已被消费
            else:
                print("ERR mode", mode); sys.exit(1)
            lines[idx:idx + 1] = new
            # 若上一轮标记了下一行为 None（被消费），清掉
            # 注意：自下而上处理，多行调用没有更靠后的同块修改，安全
        # 清理被多行调用消费的占位 None
        lines = [l for l in lines if l is not None]

        if rel == r"02—FormMain\Form_Main.cs":
            # 重新定位 UpdateProductLog 方法（前面 1797 行已加了一行，方法整体下移 1 行）
            start = None
            for i, l in enumerate(lines):
                if l.strip() == "public void UpdateProductLog(string ProductLog)":
                    start = i
                    break
            if start is None:
                print("ERR 找不到 UpdateProductLog 方法"); sys.exit(1)
            end = None
            for j in range(start + 1, len(lines)):
                if lines[j] == "        }":
                    end = j
                    break
            if end is None:
                print("ERR 找不到方法结束"); sys.exit(1)
            block = lines[start:end + 1]
            base = "        "  # 原方法体缩进（方法声明处 8 空格）
            out = [METHOD_MARK.format(d=DATE)]
            for l in block:
                if l.strip() == "":
                    out.append(l)          # 空行保持空行
                elif l.lstrip().startswith("//"):
                    out.append(l)          # 方法里原本就是注释的行保持原样
                else:
                    # 保留每一行相对方法体缩进的列位置：// 放在 8 列处
                    out.append(base + "//" + l[len(base):])
            lines[start:end + 1] = out

            # 同时确保不会再被其它位置调用（内部 1917 行是在被注释的方法里）
        newtext = nl.join(lines)
        if enc == "utf-8-sig":
            data = newtext.encode("utf-8-sig")   # encode 自带 BOM，不要再手动拼 BOM
        else:
            data = newtext.encode(enc)
        open(p, "wb").write(data)
        print("OK", rel, len(edits), "处; 编码", enc, "换行", "CRLF" if nl == "\r\n" else "LF")


if __name__ == "__main__":
    main()
