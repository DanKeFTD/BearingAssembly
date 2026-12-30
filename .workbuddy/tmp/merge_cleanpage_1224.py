# -*- coding: utf-8 -*-
# 2026-12-24：去掉 NeedleCleanPage 中间类，把逻辑并入 Form_NeedleCleanPara（partial class 本身）
import io, os, re, shutil

base = r"MainCode/03—FormStation/NeedlePara"
pg_path = os.path.join(base, "NeedleCleanPage.cs")
fm_path = os.path.join(base, "Form_NeedleCleanPara.cs")
bak = r".workbuddy/tmp/bak_cleanlayout_1224"

# 0) 备份原文件
shutil.copyfile(pg_path, os.path.join(bak, "NeedleCleanPage_before_merge.cs"))
shutil.copyfile(fm_path, os.path.join(bak, "Form_NeedleCleanPara_before_merge.cs"))

page_src = io.open(pg_path, encoding="utf-8-sig").read().replace("\r\n", "\n")
form_src = io.open(fm_path, encoding="utf-8-sig").read().replace("\r\n", "\n")

# 1) 取 NeedleCleanPage 类体（从“字段”region 到最后一个 #endregion）
b0 = page_src.index("        #region ================= 字段 =================")
b1 = page_src.rindex("        #endregion")
body = page_src[b0:b1] + "        #endregion\n"

# 2) 去掉控件字段声明块（含原注释），换成说明
m1 = "        // ==== 以下控件由 LoadControls() 按“名字+后缀”从宿主里取（不在本类创建；2026-12-24 起后缀为空串）====\n"
e1 = "        private System.Windows.Forms.Label lblFlow51;\n"
i0 = body.index(m1)
i1 = body.index(e1) + len(e1)
note_controls = (
    "        //===== 2026-12-24 修改（第三次）：原 NeedleCleanPage 的控件字段声明已删除 =====\n"
    "        //  现在本类就是窗体本身（partial class Form_NeedleCleanPara 的另一个文件），\n"
    "        //  控件字段全部在 Form_NeedleCleanPara.Designer.cs 里（名字不带后缀），这里直接用。\n"
    "        //  旧声明（原文不逐一保留，见 .workbuddy/tmp/bak_cleanlayout_1224/NeedleCleanPage_before_merge.cs）：\n"
    "        //  private System.Windows.Forms.Label lblTitle; ... lblFlow0..lblFlow51（共 92 个控件）\n"
)
body = body[:i0] + note_controls + body[i1:]

# 3) 去掉 _root / _suf 字段声明
m2 = "        // 宿主与控件名后缀（由 Form 传入；2026-12-24 起宿主是 Form 本身、后缀传空串，三个工位共用这份逻辑）\n"
e2 = "        private readonly string _suf;\n"
i0 = body.index(m2)
i1 = body.index(e2) + len(e2)
note_root = (
    "        //===== 2026-12-24 修改（第三次）：_root / _suf 已删除（不再反射找控件，本类就是窗体）=====\n"
    "        //  【2026-12-24 修改前原文】宿主与控件名后缀（由 Form 传入；宿主是 Form 本身、后缀传空串，三个工位共用这份逻辑）\n"
    "        //  private readonly Control _root;\n"
    "        //  private readonly string _suf;\n"
)
body = body[:i0] + note_root + body[i1:]

# 4) 去掉原构造函数（Bind 之前的整块），保留 Bind
m3 = "        /// <summary>\n        /// 运行时用：接管窗体设计器摆好的那一份控件，并绑定到指定工位。\n"
e3 = "            Bind(station);\n        }\n\n"
i0 = body.index(m3)
i1 = body.index(e3) + len(e3)
note_ctor = (
    "        //===== 2026-12-24 修改（第三次）：原 NeedleCleanPage 构造函数删除 =====\n"
    "        //  原来：构造时 LoadControls() + 建 timer1 + Bind(station)；\n"
    "        //  现在：窗体构造函数 Form_NeedleCleanPara() 里建 timer1 并 Bind(NeedleCleanStation.A3)，\n"
    "        //  控件直接用设计器字段，不再有 LoadControls()/C<T>()。\n"
    "        //  原文保留在 .workbuddy/tmp/bak_cleanlayout_1224/NeedleCleanPage_before_merge.cs\n\n"
)
body = body[:i0] + note_ctor + body[i1:]

# 5) 去掉 LoadControls() 与 C<T>()
m4 = "        /// <summary>\n        /// 把本页需要的控件从宿主里取出来（名字 + 后缀；2026-12-24 起后缀为空串）。\n"
e4 = ("        private T C<T>(string name) where T : class\n"
      "        {\n"
      "            if (_root == null) return null;\n"
      "            Control[] a = _root.Controls.Find(name + _suf, true);\n"
      "            return a.Length > 0 ? a[0] as T : null;\n"
      "        }\n\n")
i0 = body.index(m4)
i1 = body.index(e4) + len(e4)
note_load = (
    "        //===== 2026-12-24 修改（第三次）：LoadControls() 与 C<T>() 已删除 =====\n"
    "        //  原来按“名字 + 后缀”在宿主里 Find 控件；现在控件字段是设计器直接生成的，直接用。\n"
    "        //  原文保留在 .workbuddy/tmp/bak_cleanlayout_1224/NeedleCleanPage_before_merge.cs\n\n"
)
body = body[:i0] + note_load + body[i1:]

# 6) _root → this，并单独修掉 this == null / this.IsDisposed 写法
body = body.replace("_root", "this")
body = body.replace("if (this == null || this.IsDisposed) { _manualRunning = false; break; }",
                    "if (IsDisposed) { _manualRunning = false; break; }")
# Bind 里的注释残留（“父级是 this”之类的注释不动）
body = body.replace("NeedleUiKit.ShowBuildError(this, ex);", "NeedleUiKit.ShowBuildError(this, ex);")

# 7) 从旧 Form 里取 StyleStationButton / UseLevelSetForm 两个方法块
s0 = form_src.index("        private static void StyleStationButton(Button b, bool on)")
s1 = form_src.index("\n        #endregion", s0)
style_method = form_src[s0:s1].rstrip("\n") + "\n"
u0 = form_src.index("        /// <summary>按用户等级放开编辑权限")
u1 = form_src.index("\n        /// <summary>外部（切到该页时）可以调用一次", u0)
use_level_method = form_src[u0:u1].rstrip("\n") + "\n"

# 8) 组装新 Form_NeedleCleanPara.cs
header = '''using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Threading;              //===== 2026-12-24 二次修改：一键清洗改线程驱动（Thread）=====
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 针头清洗参数窗口 —— 一个窗口，三个工位（A3 左下层涂脂针 / A6 左上层涂脂针 / B6 右点胶针）共用一份版面。
    ///
    /// ===== 2026-12-24 修改（第三次）：去掉 NeedleCleanPage 类，页面逻辑直接并入本窗体 =====
    /// 旧版：本类只负责工位切换与事件转发，真正的逻辑在单独的 NeedleCleanPage 类里
    ///       （private NeedleCleanPage _page; 由 LoadControls() 按“控件名 + 后缀”反射取控件）。
    /// 现在：本类就是 partial class 本身，直接使用设计器里的控件字段（名字不带后缀）；
    ///       原 NeedleCleanPage 的字段/方法全部搬进本文件（见下方各 region），不再有中间对象 _page。
    ///       旧 NeedleCleanPage.cs 已备份到 .workbuddy/tmp/bak_cleanlayout_1224/，编译项已从 csproj 去掉。
    ///
    /// 版面：设计器里只有一份控件，顶部 btnStA3/btnStA6/btnStB6 切换工位：
    ///       点哪个按钮 → SwitchStation → Bind(station) 把这份版面重新绑到那个工位的
    ///       参数对象 / 步骤对象 / 轴 / 擦洗气缸窗口，界面数值跟着换。
    ///       清洗流程（MainProcess.Logic_NeedleClean）和步骤跳转一点没改，步骤条只是跟着步骤号高亮。
    ///
    /// 【2026-12-24 修改前原文】下面两段是旧版（三页签 / Form + NeedleCleanPage 两层）的说法，保留备查：
    ///   针头清洗参数窗口 —— 一个窗口，三个工位（A3 左下层涂脂针 / A6 左上层涂脂针 / B6 右点胶针）共用一份版面。
    ///   ===== 2026-12-24 修改：三页签三套控件 → 一份版面 + 顶部三个按钮切工位 =====
    ///   旧版：tabControl_Clean 三个页签，每个页签放一套带 _A3/_A6/_B6 后缀的控件（三份界面复制），
    ///        打开设计视图能看到三页，但文字/间距略有一份改了另两份忘改的风险，版面也挤。
    ///   新版：设计器只摆一份控件（名字不带后缀），顶部 btnStA3/btnStA6/btnStB6 切换工位：
    ///        点哪个按钮 → NeedleCleanPage.Bind(station) 把这份版面重新绑到那个工位的
    ///        参数对象 / 步骤对象 / 轴 / 擦洗气缸窗口，界面数值跟着换。
    ///        清洗流程（MainProcess.Logic_NeedleClean）和步骤跳转一点没改，步骤条只是跟着步骤号高亮。
    ///        旧版三页的字段、构造与 PageOf 原文保留在下面注释里，需要回退时对照 .workbuddy/tmp/bak_cleanlayout_1224/。
    ///
    /// 【逻辑怎么共用】NeedleCleanPage 仍是“这一页的逻辑”，构造时传「宿主窗体 + 控件名后缀（空串）」，
    /// 它按 “名字 + 后缀” 把控件找出来（LoadControls），所以三个工位共用一份逻辑、一份版面。
    ///
    /// 挂载位置：参数设置 → “针头清洗参数”页签（Form_Main.Designer.cs 的 tabControlPanel3）。
    /// </summary>
    public partial class Form_NeedleCleanPara : Form
    {
        //===== 2026-12-24 修改（第三次）：去掉 NeedleCleanPage 中间对象，窗体本身就是页面逻辑 =====
        //  旧字段原文保留在下面注释里：
        // private NeedleCleanPage _pageA3;
        // private NeedleCleanPage _pageA6;
        // private NeedleCleanPage _pageB6;
        // private NeedleCleanPage _page;

        /// <summary>选中工位按钮的深蓝底（与设计器里 btnStA3 的初始 BackColor 一致）</summary>
        private static readonly Color StationBtnOnBack = Color.FromArgb(46, 98, 158);

        public Form_NeedleCleanPara()
        {
            InitializeComponent();

            // 设计器里只搭版面：不读参数文件、不绑工位（绑工位会碰轴/气缸对象，还会起定时器）
            if (NeedleUiKit.DesignTime) return;

            try
            {
                NeedlePara.EnsureLoaded();          // 工艺参数 → NeedlePara.ini

                //===== 2026-12-24 修改（第三次）：不再 new NeedleCleanPage(...)，直接在窗体里建定时器并绑定 A3 =====
                //  旧版：
                // _page = new NeedleCleanPage(NeedleCleanStation.A3, this, string.Empty);
                // _curStation = NeedleCleanStation.A3;
                // UpdateStationButtons();
                timer1 = new Timer();
                timer1.Interval = 100;
                timer1.Tick += timer1_Tick;
                timer1.Start();

                Bind(NeedleCleanStation.A3);
                UpdateStationButtons();

                MainData.UserLogSetForm += UseLevelSetForm;
                UseLevelSetForm(User.UserLevel);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗参数窗口初始化失败", ex);
                ShowBuildError(ex);
            }
        }

        /// <summary>初始化失败时把原因写在窗体上（配合日志定位），不再留一片空白</summary>
        private void ShowBuildError(Exception ex)
        {
            //===== 2026-12-24 修改：宿主从 tabPage_CleanA3 改成窗体本身 =====
            // NeedleUiKit.ShowBuildError(tabPage_CleanA3, ex);
            NeedleUiKit.ShowBuildError(this, ex);
        }

        #region ================= 工位切换（2026-12-24 新增） =================

        // 三个按钮的事件在 Form_NeedleCleanPara.Designer.cs 里绑到这三个方法
        private void btnStA3_Click(object sender, EventArgs e) { SwitchStation(NeedleCleanStation.A3); }
        private void btnStA6_Click(object sender, EventArgs e) { SwitchStation(NeedleCleanStation.A6); }
        private void btnStB6_Click(object sender, EventArgs e) { SwitchStation(NeedleCleanStation.B6); }

        /// <summary>
        /// 切换当前显示的工位：
        ///   1) 同一工位重复点直接返回；
        ///   2) 清洗流程在跑时不允许切（CanSwitchStation() 会给提示），
        ///      否则切走后上一次的 _manualRunning / 页面推进就会认错工位；
        ///   3) 切成功后 Bind(st) 重新取那个工位的参数/步骤对象、重建轴窗与气缸窗、刷新数值。
        /// </summary>
        private void SwitchStation(NeedleCleanStation st)
        {
            //===== 2026-12-24 修改（第三次）：去掉 _page 转发，直接调本窗体的 Bind / CanSwitchStation =====
            //  旧版原文保留在下面注释里：
            // if (_page == null) return;
            // if (st == _curStation) return;
            // if (!_page.CanSwitchStation()) return;
            // _curStation = st;
            // _page.Bind(st);
            // UpdateStationButtons();
            if (st == _station) return;
            if (!CanSwitchStation()) return;

            Bind(st);
            UpdateStationButtons();
        }

        /// <summary>按当前工位刷新三个按钮的高亮（选中的深蓝底白字 + 粗体，其余系统默认）</summary>
        private void UpdateStationButtons()
        {
            try
            {
                StyleStationButton(btnStA3, _station == NeedleCleanStation.A3);
                StyleStationButton(btnStA6, _station == NeedleCleanStation.A6);
                StyleStationButton(btnStB6, _station == NeedleCleanStation.B6);
            }
            catch
            {
            }
        }

'''

events_region = '''        #endregion

        //===== 2026-12-24 修改（第三次）：事件转发区整块去掉 =====
        //  旧版本类里这 8 个方法只是转发给 _page：
        // private void btn_Move_Click(object sender, EventArgs e) { if (_page != null) _page.btn_Move_Click(sender, e); }
        //  同理 btn_Take / btn_Save / btn_Reload / btn_Refresh / btn_Run / btn_Abort / btn_Reset。
        //  现在设计器直接绑到下面各 region 里同名的 public void btn_XXX_Click（逻辑本体），不再转发。
        //
        //  旧版按 sender 反查页签的 PageOf 原文也保留在下面注释里：
        // /// <summary>由事件源反查它属于哪个工位的页（控件都在页签里，沿 Parent 往上找 TabPage）</summary>
        // private NeedleCleanPage PageOf(object sender)
        // {
        //     Control c = sender as Control;
        //     while (c != null && !(c is TabPage))
        //     {
        //         c = c.Parent;
        //     }
        //
        //     if (c == tabPage_CleanA6) return _pageA6;
        //     if (c == tabPage_CleanB6) return _pageB6;
        //     if (c == tabPage_CleanA3) return _pageA3;
        //     return null;
        // }

'''

tail = '''
        //===== 2026-12-24 修改（第三次）：原来只是转发给 _page，现在逻辑本体（ShowParaToUi）已在本类里 =====
        // public void ShowParaToUI()
        // {
        //     //===== 2026-12-24 修改：从“三页都刷”改为“刷当前显示的这一页” =====
        //     // if (_pageA3 != null) _pageA3.ShowParaToUi();
        //     // if (_pageA6 != null) _pageA6.ShowParaToUi();
        //     // if (_pageB6 != null) _pageB6.ShowParaToUi();
        //     if (_page != null) _page.ShowParaToUi();
        // }

        //===== 2026-12-24 修改：新设计器里已经没 tabPage_CleanA3 页签了，这个空处理器随之停用（原样注释保留）=====
        // private void tabPage_CleanA3_Click(object sender, EventArgs e)
        // {
        // }
    }
}
'''

new_form = header + style_method + "\n" + events_region + use_level_method + "\n\n" + body + tail
new_form = new_form.replace("\r\n", "\n")

with io.open(fm_path, "w", encoding="utf-8-sig", newline="\r\n") as f:
    f.write(new_form)

# 9) 删掉 NeedleCleanPage.cs（备份已在上面）
os.remove(pg_path)

# 10) csproj 去掉 NeedleCleanPage.cs 编译项（保留注释）
csproj = r"MainCode/BearingAssembyMachine.csproj"
raw = open(csproj, "rb").read()
bom = raw[:3] == b"\xef\xbb\xbf"
enc = "utf-8-sig" if bom else "utf-8"
s = raw.decode(enc)
old = '    <Compile Include="03—FormStation\\NeedlePara\\NeedleCleanPage.cs" />'
if old in s:
    s = s.replace(old, '    <!-- 2026-12-24 修改：NeedleCleanPage 类已并入 Form_NeedleCleanPara.cs，不再单独编译：' + old.strip() + ' -->')
with io.open(csproj, "w", encoding=enc, newline="\r\n" if b"\r\n" in raw else "\n") as f:
    f.write(s)

# 11) Designer 头部注释里 NeedleCleanPage.Bind 说法更新
des_path = os.path.join(base, "Form_NeedleCleanPara.Designer.cs")
d = io.open(des_path, encoding="utf-8-sig").read()
old_d = "Form 里切换后 NeedleCleanPage.Bind 重新绑定；"
new_d = "Form 里切换后 Bind 重新绑定（2026-12-24 第三改：NeedleCleanPage 已并入 Form_NeedleCleanPara，原文说的是 NeedleCleanPage.Bind）；"
if old_d in d:
    d = d.replace(old_d, new_d)
    with io.open(des_path, "w", encoding="utf-8-sig", newline="\r\n") as f:
        f.write(d.replace("\r\n", "\n"))

print("merged OK, form lines:", new_form.count("\n"))
