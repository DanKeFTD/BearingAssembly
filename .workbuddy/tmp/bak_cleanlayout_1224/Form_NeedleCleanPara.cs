using System;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 针头清洗参数窗口 —— 1 个窗口 3 个页签，对应三个独立的点胶/涂脂工位：
    ///   A3 左下层涂脂针、A6 左上层涂脂针、B6 右点胶针。
    ///
    /// 【版式】三个页签里的控件全部在 Form_NeedleCleanPara.Designer.cs 里声明（名字带 _A3/_A6/_B6 后缀），
    /// 和 Form_CommSetting、Form_A6GreasePos 等参数页完全同一做法——
    /// 打开本窗体的设计视图就能直接看到三页完整版面，可以拖控件、改文字、双击按钮生成事件。
    ///
    /// 【为什么不放 UserControl】以前把版面做成 NeedleCleanPage 控件再塞进页签，
    /// 设计器一直报「未能找到类型 AttachMachine.NeedleCleanPage」。改成控件直接放在页签里以后，
    /// 设计器不再需要解析任何自定义类型，这个报错从根上没有了。
    ///
    /// 【逻辑怎么共用】NeedleCleanPage 仍是“一页的逻辑”，但它不继承 UserControl：
    /// 构造时传入“宿主页签 + 名字后缀”，它按 “名字+后缀” 把控件找出来（LoadControls），
    /// 所以三个工位共用一份逻辑，不会出现“改了 A3 忘了 B6”。
    ///
    /// 挂载位置：参数设置 → “针头清洗参数”页签（Form_Main.Designer.cs 的 tabControlPanel3）。
    /// </summary>
    public partial class Form_NeedleCleanPara : Form
    {
        private NeedleCleanPage _pageA3;
        private NeedleCleanPage _pageA6;
        private NeedleCleanPage _pageB6;

        public Form_NeedleCleanPara()
        {
            InitializeComponent();

            // 设计器里只搭版面：不读参数文件、不绑工位（绑工位会碰轴/气缸对象，还会起定时器）
            if (NeedleUiKit.DesignTime) return;

            try
            {
                NeedlePara.EnsureLoaded();          // 工艺参数 → NeedlePara.ini

                _pageA3 = new NeedleCleanPage(NeedleCleanStation.A3, tabPage_CleanA3, "_A3");
                _pageA6 = new NeedleCleanPage(NeedleCleanStation.A6, tabPage_CleanA6, "_A6");
                _pageB6 = new NeedleCleanPage(NeedleCleanStation.B6, tabPage_CleanB6, "_B6");

                MainData.UserLogSetForm += UseLevelSetForm;
                UseLevelSetForm(User.UserLevel);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗参数窗口初始化失败", ex);
                ShowBuildError(ex);
            }
        }

        /// <summary>初始化失败时把原因写在页签里（配合日志定位），不再留一片空白</summary>
        private void ShowBuildError(Exception ex)
        {
            NeedleUiKit.ShowBuildError(tabPage_CleanA3, ex);
        }

        /// <summary>由事件源反查它属于哪个工位的页（控件都在页签里，沿 Parent 往上找 TabPage）</summary>
        private NeedleCleanPage PageOf(object sender)
        {
            Control c = sender as Control;
            while (c != null && !(c is TabPage))
            {
                c = c.Parent;
            }

            if (c == tabPage_CleanA6) return _pageA6;
            if (c == tabPage_CleanB6) return _pageB6;
            if (c == tabPage_CleanA3) return _pageA3;
            return null;
        }

        #region ================= 事件转发（设计器里的 8 个处理器，三页共用） =================

        private void btn_Move_Click(object sender, EventArgs e)
        {
            NeedleCleanPage p = PageOf(sender);
            if (p != null) p.btn_Move_Click(sender, e);
        }

        private void btn_Take_Click(object sender, EventArgs e)
        {
            NeedleCleanPage p = PageOf(sender);
            if (p != null) p.btn_Take_Click(sender, e);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            NeedleCleanPage p = PageOf(sender);
            if (p != null) p.btn_Save_Click(sender, e);
        }

        private void btn_Reload_Click(object sender, EventArgs e)
        {
            NeedleCleanPage p = PageOf(sender);
            if (p != null) p.btn_Reload_Click(sender, e);
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            NeedleCleanPage p = PageOf(sender);
            if (p != null) p.btn_Refresh_Click(sender, e);
        }

        private void btn_Run_Click(object sender, EventArgs e)
        {
            NeedleCleanPage p = PageOf(sender);
            if (p != null) p.btn_Run_Click(sender, e);
        }

        private void btn_Abort_Click(object sender, EventArgs e)
        {
            NeedleCleanPage p = PageOf(sender);
            if (p != null) p.btn_Abort_Click(sender, e);
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            NeedleCleanPage p = PageOf(sender);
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

        private void tabPage_CleanA3_Click(object sender, EventArgs e)
        {

        }
    }
}
