using System;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 点胶参数窗口 —— 【2026-12-19 修改】原 4 个页签中的 A3 / A6 / B6 三个工位页已整页删除
    ///   （设计器里的控件/布局语句、本文件的字段/事件转发、DispensePage.cs 逻辑全部注释保留），
    ///   现在窗口里只剩 1 个页签："坐标系测试"（临时调试页），逻辑只在 DispenseTestPage.cs。
    ///
    ///   （以下为 2026-12-19 修改前原文，保留备查）
    /// 点胶参数窗口 —— 1 个窗口 4 个页签：
    ///   A3 左下层涂脂点胶、A6 左上层涂脂点胶、B6 右涂胶，以及"坐标系测试"（临时调试页）。
    ///
    /// 【版面全部在 Form_DispensePara.Designer.cs 里】三个工位页的控件名只在末尾差一个
    /// _A3 / _A6 / _B6 后缀，"坐标系测试"页带 _T 后缀。
    /// 打开本窗体的设计视图就能看到四页完整版面，可以直接拖控件、改文字、双击按钮生成事件——
    /// 和"针头清洗参数"窗口（Form_NeedleCleanPara）完全同一套做法。
    ///
    /// 【逻辑怎么共用】DispensePage / DispenseTestPage 仍各是“一页的逻辑”，但它们不继承 UserControl：
    /// 构造时传入「宿主页签 + 名字后缀」，按“名字+后缀”把控件找出来（LoadControls）。
    /// 三个工位共用一份逻辑，加一个参数只改 DispensePage 一处 + 设计器里三页各加一遍控件，
    /// 不会出现"改了 A3 忘了 B6"。
    ///
    /// 挂载位置：机械参数 → "点胶测试"页签（Form_Main.Designer.cs 的 tabControlPanel5），
    /// 由 Form_Main.InitPositionParaForm() 用 InitialParaForm 嵌进去。
    /// </summary>
    public partial class Form_DispensePara : Form
    {
        //===== 2026-12-19 修改：A3/A6/B6 三个工位页已删除，只留“坐标系测试”页（旧字段保留在下面注释里）=====
        //private DispensePage _pageA3;
        //private DispensePage _pageA6;
        //private DispensePage _pageB6;
        //===== 2026-12-19 修改：坐标系测试页（DispenseTestPage / DispenseParaStore）已随工位点胶线数据整套注释停用（旧代码保留在下面注释里）=====
        //private DispenseTestPage _pageTest;

        public Form_DispensePara()
        {
            InitializeComponent();

            // 设计器里只显示版面：不读参数文件、不绑工位（绑工位会碰轴对象、还会起定时器）
            if (NeedleUiKit.DesignTime) return;

            try
            {
                //===== 2026-12-19 修改：DispenseParaStore 已停用，不再加载点胶工艺参数（旧代码保留在下面注释里）=====
                //DispenseParaStore.EnsureLoaded();

                //===== 2026-12-19 修改：三个工位页的页签/逻辑对象已删除，不再创建（旧代码保留在下面注释里）=====
                //_pageA3 = new DispensePage(DispenseStation.A3, tabPage_DispenseA3, "_A3");
                //_pageA6 = new DispensePage(DispenseStation.A6, tabPage_DispenseA6, "_A6");
                //_pageB6 = new DispensePage(DispenseStation.B6, tabPage_DispenseB6, "_B6");
                //===== 2026-12-19 修改：坐标系测试页已停用，不再创建逻辑对象（旧代码保留在下面注释里）=====
                //_pageTest = new DispenseTestPage(tabPage_DispenseTest, "_T");

                MainData.UserLogSetForm += UseLevelSetForm;
                UseLevelSetForm(User.UserLevel);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("点胶参数窗口初始化失败", ex);
                //===== 2026-12-19 修改：tabPage_DispenseA3 已随工位页删除，构建失败提示改挂到仅剩的“坐标系测试”页（旧代码保留在下面注释里）=====
                //NeedleUiKit.ShowBuildError(tabPage_DispenseA3, ex);
                NeedleUiKit.ShowBuildError(tabPage_DispenseTest, ex);
            }
        }

        //===== 2026-12-19 修改：A3/A6/B6 三个工位页已删除（只留“坐标系测试”页），工位页的事件转发与 PageOf 一并注释保留 =====
        ///// <summary>由事件源反查它属于哪个工位的页（控件都在页签里，沿 Parent 往上找 TabPage）</summary>
        //private DispensePage PageOf(object sender)
        //{
            //Control c = sender as Control;
            //while (c != null && !(c is TabPage))
            //{
                //c = c.Parent;
            //}

            //if (c == tabPage_DispenseA3) return _pageA3;
            //if (c == tabPage_DispenseA6) return _pageA6;
            //if (c == tabPage_DispenseB6) return _pageB6;
            //return null;
        //}

        //#region ================= 事件转发（工位页：三个页签共用） =================

        //private void btn_Save_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.SavePara();
        //}

        //private void btn_Reload_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.ReloadPara();
        //}

        //private void btn_Refresh_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.ShowParaToUi();
        //}

        //private void btn_RunOne_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.RunOne();
        //}

        //private void btn_RunAll_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.RunAll();
        //}

        //private void btn_Stop_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.StopDispense();
        //}

        //private void btn_MoveStart_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.MoveToStart();
        //}

        //private void btn_TakeStart_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.TakeStart();
        //}

        //private void btn_MoveZ_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.MoveToDispenseZ();
        //}

        //private void btn_TakeZ_Click(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.TakeDispenseZ();
        //}

        ///// <summary>表格里点了某一行 → 该页的线号跟着变</summary>
        //private void dgv_SelectionChanged(object sender, EventArgs e)
        //{
            //DispensePage p = PageOf(sender);
            //if (p != null) p.SyncLineNoToSelection();
        //}

        //#endregion

        //===== 2026-12-19 修改：坐标系测试页已停用，以下事件处理方法保留空壳（窗体设计器仍绑定这些方法名，不能删），方法体里的 _pageTest 调用全部注释（旧代码保留在下面注释里）=====
        #region ================= 事件转发（坐标系测试页） =================

        private void btn_InitGroup_Click(object sender, EventArgs e)
        {
//            if (_pageTest != null) _pageTest.InitGroup();
        }

        private void btn_DeInitGroup_Click(object sender, EventArgs e)
        {
//            if (_pageTest != null) _pageTest.DeInitGroup();
        }

        private void btn_StopGroup_Click(object sender, EventArgs e)
        {
//            if (_pageTest != null) _pageTest.StopGroup();
        }

        private void btn_MovePoint_Click(object sender, EventArgs e)
        {
//            if (_pageTest != null) _pageTest.MoveToPoint();
        }

        private void btn_RaiseZ_Click(object sender, EventArgs e)
        {
//            if (_pageTest != null) _pageTest.RaiseZ();
        }

        private void btn_RunOneLine_Click(object sender, EventArgs e)
        {
//            if (_pageTest != null) _pageTest.RunOneLine();
        }

        private void btn_StopRun_Click(object sender, EventArgs e)
        {
//            if (_pageTest != null) _pageTest.StopRun();
        }

        /// <summary>
        /// 测试页顶部的工位切换。初始化时设计器会把 A3 置为选中（那时 _pageTest 还没建，直接返回），
        /// 运行时用户点选才真正切工位。
        /// </summary>
        private void rdoA3_CheckedChanged(object sender, EventArgs e)
        {
//            if (_pageTest != null && rdoA3_T.Checked) _pageTest.BindStation(DispenseStation.A3);
        }

        private void rdoA6_CheckedChanged(object sender, EventArgs e)
        {
//            if (_pageTest != null && rdoA6_T.Checked) _pageTest.BindStation(DispenseStation.A6);
        }

        private void rdoB6_CheckedChanged(object sender, EventArgs e)
        {
//            if (_pageTest != null && rdoB6_T.Checked) _pageTest.BindStation(DispenseStation.B6);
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
            //===== 2026-12-19 修改：三个工位页已删除，不再刷新它们（旧代码保留在下面注释里）=====
            //if (_pageA3 != null) _pageA3.ShowParaToUi();
            //if (_pageA6 != null) _pageA6.ShowParaToUi();
            //if (_pageB6 != null) _pageB6.ShowParaToUi();
        }
    }
}
