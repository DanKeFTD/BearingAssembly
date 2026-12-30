using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 针头清洗参数窗口 —— 一个窗口，三个工位（A3 左下层涂脂针 / A6 左上层涂脂针 / B6 右点胶针）共用一份版面。
    ///
    /// ===== 2026-12-24 修改：三页签三套控件 → 一份版面 + 顶部三个按钮切工位 =====
    /// 旧版：tabControl_Clean 三个页签，每个页签放一套带 _A3/_A6/_B6 后缀的控件（三份界面复制），
    ///       打开设计视图能看到三页，但文字/间距略有一份改了另两份忘改的风险，版面也挤。
    /// 新版：设计器只摆一份控件（名字不带后缀），顶部 btnStA3/btnStA6/btnStB6 切换工位：
    ///       点哪个按钮 → NeedleCleanPage.Bind(station) 把这份版面重新绑到那个工位的
    ///       参数对象 / 步骤对象 / 轴 / 擦洗气缸窗口，界面数值跟着换。
    ///       清洗流程（MainProcess.Logic_NeedleClean）和步骤跳转一点没改，步骤条只是跟着步骤号高亮。
    ///       旧版三页的字段、构造与 PageOf 原文保留在下面注释里，需要回退时对照 .workbuddy/tmp/bak_cleanlayout_1224/。
    ///
    /// 【逻辑怎么共用】NeedleCleanPage 仍是“这一页的逻辑”，构造时传「宿主窗体 + 控件名后缀（空串）」，
    /// 它按 “名字 + 后缀” 把控件找出来（LoadControls），所以三个工位共用一份逻辑、一份版面。
    ///
    /// 挂载位置：参数设置 → “针头清洗参数”页签（Form_Main.Designer.cs 的 tabControlPanel3）。
    /// </summary>
    public partial class Form_NeedleCleanPara : Form
    {
        //===== 2026-12-24 修改：三个页签各一页 → 一份版面一个逻辑实例，切工位时 Bind 重新绑定 =====
        // （旧版三个页签字段保留在下面注释里）
        // private NeedleCleanPage _pageA3;
        // private NeedleCleanPage _pageA6;
        // private NeedleCleanPage _pageB6;
        private NeedleCleanPage _page;

        /// <summary>当前这份版面绑的是哪个工位（切工位时更新；用来决定哪个按钮高亮）</summary>
        private NeedleCleanStation _curStation = NeedleCleanStation.A3;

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

                //===== 2026-12-24 修改：只建一个页面，宿主传 this（控件直接挂在窗体上），后缀传空串 =====
                //      旧版是三个页签各建一份：
                // _pageA3 = new NeedleCleanPage(NeedleCleanStation.A3, tabPage_CleanA3, "_A3");
                // _pageA6 = new NeedleCleanPage(NeedleCleanStation.A6, tabPage_CleanA6, "_A6");
                // _pageB6 = new NeedleCleanPage(NeedleCleanStation.B6, tabPage_CleanB6, "_B6");
                _page = new NeedleCleanPage(NeedleCleanStation.A3, this, string.Empty);
                _curStation = NeedleCleanStation.A3;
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
        ///   2) 清洗流程在跑时不允许切（_page.CanSwitchStation() 会给提示），
        ///      否则切走后上一次的 _manualRunning / 页面推进就会认错工位；
        ///   3) 切成功后 _page.Bind(st) 重新取那个工位的参数/步骤对象、重建轴窗与气缸窗、刷新数值。
        /// </summary>
        private void SwitchStation(NeedleCleanStation st)
        {
            if (_page == null) return;
            if (st == _curStation) return;

            if (!_page.CanSwitchStation()) return;

            _curStation = st;
            _page.Bind(st);
            UpdateStationButtons();
        }

        /// <summary>按当前工位刷新三个按钮的高亮（选中的深蓝底白字 + 粗体，其余系统默认）</summary>
        private void UpdateStationButtons()
        {
            try
            {
                StyleStationButton(btnStA3, _curStation == NeedleCleanStation.A3);
                StyleStationButton(btnStA6, _curStation == NeedleCleanStation.A6);
                StyleStationButton(btnStB6, _curStation == NeedleCleanStation.B6);
            }
            catch
            {
            }
        }

        private static void StyleStationButton(Button b, bool on)
        {
            if (b == null) return;
            if (on)
            {
                b.BackColor = StationBtnOnBack;
                b.ForeColor = Color.White;
                b.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                b.UseVisualStyleBackColor = false;
            }
            else
            {
                b.BackColor = SystemColors.Control;
                b.ForeColor = Color.FromArgb(32, 32, 32);
                b.Font = new Font("微软雅黑", 9F, FontStyle.Regular);
                b.UseVisualStyleBackColor = true;
            }
        }

        #endregion

        //===== 2026-12-24 修改：单页后事件统一转给唯一的那一页，不再按 sender 反查 TabPage =====
        //  旧版（三页签时用）原文保留在下面注释里：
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

        #region ================= 事件转发（设计器里的 8 个处理器，一份版面共用） =================

        private void btn_Move_Click(object sender, EventArgs e)
        {
            // 旧：NeedleCleanPage p = PageOf(sender); if (p != null) p.btn_Move_Click(sender, e);
            if (_page != null) _page.btn_Move_Click(sender, e);
        }

        private void btn_Take_Click(object sender, EventArgs e)
        {
            // 旧：NeedleCleanPage p = PageOf(sender); if (p != null) p.btn_Take_Click(sender, e);
            if (_page != null) _page.btn_Take_Click(sender, e);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            // 旧：NeedleCleanPage p = PageOf(sender); if (p != null) p.btn_Save_Click(sender, e);
            if (_page != null) _page.btn_Save_Click(sender, e);
        }

        private void btn_Reload_Click(object sender, EventArgs e)
        {
            // 旧：NeedleCleanPage p = PageOf(sender); if (p != null) p.btn_Reload_Click(sender, e);
            if (_page != null) _page.btn_Reload_Click(sender, e);
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            // 旧：NeedleCleanPage p = PageOf(sender); if (p != null) p.btn_Refresh_Click(sender, e);
            if (_page != null) _page.btn_Refresh_Click(sender, e);
        }

        private void btn_Run_Click(object sender, EventArgs e)
        {
            // 旧：NeedleCleanPage p = PageOf(sender); if (p != null) p.btn_Run_Click(sender, e);
            if (_page != null) _page.btn_Run_Click(sender, e);
        }

        private void btn_Abort_Click(object sender, EventArgs e)
        {
            // 旧：NeedleCleanPage p = PageOf(sender); if (p != null) p.btn_Abort_Click(sender, e);
            if (_page != null) _page.btn_Abort_Click(sender, e);
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            // 旧：NeedleCleanPage p = PageOf(sender); if (p != null) p.btn_Reset_Click(sender, e);
            if (_page != null) _page.btn_Reset_Click(sender, e);
        }

        #endregion

        /// <summary>按用户等级放开编辑权限（与其它参数窗口一致：设备工程师 / 管理员可改）</summary>
        public void UseLevelSetForm(int userLevel)
        {
            try
            {
                this.Enabled = userLevel == (int)User.UserLevelEnum.NotInit
                            || userLevel == (int)User.UserLevelEnum.EquipEngineer
                            || userLevel == (int)User.UserLevelEnum.Manager;
            }
            catch
            {
            }
        }

        /// <summary>外部（切到该页时）可以调用一次，把参数重新刷到界面</summary>
        public void ShowParaToUI()
        {
            //===== 2026-12-24 修改：从“三页都刷”改为“刷当前显示的这一页” =====
            // if (_pageA3 != null) _pageA3.ShowParaToUi();
            // if (_pageA6 != null) _pageA6.ShowParaToUi();
            // if (_pageB6 != null) _pageB6.ShowParaToUi();
            if (_page != null) _page.ShowParaToUi();
        }

        //===== 2026-12-24 修改：新设计器里已经没 tabPage_CleanA3 页签了，这个空处理器随之停用（原样注释保留）=====
        // private void tabPage_CleanA3_Click(object sender, EventArgs e)
        // {
        // }
    }
}
