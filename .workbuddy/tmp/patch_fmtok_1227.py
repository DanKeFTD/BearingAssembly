# -*- coding: utf-8 -*-
# 2026-12-27 修改：图片格式选择只针对 OK 原图；NG 原图与效果图固定 bmp
import re

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227"
F_VISION = ROOT + r"/MainCode/04—FormCam/VisionPara/VisionAbstract.cs"
DESIGNS = [
    ROOT + r"/MainCode/04—FormCam/VisionPara/LocalAlgo/Form_PosCam.designer.cs",
    ROOT + r"/MainCode/04—FormCam/VisionPara/LocalAlgo/Form_BallCam.designer.cs",
    ROOT + r"/MainCode/04—FormCam/VisionPara/LocalAlgo/Form_GlauCam.designer.cs",
    ROOT + r"/MainCode/04—FormCam/VisionPara/LocalAlgo/Form_DispenseCheckCam.designer.cs",
]

def read(f):
    b = open(f, 'rb').read()
    return b.startswith(b'\xef\xbb\xbf'), b.decode('utf-8-sig')

def write(f, bom, t):
    open(f, 'wb').write((b'\xef\xbb\xbf' if bom else b'') + t.encode('utf-8'))

def J(*lines):
    return '\r\n'.join(lines)

def comment(old, indent=''):
    out = []
    for ln in old.splitlines(True):
        s = ln.rstrip('\r\n'); eol = ln[len(s):]
        if s.strip() == '':
            out.append(ln); continue
        lead = s[:len(s) - len(s.lstrip())]
        out.append(lead + '//' + s[len(lead):] + eol)
    return ''.join(out)

def rep(t, old, new, cnt=1):
    assert t.count(old) == cnt, "anchor count %d != %d : %r" % (t.count(old), cnt, old[:90].encode('unicode_escape'))
    return t.replace(old, new, cnt)

bom, t = read(F_VISION)

# ---- NG 原图固定 bmp ----
start = '        public void SaveNG识别图像'
end = '        //===== 2026-12-27 修改：新增保存效果图'
i = t.index(start); j = t.index(end, i)
reg = t[i:j]

o1 = '            string str格式 = GetSaveImageFormat();\r\n'
n1 = J('            //===== 2026-12-27 修改：NG原图固定用 bmp 保存（图片格式选择只针对OK原图，旧行保留在下面注释里）=====',
       '            string str格式 = "bmp";',
       '            //string str格式 = GetSaveImageFormat();') + '\r\n'
reg = rep(reg, o1, n1)

o2 = '            string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）\r\n'
n2 = J('            //===== 2026-12-27 修改：NG原图扩展名固定 .bmp（旧行保留在下面注释里）=====',
       '            string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）',
       '            //string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）') + '\r\n'
reg = rep(reg, o2, n2)
t = t[:i] + reg + t[j:]

# ---- 效果图固定 bmp ----
start = '        private void SaveEffectImage'
end = '        /// <summary>\r\n        /// 保存图片格式规范化'
i = t.index(start); j = t.index(end, i)
reg = t[i:j]

o1 = '                string str格式 = GetSaveImageFormat();\r\n'
n1 = J('                //===== 2026-12-27 修改：效果图(OK/NG)固定用 bmp 保存（图片格式选择只针对OK原图，旧行保留在下面注释里）=====',
       '                string str格式 = "bmp";',
       '                //string str格式 = GetSaveImageFormat();') + '\r\n'
reg = rep(reg, o1, n1)

o2 = '                string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）\r\n'
n2 = J('                //===== 2026-12-27 修改：效果图扩展名固定 .bmp（旧行保留在下面注释里）=====',
       '                string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）',
       '                //string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）') + '\r\n'
reg = rep(reg, o2, n2)
t = t[:i] + reg + t[j:]

write(F_VISION, bom, t)
print("VisionAbstract ok")

# ---- 四个窗体标签改为“OK图片格式：” ----
for f in DESIGNS:
    bom, t = read(f)
    old = '            this.labelX_ImgFormat.Text = "图片格式：";'
    new = J('            //===== 2026-12-27 修改：图片格式选择只作用于OK原图（NG原图/效果图固定bmp），标签改为“OK图片格式”（旧行保留在下面注释里）=====',
            '            this.labelX_ImgFormat.Text = "OK图片格式：";',
            '            //this.labelX_ImgFormat.Text = "图片格式：";')
    t = rep(t, old, new)
    write(f, bom, t)
    print(f.split('/')[-1], "ok")
