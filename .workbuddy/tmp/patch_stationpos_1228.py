# -*- coding: utf-8 -*-
"""2026-12-28: 删除工位类(Clean/CalbNeedle*)并迁到针头设置页参数 NeedlePara.ini"""
import re, sys, os

ROOT = r"e:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228"

def rd(p):
    with open(os.path.join(ROOT, p), encoding="utf-8-sig", newline="") as f:
        return f.read().replace("\r\n", "\n")

def wr(p, s):
    with open(os.path.join(ROOT, p), "w", encoding="utf-8-sig", newline="") as f:
        f.write(s.replace("\n", "\r\n"))

def rep(s, old, new, name=""):
    cnt = s.count(old)
    if cnt != 1:
        print("!! REPLACE FAIL [%s] count=%d" % (name, cnt))
        sys.exit(1)
    return s.replace(old, new)

# ------------------------------------------------------------------ 1. NeedleAlign_Define.cs
p = "MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/NeedleAlign/NeedleAlign_Define.cs"
s = rd(p)
s = rep(s,
"""    //  位置参数（SafeZ / 对针X / 对针Y / 对针下降Z）不在这两个类里，
    //  流程直接用 AStaionPos.A3Glue / AStaionPos.A6Grease / BStaionPos.B6Grease 的示教值，保持单一数据源。""",
"""    //===== 2026-12-28 修改：对针位置 X/Y/下降 Z 已迁回 NeedleAlignPara 自己保存（NeedlePara.ini 的 [Align_x]），
    //      工位类 A3GluePos / A6GreasePos / B6GreasePos 里的 CalbNeedleX/Y/Z 已删除；SafeZ 仍取工位 WaitZ（旧说明保留在下面注释里）=====
    //  旧说明：位置参数（SafeZ / 对针X / 对针Y / 对针下降Z）不在这两个类里，
    //  流程直接用 AStaionPos.A3Glue / AStaionPos.A6Grease / BStaionPos.B6Grease 的示教值，保持单一数据源。""", "define-header")
s = rep(s,
"""        public string Name = "针头对针";
        public NeedleAlignStation Station = NeedleAlignStation.None;

        //-----------------------------------------------------------------------------------
        // 2. Z 轴方向约定（2026-12-28 固定死）""",
"""        public string Name = "针头对针";
        public NeedleAlignStation Station = NeedleAlignStation.None;

        //-----------------------------------------------------------------------------------
        // 1.1 位置参数（2026-12-28 新增：从工位类 A3GluePos / A6GreasePos / B6GreasePos 迁入，
        //     存在 NeedlePara.ini 的 [Align_x] 段，由“针头对针参数”设置页读写）
        //-----------------------------------------------------------------------------------
        public double CalbNeedleX = 0;   // 对针位置 X
        public double CalbNeedleY = 0;   // 对针位置 Y
        public double CalbNeedleZ = 0;   // 对针下降位 Z（Z 向上增大、向下为负）

        //-----------------------------------------------------------------------------------
        // 2. Z 轴方向约定（2026-12-28 固定死）""", "define-fields")
wr(p, s)

# ------------------------------------------------------------------ 2. MainProcess_NeedleAlign.cs
p = "MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/NeedleAlign/MainProcess_NeedleAlign.cs"
s = rd(p)
for stn, cls, par in [("A3", "AStaionPos.A3Glue", "A3NeedleAlignPara"),
                      ("A6", "AStaionPos.A6Grease", "A6NeedleAlignPara"),
                      ("B6", "BStaionPos.B6Grease", "B6NeedleAlignPara")]:
    for suffix, prop, cmt in [("StartX", "CalbNeedleX", "对针位置 X"),
                              ("StartY", "CalbNeedleY", "对针位置 Y"),
                              ("DropZ", "CalbNeedleZ", "对针下降位 Z")]:
        old = "        private static double %s%s { get { return %s.%s; } }" % (stn, suffix, cls, prop)
        i = s.find(old)
        if i < 0:
            print("!! getter not found", stn, suffix); sys.exit(1)
        eol = s.find("\n", i)
        oldline = s[i:eol]
        newline = ("        //===== 2026-12-28 修改：%s%s 改读对针参数对象（NeedlePara.ini [Align_%s]），工位类里 CalbNeedle* 已删除（旧行保留在下面注释里）=====\n"
                   "        //%s\n"
                   "        private static double %s%s { get { return %s.%s; } }%s"
                   % (stn, suffix, stn, oldline.lstrip(), stn, suffix, par, prop, oldline[eol - i - len(oldline):])) 
        # simpler: rebuild preserving trailing comment
        tail = oldline[len(old):]
        newline = ("        //===== 2026-12-28 修改：%s%s 改读对针参数对象（NeedlePara.ini [Align_%s]），工位类里 CalbNeedle* 已删除（旧行保留在下面注释里）=====\n"
                   "        //%s\n"
                   "        private static double %s%s { get { return %s.%s; } }%s"
                   % (stn, suffix, stn, oldline.lstrip(), stn, suffix, par, prop, tail))
        s = s[:i] + newline + s[eol:]
wr(p, s)

# ------------------------------------------------------------------ 3. NeedleClean_Define.cs
p = "MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/NeedleClean/NeedleClean_Define.cs"
s = rd(p)
s = rep(s,
"        // 4. 位置参数（mm；Step0 里由 RefreshPos() 从工位示教参数刷新，保持单一数据源）",
"        // 4. 位置参数（mm；2026-12-28 起 CleanX/Y/Z 存 NeedlePara.ini 的 [Clean_x]，由设置页读写；SafeZ 仍同步工位 WaitZ）", "clean-fields-note")
s = rep(s,
"""        //-----------------------------------------------------------------------------------
        // 位置刷新：把"工位示教参数"里的清洗坐标取过来
        // 这一步保证：在参数界面改了清洗位置，流程立刻生效，不会用到旧值
        //-----------------------------------------------------------------------------------
        public void RefreshPos()
        {
            switch (Station)
            {
                case NeedleCleanStation.A3:
                    SafeZ = AStaionPos.A3Glue.WaitZ;          // A3 的 Z 以 0 为最高位（见 HomeA3）
                    CleanX = AStaionPos.A3Glue.CleanNeedleX;
                    CleanY = AStaionPos.A3Glue.CleanNeedleY;
                    CleanZ = AStaionPos.A3Glue.CleanNeedleZ;
                    break;

                case NeedleCleanStation.A6:
                    SafeZ = AStaionPos.A6Grease.WaitZ;
                    CleanX = AStaionPos.A6Grease.CleanNeedleX;
                    CleanY = AStaionPos.A6Grease.CleanNeedleY;
                    CleanZ = AStaionPos.A6Grease.CleanNeedleZ;
                    break;

                case NeedleCleanStation.B6:
                    SafeZ = BStaionPos.B6Grease.WaitZ;
                    CleanX = BStaionPos.B6Grease.CleanNeedleX;
                    CleanY = BStaionPos.B6Grease.CleanNeedleY;
                    CleanZ = BStaionPos.B6Grease.CleanNeedleZ;
                    break;
            }
        }""",
"""        //-----------------------------------------------------------------------------------
        // 位置刷新：只同步工位的等待高度 WaitZ（安全高度）
        //===== 2026-12-28 修改：清洗坐标 CleanX/Y/Z 已存进本参数对象（NeedlePara.ini [Clean_x]），不再从工位类取
        //      （工位类 A3GluePos/A6GreasePos/B6GreasePos 里的 CleanNeedleX/Y/Z 已删除；旧说明保留在下面注释里）=====
        // 旧说明：位置刷新：把"工位示教参数"里的清洗坐标取过来；在参数界面改了清洗位置，流程立刻生效，不会用到旧值
        //-----------------------------------------------------------------------------------
        public void RefreshPos()
        {
            switch (Station)
            {
                case NeedleCleanStation.A3:
                    SafeZ = AStaionPos.A3Glue.WaitZ;          // A3 的 Z 以 0 为最高位（见 HomeA3）
                    //CleanX = AStaionPos.A3Glue.CleanNeedleX;
                    //CleanY = AStaionPos.A3Glue.CleanNeedleY;
                    //CleanZ = AStaionPos.A3Glue.CleanNeedleZ;
                    break;

                case NeedleCleanStation.A6:
                    SafeZ = AStaionPos.A6Grease.WaitZ;
                    //CleanX = AStaionPos.A6Grease.CleanNeedleX;
                    //CleanY = AStaionPos.A6Grease.CleanNeedleY;
                    //CleanZ = AStaionPos.A6Grease.CleanNeedleZ;
                    break;

                case NeedleCleanStation.B6:
                    SafeZ = BStaionPos.B6Grease.WaitZ;
                    //CleanX = BStaionPos.B6Grease.CleanNeedleX;
                    //CleanY = BStaionPos.B6Grease.CleanNeedleY;
                    //CleanZ = BStaionPos.B6Grease.CleanNeedleZ;
                    break;
            }
        }""", "clean-refreshpos")
wr(p, s)

# ------------------------------------------------------------------ 4. NeedlePara.cs
p = "MainCode/03—FormStation/NeedlePara/NeedlePara.cs"
s = rd(p)
s = rep(s,
"""            p.UseCylSensor = ReadBool(sec, "UseCylSensor", p.UseCylSensor);
            p.CheckPosTaught = ReadBool(sec, "CheckPosTaught", p.CheckPosTaught);
        }

        public static void LoadAlign(NeedleAlignStation st)""",
"""            p.UseCylSensor = ReadBool(sec, "UseCylSensor", p.UseCylSensor);
            p.CheckPosTaught = ReadBool(sec, "CheckPosTaught", p.CheckPosTaught);

            //===== 2026-12-28 新增：清洗位置 X/Y/Z 改存本参数文件 [Clean_x]（工位类里 CleanNeedleX/Y/Z 已删除）；
            //      首次找不到新键时从旧 StationPara.ini 工位段迁一次值，避免现场升级后示教值丢失 =====
            string oldSec = StationSectionOf(st);
            p.CleanX = ReadPosDouble(sec, "CleanX", oldSec, "CleanNeedleX", p.CleanX);
            p.CleanY = ReadPosDouble(sec, "CleanY", oldSec, "CleanNeedleY", p.CleanY);
            p.CleanZ = ReadPosDouble(sec, "CleanZ", oldSec, "CleanNeedleZ", p.CleanZ);
        }

        public static void LoadAlign(NeedleAlignStation st)""", "loadclean")
s = rep(s,
"""            p.CheckPosTaught = ReadBool(sec, "CheckPosTaught", p.CheckPosTaught);

            //===== 2026-12-28 修改：删除 ZDownSign（项目已固定 Z 向上增大、向下为负，不再从 ini 读方向符号）；旧代码保留在下面注释里 =====""",
"""            p.CheckPosTaught = ReadBool(sec, "CheckPosTaught", p.CheckPosTaught);

            //===== 2026-12-28 新增：对针位置/下降 Z 改存本参数文件 [Align_x]（工位类里 CalbNeedleX/Y/Z 已删除）；
            //      首次找不到新键时从旧 StationPara.ini 工位段迁一次值，避免现场升级后示教值丢失 =====
            string oldSec = StationSectionOf(st);
            p.CalbNeedleX = ReadPosDouble(sec, "CalbNeedleX", oldSec, "CalbNeedleX", p.CalbNeedleX);
            p.CalbNeedleY = ReadPosDouble(sec, "CalbNeedleY", oldSec, "CalbNeedleY", p.CalbNeedleY);
            p.CalbNeedleZ = ReadPosDouble(sec, "CalbNeedleZ", oldSec, "CalbNeedleZ", p.CalbNeedleZ);

            //===== 2026-12-28 修改：删除 ZDownSign（项目已固定 Z 向上增大、向下为负，不再从 ini 读方向符号）；旧代码保留在下面注释里 =====""", "loadalign")
s = rep(s,
"""                IniOperate.Write(sec, "CheckPosTaught", p.CheckPosTaught ? "1" : "0", Path);
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"针头清洗工艺参数保存失败({p.Name})", ex);""",
"""                IniOperate.Write(sec, "CheckPosTaught", p.CheckPosTaught ? "1" : "0", Path);
                //===== 2026-12-28 新增：清洗位置写本参数文件（工位类里不再有这些字段）=====
                IniOperate.Write(sec, "CleanX", N(p.CleanX), Path);
                IniOperate.Write(sec, "CleanY", N(p.CleanY), Path);
                IniOperate.Write(sec, "CleanZ", N(p.CleanZ), Path);
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"针头清洗工艺参数保存失败({p.Name})", ex);""", "saveclean")
s = rep(s,
"""                IniOperate.Write(sec, "CheckPosTaught", p.CheckPosTaught ? "1" : "0", Path);
                //===== 2026-12-28 修改：删除 ZDownSign，不再把方向符号写回 ini；旧行保留在下面注释里 =====""",
"""                IniOperate.Write(sec, "CheckPosTaught", p.CheckPosTaught ? "1" : "0", Path);
                //===== 2026-12-28 新增：对针位置/下降 Z 写本参数文件（工位类里不再有这些字段）=====
                IniOperate.Write(sec, "CalbNeedleX", N(p.CalbNeedleX), Path);
                IniOperate.Write(sec, "CalbNeedleY", N(p.CalbNeedleY), Path);
                IniOperate.Write(sec, "CalbNeedleZ", N(p.CalbNeedleZ), Path);
                //===== 2026-12-28 修改：删除 ZDownSign，不再把方向符号写回 ini；旧行保留在下面注释里 =====""", "savealign")
s = rep(s,
"""        /// <summary>读 double：空值/脏值返回默认（不用 IniOperate.Read_double，它在空值时会返回 0、脏值会抛异常）</summary>
        private static double ReadDouble(string section, string key, double def)""",
"""        //===== 2026-12-28 新增：工位 → 旧 StationPara.ini 段名（首次升级迁移清洗/对针位置用）=====
        private static string StationSectionOf(NeedleCleanStation st)
        {
            switch (st)
            {
                case NeedleCleanStation.A3: return "A3GluePos";
                case NeedleCleanStation.A6: return "A6GreasePos";
                case NeedleCleanStation.B6: return "B6GreasePos";
            }
            return "";
        }

        private static string StationSectionOf(NeedleAlignStation st)
        {
            switch (st)
            {
                case NeedleAlignStation.A3: return "A3GluePos";
                case NeedleAlignStation.A6: return "A6GreasePos";
                case NeedleAlignStation.B6: return "B6GreasePos";
            }
            return "";
        }

        /// <summary>读位置参数：先读 NeedlePara.ini 新键；没有则从旧 StationPara.ini 工位段迁一次（2026-12-28 新增）</summary>
        private static double ReadPosDouble(string section, string key, string oldSection, string oldKey, double def)
        {
            double v;
            if (TryReadDouble(section, key, Path, out v)) return v;
            try
            {
                if (!string.IsNullOrWhiteSpace(CPath.StationParaFilePath)
                    && TryReadDouble(oldSection, oldKey, CPath.StationParaFilePath, out v))
                {
                    return v;
                }
            }
            catch
            {
            }
            return def;
        }

        private static bool TryReadDouble(string section, string key, string filePath, out double v)
        {
            v = 0;
            try
            {
                string s = IniOperate.Read_string(section, key, filePath);
                return !string.IsNullOrWhiteSpace(s)
                    && double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>读 double：空值/脏值返回默认（不用 IniOperate.Read_double，它在空值时会返回 0、脏值会抛异常）</summary>
        private static double ReadDouble(string section, string key, double def)""", "helpers")
wr(p, s)

# ------------------------------------------------------------------ 5. Form_NeedleAlignPara.cs (属性改读写 _para)
p = "MainCode/03—FormStation/NeedlePara/Form_NeedleAlignPara.cs"
s = rd(p)
s = rep(s,
"""        //===== 2026-11-26 修改：对针参数对象里不再存位置，页面统一按工位读写工位示教值
        //      （AStaionPos / BStaionPos → StationPara.ini），流程里读的也是这三个字段。""",
"""        //===== 2026-12-28 修改：对针位置改由对针参数对象 _para 保存（NeedlePara.ini [Align_x]），不再读写工位类 A3GluePos 等
        //      （工位类里 CalbNeedleX/Y/Z 已删除；原说明保留在下面注释里）=====
        //===== 2026-11-26 修改：对针参数对象里不再存位置，页面统一按工位读写工位示教值
        //      （AStaionPos / BStaionPos → StationPara.ini），流程里读的也是这三个字段。""", "alignform-note")

for prop in ["CalbNeedleX", "CalbNeedleY", "CalbNeedleZ"]:
    old = """        private double %s
        {
            get
            {
                switch (StationId)
                {
                    case 3: return AStaionPos.A3Glue.%s;
                    case 6: return AStaionPos.A6Grease.%s;
                    case 16: return BStaionPos.B6Grease.%s;
                }
                return 0;
            }
            set
            {
                switch (StationId)
                {
                    case 3: AStaionPos.A3Glue.%s = value; break;
                    case 6: AStaionPos.A6Grease.%s = value; break;
                    case 16: BStaionPos.B6Grease.%s = value; break;
                }
            }
        }""" % (prop, prop, prop, prop, prop, prop, prop)
    old_c = "\n".join(("        //" + ln[8:]) if ln.strip() else "        //" for ln in old.split("\n"))
    new = """        //===== 2026-12-28 修改：改读写 _para（NeedlePara.ini [Align_x]），不再读写工位类；旧代码保留在下面注释里 =====
        private double %s
        {
            get { return _para != null ? _para.%s : 0; }
            set { if (_para != null) _para.%s = value; }
        }
%s""" % (prop, prop, prop, old_c)
    s = rep(s, old, new, "alignprop-" + prop)
wr(p, s)

# ------------------------------------------------------------------ 6. Form_NeedleCleanPara.cs (只改 RefreshPos 注释)
p = "MainCode/03—FormStation/NeedlePara/Form_NeedleCleanPara.cs"
s = rd(p)
s = rep(s,
"                _para.RefreshPos();     // 位置参数以工位示教值为准（单一数据源）",
"""                //===== 2026-12-28 修改：RefreshPos 现在只同步安全高度 WaitZ；清洗 X/Y/Z 由 _para 自己从 NeedlePara.ini 读，不再被工位值覆盖 =====
                _para.RefreshPos();     // 同步工位安全高度 WaitZ（清洗 X/Y/Z 用 NeedlePara.ini 的值）""", "cleanform-refresh")
wr(p, s)

# ------------------------------------------------------------------ 7. ABStationPara.cs
p = "MainCode/03—FormStation/MovePara/FormABStationPara/ABStationPara.cs"
s = rd(p)
names = ("CleanNeedleX", "CleanNeedleY", "CleanNeedleZ", "CalbNeedleX", "CalbNeedleY", "CalbNeedleZ")
lines = s.split("\n")
out = []
marker = "//===== 2026-12-28 修改：删除针头清洗/对针位置字段（与“针头清洗参数/针头对针参数”设置页重复；已迁到 NeedlePara.ini 的 [Clean_x]/[Align_x]，由 NeedlePara 读写），旧代码注释保留在下面 ====="
prev_was_removed = False
for ln in lines:
    is_target = False
    st = ln.strip()
    if st.startswith("//"):
        pass
    else:
        for nm in names:
            if re.match(r'^public double %s\s*\{\s*get;\s*set;\s*\}' % nm, st):
                is_target = True; break
            if ("IniOperate.Write(strSection, \"%s\"" % nm) in st:
                is_target = True; break
            if re.match(r'^%s\s*=\s*IniOperate\.Read_double\(strSection, "%s"' % (nm, nm), st):
                is_target = True; break
    if is_target:
        if not prev_was_removed:
            out.append(ln[:len(ln) - len(ln.lstrip())] + marker)
        out.append("//" + ln)
        prev_was_removed = True
    else:
        if st == "":
            out.append(ln)
            # keep prev flag across blank lines? only same contiguous block matters; reset so next group gets marker
            prev_was_removed = False
        else:
            out.append(ln)
            prev_was_removed = False
wr(p, "\n".join(out))

# ------------------------------------------------------------------ 8. A6/B6 工位窗体 .cs
for f, tag in [("MainCode/03—FormStation/MovePara/FormABStationPara/Form_A6GreasePos.cs", "A6"),
               ("MainCode/03—FormStation/MovePara/FormABStationPara/Form_B6GreasePos.cs", "B6")]:
    s = rd(f)
    # 8.1 XML 说明 6 行
    old_doc = """    ///   针头校验X(CalbNeedleX) → 无（仅可编辑）
    ///   针头校验Y(CalbNeedleY) → 无（仅可编辑）
    ///   针头校验Z(CalbNeedleZ) → 无（仅可编辑）
    ///   针头清洗X(CleanNeedleX) → 无（仅可编辑）
    ///   针头清洗Y(CleanNeedleY) → 无（仅可编辑）
    ///   针头清洗Z(CleanNeedleZ) → 无（仅可编辑）"""
    if old_doc in s:
        new_doc = "    //===== 2026-12-28 修改：针头校验/清洗位置已统一到针头设置页（NeedlePara.ini），工位页不再重复设置（旧说明保留在下面注释里）=====\n" + \
                  "\n".join("//" + x for x in old_doc.split("\n"))
        s = s.replace(old_doc, new_doc)
    lines = s.split("\n")
    # 8.2 点击标题移动轴的 6 个事件方法整体注释
    start = None; end = None
    for i, ln in enumerate(lines):
        if "private void lbl_Header_CalbNeedleX_Click" in ln:
            start = i
        if "private void lbl_Header_CleanNeedleZ_Click" in ln:
            end = i
    if start is None or end is None:
        print("!! handler not found", f); sys.exit(1)
    j = end
    while j < len(lines) and lines[j].strip() != "}":
        j += 1
    for k in range(start, j + 1):
        lines[k] = "//" + lines[k]
    lines.insert(start, "        //===== 2026-12-28 修改：针头校验/清洗参数已从工位页删除（移到针头设置页），这几个点击事件一并停用；旧代码保留在下面注释里 =====")
    # 8.3 其余含 CalbNeedle/CleanNeedle 的非注释行注释掉（ShowPara/GetPara）
    out = []; prev = False
    pat = re.compile(r'(CalbNeedle[XYZ]|CleanNeedle[XYZ])|din_(Calb|Clean)Needle[XYZ]|lbl_Header_(Calb|Clean)Needle[XYZ]')
    for ln in lines:
        st = ln.strip()
        if st.startswith("//") or not pat.search(ln):
            out.append(ln)
            if st != "":
                prev = False
            continue
        if not prev:
            out.append(marker)
        out.append("//" + ln)
        prev = True
    wr(f, "\n".join(out))

# ------------------------------------------------------------------ 9. A6/B6 设计器：注释掉针头校验/清洗两张表
ctrl_names = ["tbl_G2", "tbl_G3",
              "lbl_G2Title", "lbl_G2Data", "lbl_G2Update",
              "lbl_G3Title", "lbl_G3Data", "lbl_G3Update",
              "lbl_Header_CalbNeedleX", "lbl_Header_CalbNeedleY", "lbl_Header_CalbNeedleZ",
              "din_CalbNeedleX", "din_CalbNeedleY", "din_CalbNeedleZ",
              "lbl_Header_CleanNeedleX", "lbl_Header_CleanNeedleY", "lbl_Header_CleanNeedleZ",
              "din_CleanNeedleX", "din_CleanNeedleY", "din_CleanNeedleZ"]
nameset = set(ctrl_names)
wordpat = re.compile(r'\b(' + "|".join(ctrl_names) + r')\b')
headerpat = re.compile(r'^\s*//\s+([A-Za-z_][A-Za-z0-9_]*)(（.*）)?\s*$')

for f in ["MainCode/03—FormStation/MovePara/FormABStationPara/Form_A6GreasePos.Designer.cs",
          "MainCode/03—FormStation/MovePara/FormABStationPara/Form_B6GreasePos.Designer.cs"]:
    s = rd(f)
    lines = s.split("\n")
    # 找 property block 头
    headers = []
    for i, ln in enumerate(lines):
        m = headerpat.match(ln)
        if m:
            nxt = lines[i + 1] if i + 1 < len(lines) else ""
            if nxt.lstrip().startswith("this.") or nxt.strip() == "//":
                headers.append((i, m.group(1)))
    # 只保留我们关心的头，计算每个块的结束（到下一个 header）
    all_hdr_idx = [i for i, _ in headers] + [len(lines)]
    to_comment = set()
    first_block = None
    for k, (i, nm) in enumerate(headers):
        if nm in nameset:
            endi = all_hdr_idx[k + 1] - 1
            # 去掉末尾分隔用的空 "// " 行（保留也无妨）
            if first_block is None:
                first_block = i
            for j in range(i, endi + 1):
                if not lines[j].strip().startswith("//"):
                    to_comment.add(j)
    # 其余非注释行里引用这些控件的也注释
    first_other = None
    for i, ln in enumerate(lines):
        if lines[i] is None:
            continue
        if i in to_comment:
            continue
        st = ln.strip()
        if st.startswith("//"):
            continue
        if wordpat.search(ln):
            to_comment.add(i)
            if first_other is None:
                first_other = i
    dmarker = "//===== 2026-12-28 修改：针头校验/清洗已统一到针头设置页（NeedlePara.ini），工位页删除这两张表（旧代码注释保留在下面）====="
    for i in sorted(to_comment):
        ln = lines[i]
        if not ln.strip().startswith("//"):
            lines[i] = "//" + ln
    ins = []
    if first_block is not None:
        ins.append((first_block, "            " + dmarker))
    if first_other is not None:
        # 声明/初始化里第一处的行号（排在前面的）
        pass
    # 在第一个被注释的“初始化行”前也加标记（若比 first_block 靠前）
    init_idx = None
    for i in sorted(to_comment):
        if " = new " in lines[i]:
            init_idx = i; break
    # 重新计算插入位置（要在原始行号插入）
    inserts = []
    if first_block is not None:
        inserts.append((first_block, "            " + dmarker))
    if init_idx is not None and (first_block is None or init_idx < first_block):
        inserts.append((init_idx, "            " + dmarker))
    # 声明区标记
    decl_idx = None
    for i in sorted(to_comment):
        if re.match(r'^\s*//\s*private\s+.*\b(tbl_G2|tbl_G3)\b', lines[i]):
            decl_idx = i; break
    if decl_idx is not None:
        inserts.append((decl_idx, "            " + dmarker))
    # 去重 & 从后往前插入
    seen = set()
    for idx, txt in sorted(inserts, key=lambda x: -x[0]):
        if idx in seen: continue
        seen.add(idx)
        lines.insert(idx, txt)
    wr(f, "\n".join(lines))

print("code patched OK")
