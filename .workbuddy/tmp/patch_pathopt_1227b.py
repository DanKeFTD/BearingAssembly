# -*- coding: utf-8 -*-
# 2026-12-27 修改（续）：Form_SystemPara / Designer / Form_Main 路径层级调整（旧代码注释保留）
import re

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227"
F_FORM = ROOT + r"/MainCode/03—FormStation/SystemPara/Form_SystemPara.cs"
F_DESIGN = ROOT + r"/MainCode/03—FormStation/SystemPara/Form_SystemPara.Designer.cs"
F_MAIN = ROOT + r"/MainCode/02—FormMain/Form_Main.cs"

def read(f):
    b = open(f, 'rb').read()
    return b.startswith(b'\xef\xbb\xbf'), b.decode('utf-8-sig')

def write(f, bom, t):
    open(f, 'wb').write((b'\xef\xbb\xbf' if bom else b'') + t.encode('utf-8'))

def J(*lines):
    return '\r\n'.join(lines)

def rep(t, old, new, cnt=1):
    assert t.count(old) == cnt, "anchor count %d != %d : %r" % (t.count(old), cnt, old[:80].encode('unicode_escape'))
    return t.replace(old, new, cnt)

# ==================== 3. Form_SystemPara.cs ====================
bom, t = read(F_FORM)

old_cmp = J(
    '            if (Para_System.strPath_保存NG图像路径 != txt_NG图像保存Path.Text)',
    '            {',
    '                Form_Main.Instance().AddModifyRecord("工艺参数—保存NG图像路径", Para_System.strPath_保存NG图像路径.ToString(), txt_NG图像保存Path.Text);',
    '            }')
new_cmp = J(
    '            //===== 2026-12-27 修改：该路径现在是图像保存根路径（其下自动建 图像保存\\OK|NG\\日期），保存前先规范化（旧代码保留在下面注释里）=====',
    '            string str图像保存根路径 = Para_System.NormalizeImageSaveRootPath(txt_NG图像保存Path.Text);',
    '            if (Para_System.strPath_保存NG图像路径 != str图像保存根路径)',
    '            {',
    '                Form_Main.Instance().AddModifyRecord("工艺参数—图像保存路径", Para_System.strPath_保存NG图像路径.ToString(), str图像保存根路径);',
    '            }',
    '            //if (Para_System.strPath_保存NG图像路径 != txt_NG图像保存Path.Text)',
    '            //{',
    '            //    Form_Main.Instance().AddModifyRecord("工艺参数—保存NG图像路径", Para_System.strPath_保存NG图像路径.ToString(), txt_NG图像保存Path.Text);',
    '            //}')
t = rep(t, old_cmp, new_cmp)

old_save = '            Para_System.strPath_保存NG图像路径 = txt_NG图像保存Path.Text;'
new_save = J(
    '            //===== 2026-12-27 修改：保存根路径（旧行保留在下面注释里）=====',
    '            Para_System.strPath_保存NG图像路径 = str图像保存根路径;',
    '            //Para_System.strPath_保存NG图像路径 = txt_NG图像保存Path.Text;')
t = rep(t, old_save, new_save)

old_show = '                txt_NG图像保存Path.Text = Para_System.strPath_保存NG图像路径;'
new_show = J(
    '                //===== 2026-12-27 修改：显示时也按根路径规范化（旧行保留在下面注释里）=====',
    '                txt_NG图像保存Path.Text = Para_System.NormalizeImageSaveRootPath(Para_System.strPath_保存NG图像路径);',
    '                //txt_NG图像保存Path.Text = Para_System.strPath_保存NG图像路径;')
t = rep(t, old_show, new_show)

write(F_FORM, bom, t)
print("Form_SystemPara ok")

# ==================== 4. Form_SystemPara.Designer.cs ====================
bom, t = read(F_DESIGN)
old_lbl = '            this.labelX1.Text = "NG图像保存路径：";'
new_lbl = J(
    '            //===== 2026-12-27 修改：路径含义改为图像保存根路径（其下自动建 图像保存\\OK|NG\\日期），标签改为“图像保存路径”（旧行保留在下面注释里）=====',
    '            this.labelX1.Text = "图像保存路径：";',
    '            //this.labelX1.Text = "NG图像保存路径：";')
t = rep(t, old_lbl, new_lbl)
write(F_DESIGN, bom, t)
print("Form_SystemPara.Designer ok")

# ==================== 5. Form_Main.cs ====================
bom, t = read(F_MAIN)
old_clean = J(
    '                // 清理NG图像',
    '                LogOperate.DeleteFolder(Para_System.strPath_保存NG图像路径, Para_System.n图片保存时间);',
    '',
    '                // 清理普通图像',
    '                LogOperate.DeleteFolder(Para_System.strPath_保存图像路径, Para_System.n图片保存时间);')
new_clean = J(
    '                //===== 2026-12-27 修改：图像路径改为 设置路径\\图像保存\\OK|NG\\yyyyMMdd\\...，过期清理分别对 OK/NG 目录按日期子文件夹清理（旧代码保留在下面注释里）=====',
    '                // 清理NG图像',
    '                LogOperate.DeleteFolder(VisionAbstract.GetNGImageSaveDir(), Para_System.n图片保存时间);',
    '',
    '                // 清理OK图像',
    '                LogOperate.DeleteFolder(VisionAbstract.GetOKImageSaveDir(), Para_System.n图片保存时间);',
    '',
    '                //// 清理NG图像',
    '                //LogOperate.DeleteFolder(Para_System.strPath_保存NG图像路径, Para_System.n图片保存时间);',
    '',
    '                //// 清理普通图像',
    '                //LogOperate.DeleteFolder(Para_System.strPath_保存图像路径, Para_System.n图片保存时间);')
t = rep(t, old_clean, new_clean)
write(F_MAIN, bom, t)
print("Form_Main ok")
