# -*- coding: utf-8 -*-
# 2026-12-19 A3工位位置面板：去掉 测高 X/Y/Z 三行，只保留 拍照 X/Y/Z
import io, os, shutil

root = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程"
f = os.path.join(root, r"MainCode\03—FormStation\MovePara\FormABStationPara\Form_A3GluePos.cs")

s = io.open(f, "r", encoding="utf-8-sig", newline="").read()

def rep(old, new):
    global s
    assert s.count(old) == 1, (old[:60], s.count(old))
    s = s.replace(old, new)

rep(
"    ///   工位位置（代码挂在右中空白处，不在设计器里）：测高X/Y/Z → LeftDownGreaseX/Y/Z，\r\n"
"    ///     拍照X/Y/Z → LeftDownGreaseX/Y/Z，用于自动流程的\"测高 → 点胶 → 涂胶检测\"三段。\r\n",
"    //===== 2026-12-19 修改：工位位置面板去掉测高X/Y/Z，只保留拍照X/Y/Z（旧说明保留在下面注释里）=====\r\n"
"    //    ///   工位位置（代码挂在右中空白处，不在设计器里）：测高X/Y/Z → LeftDownGreaseX/Y/Z，\r\n"
"    //    ///     拍照X/Y/Z → LeftDownGreaseX/Y/Z，用于自动流程的\"测高 → 点胶 → 涂胶检测\"三段。\r\n"
"    ///   工位位置（代码挂在右中空白处，不在设计器里）：拍照X/Y/Z → LeftDownGreaseX/Y/Z，\r\n"
"    ///     用于自动流程的\"拍照 → 点胶 → 涂胶检测\"三段。\r\n"
)

rep(
"        private NumericUpDown _numMeasureX, _numMeasureY, _numMeasureZ;\r\n"
"        private NumericUpDown _numPhotoX, _numPhotoY, _numPhotoZ;\r\n",
"        //===== 2026-12-19 修改：工位位置面板去掉测高X/Y/Z，测高输入框字段一并注释（旧代码保留在下面注释里）=====\r\n"
"        //private NumericUpDown _numMeasureX, _numMeasureY, _numMeasureZ;\r\n"
"        private NumericUpDown _numPhotoX, _numPhotoY, _numPhotoZ;\r\n"
)

rep(
"        /// 用代码生成\"工位位置\"面板：6 行（测高X/Y/Z、拍照X/Y/Z），每行 = 输入框 +【移动】+【取当前】。\r\n",
"        //===== 2026-12-19 修改：面板只剩拍照 3 行（旧说明保留在下面注释里）=====\r\n"
"        ///// 用代码生成\"工位位置\"面板：6 行（测高X/Y/Z、拍照X/Y/Z），每行 = 输入框 +【移动】+【取当前】。\r\n"
"        /// 用代码生成\"工位位置\"面板：3 行（拍照X/Y/Z），每行 = 输入框 +【移动】+【取当前】。\r\n"
)

rep(
"        /// 位置对应自动流程：测高 = Step1~Step4，拍照 = Step20~Step22。\r\n",
"        ///// 位置对应自动流程：测高 = Step1~Step4，拍照 = Step20~Step22。\r\n"
"        /// 位置对应自动流程：拍照 = Step20~Step22。\r\n"
)

rep(
"            _grpTeach.Text = \"工位位置（自动流程：测高 → 点胶 → 涂胶检测）\";\r\n",
"            //===== 2026-12-19 修改：面板里测高已去掉，标题同步改为\"拍照\"（旧标题保留在下面注释里）=====\r\n"
"            //_grpTeach.Text = \"工位位置（自动流程：测高 → 点胶 → 涂胶检测）\";\r\n"
"            _grpTeach.Text = \"工位位置（自动流程：拍照 → 点胶 → 涂胶检测）\";\r\n"
)

rep(
"            _grpTeach.Size = new Size(650, 214);\r\n",
"            //===== 2026-12-19 修改：去掉 3 行测高后高度 214→140，避免下方留一大块空白（旧尺寸保留在下面注释里）=====\r\n"
"            //_grpTeach.Size = new Size(650, 214);\r\n"
"            _grpTeach.Size = new Size(650, 140);\r\n"
)

rep(
"            _numMeasureX = AddTeachRow(_grpTeach, 0, \"测高 X\", MainData.LeftDownGreaseX);\r\n"
"            _numMeasureY = AddTeachRow(_grpTeach, 1, \"测高 Y\", MainData.LeftDownGreaseY);\r\n"
"            _numMeasureZ = AddTeachRow(_grpTeach, 2, \"测高 Z\", MainData.LeftDownGreaseZ);\r\n"
"            _numPhotoX = AddTeachRow(_grpTeach, 3, \"拍照 X\", MainData.LeftDownGreaseX);\r\n"
"            _numPhotoY = AddTeachRow(_grpTeach, 4, \"拍照 Y\", MainData.LeftDownGreaseY);\r\n"
"            _numPhotoZ = AddTeachRow(_grpTeach, 5, \"拍照 Z\", MainData.LeftDownGreaseZ);\r\n",
"            //===== 2026-12-19 修改：去掉测高 X/Y/Z 三行，只保留拍照 X/Y/Z；拍照行号 3/4/5 上移为 0/1/2（旧代码保留在下面注释里）=====\r\n"
"            //_numMeasureX = AddTeachRow(_grpTeach, 0, \"测高 X\", MainData.LeftDownGreaseX);\r\n"
"            //_numMeasureY = AddTeachRow(_grpTeach, 1, \"测高 Y\", MainData.LeftDownGreaseY);\r\n"
"            //_numMeasureZ = AddTeachRow(_grpTeach, 2, \"测高 Z\", MainData.LeftDownGreaseZ);\r\n"
"            //_numPhotoX = AddTeachRow(_grpTeach, 3, \"拍照 X\", MainData.LeftDownGreaseX);\r\n"
"            //_numPhotoY = AddTeachRow(_grpTeach, 4, \"拍照 Y\", MainData.LeftDownGreaseY);\r\n"
"            //_numPhotoZ = AddTeachRow(_grpTeach, 5, \"拍照 Z\", MainData.LeftDownGreaseZ);\r\n"
"            _numPhotoX = AddTeachRow(_grpTeach, 0, \"拍照 X\", MainData.LeftDownGreaseX);\r\n"
"            _numPhotoY = AddTeachRow(_grpTeach, 1, \"拍照 Y\", MainData.LeftDownGreaseY);\r\n"
"            _numPhotoZ = AddTeachRow(_grpTeach, 2, \"拍照 Z\", MainData.LeftDownGreaseZ);\r\n"
)

rep(
"            lblTip.Location = new Point(12, 188);\r\n",
"            //===== 2026-12-19 修改：去掉 3 行测高后提示行跟着上移（旧位置 188 注释保留）=====\r\n"
"            //lblTip.Location = new Point(12, 188);\r\n"
"            lblTip.Location = new Point(12, 112);\r\n"
)

io.open(f, "w", encoding="utf-8-sig", newline="").write(s)
print("patched", f)
