# -*- coding: utf-8 -*-
# 2026-12-21: 补齐 Form_PosCam「数据检测」页 (superTabControlPanel5 / panel4) 的 UI，
# 对应 ImageDataCheck 类字段 (UseImageDataCheck / UseSaveOKImage / UseSaveNgImage /
# BaseImageX / BaseImageY / BaseImageR / LimitDX / LimitDY / LimitDR)。
# 同时：DealPosAlgo.ImageDataCheck 类型改为新 ImageDataCheck 类；Form_PosCam Get/Show 绑定全部字段并挂到总存取入口。
import io, os, sys

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1221/MainCode/04—FormCam/VisionPara/LocalAlgo"
DEAL = os.path.join(ROOT, "DealPosAlgo.cs")
FORM = os.path.join(ROOT, "Form_PosCam.cs")
DES = os.path.join(ROOT, "Form_PosCam.designer.cs")

TAG = "===== 2026-12-21 修改："

def read(p):
    b = open(p, "rb").read()
    assert b[:3] == b"\xef\xbb\xbf", p + " 不是 UTF-8 BOM"
    t = b.decode("utf-8-sig").replace("\r\n", "\n")
    return t

def write(p, t):
    t = t.replace("\r\n", "\n").replace("\n", "\r\n")
    open(p, "wb").write(b"\xef\xbb\xbf" + t.encode("utf-8"))

def rep_once(t, old, new, name):
    c = t.count(old)
    assert c == 1, f"[{name}] 期望命中 1 次，实际 {c} 次：{old[:60]!r}"
    return t.replace(old, new, 1)

# ---------------------------------------------------------------- 1. DealPosAlgo.cs
t = read(DEAL)
old = "        public ImagePosCheck ImageDataCheck = new ImagePosCheck(\"ImageCheck\");              //图像定位数据检测"
new = (
    "        //" + TAG + "图像数据检测改用新 ImageDataCheck 类（支持OK/NG存图、基准R、上限DX/DY/DR），"
    "与 Form_PosCam 数据检测页绑定；旧类 ImagePosCheck 行保留在下面注释里 =====\n"
    "        public ImageDataCheck ImageDataCheck = new ImageDataCheck(\"ImageCheck\");              //图像定位数据检测\n"
    "        //public ImagePosCheck ImageDataCheck = new ImagePosCheck(\"ImageCheck\");              //图像定位数据检测"
)
# 四个 Deal*Algo 里同一行写法相同，只改第一处（DealPosAlgo，类开头 28 行）
assert t.count(old) == 4, t.count(old)
assert t.index(old) < t.index("public class DealGlauAlgo"), "第一处不是 DealPosAlgo"
t = t.replace(old, new, 1)
write(DEAL, t)
print("DealPosAlgo.cs OK")

# ---------------------------------------------------------------- 2. Form_PosCam.cs
t = read(FORM)

old = """            GetLIneMeasPara();
        }
        public void ShowAllVisionParaToUI()"""
new = """            GetLIneMeasPara();
            //""" + TAG + """保存参数时把「数据检测」页的值写回 _ImageDataCheck（原总入口未调用，导致本页参数保存不生效）=====
            GetImageDataCheckPara();
        }
        public void ShowAllVisionParaToUI()"""
t = rep_once(t, old, new, "GetAllParaFromUI")

old = """            ShowLineMeasPara();

        }"""
new = """            ShowLineMeasPara();
            //""" + TAG + """切换检测项目时把 _ImageDataCheck 的值显示到「数据检测」页（原总入口未调用，导致本页空白）=====
            ShowImageDataCheckPara();

        }"""
assert t.count(old) == 1, ('ShowAllVisionParaToUI 命中', t.count(old))
t = t.replace(old, new, 1)

old = """        #region 图像数据检测
        public void GetImageDataCheckPara()
        {
            _ImageDataCheck.AllowMaxDis = din_LimtMaxOffset.Value;
            _ImageDataCheck.BaseImageX = din_BaseImageX.Value;
            _ImageDataCheck.BaseImageY = din_BaseImageY.Value;
        }

        public void ShowImageDataCheckPara()
        {
            try
            {
                din_LimtMaxOffset.Value = _ImageDataCheck.AllowMaxDis;
                din_BaseImageX.Value = _ImageDataCheck.BaseImageX;
                din_BaseImageY.Value = _ImageDataCheck.BaseImageY;
                CB_UseImageDataCheck.Checked = _ImageDataCheck.UseImageDataCheck;
            }
            catch (Exception ex)
            {


            }
        }"""
new = """        #region 图像数据检测
        public void GetImageDataCheckPara()
        {
            //""" + TAG + """「数据检测」页补齐 ImageDataCheck 全部字段（启用/OK存图/NG存图/基准XYR/上限XYR）；
            //新类已无 AllowMaxDis 字段，旧代码只写 AllowMaxDis+基准XY，保留在下面注释里 =====
            if (_ImageDataCheck == null) return;
            _ImageDataCheck.UseImageDataCheck = CB_UseImageDataCheck.Checked;
            _ImageDataCheck.UseSaveOKImage = CB_UseSaveOKImage.Checked;
            _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
            _ImageDataCheck.BaseImageX = din_BaseImageX.Value;
            _ImageDataCheck.BaseImageY = din_BaseImageY.Value;
            _ImageDataCheck.BaseImageR = din_BaseImageR.Value;
            _ImageDataCheck.LimitDX = din_LimitDX.Value;
            _ImageDataCheck.LimitDY = din_LimitDY.Value;
            _ImageDataCheck.LimitDR = din_LimitDR.Value;
            //_ImageDataCheck.AllowMaxDis = din_LimtMaxOffset.Value;
            //_ImageDataCheck.BaseImageX = din_BaseImageX.Value;
            //_ImageDataCheck.BaseImageY = din_BaseImageY.Value;
        }

        public void ShowImageDataCheckPara()
        {
            try
            {
                if (_ImageDataCheck == null) return;
                //""" + TAG + """「数据检测」页补齐 ImageDataCheck 全部字段显示；
                //旧代码只显示 AllowMaxDis+基准XY（AllowMaxDis 新类已无），保留在下面注释里 =====
                CB_UseImageDataCheck.Checked = _ImageDataCheck.UseImageDataCheck;
                CB_UseSaveOKImage.Checked = _ImageDataCheck.UseSaveOKImage;
                CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
                din_BaseImageX.Value = _ImageDataCheck.BaseImageX;
                din_BaseImageY.Value = _ImageDataCheck.BaseImageY;
                din_BaseImageR.Value = _ImageDataCheck.BaseImageR;
                din_LimitDX.Value = _ImageDataCheck.LimitDX;
                din_LimitDY.Value = _ImageDataCheck.LimitDY;
                din_LimitDR.Value = _ImageDataCheck.LimitDR;
                //din_LimtMaxOffset.Value = _ImageDataCheck.AllowMaxDis;
                //din_BaseImageX.Value = _ImageDataCheck.BaseImageX;
                //din_BaseImageY.Value = _ImageDataCheck.BaseImageY;
                //CB_UseImageDataCheck.Checked = _ImageDataCheck.UseImageDataCheck;
            }
            catch (Exception ex)
            {


            }
        }"""
t = rep_once(t, old, new, "GetImageDataCheckPara/ShowImageDataCheckPara")
write(FORM, t)
print("Form_PosCam.cs OK")

# ---------------------------------------------------------------- 3. Form_PosCam.designer.cs
t = read(DES)

# 3.1 实例创建
old = "            this.panel4 = new System.Windows.Forms.Panel();\n"
assert t.count(old) == 1
new = old + """            //""" + TAG + """「数据检测」页(panel4)新增 ImageDataCheck 参数控件 =====
            this.gp_ImageDataCheck = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.labelX_DataCheckTip = new DevComponents.DotNetBar.LabelX();
            this.CB_UseImageDataCheck = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.CB_UseSaveOKImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.CB_UseSaveNgImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.labelX_BaseTitle = new DevComponents.DotNetBar.LabelX();
            this.labelX_BaseImageX = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageX = new DevComponents.Editors.DoubleInput();
            this.labelX_BaseImageY = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageY = new DevComponents.Editors.DoubleInput();
            this.labelX_BaseImageR = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageR = new DevComponents.Editors.DoubleInput();
            this.labelX_LimitTitle = new DevComponents.DotNetBar.LabelX();
            this.labelX_LimitDX = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDX = new DevComponents.Editors.DoubleInput();
            this.labelX_LimitDY = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDY = new DevComponents.Editors.DoubleInput();
            this.labelX_LimitDR = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDR = new DevComponents.Editors.DoubleInput();
"""
t = t.replace(old, new, 1)

# 3.2 BeginInit / SuspendLayout
old = "            this.superTabControlPanel5.SuspendLayout();\n"
assert t.count(old) == 1
new = """            //""" + TAG + """「数据检测」页新增控件：开始布局/初始化 =====
            this.panel4.SuspendLayout();
            this.gp_ImageDataCheck.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDR)).BeginInit();
""" + old
t = t.replace(old, new, 1)

# 3.3 控件属性块 + 挂到 panel4
old = """            // 
            // panel4
            // 
            this.panel4.Location = new System.Drawing.Point(3, 7);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(515, 517);
            this.panel4.TabIndex = 0;
"""
assert t.count(old) == 1, t.count(old)

def lbl(name, x, y, w, text, tab, *, far=False, bold=False, h=21):
    s = f"            // \n            // {name}\n            // \n"
    s += f"            this.{name}.BackColor = System.Drawing.Color.Transparent;\n"
    s += f"            this.{name}.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;\n"
    if bold:
        s += f"            this.{name}.Font = new System.Drawing.Font(\"宋体\", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));\n"
    s += f"            this.{name}.ForeColor = System.Drawing.Color.Black;\n"
    s += f"            this.{name}.Location = new System.Drawing.Point({x}, {y});\n"
    s += f"            this.{name}.Name = \"{name}\";\n"
    s += f"            this.{name}.Size = new System.Drawing.Size({w}, {h});\n"
    s += f"            this.{name}.TabIndex = {tab};\n"
    s += f"            this.{name}.Text = \"{text}\";\n"
    if far:
        s += f"            this.{name}.TextAlignment = System.Drawing.StringAlignment.Far;\n"
    return s

def chk(name, x, y, w, text, tab):
    s = f"            // \n            // {name}\n            // \n"
    s += f"            this.{name}.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;\n"
    s += f"            this.{name}.Location = new System.Drawing.Point({x}, {y});\n"
    s += f"            this.{name}.Name = \"{name}\";\n"
    s += f"            this.{name}.Size = new System.Drawing.Size({w}, 26);\n"
    s += f"            this.{name}.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;\n"
    s += f"            this.{name}.TabIndex = {tab};\n"
    s += f"            this.{name}.Text = \"{text}\";\n"
    return s

def din(name, x, y, tab, w=150):
    s = f"            // \n            // {name}\n            // \n"
    s += f"            this.{name}.AllowEmptyState = false;\n"
    s += f"            this.{name}.BackColor = System.Drawing.Color.White;\n"
    s += f"            this.{name}.BackgroundStyle.Class = \"DateTimeInputBackground\";\n"
    s += f"            this.{name}.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;\n"
    s += f"            this.{name}.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;\n"
    s += f"            this.{name}.DisplayFormat = \"0.000\";\n"
    s += f"            this.{name}.ForeColor = System.Drawing.Color.Black;\n"
    s += f"            this.{name}.Increment = 0.01D;\n"
    s += f"            this.{name}.Location = new System.Drawing.Point({x}, {y});\n"
    s += f"            this.{name}.Name = \"{name}\";\n"
    s += f"            this.{name}.ShowUpDown = true;\n"
    s += f"            this.{name}.Size = new System.Drawing.Size({w}, 27);\n"
    s += f"            this.{name}.TabIndex = {tab};\n"
    s += f"            this.{name}.Value = 0D;\n"
    return s

children = [
    "labelX_DataCheckTip",
    "CB_UseImageDataCheck", "CB_UseSaveOKImage", "CB_UseSaveNgImage",
    "labelX_BaseTitle", "labelX_BaseImageX", "din_BaseImageX",
    "labelX_BaseImageY", "din_BaseImageY", "labelX_BaseImageR", "din_BaseImageR",
    "labelX_LimitTitle", "labelX_LimitDX", "din_LimitDX",
    "labelX_LimitDY", "din_LimitDY", "labelX_LimitDR", "din_LimitDR",
]

gp = """            // 
            // gp_ImageDataCheck
            // 
            this.gp_ImageDataCheck.BackColor = System.Drawing.Color.White;
            this.gp_ImageDataCheck.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
"""
for c in children:
    gp += f"            this.gp_ImageDataCheck.Controls.Add(this.{c});\n"
gp += """            this.gp_ImageDataCheck.DisabledBackColor = System.Drawing.Color.Empty;
            this.gp_ImageDataCheck.Location = new System.Drawing.Point(6, 6);
            this.gp_ImageDataCheck.Name = "gp_ImageDataCheck";
            this.gp_ImageDataCheck.Size = new System.Drawing.Size(503, 500);
            this.gp_ImageDataCheck.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.gp_ImageDataCheck.Style.BackColorGradientAngle = 90;
            this.gp_ImageDataCheck.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.gp_ImageDataCheck.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.gp_ImageDataCheck.Style.BorderBottomWidth = 1;
            this.gp_ImageDataCheck.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.gp_ImageDataCheck.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.gp_ImageDataCheck.Style.BorderLeftWidth = 1;
            this.gp_ImageDataCheck.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.gp_ImageDataCheck.Style.BorderRightWidth = 1;
            this.gp_ImageDataCheck.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.gp_ImageDataCheck.Style.BorderTopWidth = 1;
            this.gp_ImageDataCheck.Style.CornerDiameter = 4;
            this.gp_ImageDataCheck.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.gp_ImageDataCheck.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.gp_ImageDataCheck.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.gp_ImageDataCheck.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            this.gp_ImageDataCheck.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.gp_ImageDataCheck.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.gp_ImageDataCheck.TabIndex = 0;
            this.gp_ImageDataCheck.Text = "数据检测参数";
"""

blocks = [gp]
blocks.append(lbl("labelX_DataCheckTip", 18, 28, 460, "启用后：将当前定位结果与基准图像比较，偏差超出上限判 NG", 0))
blocks.append(chk("CB_UseImageDataCheck", 26, 58, 220, "启用图像数据检查", 1))
blocks.append(chk("CB_UseSaveOKImage", 26, 92, 220, "启用OK图像保存", 2))
blocks.append(chk("CB_UseSaveNgImage", 26, 126, 220, "启用NG图像保存", 3))

blocks.append(lbl("labelX_BaseTitle", 18, 172, 120, "基准图像", 4, bold=True))
blocks.append(lbl("labelX_BaseImageX", 30, 210, 100, "基准图像X：", 5, far=True))
blocks.append(din("din_BaseImageX", 136, 204, 6))
blocks.append(lbl("labelX_BaseImageY", 30, 248, 100, "基准图像Y：", 7, far=True))
blocks.append(din("din_BaseImageY", 136, 242, 8))
blocks.append(lbl("labelX_BaseImageR", 30, 286, 100, "基准图像R：", 9, far=True))
blocks.append(din("din_BaseImageR", 136, 280, 10))

blocks.append(lbl("labelX_LimitTitle", 18, 332, 120, "允许偏差上限", 11, bold=True))
blocks.append(lbl("labelX_LimitDX", 30, 370, 100, "上限X：", 12, far=True))
blocks.append(din("din_LimitDX", 136, 364, 13))
blocks.append(lbl("labelX_LimitDY", 30, 408, 100, "上限Y：", 14, far=True))
blocks.append(din("din_LimitDY", 136, 402, 15))
blocks.append(lbl("labelX_LimitDR", 30, 446, 100, "上限R：", 16, far=True))
blocks.append(din("din_LimitDR", 136, 440, 17))

new = """            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.gp_ImageDataCheck);
            this.panel4.Location = new System.Drawing.Point(3, 7);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(515, 517);
            this.panel4.TabIndex = 0;
            //""" + TAG + """「数据检测」页(panel4)补齐 ImageDataCheck 参数控件属性 =====
""" + "".join(blocks)
t = t.replace(old, new, 1)

# 3.4 EndInit / ResumeLayout
old = "            this.superTabControlPanel5.ResumeLayout(false);\n"
assert t.count(old) == 1
new = """            //""" + TAG + """「数据检测」页新增控件：结束布局/初始化 =====
            this.panel4.ResumeLayout(false);
            this.gp_ImageDataCheck.ResumeLayout(false);
            this.gp_ImageDataCheck.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDR)).EndInit();
""" + old
t = t.replace(old, new, 1)

# 3.5 字段声明
old = "        private System.Windows.Forms.Panel panel4;\n"
assert t.count(old) == 1
new = old + """        //""" + TAG + """「数据检测」页(panel4)新增控件字段（ImageDataCheck 参数界面）=====
        private DevComponents.DotNetBar.Controls.GroupPanel gp_ImageDataCheck;
        private DevComponents.DotNetBar.LabelX labelX_DataCheckTip;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseImageDataCheck;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveOKImage;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveNgImage;
        private DevComponents.DotNetBar.LabelX labelX_BaseTitle;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageX;
        private DevComponents.Editors.DoubleInput din_BaseImageX;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageY;
        private DevComponents.Editors.DoubleInput din_BaseImageY;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageR;
        private DevComponents.Editors.DoubleInput din_BaseImageR;
        private DevComponents.DotNetBar.LabelX labelX_LimitTitle;
        private DevComponents.DotNetBar.LabelX labelX_LimitDX;
        private DevComponents.Editors.DoubleInput din_LimitDX;
        private DevComponents.DotNetBar.LabelX labelX_LimitDY;
        private DevComponents.Editors.DoubleInput din_LimitDY;
        private DevComponents.DotNetBar.LabelX labelX_LimitDR;
        private DevComponents.Editors.DoubleInput din_LimitDR;
"""
t = t.replace(old, new, 1)
write(DES, t)
print("Form_PosCam.designer.cs OK")
