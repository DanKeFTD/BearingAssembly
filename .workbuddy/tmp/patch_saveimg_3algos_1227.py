# -*- coding: utf-8 -*-
# 2026-12-27: 让 DealGlauAlgo / DealBallAlgo / DealDispenseCheckAlgo 三个算法也按对象控制存图
#   1) DealPosAlgo.cs：三个算法的 ImageDataCheck 由旧 ImagePosCheck 迁到新 ImageDataCheck，并 override UseSaveOKImage/UseSaveNgImage
#   2) Form_GlauCam / Form_BallCam / Form_DispenseCheckCam：
#        - _ImageDataCheck 字段类型改 ImageDataCheck
#        - 「图像参数」页(superTabControlPanel1) 底部空位加“图像保存”分组(2 个 CheckBoxX：CB_UseSaveOKImage / CB_UseSaveNgImage)
#        - Show/Get 写进“数据检测”region，并挂到 ShowAllVisionParaToUI / GetAllParaFromUI 总入口
import os, sys

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227/MainCode/04—FormCam/VisionPara"
LOCAL = os.path.join(ROOT, "LocalAlgo")
TAG = "===== 2026-12-27 修改："

def read(p):
    b = open(p, "rb").read()
    assert b[:3] == b"\xef\xbb\xbf", p + " 不是 UTF-8 BOM"
    return b.decode("utf-8-sig").replace("\r\n", "\n")

def write(p, t):
    t = t.replace("\r\n", "\n").replace("\n", "\r\n")
    open(p, "wb").write(b"\xef\xbb\xbf" + t.encode("utf-8"))

def rep_once(t, old, new, name):
    c = t.count(old)
    assert c == 1, f"[{name}] 期望命中 1 次，实际 {c} 次：{old[:70]!r}"
    return t.replace(old, new, 1)

# ============================================================ 1. DealPosAlgo.cs
p = os.path.join(LOCAL, "DealPosAlgo.cs")
t = read(p)

old = '        public ImagePosCheck ImageDataCheck = new ImagePosCheck("ImageCheck");              //图像定位数据检测'
assert t.count(old) == 3, t.count(old)
new = (
    '        //' + TAG + '图像数据检测改用新 ImageDataCheck 类（与 DealPosAlgo 一致，支持 OK/NG 存图勾选）；旧类 ImagePosCheck 行保留在下面注释里 =====\n'
    '        public ImageDataCheck ImageDataCheck = new ImageDataCheck("ImageCheck");              //图像定位数据检测\n'
    '        //public ImagePosCheck ImageDataCheck = new ImagePosCheck("ImageCheck");              //图像定位数据检测\n'
    '        //' + TAG + '存图条件取本工具 ImageDataCheck 的 OK/NG 存图勾选（对应窗体“图像参数”页“图像保存”分组）=====\n'
    '        public override bool UseSaveOKImage { get { return ImageDataCheck.UseSaveOKImage; } }   //OK图像保存条件（本工具）\n'
    '        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具）'
)
t = t.replace(old, new)
write(p, t)
print("DealPosAlgo.cs OK")

# ============================================================ 2. 三个窗体 + 设计器
FORMS = [
    ("Form_BallCam", "DealBallAlgo"),
    ("Form_GlauCam", "DealGlauAlgo"),
    ("Form_DispenseCheckCam", "DealDispenseCheckAlgo"),
]

def lbl_prop_block(name, x, y, w, text, tab, h=21):
    return (
        "            // \n"
        f"            // {name}\n"
        "            // \n"
        f"            this.{name}.BackColor = System.Drawing.Color.Transparent;\n"
        f"            this.{name}.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;\n"
        f"            this.{name}.ForeColor = System.Drawing.Color.Black;\n"
        f"            this.{name}.Location = new System.Drawing.Point({x}, {y});\n"
        f'            this.{name}.Name = "{name}";\n'
        f"            this.{name}.Size = new System.Drawing.Size({w}, {h});\n"
        f"            this.{name}.TabIndex = {tab};\n"
        f'            this.{name}.Text = "{text}";\n'
    )

def chk_block(name, x, y, w, text, tab):
    return (
        "            // \n"
        f"            // {name}\n"
        "            // \n"
        f"            this.{name}.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;\n"
        f"            this.{name}.Location = new System.Drawing.Point({x}, {y});\n"
        f'            this.{name}.Name = "{name}";\n'
        f"            this.{name}.Size = new System.Drawing.Size({w}, 26);\n"
        f"            this.{name}.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;\n"
        f"            this.{name}.TabIndex = {tab};\n"
        f'            this.{name}.Text = "{text}";\n'
    )

GP_PROPS = (
    "            // \n"
    "            // gp_SaveImg\n"
    "            // \n"
    "            this.gp_SaveImg.BackColor = System.Drawing.Color.White;\n"
    "            this.gp_SaveImg.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;\n"
    "            this.gp_SaveImg.Controls.Add(this.CB_UseSaveOKImage);\n"
    "            this.gp_SaveImg.Controls.Add(this.CB_UseSaveNgImage);\n"
    "            this.gp_SaveImg.DisabledBackColor = System.Drawing.Color.Empty;\n"
    "            this.gp_SaveImg.Location = new System.Drawing.Point(10, 340);\n"
    "            this.gp_SaveImg.Name = \"gp_SaveImg\";\n"
    "            this.gp_SaveImg.Size = new System.Drawing.Size(285, 96);\n"
    "            // \n"
    "            // \n"
    "            // \n"
    "            this.gp_SaveImg.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;\n"
    "            this.gp_SaveImg.Style.BackColorGradientAngle = 90;\n"
    "            this.gp_SaveImg.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;\n"
    "            this.gp_SaveImg.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;\n"
    "            this.gp_SaveImg.Style.BorderBottomWidth = 1;\n"
    "            this.gp_SaveImg.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;\n"
    "            this.gp_SaveImg.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;\n"
    "            this.gp_SaveImg.Style.BorderLeftWidth = 1;\n"
    "            this.gp_SaveImg.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;\n"
    "            this.gp_SaveImg.Style.BorderRightWidth = 1;\n"
    "            this.gp_SaveImg.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;\n"
    "            this.gp_SaveImg.Style.BorderTopWidth = 1;\n"
    "            this.gp_SaveImg.Style.CornerDiameter = 4;\n"
    "            this.gp_SaveImg.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;\n"
    "            this.gp_SaveImg.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;\n"
    "            this.gp_SaveImg.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;\n"
    "            this.gp_SaveImg.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;\n"
    "            // \n"
    "            // \n"
    "            // \n"
    "            this.gp_SaveImg.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;\n"
    "            // \n"
    "            // \n"
    "            // \n"
    "            this.gp_SaveImg.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;\n"
    "            this.gp_SaveImg.TabIndex = 0;\n"
    "            this.gp_SaveImg.Text = \"图像保存\";\n"
) + chk_block("CB_UseSaveOKImage", 26, 26, 220, "启用OK图像保存", 1) + chk_block("CB_UseSaveNgImage", 26, 60, 220, "启用NG图像保存", 2)

for form, algo in FORMS:
    # ---------- form cs
    p = os.path.join(LOCAL, form + ".cs")
    t = read(p)

    t = rep_once(t,
        "        public ImagePosCheck _ImageDataCheck;",
        "        //" + TAG + f"图像数据检测对象改用新 ImageDataCheck 类（与 {algo}.ImageDataCheck 同类型）；旧 ImagePosCheck 行保留在下面注释里 =====\n"
        + "        public ImageDataCheck _ImageDataCheck;\n"
        + "        //public ImagePosCheck _ImageDataCheck;",
        form + " decl")

    old = """            GetOtherParaFromUI();
            //GetModelMatchParaFromUI_2();
            //GetNccModelMatchParaFromUI();

        }
        public void ShowAllVisionParaToUI()"""
    new = """            GetOtherParaFromUI();
            //GetModelMatchParaFromUI_2();
            //GetNccModelMatchParaFromUI();
            //""" + TAG + """保存参数时把“图像保存”分组(OK/NG存图勾选)写回 _ImageDataCheck（旧代码未调用）=====
            GetImageDataCheckPara();

        }
        public void ShowAllVisionParaToUI()"""
    t = rep_once(t, old, new, form + " GetAllParaFromUI")

    old = """            ShowOtherParaToUI();
            //ShowModelMatchParaToUI_2();
            //ShowNccModelMatchParaToUI();

        }"""
    new = """            ShowOtherParaToUI();
            //ShowModelMatchParaToUI_2();
            //ShowNccModelMatchParaToUI();
            //""" + TAG + """切换检测项目时把 _ImageDataCheck 的 OK/NG 存图勾选显示到“图像保存”分组（旧代码未调用）=====
            ShowImageDataCheckPara();

        }"""
    t = rep_once(t, old, new, form + " ShowAllVisionParaToUI")

    old = """        #region 图像数据检测

        private void BtZMovePhotoPos_Click(object sender, EventArgs e)
        {

        }
        private void BtZMoveZeroPos_Click(object sender, EventArgs e)
        {

        }



        #endregion"""
    new = """        #region 图像数据检测

        private void BtZMovePhotoPos_Click(object sender, EventArgs e)
        {

        }
        private void BtZMoveZeroPos_Click(object sender, EventArgs e)
        {

        }

        //""" + TAG + """新增：按对象控制存图 —— 读写“图像参数”页“图像保存”分组的 OK/NG 存图勾选（存到本工具 ImageCheck.ini 的 [ImageDataCheck]）=====
        public void GetImageDataCheckPara()
        {
            if (_ImageDataCheck == null) return;
            _ImageDataCheck.UseSaveOKImage = CB_UseSaveOKImage.Checked;
            _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
        }

        public void ShowImageDataCheckPara()
        {
            try
            {
                if (_ImageDataCheck == null) return;
                CB_UseSaveOKImage.Checked = _ImageDataCheck.UseSaveOKImage;
                CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
            }
            catch (Exception ex)
            {

            }
        }

        #endregion"""
    t = rep_once(t, old, new, form + " region")
    write(p, t)

    # ---------- designer
    p = os.path.join(LOCAL, form + ".designer.cs")
    t = read(p)

    old = "            this.groupPanel8 = new DevComponents.DotNetBar.Controls.GroupPanel();"
    new = old + """
            //""" + TAG + """「图像参数」页新增“图像保存”分组控件（OK/NG 存图勾选，按工具对象控制存图）=====
            this.gp_SaveImg = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.CB_UseSaveOKImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.CB_UseSaveNgImage = new DevComponents.DotNetBar.Controls.CheckBoxX();"""
    t = rep_once(t, old, new, form + " new")

    old = "            this.superTabControlPanel1.Controls.Add(this.groupPanel8);"
    new = old + "\n            //" + TAG + "把“图像保存”分组加到图像参数页（放在图像预处理分组下方空位）=====\n            this.superTabControlPanel1.Controls.Add(this.gp_SaveImg);"
    t = rep_once(t, old, new, form + " Controls.Add")

    old = """            // superTabControlPanel1
            // 
"""
    new = GP_PROPS + """            // superTabControlPanel1
            // 
"""
    t = rep_once(t, old, new, form + " props")

    old = "        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel8;"
    new = old + """
        //""" + TAG + """「图像参数」页“图像保存”分组控件字段 =====
        private DevComponents.DotNetBar.Controls.GroupPanel gp_SaveImg;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveOKImage;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveNgImage;"""
    t = rep_once(t, old, new, form + " fields")
    write(p, t)
    print(form + " OK")
