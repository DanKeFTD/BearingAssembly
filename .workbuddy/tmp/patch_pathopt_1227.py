# -*- coding: utf-8 -*-
# 2026-12-27 修改：图像保存路径层级改为「系统参数设置路径\图像保存\OK|NG\yyyyMMdd\工位_检测项\文件」
# 旧代码全部以注释保留
import re, os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227"
F_VISION = ROOT + r"/MainCode/04—FormCam/VisionPara/VisionAbstract.cs"
F_PARASY = ROOT + r"/MainCode/03—FormStation/SystemPara/Para_System.cs"
F_FORM = ROOT + r"/MainCode/03—FormStation/SystemPara/Form_SystemPara.cs"
F_DESIGN = ROOT + r"/MainCode/03—FormStation/SystemPara/Form_SystemPara.Designer.cs"
F_MAIN = ROOT + r"/MainCode/02—FormMain/Form_Main.cs"

def read(f):
    b = open(f, 'rb').read()
    return b.startswith(b'\xef\xbb\xbf'), b.decode('utf-8-sig')

def write(f, bom, t):
    open(f, 'wb').write((b'\xef\xbb\xbf' if bom else b'') + t.encode('utf-8'))

def comment(old):
    out = []
    for ln in old.splitlines(True):
        s = ln.rstrip('\r\n')
        eol = ln[len(s):]
        if s.strip() == '':
            out.append(ln)
            continue
        lead = s[:len(s) - len(s.lstrip())]
        out.append(lead + '//' + s[len(lead):] + eol)
    return ''.join(out)

def rep(t, old, new, cnt=1):
    assert t.count(old) == cnt, "anchor count %d != %d : %r" % (t.count(old), cnt, old[:80])
    return t.replace(old, new, cnt)

# ==================== 1. VisionAbstract.cs ====================
bom, t = read(F_VISION)

helpers = '''        //===== 2026-12-27 修改：图像保存路径层级统一为「系统参数设置路径\\图像保存\\OK|NG\\yyyyMMdd\\工位_检测项\\文件」=====
        /// <summary>系统参数设置的图像保存根路径（兼容旧配置：填成 ...\\NG图像保存 或 ...\\图像保存 时自动退回上级目录）</summary>
        public static string GetImageSaveRootPath()
        {
            return Para_System.NormalizeImageSaveRootPath(Para_System.strPath_保存NG图像路径);
        }

        /// <summary>OK图像总目录：设置路径\\图像保存\\OK</summary>
        public static string GetOKImageSaveDir()
        {
            return GetImageSaveRootPath() + "\\\\图像保存\\\\OK";
        }

        /// <summary>NG图像总目录：设置路径\\图像保存\\NG</summary>
        public static string GetNGImageSaveDir()
        {
            return GetImageSaveRootPath() + "\\\\图像保存\\\\NG";
        }

        /// <summary>按结果拼出当天该工位的存图目录并创建：图像保存\\OK|NG\\yyyyMMdd\\功能名_检测项</summary>
        private string GetOrCreateImageSaveDir(bool bNG)
        {
            string strDir = (bNG ? GetNGImageSaveDir() : GetOKImageSaveDir()) + "\\\\" + DateTime.Now.ToString("yyyyMMdd") + "\\\\" + StrFuncName + "_" + CheckName;
            if (Directory.Exists(strDir) == false)
            {
                Directory.CreateDirectory(strDir);
            }
            return strDir;
        }

        private static readonly object saveLock = new object();'''

old_lock = '        private static readonly object saveLock = new object();'
assert t.count(old_lock) == 1
t = t.replace(old_lock, helpers, 1)

# --- Save识别图像 ---
pat = re.compile(r'(public void Save识别图像\(HImage img , string str图像类型 =""\)\r\n        \{\r\n            HImage Image2 = img\.CopyImage\(\);\r\n)(.*?)(            //===== 2026-12-27 修改：保存格式按当前视觉对象的 ImageSaveFormat)', re.S)
m = pat.search(t)
assert m, "Save识别图像 block not found"
new_block = (m.group(1)
    + '            //===== 2026-12-27 修改：保存路径改为「设置路径\\图像保存\\OK\\yyyyMMdd\\工位_检测项」（原为 strPath_保存图像路径\\yyyyMMdd\\工位_检测项，旧代码保留在下面注释里）=====\r\n'
    + '            string str三级路径 = GetOrCreateImageSaveDir(false);\r\n'
    + comment(m.group(2))
    + m.group(3))
t = t[:m.start()] + new_block + t[m.end():]

# --- SaveNG识别图像 ---
pat = re.compile(r'(public void SaveNG识别图像\(HImage img, string str图像类型 = ""\)\r\n        \{\r\n            HImage Image2 = img\.CopyImage\(\);\r\n)(.*?)(            //===== 2026-12-27 修改：保存格式按当前视觉对象的 ImageSaveFormat)', re.S)
m = pat.search(t)
assert m, "SaveNG识别图像 block not found"
new_block = (m.group(1)
    + '            //===== 2026-12-27 修改：保存路径改为「设置路径\\图像保存\\NG\\yyyyMMdd\\工位_检测项\\文件」（原为 strPath_保存NG图像路径\\yyyyMMdd\\工位_检测项，旧代码保留在下面注释里）=====\r\n'
    + '            string str三级路径 = GetOrCreateImageSaveDir(true);\r\n'
    + comment(m.group(2))
    + m.group(3))
t = t[:m.start()] + new_block + t[m.end():]

# --- SaveEffectImage ---
pat = re.compile(r'                string FolderPath = bNG \? Para_System\.strPath_保存NG图像路径 : Para_System\.strPath_保存图像路径;\r\n.*?(?=                string str格式 = GetSaveImageFormat\(\);)', re.S)
m = pat.search(t)
assert m, "SaveEffectImage block not found"
new_block = ('                //===== 2026-12-27 修改：效果图保存路径同样改为「设置路径\\图像保存\\OK|NG\\yyyyMMdd\\工位_检测项\\文件」（旧代码保留在下面注释里）=====\r\n'
    + '                string str三级路径 = GetOrCreateImageSaveDir(bNG);\r\n'
    + comment(m.group(0)))
t = t[:m.start()] + new_block + t[m.end():]

write(F_VISION, bom, t)
print("VisionAbstract ok")

# ==================== 2. Para_System.cs ====================
bom, t = read(F_PARASY)

old_def = '        public static string strPath_保存NG图像路径 = "D:\\\\LOG\\\\NG图像保存";'
new_def = ('        //===== 2026-12-27 修改：图像保存路径改为统一根路径（其下自动建 图像保存\\OK 与 图像保存\\NG\\日期），默认值由 D:\\LOG\\NG图像保存 改为 D:\\LOG；\r\n'
    '        //  字段名与 ini 键名沿用旧名以兼容旧配置，实际含义已是根路径；旧行保留在下面注释里 =====\r\n'
    '        public static string strPath_保存NG图像路径 = "D:\\\\LOG";\r\n'
    '        //public static string strPath_保存NG图像路径 = "D:\\\\LOG\\\\NG图像保存";')
t = rep(t, old_def, new_def)

# 在类开头加规范化方法（放在枚举之后、第一个静态字段之前更安全；这里插在 "public static class Para_System\n    {\n" 后面）
anchor = '    public static class Para_System\r\n    {\r\n'
assert t.count(anchor) == 1
norm = '''    public static class Para_System
    {
        //===== 2026-12-27 修改：图像保存根路径规范化（空则默认 D:\\LOG；去末尾斜杠；旧配置 ...\\NG图像保存 / ...\\图像保存 退回上级目录）=====
        public static string NormalizeImageSaveRootPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return "D:\\\\LOG";
            }
            path = path.Trim().TrimEnd('\\\\', '/');
            if (path.EndsWith("\\\\NG图像保存", StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring(0, path.Length - "\\\\NG图像保存".Length);
            }
            else if (path.EndsWith("\\\\图像保存", StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring(0, path.Length - "\\\\图像保存".Length);
            }
            path = path.TrimEnd('\\\\', '/');
            if (string.IsNullOrWhiteSpace(path))
            {
                return "D:\\\\LOG";
            }
            return path;
        }

'''
t = t.replace(anchor, norm, 1)

old_read = '                strPath_保存NG图像路径 = IniOperate.Read_string(Section, "保存NG图像路径", strPath);'
new_read = ('                strPath_保存NG图像路径 = IniOperate.Read_string(Section, "保存NG图像路径", strPath);\r\n'
    '                //===== 2026-12-27 修改：读取后规范化为根路径（旧 ini 里存的是 ...\\NG图像保存，这里自动退回上一级）=====\r\n'
    '                strPath_保存NG图像路径 = NormalizeImageSaveRootPath(strPath_保存NG图像路径);')
t = rep(t, old_read, new_read)

write(F_PARASY, bom, t)
print("Para_System ok")

# ==================== 3. Form_SystemPara.cs ====================
bom, t = read(F_FORM)

old_cmp = '''            if (Para_System.strPath_保存NG图像路径 != txt_NG图像保存Path.Text)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—保存NG图像路径", Para_System.strPath_保存NG图像路径.ToString(), txt_NG图像保存Path.Text);
            }'''
new_cmp = '''            //===== 2026-12-27 修改：该路径现在是图像保存根路径（其下自动建 图像保存\\OK|NG\\日期），保存前先规范化（旧代码保留在下面注释里）=====
            string str图像保存根路径 = Para_System.NormalizeImageSaveRootPath(txt_NG图像保存Path.Text);
            if (Para_System.strPath_保存NG图像路径 != str图像保存根路径)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—图像保存路径", Para_System.strPath_保存NG图像路径.ToString(), str图像保存根路径);
            }
            //if (Para_System.strPath_保存NG图像路径 != txt_NG图像保存Path.Text)
            //{
            //    Form_Main.Instance().AddModifyRecord("工艺参数—保存NG图像路径", Para_System.strPath_保存NG图像路径.ToString(), txt_NG图像保存Path.Text);
            //}'''
t = rep(t, old_cmp, new_cmp)

old_save = '            Para_System.strPath_保存NG图像路径 = txt_NG图像保存Path.Text;'
new_save = ('            //===== 2026-12-27 修改：保存根路径（旧行保留在下面注释里）=====\r\n'
    '            Para_System.strPath_保存NG图像路径 = str图像保存根路径;\r\n'
    '            //Para_System.strPath_保存NG图像路径 = txt_NG图像保存Path.Text;')
t = rep(t, old_save, new_save)

old_show = '                txt_NG图像保存Path.Text = Para_System.strPath_保存NG图像路径;'
new_show = ('                //===== 2026-12-27 修改：显示时也按根路径规范化（旧行保留在下面注释里）=====\r\n'
    '                txt_NG图像保存Path.Text = Para_System.NormalizeImageSaveRootPath(Para_System.strPath_保存NG图像路径);\r\n'
    '                //txt_NG图像保存Path.Text = Para_System.strPath_保存NG图像路径;')
t = rep(t, old_show, new_show)

write(F_FORM, bom, t)
print("Form_SystemPara ok")

# ==================== 4. Form_SystemPara.Designer.cs ====================
bom, t = read(F_DESIGN)
old_lbl = '            this.labelX1.Text = "NG图像保存路径：";'
new_lbl = ('            //===== 2026-12-27 修改：路径含义改为图像保存根路径（其下自动建 图像保存\\OK|NG\\日期），标签改为“图像保存路径”（旧行保留在下面注释里）=====\r\n'
    '            this.labelX1.Text = "图像保存路径：";\r\n'
    '            //this.labelX1.Text = "NG图像保存路径：";')
t = rep(t, old_lbl, new_lbl)
write(F_DESIGN, bom, t)
print("Form_SystemPara.Designer ok")

# ==================== 5. Form_Main.cs ====================
bom, t = read(F_MAIN)
old_clean = '''                // 清理NG图像
                LogOperate.DeleteFolder(Para_System.strPath_保存NG图像路径, Para_System.n图片保存时间);

                // 清理普通图像
                LogOperate.DeleteFolder(Para_System.strPath_保存图像路径, Para_System.n图片保存时间);'''
new_clean = '''                //===== 2026-12-27 修改：图像路径改为 设置路径\\图像保存\\OK|NG\\yyyyMMdd\\...，过期清理分别对 OK/NG 目录按日期子文件夹清理（旧代码保留在下面注释里）=====
                // 清理NG图像
                LogOperate.DeleteFolder(VisionAbstract.GetNGImageSaveDir(), Para_System.n图片保存时间);

                // 清理OK图像
                LogOperate.DeleteFolder(VisionAbstract.GetOKImageSaveDir(), Para_System.n图片保存时间);

                //// 清理NG图像
                //LogOperate.DeleteFolder(Para_System.strPath_保存NG图像路径, Para_System.n图片保存时间);

                //// 清理普通图像
                //LogOperate.DeleteFolder(Para_System.strPath_保存图像路径, Para_System.n图片保存时间);'''
t = rep(t, old_clean, new_clean)
write(F_MAIN, bom, t)
print("Form_Main ok")
