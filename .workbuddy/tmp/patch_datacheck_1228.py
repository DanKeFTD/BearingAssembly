# -*- coding: utf-8 -*-
# 2026-12-28：给 Form_BallCam / Form_GlauCam / Form_DispenseCheckCam 加「数据检测」页（照 Form_PosCam 同款）
# 做法：
#   1) 设计器：新增 数据检测 页签(superTabItem2 + superTabControlPanel5 + panel4 + gp_ImageDataCheck)；
#      把原本放在「图像参数」页 gp_SaveImg 分组里的 OK/NG/效果图存图勾选与图片格式下拉框移到 gp_ImageDataCheck 里（PosCam 布局坐标），
#      gp_SaveImg 整块按规矩注释保留；
#   2) 代码：GetImageDataCheckPara/ShowImageDataCheckPara 补齐全部字段；btn_ImageTestAll_Click 加 _hasTestResult 标记；
#      新增 btn_SetBaseFromTest_Click（取测试结果为基准）。
import os, re, shutil

BASE = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228"
ALGO = BASE + "/MainCode/04—FormCam/VisionPara/LocalAlgo"
BAK = BASE + "/.workbuddy/tmp/bak_datacheck_1228"
os.makedirs(BAK, exist_ok=True)

FORMS = ["Form_BallCam", "Form_GlauCam", "Form_DispenseCheckCam"]

MARK = "2026-12-28"


def load(path):
    raw = open(path, "rb").read()
    assert raw[:3] == b"\xef\xbb\xbf", path
    return raw.decode("utf-8-sig").replace("\r\n", "\n")


def save(path, text):
    data = b"\xef\xbb\xbf" + text.replace("\n", "\r\n").encode("utf-8")
    open(path, "wb").write(data)


def rep(t, old, new, cnt=1, tag=""):
    n = t.count(old)
    assert n == cnt, "anchor count %d != %d [%s] %r" % (n, cnt, tag, old[:80])
    return t.replace(old, new, cnt)


def comment_block(block, marker_note):
    out = ["            //===== %s 修改：%s（旧代码保留在下面注释里）=====" % (MARK, marker_note)]
    for ln in block.split("\n"):
        out.append("            //" + ln[12:] if ln.startswith("            ") else "//" + ln)
    return "\n".join(out)


# ---------------------------------------------------------------- 新页设计器代码
def new_page_block(w, h):
    w4, h4 = int(w) - 6, int(h) - 10
    return """            //===== 2026-12-28 修改：新增「数据检测」页（照 Form_PosCam 同款：数据检测参数分组 + 侧边“数据检测”页签；原「图像参数」页 gp_SaveImg 分组的存图勾选/图片格式已移到本页）=====
            // 
            // superTabControlPanel5
            // 
            this.superTabControlPanel5.Controls.Add(this.panel4);
            this.superTabControlPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.superTabControlPanel5.Location = new System.Drawing.Point(38, 0);
            this.superTabControlPanel5.Name = "superTabControlPanel5";
            this.superTabControlPanel5.Size = new System.Drawing.Size(%(w)s, %(h)s);
            this.superTabControlPanel5.TabIndex = 0;
            this.superTabControlPanel5.TabItem = this.superTabItem2;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.gp_ImageDataCheck);
            this.panel4.Location = new System.Drawing.Point(3, 7);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(%(w4)s, %(h4)s);
            this.panel4.TabIndex = 0;
            // 
            // gp_ImageDataCheck
            // 
            this.gp_ImageDataCheck.BackColor = System.Drawing.Color.White;
            this.gp_ImageDataCheck.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseImageDataCheck);
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveOKImage);
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveNgImage);
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveEffectImage);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_ImgFormat);
            this.gp_ImageDataCheck.Controls.Add(this.cbx_ImageFormat);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_BaseTitle);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_BaseImageX);
            this.gp_ImageDataCheck.Controls.Add(this.din_BaseImageX);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_BaseImageY);
            this.gp_ImageDataCheck.Controls.Add(this.din_BaseImageY);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_BaseImageR);
            this.gp_ImageDataCheck.Controls.Add(this.din_BaseImageR);
            this.gp_ImageDataCheck.Controls.Add(this.btn_SetBaseFromTest);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_LimitTitle);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_LimitDX);
            this.gp_ImageDataCheck.Controls.Add(this.din_LimitDX);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_LimitDY);
            this.gp_ImageDataCheck.Controls.Add(this.din_LimitDY);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_LimitDR);
            this.gp_ImageDataCheck.Controls.Add(this.din_LimitDR);
            this.gp_ImageDataCheck.DisabledBackColor = System.Drawing.Color.Empty;
            this.gp_ImageDataCheck.Location = new System.Drawing.Point(6, 6);
            this.gp_ImageDataCheck.Name = "gp_ImageDataCheck";
            this.gp_ImageDataCheck.Size = new System.Drawing.Size(503, 500);
            // 
            // 
            // 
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
            // 
            // 
            // 
            this.gp_ImageDataCheck.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.gp_ImageDataCheck.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.gp_ImageDataCheck.TabIndex = 0;
            this.gp_ImageDataCheck.Text = "数据检测参数";
            // 
            // CB_UseImageDataCheck
            // 
            this.CB_UseImageDataCheck.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.CB_UseImageDataCheck.Location = new System.Drawing.Point(26, 25);
            this.CB_UseImageDataCheck.Name = "CB_UseImageDataCheck";
            this.CB_UseImageDataCheck.Size = new System.Drawing.Size(220, 26);
            this.CB_UseImageDataCheck.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.CB_UseImageDataCheck.TabIndex = 1;
            this.CB_UseImageDataCheck.Text = "启用图像数据检查";
            // 
            // labelX_BaseTitle
            // 
            this.labelX_BaseTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelX_BaseTitle.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_BaseTitle.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelX_BaseTitle.ForeColor = System.Drawing.Color.Black;
            this.labelX_BaseTitle.Location = new System.Drawing.Point(18, 139);
            this.labelX_BaseTitle.Name = "labelX_BaseTitle";
            this.labelX_BaseTitle.Size = new System.Drawing.Size(120, 21);
            this.labelX_BaseTitle.TabIndex = 4;
            this.labelX_BaseTitle.Text = "基准图像";
            // 
            // labelX_BaseImageX
            // 
            this.labelX_BaseImageX.BackColor = System.Drawing.Color.Transparent;
            this.labelX_BaseImageX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_BaseImageX.ForeColor = System.Drawing.Color.Black;
            this.labelX_BaseImageX.Location = new System.Drawing.Point(30, 177);
            this.labelX_BaseImageX.Name = "labelX_BaseImageX";
            this.labelX_BaseImageX.Size = new System.Drawing.Size(100, 21);
            this.labelX_BaseImageX.TabIndex = 5;
            this.labelX_BaseImageX.Text = "基准图像X：";
            this.labelX_BaseImageX.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_BaseImageX
            // 
            this.din_BaseImageX.AllowEmptyState = false;
            this.din_BaseImageX.BackColor = System.Drawing.Color.White;
            this.din_BaseImageX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_BaseImageX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_BaseImageX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_BaseImageX.DisplayFormat = "0.000";
            this.din_BaseImageX.ForeColor = System.Drawing.Color.Black;
            this.din_BaseImageX.Increment = 0.01D;
            this.din_BaseImageX.Location = new System.Drawing.Point(136, 171);
            this.din_BaseImageX.Name = "din_BaseImageX";
            this.din_BaseImageX.ShowUpDown = true;
            this.din_BaseImageX.Size = new System.Drawing.Size(150, 25);
            this.din_BaseImageX.TabIndex = 6;
            // 
            // labelX_BaseImageY
            // 
            this.labelX_BaseImageY.BackColor = System.Drawing.Color.Transparent;
            this.labelX_BaseImageY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_BaseImageY.ForeColor = System.Drawing.Color.Black;
            this.labelX_BaseImageY.Location = new System.Drawing.Point(30, 215);
            this.labelX_BaseImageY.Name = "labelX_BaseImageY";
            this.labelX_BaseImageY.Size = new System.Drawing.Size(100, 21);
            this.labelX_BaseImageY.TabIndex = 7;
            this.labelX_BaseImageY.Text = "基准图像Y：";
            this.labelX_BaseImageY.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_BaseImageY
            // 
            this.din_BaseImageY.AllowEmptyState = false;
            this.din_BaseImageY.BackColor = System.Drawing.Color.White;
            this.din_BaseImageY.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_BaseImageY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_BaseImageY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_BaseImageY.DisplayFormat = "0.000";
            this.din_BaseImageY.ForeColor = System.Drawing.Color.Black;
            this.din_BaseImageY.Increment = 0.01D;
            this.din_BaseImageY.Location = new System.Drawing.Point(136, 209);
            this.din_BaseImageY.Name = "din_BaseImageY";
            this.din_BaseImageY.ShowUpDown = true;
            this.din_BaseImageY.Size = new System.Drawing.Size(150, 25);
            this.din_BaseImageY.TabIndex = 8;
            // 
            // labelX_BaseImageR
            // 
            this.labelX_BaseImageR.BackColor = System.Drawing.Color.Transparent;
            this.labelX_BaseImageR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_BaseImageR.ForeColor = System.Drawing.Color.Black;
            this.labelX_BaseImageR.Location = new System.Drawing.Point(30, 253);
            this.labelX_BaseImageR.Name = "labelX_BaseImageR";
            this.labelX_BaseImageR.Size = new System.Drawing.Size(100, 21);
            this.labelX_BaseImageR.TabIndex = 9;
            this.labelX_BaseImageR.Text = "基准图像R：";
            this.labelX_BaseImageR.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_BaseImageR
            // 
            this.din_BaseImageR.AllowEmptyState = false;
            this.din_BaseImageR.BackColor = System.Drawing.Color.White;
            this.din_BaseImageR.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_BaseImageR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_BaseImageR.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_BaseImageR.DisplayFormat = "0.000";
            this.din_BaseImageR.ForeColor = System.Drawing.Color.Black;
            this.din_BaseImageR.Increment = 0.01D;
            this.din_BaseImageR.Location = new System.Drawing.Point(136, 247);
            this.din_BaseImageR.Name = "din_BaseImageR";
            this.din_BaseImageR.ShowUpDown = true;
            this.din_BaseImageR.Size = new System.Drawing.Size(150, 25);
            this.din_BaseImageR.TabIndex = 10;
            // 
            // labelX_LimitTitle
            // 
            this.labelX_LimitTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelX_LimitTitle.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_LimitTitle.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelX_LimitTitle.ForeColor = System.Drawing.Color.Black;
            this.labelX_LimitTitle.Location = new System.Drawing.Point(18, 299);
            this.labelX_LimitTitle.Name = "labelX_LimitTitle";
            this.labelX_LimitTitle.Size = new System.Drawing.Size(120, 21);
            this.labelX_LimitTitle.TabIndex = 11;
            this.labelX_LimitTitle.Text = "允许偏差上限";
            // 
            // labelX_LimitDX
            // 
            this.labelX_LimitDX.BackColor = System.Drawing.Color.Transparent;
            this.labelX_LimitDX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_LimitDX.ForeColor = System.Drawing.Color.Black;
            this.labelX_LimitDX.Location = new System.Drawing.Point(30, 333);
            this.labelX_LimitDX.Name = "labelX_LimitDX";
            this.labelX_LimitDX.Size = new System.Drawing.Size(100, 21);
            this.labelX_LimitDX.TabIndex = 12;
            this.labelX_LimitDX.Text = "上限X：";
            this.labelX_LimitDX.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_LimitDX
            // 
            this.din_LimitDX.AllowEmptyState = false;
            this.din_LimitDX.BackColor = System.Drawing.Color.White;
            this.din_LimitDX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_LimitDX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_LimitDX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_LimitDX.DisplayFormat = "0.000";
            this.din_LimitDX.ForeColor = System.Drawing.Color.Black;
            this.din_LimitDX.Increment = 0.01D;
            this.din_LimitDX.Location = new System.Drawing.Point(136, 327);
            this.din_LimitDX.Name = "din_LimitDX";
            this.din_LimitDX.ShowUpDown = true;
            this.din_LimitDX.Size = new System.Drawing.Size(150, 25);
            this.din_LimitDX.TabIndex = 13;
            // 
            // labelX_LimitDY
            // 
            this.labelX_LimitDY.BackColor = System.Drawing.Color.Transparent;
            this.labelX_LimitDY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_LimitDY.ForeColor = System.Drawing.Color.Black;
            this.labelX_LimitDY.Location = new System.Drawing.Point(30, 371);
            this.labelX_LimitDY.Name = "labelX_LimitDY";
            this.labelX_LimitDY.Size = new System.Drawing.Size(100, 21);
            this.labelX_LimitDY.TabIndex = 14;
            this.labelX_LimitDY.Text = "上限Y：";
            this.labelX_LimitDY.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_LimitDY
            // 
            this.din_LimitDY.AllowEmptyState = false;
            this.din_LimitDY.BackColor = System.Drawing.Color.White;
            this.din_LimitDY.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_LimitDY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_LimitDY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_LimitDY.DisplayFormat = "0.000";
            this.din_LimitDY.ForeColor = System.Drawing.Color.Black;
            this.din_LimitDY.Increment = 0.01D;
            this.din_LimitDY.Location = new System.Drawing.Point(136, 365);
            this.din_LimitDY.Name = "din_LimitDY";
            this.din_LimitDY.ShowUpDown = true;
            this.din_LimitDY.Size = new System.Drawing.Size(150, 25);
            this.din_LimitDY.TabIndex = 15;
            // 
            // labelX_LimitDR
            // 
            this.labelX_LimitDR.BackColor = System.Drawing.Color.Transparent;
            this.labelX_LimitDR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_LimitDR.ForeColor = System.Drawing.Color.Black;
            this.labelX_LimitDR.Location = new System.Drawing.Point(30, 409);
            this.labelX_LimitDR.Name = "labelX_LimitDR";
            this.labelX_LimitDR.Size = new System.Drawing.Size(100, 21);
            this.labelX_LimitDR.TabIndex = 16;
            this.labelX_LimitDR.Text = "上限R：";
            this.labelX_LimitDR.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_LimitDR
            // 
            this.din_LimitDR.AllowEmptyState = false;
            this.din_LimitDR.BackColor = System.Drawing.Color.White;
            this.din_LimitDR.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_LimitDR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_LimitDR.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_LimitDR.DisplayFormat = "0.000";
            this.din_LimitDR.ForeColor = System.Drawing.Color.Black;
            this.din_LimitDR.Increment = 0.01D;
            this.din_LimitDR.Location = new System.Drawing.Point(136, 403);
            this.din_LimitDR.Name = "din_LimitDR";
            this.din_LimitDR.ShowUpDown = true;
            this.din_LimitDR.Size = new System.Drawing.Size(150, 25);
            this.din_LimitDR.TabIndex = 17;
            // 
            // btn_SetBaseFromTest
            // 
            this.btn_SetBaseFromTest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SetBaseFromTest.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_SetBaseFromTest.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_SetBaseFromTest.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SetBaseFromTest.Location = new System.Drawing.Point(306, 199);
            this.btn_SetBaseFromTest.Name = "btn_SetBaseFromTest";
            this.btn_SetBaseFromTest.Size = new System.Drawing.Size(150, 45);
            this.btn_SetBaseFromTest.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SetBaseFromTest.TabIndex = 20;
            this.btn_SetBaseFromTest.Text = "取测试结果为基准";
            this.btn_SetBaseFromTest.Click += new System.EventHandler(this.btn_SetBaseFromTest_Click);
            // 
            // superTabItem2
            // 
            this.superTabItem2.AttachedControl = this.superTabControlPanel5;
            this.superTabItem2.GlobalItem = false;
            this.superTabItem2.Name = "superTabItem2";
            this.superTabItem2.Text = "数\\r\\n据\\r\\n检\\r\\n测";
""" % dict(w=w, h=h, w4=w4, h4=h4)


NEW_FIELDS = """        //===== 2026-12-28 修改：新增「数据检测」页（panel4/gp_ImageDataCheck）控件字段（与 Form_PosCam 同名同类型）=====
        private DevComponents.DotNetBar.SuperTabControlPanel superTabControlPanel5;
        private System.Windows.Forms.Panel panel4;
        private DevComponents.DotNetBar.Controls.GroupPanel gp_ImageDataCheck;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseImageDataCheck;
        private DevComponents.DotNetBar.LabelX labelX_BaseTitle;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageX;
        private DevComponents.Editors.DoubleInput din_BaseImageX;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageY;
        private DevComponents.Editors.DoubleInput din_BaseImageY;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageR;
        private DevComponents.Editors.DoubleInput din_BaseImageR;
        private DevComponents.DotNetBar.ButtonX btn_SetBaseFromTest;
        private DevComponents.DotNetBar.LabelX labelX_LimitTitle;
        private DevComponents.DotNetBar.LabelX labelX_LimitDX;
        private DevComponents.Editors.DoubleInput din_LimitDX;
        private DevComponents.DotNetBar.LabelX labelX_LimitDY;
        private DevComponents.Editors.DoubleInput din_LimitDY;
        private DevComponents.DotNetBar.LabelX labelX_LimitDR;
        private DevComponents.Editors.DoubleInput din_LimitDR;
        private DevComponents.DotNetBar.SuperTabItem superTabItem2;
"""

NEW_DECLS = """            //===== 2026-12-28 修改：新增「数据检测」页控件（照 Form_PosCam，见 superTabControlPanel5/gp_ImageDataCheck）=====
            this.superTabControlPanel5 = new DevComponents.DotNetBar.SuperTabControlPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.gp_ImageDataCheck = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.CB_UseImageDataCheck = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.labelX_BaseTitle = new DevComponents.DotNetBar.LabelX();
            this.labelX_BaseImageX = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageX = new DevComponents.Editors.DoubleInput();
            this.labelX_BaseImageY = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageY = new DevComponents.Editors.DoubleInput();
            this.labelX_BaseImageR = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageR = new DevComponents.Editors.DoubleInput();
            this.btn_SetBaseFromTest = new DevComponents.DotNetBar.ButtonX();
            this.labelX_LimitTitle = new DevComponents.DotNetBar.LabelX();
            this.labelX_LimitDX = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDX = new DevComponents.Editors.DoubleInput();
            this.labelX_LimitDY = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDY = new DevComponents.Editors.DoubleInput();
            this.labelX_LimitDR = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDR = new DevComponents.Editors.DoubleInput();
            this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
"""


def patch_designer(path):
    t = load(path)
    m = re.search(r"this\.superTabControlPanel1\.Size = new System\.Drawing\.Size\((\d+), (\d+)\);", t)
    assert m, path
    pw, ph = m.group(1), m.group(2)
    sz_prefix = "new System.Drawing.Size(%s, %s)" % (pw, ph)

    # 1) new 声明
    t = rep(t, "            this.cbi_ImageFormat_jpeg = new DevComponents.Editors.ComboItem();\n",
            "            this.cbi_ImageFormat_jpeg = new DevComponents.Editors.ComboItem();\n" + NEW_DECLS, 1, "decls-new")

    # 2) superTabControl1.Controls.Add：放到最前（与 Form_PosCam 一致）
    t = rep(t, "            this.superTabControl1.Controls.Add(this.superTabControlPanel1);\n",
            "            this.superTabControl1.Controls.Add(this.superTabControlPanel5);\n"
            "            this.superTabControl1.Controls.Add(this.superTabControlPanel1);\n", 1, "add-panel")

    # 3) Tabs.AddRange 末尾加 superTabItem2
    t = rep(t, "            this.superTabItem4});\n",
            "            this.superTabItem4,\n            this.superTabItem2});\n", 1, "tabs")

    # 4) SuspendLayout / BeginInit
    t = rep(t, "            this.superTabControl1.SuspendLayout();\n",
            "            this.superTabControl1.SuspendLayout();\n"
            "            //===== 2026-12-28 修改：新增「数据检测」页容器/输入框布局挂起 =====\n"
            "            this.superTabControlPanel5.SuspendLayout();\n"
            "            this.panel4.SuspendLayout();\n"
            "            this.gp_ImageDataCheck.SuspendLayout();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageX)).BeginInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageY)).BeginInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageR)).BeginInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDX)).BeginInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDY)).BeginInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDR)).BeginInit();\n", 1, "suspend")

    t = rep(t, "            this.superTabControl1.ResumeLayout(false);\n",
            "            this.superTabControl1.ResumeLayout(false);\n"
            "            //===== 2026-12-28 修改：新增「数据检测」页容器/输入框布局恢复 =====\n"
            "            this.superTabControlPanel5.ResumeLayout(false);\n"
            "            this.panel4.ResumeLayout(false);\n"
            "            this.gp_ImageDataCheck.ResumeLayout(false);\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageX)).EndInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageY)).EndInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageR)).EndInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDX)).EndInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDY)).EndInit();\n"
            "            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDR)).EndInit();\n", 1, "resume")

    # 5) 注释 gp_SaveImg 整块（从 "// gp_SaveImg" 到 Text="图像保存"）
    a = t.index("            // gp_SaveImg\n")
    b_key = '            this.gp_SaveImg.Text = "图像保存";\n'
    b = t.index(b_key) + len(b_key)
    block = t[a:b].rstrip("\n")
    t = t[:a] + comment_block(block, "原「图像参数」页 gp_SaveImg(图像保存)分组已并入新增的「数据检测」页，整块注释停用") + "\n" + t[b:]

    # 6) 注释 superTabControlPanel1.Controls.Add(this.gp_SaveImg)
    old_marker = "            //===== 2026-12-27 修改：把“图像保存”分组加到图像参数页（放在图像预处理分组下方空位）=====\n            this.superTabControlPanel1.Controls.Add(this.gp_SaveImg);\n"
    t = rep(t, old_marker,
            "            //===== 2026-12-28 修改：“图像保存”分组已移到新增的「数据检测」页(superTabControlPanel5/gp_ImageDataCheck)，原添加行保留在下面注释里 =====\n"
            "            //this.superTabControlPanel1.Controls.Add(this.gp_SaveImg);\n", 1, "add-save-group")

    # 7) 注释 gp_SaveImg 声明
    t = rep(t, "            this.gp_SaveImg = new DevComponents.DotNetBar.Controls.GroupPanel();\n",
            "            //===== 2026-12-28 修改：gp_SaveImg 分组已并入「数据检测」页，声明注释停用 =====\n"
            "            //this.gp_SaveImg = new DevComponents.DotNetBar.Controls.GroupPanel();\n", 1, "decl-save")
    t = rep(t, "        private DevComponents.DotNetBar.Controls.GroupPanel gp_SaveImg;\n",
            "        //===== 2026-12-28 修改：gp_SaveImg 分组已并入「数据检测」页，字段注释停用 =====\n"
            "        //private DevComponents.DotNetBar.Controls.GroupPanel gp_SaveImg;\n", 1, "field-save")

    # 8) 存图控件坐标/尺寸/TabIndex 改成 Form_PosCam 数据检测页里的布局（旧行注释保留）
    moves = [
        ("this.CB_UseSaveOKImage.Location = new System.Drawing.Point(26, 26);",
         ["this.CB_UseSaveOKImage.Location = new System.Drawing.Point(26, 59);"], "CB_UseSaveOKImage 坐标(26,26)->(26,59)"),
        ("this.CB_UseSaveOKImage.TabIndex = 1;",
         ["this.CB_UseSaveOKImage.TabIndex = 2;"], "CB_UseSaveOKImage TabIndex"),
        ("this.CB_UseSaveNgImage.Location = new System.Drawing.Point(26, 60);",
         ["this.CB_UseSaveNgImage.Location = new System.Drawing.Point(26, 93);"], "CB_UseSaveNgImage 坐标(26,60)->(26,93)"),
        ("this.CB_UseSaveNgImage.TabIndex = 2;",
         ["this.CB_UseSaveNgImage.TabIndex = 3;"], "CB_UseSaveNgImage TabIndex"),
        ("this.CB_UseSaveEffectImage.Location = new System.Drawing.Point(26, 94);",
         ["this.CB_UseSaveEffectImage.Location = new System.Drawing.Point(305, 52);"], "CB_UseSaveEffectImage 坐标(26,94)->(305,52)"),
        ("this.CB_UseSaveEffectImage.Size = new System.Drawing.Size(220, 26);",
         ["this.CB_UseSaveEffectImage.Size = new System.Drawing.Size(181, 26);"], "CB_UseSaveEffectImage 尺寸"),
        ("this.CB_UseSaveEffectImage.TabIndex = 3;",
         ["this.CB_UseSaveEffectImage.TabIndex = 17;"], "CB_UseSaveEffectImage TabIndex"),
        ("this.labelX_ImgFormat.Location = new System.Drawing.Point(26, 134);",
         ["this.labelX_ImgFormat.Location = new System.Drawing.Point(26, 476);"], "labelX_ImgFormat 坐标(26,134)->(26,476)"),
        ("this.labelX_ImgFormat.TabIndex = 4;",
         ["this.labelX_ImgFormat.TabIndex = 18;"], "labelX_ImgFormat TabIndex"),
        ("this.cbx_ImageFormat.Location = new System.Drawing.Point(130, 128);",
         ["this.cbx_ImageFormat.Location = new System.Drawing.Point(305, 25);"], "cbx_ImageFormat 坐标(130,128)->(305,25)"),
        ("this.cbx_ImageFormat.Size = new System.Drawing.Size(145, 21);",
         ["this.cbx_ImageFormat.Size = new System.Drawing.Size(150, 21);"], "cbx_ImageFormat 尺寸"),
        ("this.cbx_ImageFormat.TabIndex = 5;",
         ["this.cbx_ImageFormat.TabIndex = 19;"], "cbx_ImageFormat TabIndex"),
    ]
    for old, news, note in moves:
        old_full = "            " + old + "\n"
        if old_full not in t:
            raise AssertionError("move anchor missing: " + old)
        new_full = ("            //===== %s 修改：%s，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====\n" % (MARK, note)
                    + "            //" + old + "\n"
                    + "\n".join("            " + x for x in news) + "\n")
        t = rep(t, old_full, new_full, 1, note)

    # 9) 插入新页整块（放在 superTabControlPanel1 段之前）
    t = rep(t, "            // superTabControlPanel1\n",
            new_page_block(pw, ph) + "            // superTabControlPanel1\n", 1, "page-block")

    # 10) 字段声明追加到类末尾
    t = rep(t, "        private System.Windows.Forms.DataGridViewTextBoxColumn 参数值;\n",
            "        private System.Windows.Forms.DataGridViewTextBoxColumn 参数值;\n" + NEW_FIELDS, 1, "fields")

    save(path, t)


# ---------------------------------------------------------------- 代码文件
NEW_GET_SHOW = """        //===== 2026-12-28 修改：「数据检测」页补齐 ImageDataCheck 全部字段（启用图像数据检查/OK、NG、效果图存图勾选/图片格式/基准XYR/上限XYR），与 Form_PosCam 完全一致 =====
        public void GetImageDataCheckPara()
        {
            if (_ImageDataCheck == null) return;
            //===== 2026-12-28 修改：新增读取“启用图像数据检查”勾选、基准图像X/Y/R、允许偏差上限X/Y/R（与 Form_PosCam 一致）=====
            _ImageDataCheck.UseImageDataCheck = CB_UseImageDataCheck.Checked;
            _ImageDataCheck.UseSaveOKImage = CB_UseSaveOKImage.Checked;
            _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
            //===== 2026-12-27 修改：读取效果图保存勾选与图片格式选择（bmp/jpeg）=====
            _ImageDataCheck.UseSaveEffectImage = CB_UseSaveEffectImage.Checked;
            string strFmt = (cbx_ImageFormat.Text ?? "").Trim().ToLower();
            _ImageDataCheck.ImageFormat = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
            _ImageDataCheck.BaseImageX = din_BaseImageX.Value;
            _ImageDataCheck.BaseImageY = din_BaseImageY.Value;
            _ImageDataCheck.BaseImageR = din_BaseImageR.Value;
            _ImageDataCheck.LimitDX = din_LimitDX.Value;
            _ImageDataCheck.LimitDY = din_LimitDY.Value;
            _ImageDataCheck.LimitDR = din_LimitDR.Value;
        }

        public void ShowImageDataCheckPara()
        {
            try
            {
                if (_ImageDataCheck == null) return;
                //===== 2026-12-28 修改：新增显示“启用图像数据检查”勾选、基准图像X/Y/R、允许偏差上限X/Y/R（与 Form_PosCam 一致）=====
                CB_UseImageDataCheck.Checked = _ImageDataCheck.UseImageDataCheck;
                CB_UseSaveOKImage.Checked = _ImageDataCheck.UseSaveOKImage;
                CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
                //===== 2026-12-27 修改：显示效果图保存勾选与图片格式（兼容旧 ini 空值/非法值按 bmp）=====
                CB_UseSaveEffectImage.Checked = _ImageDataCheck.UseSaveEffectImage;
                string strFmt = (_ImageDataCheck.ImageFormat ?? "").Trim().ToLower();
                cbx_ImageFormat.Text = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
                din_BaseImageX.Value = _ImageDataCheck.BaseImageX;
                din_BaseImageY.Value = _ImageDataCheck.BaseImageY;
                din_BaseImageR.Value = _ImageDataCheck.BaseImageR;
                din_LimitDX.Value = _ImageDataCheck.LimitDX;
                din_LimitDY.Value = _ImageDataCheck.LimitDY;
                din_LimitDR.Value = _ImageDataCheck.LimitDR;
            }
            catch (Exception ex)
            {

            }
        }

        //===== 2026-12-28 修改前原文（仅读写 OK/NG/效果图存图勾选与图片格式，旧代码保留在下面注释里）=====
        //public void GetImageDataCheckPara()
        //{
        //    if (_ImageDataCheck == null) return;
        //    _ImageDataCheck.UseSaveOKImage = CB_UseSaveOKImage.Checked;
        //    _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
        //    //===== 2026-12-27 修改：读取效果图保存勾选与图片格式选择（bmp/jpeg）=====
        //    _ImageDataCheck.UseSaveEffectImage = CB_UseSaveEffectImage.Checked;
        //    string strFmt = (cbx_ImageFormat.Text ?? "").Trim().ToLower();
        //    _ImageDataCheck.ImageFormat = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
        //}
        //
        //public void ShowImageDataCheckPara()
        //{
        //    try
        //    {
        //        if (_ImageDataCheck == null) return;
        //        CB_UseSaveOKImage.Checked = _ImageDataCheck.UseSaveOKImage;
        //        CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
        //        //===== 2026-12-27 修改：显示效果图保存勾选与图片格式（兼容旧 ini 空值/非法值按 bmp）=====
        //        CB_UseSaveEffectImage.Checked = _ImageDataCheck.UseSaveEffectImage;
        //        string strFmt = (_ImageDataCheck.ImageFormat ?? "").Trim().ToLower();
        //        cbx_ImageFormat.Text = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
        //    }
        //    catch (Exception ex)
        //    {
        //
        //    }
        //}
"""

NEW_BASE_HANDLER = """
        //===== 2026-12-28 修改：新增「取测试结果为基准」按钮事件（数据检测页，基准图像X/Y/R 右侧，照 Form_PosCam）=====
        //  把「总体测试」AlgoProcess(Cam,0) 得到的定位结果直接写入 UI 基准：
        //  本窗体对应的 Deal*Algo 里精度管控用的就是 AlgoReasult.Col[0]=X、Row[0]=Y、ResultDeg[0]=R（ImageDataCheck.ImageResCheck(Col,Row,ResultDeg)），
        //  这里取同一组值，保证基准和实际比较口径一致；旧版要人工把结果抄进三个输入框。
        private void btn_SetBaseFromTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurVisionToolCol == null || _ImageDataCheck == null)
                {
                    Form_Main.Instance().ShowMessage("请加载视觉参数！");
                    return;
                }
                if (!_hasTestResult || CurVisionToolCol.AlgoReasult == null)
                {
                    Form_Main.Instance().ShowMessage("请先点击「总体测试」得到定位结果，再取基准！");
                    return;
                }
                double curX = CurVisionToolCol.AlgoReasult.Col[0];
                double curY = CurVisionToolCol.AlgoReasult.Row[0];
                double curR = CurVisionToolCol.AlgoReasult.ResultDeg[0];
                din_BaseImageX.Value = curX;
                din_BaseImageY.Value = curY;
                din_BaseImageR.Value = curR;
                //同步写进当前检测项目的 ImageDataCheck，下次总体测试立即按新基准算偏差；掉电保存仍要点「保存」按钮
                GetImageDataCheckPara();
                Form_Main.Instance().ShowMessage("已写入基准：" + curX.ToString("0.000") + " / " + curY.ToString("0.000") + " / " + curR.ToString("0.000") + "，请点击「保存」使参数生效");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("写入基准失败catch！");
            }
        }
"""


def patch_cs(path):
    t = load(path)

    # 1) _hasTestResult 字段
    t = rep(t, "        public ImageDataCheck _ImageDataCheck;\n",
            "        public ImageDataCheck _ImageDataCheck;\n"
            "        //===== 2026-12-28 修改：新增「取测试结果为基准」按钮用：标记当前检测项目本次「总体测试」是否已得到有效定位结果（Score>0）；\n"
            "        //  切检测项目/重新加载参数时清零，避免把上一个项目或上一次的定位结果误当基准（照 Form_PosCam）=====\n"
            "        private bool _hasTestResult = false;\n", 1, "field")

    # 2) 总体测试加标记
    pat = re.compile(r"(                CurVisionToolCol\.SetCompareImagexy\(Cam\.ImgWidth / 2, Cam\.ImgHeight / 2\);\n)"
                     r"(                CurVisionToolCol\.AlgoProcess\(Cam, 0\);\n)"
                     r"(                CurVisionToolCol\.AutoWindowDisplay\(this\.hWindow_Final1, Cam, 12, ?0\);\n)")
    mm = pat.search(t)
    assert mm, "testall anchor " + path
    rep_txt = (mm.group(1)
               + "                //===== 2026-12-28 修改：总体测试前先清标记，测完按模板匹配分数判断是否拿到了有效定位结果（模板NG时 Score 被置0，精度NG时 X/Y/R 仍是有效测量值），供「取测试结果为基准」按钮判断 =====\n"
               + "                _hasTestResult = false;\n"
               + mm.group(2) + mm.group(3)
               + "                //===== 2026-12-28 修改：记录本次总体测试是否得到有效定位结果，供「取测试结果为基准」按钮判断 =====\n"
               + "                _hasTestResult = CurVisionToolCol.AlgoReasult != null && CurVisionToolCol.AlgoReasult.Score[0] > 0;\n")
    t = t[:mm.start()] + rep_txt + t[mm.end():]

    # 3) 切换检测项目清标记
    t = rep(t, "            _ImageDataCheck = CurVisionToolCol.ImageDataCheck;\n",
            "            //===== 2026-12-28 修改：切换检测项目后清掉上一次「总体测试」的结果标记，避免把上一项目的定位结果当成基准 =====\n"
            "            _hasTestResult = false;\n"
            "            _ImageDataCheck = CurVisionToolCol.ImageDataCheck;\n", 1, "reset-flag")

    # 4) 新增 btn_SetBaseFromTest_Click（插在 btn_Pick_CreateModel_Click 之前）
    t = rep(t, "        private void btn_Pick_CreateModel_Click(object sender, EventArgs e)\n",
            NEW_BASE_HANDLER.lstrip("\n") + "\n        private void btn_Pick_CreateModel_Click(object sender, EventArgs e)\n", 1, "handler")

    # 5) 替换 Get/ShowImageDataCheckPara 整段（含 #endregion 前）
    pat2 = re.compile(r"        //===== 2026-12-27 修改：新增：按对象控制存图.*?\n        #endregion\n", re.S)
    m2 = pat2.search(t)
    assert m2, "region anchor " + path
    t = t[:m2.start()] + NEW_GET_SHOW + "\n        #endregion\n" + t[m2.end():]

    save(path, t)


for f in FORMS:
    for ext in [".designer.cs", ".cs"]:
        src = os.path.join(ALGO, f + ext)
        dst = os.path.join(BAK, f + ext)
        if not os.path.exists(dst):
            shutil.copy2(src, dst)

for f in FORMS:
    patch_designer(os.path.join(ALGO, f + ".designer.cs"))
    print("designer ok:", f)
    patch_cs(os.path.join(ALGO, f + ".cs"))
    print("cs ok:", f)
print("ALL DONE")
