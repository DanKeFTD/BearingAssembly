# -*- coding: utf-8 -*-
"""
2026-12-06 对 Form_DispensTeach.cs 打补丁
 一、GetParaFromUI：补 DispenseCalb 的 Y 方向回存（TeachImageY / TeachPhotoY / TeachDispensY）+ 修改记录 + 严格模式返回值判断
 二、ShowParaToUI：把 6 个标定值回填到 6 个 DoubleInput（以前打开窗口显示的是 Designer 初值 1）
 三、ShowSelectRowLine：修掉把 _para.IndexNum 当列表下标导致的越界
 四、btn_AddLine：修掉给 List<ROILine> 越界下标赋值导致的"增加轨迹"失败
原文件是 GBK(无BOM)，按项目约定统一转 UTF-8 带 BOM + CRLF。
"""
import io, sys

P = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1206\MainCode\05—FormCalibration\DispenseTeach\Form_DispensTeach.cs"

raw = open(P, 'rb').read()
txt = raw.decode('gbk')
lines = txt.split('\r\n')

def at(n):
    return lines[n - 1]

def check(n, must):
    if must not in at(n):
        raise SystemExit("定位失败: 第%d行没有 '%s'，实际=%r" % (n, must, at(n)))

def replace_line(n, new_lines):
    lines[n - 1:n] = new_lines

def insert_after(n, new_lines):
    lines[n:n] = new_lines

# ---------- 先做高位行，避免行号漂移 ----------

# 4. btn_AddLine —— 第 704 行
check(704, 'setROIShape(ROI_LineCheckList[_para.IndexNum])')
replace_line(704, [
    '                    //===== 2026-12-06 修改：同上，改用本次新建的那条 ROI（旧行见上面注释）=====',
    '                    //ROICont.setROIShape(ROI_LineCheckList[_para.IndexNum]);',
    '                    ROICont.setROIShape(roiNew);',
])

# 4. btn_AddLine —— 第 702 行
check(702, 'ROI_LineCheckList[_para.IndexNum].createLine')
replace_line(702, [
    '                    //===== 2026-12-06 修改：改用本次新建的那条 ROI（旧行见上面注释）=====',
    '                    //ROI_LineCheckList[_para.IndexNum].createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);',
    '                    roiNew.createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);',
])

# 4. btn_AddLine —— 第 694 行
check(694, 'setROIShape(ROI_LineCheckList[_para.IndexNum])')
replace_line(694, [
    '                    //===== 2026-12-06 修改：同上，改用本次新建的那条 ROI（旧行见上面注释）=====',
    '                    //ROICont.setROIShape(ROI_LineCheckList[_para.IndexNum]);',
    '                    ROICont.setROIShape(roiNew);',
])

# 4. btn_AddLine —— 第 690 行
check(690, 'ROI_LineCheckList[_para.IndexNum].getROIData()')
replace_line(690, [
    '                //===== 2026-12-06 修改：改用本次新建的那条 ROI（旧行见上面注释）=====',
    '                //HTuple ht = ROI_LineCheckList[_para.IndexNum].getROIData();',
    '                HTuple ht = roiNew.getROIData();',
])

# 4. btn_AddLine —— 第 688 行（真正的病根：List 越界下标赋值）
check(688, 'ROI_LineCheckList[_para.IndexNum] = new ROILine();')
replace_line(688, [
    '                //===== 2026-12-06 修改：原代码给 List<ROILine> 直接用下标赋值，Count 只有 6 时下标 6/7 必然越界，',
    '                //                      异常被下面的 catch 吞掉，表现就是「增加轨迹」一直加不上、只看得到一条日志。',
    '                //                      另外列表是 0 基、线号是 1 基，新行对应的下标应为 IndexNum - 1。',
    '                //                      旧代码：ROI_LineCheckList[_para.IndexNum] = new ROILine();',
    '                //=====',
    '                ROILine roiNew = GetOrCreateRoiLine(_para.IndexNum - 1);',
])

# 3. 在 ShowSelectRowLine 方法结束后插入工具方法（第 462 行是方法的收尾 }）
check(462, '}')
insert_after(462, [
    '',
    '        /// <summary>',
    '        /// 2026-12-06 新增：取 ROI_LineCheckList 第 nIdx 条（0 基），不够长就先补到 nIdx + 1 条。',
    '        /// List 对超出 Count 的下标赋值会抛 ArgumentOutOfRangeException，',
    '        /// 「增加轨迹」以前就是在这里失败、又被 catch 吞掉的。',
    '        /// </summary>',
    '        private ROILine GetOrCreateRoiLine(int nIdx)',
    '        {',
    '            if (nIdx < 0) nIdx = 0;',
    '',
    '            while (ROI_LineCheckList.Count <= nIdx)',
    '            {',
    '                ROI_LineCheckList.Add(new ROILine());',
    '            }',
    '',
    '            if (ROI_LineCheckList[nIdx] == null)',
    '            {',
    '                ROI_LineCheckList[nIdx] = new ROILine();',
    '            }',
    '            return ROI_LineCheckList[nIdx];',
    '        }',
])

# 3. ShowSelectRowLine —— 第 450 行
check(450, 'setROIShape(ROI_LineCheckList[_para.IndexNum])')
replace_line(450, [
    '                        //===== 2026-12-06 修改：改用当前行对应的那条 ROI（旧行见上面注释）=====',
    '                        //ROICont.setROIShape(ROI_LineCheckList[_para.IndexNum]);',
    '                        ROICont.setROIShape(roiCur);',
])

# 3. ShowSelectRowLine —— 第 448 行
check(448, 'ROI_LineCheckList[_para.IndexNum].createLine')
replace_line(448, [
    '                        //ROI_LineCheckList[_para.IndexNum].createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);',
    '                        roiCur.createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);',
])

# 3. ShowSelectRowLine —— 第 440 行
check(440, 'setROIShape(ROI_LineCheckList[nRow])')
replace_line(440, [
    '                        //===== 2026-12-06 修改：改用当前行对应的那条 ROI（旧行见上面注释）=====',
    '                        //ROICont.setROIShape(ROI_LineCheckList[nRow]);',
    '                        ROICont.setROIShape(roiCur);',
])

# 3. ShowSelectRowLine —— 第 437 行
check(437, 'ROI_LineCheckList[nRow].getROIData()')
replace_line(437, [
    '                    //===== 2026-12-06 修改：原来直接 ROI_LineCheckList[nRow] 取，列表比行数短时一样会抛异常，',
    '                    //                      统一走 GetOrCreateRoiLine 兜底（不够就补）。',
    '                    //                      旧代码：HTuple ht = ROI_LineCheckList[nRow].getROIData();',
    '                    //=====',
    '                    ROILine roiCur = GetOrCreateRoiLine(nRow);',
    '                    HTuple ht = roiCur.getROIData();',
])

# 2. ShowParaToUI —— 第 142 行的 //AI 补充
check(142, 'AI')
replace_line(142, [
    '                //===== 2026-12-06 修改：以前这里只回填了 Mark 中心和表格，6 个标定输入框一个都没填，',
    '                //                      于是打开窗口看到的是 Designer 里的初值（Value = 1），一按保存就把真实标定值改成 1，',
    '                //                      现场还看不出来。这里把 DispenseCalb 的 6 个值回填到对应控件。',
    '                //                      旧代码：//AI 补充 =====',
    '                if (_para.TeachPar != null)',
    '                {',
    '                    dinTeachUpImageX.Value = _para.TeachPar.TeachImageX;',
    '                    dinTeachUpImageY.Value = _para.TeachPar.TeachImageY;',
    '',
    '                    dinTeachPhotoX.Value = _para.TeachPar.TeachPhotoX;',
    '                    dinTeachPhotoY.Value = _para.TeachPar.TeachPhotoY;',
    '',
    '                    dinTeachX.Value = _para.TeachPar.TeachDispensX;',
    '                    dinTeachY.Value = _para.TeachPar.TeachDispensY;',
    '                }',
])

# 1. GetParaFromUI —— 第 128 行的 //AI 补充：补 Y 方向回存
check(128, 'AI')
replace_line(128, [
    '            //===== 2026-12-06 修改：补齐 DispenseCalb 的 Y 方向回存。',
    '            //                      DispenseCalb 有 TeachImageY / TeachPhotoY / TeachDispensY 三个字段，',
    '            //                      以前本函数只赋了 X，所以这三项一直是 0，存进 ini 也是 0，',
    '            //                      GetOffset() 算出来的 offsetY 因此是错的。',
    '            //                      旧代码：//AI 补充 =====',
    '            _para.TeachPar.TeachImageY = dinTeachUpImageY.Value;',
    '',
    '            _para.TeachPar.TeachPhotoY = dinTeachPhotoY.Value;',
    '',
    '            _para.TeachPar.TeachDispensY = dinTeachY.Value;',
])

# 1. 补修改记录：示教DispensY（在第 116 行 TeachX 记录之后）
check(116, '示教TeachX')
insert_after(116, [
    '            //===== 2026-12-06 新增：同上，补针头示教位 Y 的修改记录 =====',
    '            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教DispensY", _para.TeachPar.TeachDispensY.ToString(), dinTeachY.Value.ToString());',
])

# 1. 补修改记录：示教PhotoY（在第 114 行 PhotoX 记录之后）
check(114, '示教PhotoX')
insert_after(114, [
    '            //===== 2026-12-06 新增：以前只记 X 的修改，Y 改了不留痕 =====',
    '            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教PhotoY", _para.TeachPar.TeachPhotoY.ToString(), dinTeachPhotoY.Value.ToString());',
])

# 1. GetParaFromUI —— 第 100 行：严格模式返回值判断
check(100, 'CollectTeachParaFromGrid(true)')
replace_line(100, [
    '            //===== 2026-12-06 修改：补返回值判断。CollectTeachParaFromGrid(true) 在表格有非法数字时返回 false，',
    '            //                      原代码不看返回值，会带着半截表格数据继续往下把标定值写进参数。',
    '            //                      旧代码：this.CollectTeachParaFromGrid(true); =====',
    '            if (!this.CollectTeachParaFromGrid(true)) return;',
])

out = '\r\n'.join(lines)
open(P, 'wb').write(b'\xef\xbb\xbf' + out.encode('utf-8'))
print('OK, 行数=%d' % len(lines))
