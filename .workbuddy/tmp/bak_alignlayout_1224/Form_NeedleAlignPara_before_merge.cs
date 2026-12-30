using System;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 针头对针参数窗口 —— 1 个窗口 3 个页签，对应三个独立工位：
    ///   A3 左下层涂脂针、A6 左上层涂脂针、B6 右点胶针。
    ///
    /// 【版式】三个页签里的控件全部在 Form_NeedleAlignPara.Designer.cs 里声明（名字带 _A3/_A6/_B6 后缀），
    /// 与 Form_CommSetting、Form_A6GreasePos 等参数页同一做法——
    /// 打开设计视图即可看到三页完整版面，可以拖控件、改文字、双击按钮生成事件。
    ///
    /// 【逻辑】NeedleAlignPage 不继承 UserControl，构造时传入“宿主页签 + 名字后缀”，
    /// 按 “名字+后缀” 取控件，所以三个工位共用一份逻辑。
    ///
    /// 挂载位置：参数设置 → “针头对针参数”页签（Form_Main.Designer.cs 的 tabControlPanel4）。
    /// </summary>
    public partial class Form_NeedleAlignPara : Form
    {
        private NeedleAlignPage _pageA3;
        private NeedleAlignPage _pageA6;
        private NeedleAlignPage _pageB6;

        public Form_NeedleAlignPara()
        {
            InitializeComponent();

            if (NeedleUiKit.DesignTime) return;

            try
            {
                NeedlePara.EnsureLoaded();

                _pageA3 = new NeedleAlignPage(NeedleAlignStation.A3, tabPage_AlignA3, "_A3");
                _pageA6 = new NeedleAlignPage(NeedleAlignStation.A6, tabPage_AlignA6, "_A6");
                _pageB6 = new NeedleAlignPage(NeedleAlignStation.B6, tabPage_AlignB6, "_B6");

                MainData.UserLogSetForm += UseLevelSetForm;
                UseLevelSetForm(User.UserLevel);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针参数窗口初始化失败", ex);
                ShowBuildError(ex);
            }
        }

        /// <summary>初始化失败时把原因写在页签里（配合日志定位），不再留一片空白</summary>
        private void ShowBuildError(Exception ex)
        {
            NeedleUiKit.ShowBuildError(tabPage_AlignA3, ex);
        }

        /// <summary>由事件源反查它属于哪个工位的页</summary>
        private NeedleAlignPage PageOf(object sender)
        {
            Control c = sender as Control;
            while (c != null && !(c is TabPage))
            {
                c = c.Parent;
            }

            if (c == tabPage_AlignA6) return _pageA6;
            if (c == tabPage_AlignB6) return _pageB6;
            if (c == tabPage_AlignA3) return _pageA3;
            return null;
        }

        #region ================= 事件转发（设计器里的 8 个处理器，三页共用） =================

        private void btn_Move_Click(object sender, EventArgs e)
        {
            NeedleAlignPage p = PageOf(sender);
            if (p != null) p.btn_Move_Click(sender, e);
        }

        private void btn_Take_Click(object sender, EventArgs e)
        {
            NeedleAlignPage p = PageOf(sender);
            if (p != null) p.btn_Take_Click(sender, e);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            NeedleAlignPage p = PageOf(sender);
            if (p != null) p.btn_Save_Click(sender, e);
        }

        private void btn_Reload_Click(object sender, EventArgs e)
        {
            NeedleAlignPage p = PageOf(sender);
            if (p != null) p.btn_Reload_Click(sender, e);
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            NeedleAlignPage p = PageOf(sender);
            if (p != null) p.btn_Refresh_Click(sender, e);
        }

        private void btn_Run_Click(object sender, EventArgs e)
        {
            NeedleAlignPage p = PageOf(sender);
            if (p != null) p.btn_Run_Click(sender, e);
        }

        private void btn_Abort_Click(object sender, EventArgs e)
        {
            NeedleAlignPage p = PageOf(sender);
            if (p != null) p.btn_Abort_Click(sender, e);
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            NeedleAlignPage p = PageOf(sender);
            if (p != null) p.btn_Reset_Click(sender, e);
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
            if (_pageA3 != null) _pageA3.ShowParaToUi();
            if (_pageA6 != null) _pageA6.ShowParaToUi();
            if (_pageB6 != null) _pageB6.ShowParaToUi();
        }
    }
}
