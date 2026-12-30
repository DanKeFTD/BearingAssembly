# -*- coding: utf-8 -*-
# 2026-12-27: 存图文件名时间格式优化 yyyyMMdd-HHmmss -> yyyy-MM-dd_HH-mm-ss
import io, os
p = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227/MainCode/04—FormCam/VisionPara/VisionAbstract.cs"
with open(p, 'r', encoding='utf-8-sig', newline='') as f:
    t = f.read()

old = 'string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）'
new = ('//===== 2026-12-27 修改：文件名时间改为 2026-12-27_14-26-44（原 yyyyMMdd-HHmmss 连写不易辨认，旧行保留在下面注释里）=====\r\n'
       '            string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）\r\n'
       '            //string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）')
c = t.count(old)
assert c == 3, c
t = t.replace(old, new)
with open(p, 'w', encoding='utf-8-sig', newline='') as f:
    f.write(t)
print("ok", c)
