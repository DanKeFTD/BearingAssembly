using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using MyControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine
{
    public partial class Form_Auto_BarryTray : DevComponents.DotNetBar.Metro.MetroForm
    {
        public delegate void UpdateTrayShow(bool enable);
        public Form_Auto_BarryTray()
        {
            InitializeComponent();
            MainData.UpdateTrayStatue += CreateTrayStatueShow;
        }

        #region 创建显示料盘（每个Tray参数对应一个窗口）
        //窗口顺序与 MotPara.TrayParaArry 一致（与Tray盘参数界面同一组实例）：
        //0外壳Tray  1镜头Tray  2A中转盘Tray  3B中转盘Tray  4B成品Tray  5BNg盘Tray  6B底盖Tray

        /// <summary>取 WorkIndex 对应的料盘显示窗口</summary>
        public LFMapUserControl GetTrayControl(int WorkIndex)
        {
            switch (WorkIndex)
            {
                case 0: return Tray_AShell;
                case 1: return Tray_ALens;
                case 2: return Tray_TempA;
                case 3: return Tray_TempB;
                case 4: return Tray_BPro;
                case 5: return Tray_BNg;
                case 6: return Tray_BCap;
                default: return null;
            }
        }

        /// <summary>取料盘显示窗口对应的 WorkIndex，找不到返回 -1</summary>
        public int GetTrayIndex(LFMapUserControl TrayUseControl)
        {
            for (int i = 0; i < MotPara.TrayParaArry.Length; i++)
            {
                if (GetTrayControl(i) == TrayUseControl) return i;
            }
            return -1;
        }

        public void CreateTrayStatueShow(int WorkIndex)
        {
            if (WorkIndex < 0 || WorkIndex >= MotPara.TrayParaArry.Length) return;
            LFMapUserControl TrayUse = GetTrayControl(WorkIndex);
            if (TrayUse == null) return;
            InitialTrayStatue(TrayUse, MotPara.TrayParaArry[WorkIndex].FeedTray);
        }

        public void InitialTrayStatue(LFMapUserControl TrayUseControl, TraySetPara SetSiloPara)
        {
            try
            {
                TrayUseControl.CreateLFMap(SetSiloPara.RowNo, SetSiloPara.ColNo, true,
                                               (LFMapUserControl.StartPointType)SetSiloPara.m_StartPointType,
                                               (LFMapUserControl.CirlceType)SetSiloPara.m_CirlceType,
                                               (LFMapUserControl.DislocationType)SetSiloPara.m_DislocationType);
                TrayUseControl.Show设置盘Color(SetSiloPara.Status设置盘);
            }
            catch
            {
                //Tray参数尚未加载（行列数为0）时跳过，等下一次刷新
            }
        }
        #endregion

        #region 料盘状态显示
        public void ShowTrayStatue()
        {
            for (int i = 0; i < MotPara.TrayParaArry.Length; i++)
            {
                LFMapUserControl TrayUse = GetTrayControl(i);
                if (TrayUse == null) continue;
                ShowProStatue(TrayUse, MotPara.TrayParaArry[i].FeedTray);
            }
        }
        public void ShowProStatue(LFMapUserControl TrayUseControl, TraySetPara SetSiloPara)
        {
            TrayUseControl.ShowAllMatColor(SetSiloPara.Status生产盘);
        }
        #endregion

        #region 显示料仓状态（4个料仓：腔体/镜头/成品/底盖）
        public void ShowAllSiloStatue()
        {
            ShowSiloStatue(OKProUnFeed, MotPara.BoxTray.WorkPro);           //腔体料仓（外壳Tray下方）
            ShowSiloStatue(siloStatueUseControl1, MotPara.LensTray.WorkPro); //镜头料仓（镜头Tray下方）
            ShowSiloStatue(siloStatueUseControl2, MotPara.OKProTray.WorkPro); //成品料仓（B成品Tray下方）
            ShowSiloStatue(siloStatueUseControl3, MotPara.CapTray.WorkPro);   //底盖料仓（B底盖Tray下方）
        }
        public void ShowSiloStatue(SiloStatueUseControl SioUseControl, SiloWorkingPro WorkSiloPara)
        {
            SioUseControl.ShowSiloStatueColor(WorkSiloPara.EachLyerStatue);
        }
        #endregion

        #region 料盘屏蔽操作（7个Tray窗口通用：按下选起点，拖动屏蔽/取消屏蔽）
        public bool ChenageTrayMat = false;
        Point SelectTrayPoint;
        public bool b屏蔽Tray = true;

        public void ResetTrayRoi(int WorkIndex)
        {
            TraySetPara BSilo = MotPara.TrayParaArry[WorkIndex].FeedTray;
            LFMapUserControl Tray_BarryAttach = GetTrayControl(WorkIndex);
            int SelectRow = -1;
            int SelectCol = -1;
            int Index = -1;
            Rectangle rec;
            Tray_BarryAttach.FindSingleMat(SelectTrayPoint, out SelectRow, out SelectCol, out Index, out rec);
            if (Index != -1)
            {
                Tray_BarryAttach.StartIndex = Index;
                int 选中位置 = Tray_BarryAttach.StartIndex;
                //设置产品状态
                if (b屏蔽Tray)
                {
                    if (BSilo.Status生产盘[Index] != (int)LFMapUserControl.LFStatus.ManualNoMat)
                    {
                        BSilo.Status生产盘[Index] = (int)LFMapUserControl.LFStatus.ManualNoMat2;    //局部屏蔽
                    }
                }
                else
                {
                    if (BSilo.Status生产盘[Index] == (int)LFMapUserControl.LFStatus.ManualNoMat2)
                    {
                        BSilo.Status生产盘[Index] = (int)LFMapUserControl.LFStatus.Init;           //取消局部屏蔽
                    }
                }
            }
            else
            {
                Tray_BarryAttach.StartIndex = 0;
            }
        }

        private void Tray_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            LFMapUserControl Tray_BarryAttach = (LFMapUserControl)sender;
            int WorkIndex = GetTrayIndex(Tray_BarryAttach);
            if (WorkIndex == -1)
            {
                return;
            }
            if (ChenageTrayMat == false)
            {
                this.timer1.Interval = 10;
                ChenageTrayMat = true;
                int SelectRow = -1;
                int SelectCol = -1;
                int Index = -1;
                SelectTrayPoint = e.Location;
                Rectangle rec;
                Tray_BarryAttach.FindSingleMat(SelectTrayPoint, out SelectRow, out SelectCol, out Index, out rec);
                TraySetPara BSilo = MotPara.TrayParaArry[WorkIndex].FeedTray;
                if (BSilo.Status生产盘[Tray_BarryAttach.StartIndex] == (int)LFMapUserControl.LFStatus.ManualNoMat2)
                {
                    b屏蔽Tray = false;
                }
                else
                {
                    b屏蔽Tray = true;
                }
            }
        }

        private void Tray_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            LFMapUserControl Tray_BarryAttach = (LFMapUserControl)sender;
            int WorkIndex = GetTrayIndex(Tray_BarryAttach);
            if (WorkIndex == -1)
            {
                return;
            }
            SelectTrayPoint = e.Location;
            ResetTrayRoi(WorkIndex);
        }

        private void Tray_MouseUp(object sender, MouseEventArgs e)
        {
            ChenageTrayMat = false;
            this.timer1.Interval = 500;
        }

        #endregion

        #region AB中转盘二维码表（A1~An / B1~Bn，有码绿色、无码灰色）
        /// <summary>参数未加载时按 3×3 显示（中转盘实际为 3 行 3 列，共 9 穴）</summary>
        private const int TempTrayPocketFallback = 9;

        /// <summary>每行上一轮的有无码状态，避免每 400ms 重复刷样式导致闪烁</summary>
        private bool[] _tempTrayHasCode = new bool[0];

        /// <summary>刚建表/刚重建行，首轮必须无条件刷一次样式（空行默认是白底）</summary>
        private bool _tempTrayGridDirty = true;

        /// <summary>单个中转盘实际穴位总数（行列数取自 &lt;盘名&gt;.ini 的 [TrayPara] 段）</summary>
        private static int TempTrayPocketCount(TrayPara tray)
        {
            if (tray == null || tray.FeedTray == null) return TempTrayPocketFallback;
            int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
            if (total <= 0) return TempTrayPocketFallback;
            if (total > 99) total = 99;                 //参数异常时不要撑爆界面
            return total;
        }

        /// <summary>取某个穴位的 G3 二维码，没有则返回空串</summary>
        private static string TempTrayPocketCode(TrayPara tray, int pocket)
        {
            if (tray == null || tray.FeedTray == null) return "";
            string[] codes = tray.FeedTray.G3CodeString;
            if (codes == null || pocket <= 0 || pocket >= codes.Length) return "";
            string code = codes[pocket];
            return string.IsNullOrEmpty(code) ? "" : code.Trim();
        }

        /// <summary>按当前行列数建行：先 A1..An，再 B1..Bn</summary>
        private void InitTempTrayCodeGrid()
        {
            int countA = TempTrayPocketCount(MotPara.TempATray);
            int countB = TempTrayPocketCount(MotPara.TempBTray);

            dgv_TempTrayCode.Rows.Clear();
            for (int i = 1; i <= countA; i++) dgv_TempTrayCode.Rows.Add("A" + i, "");
            for (int i = 1; i <= countB; i++) dgv_TempTrayCode.Rows.Add("B" + i, "");

            _tempTrayHasCode = new bool[countA + countB];
            _tempTrayGridDirty = true;
        }

        /// <summary>把两个中转盘的码表刷到表格：有码=浅绿底深绿字，无码=灰底灰字</summary>
        private void RefreshTempTrayCodeGrid()
        {
            if (dgv_TempTrayCode == null) return;

            int countA = TempTrayPocketCount(MotPara.TempATray);
            int countB = TempTrayPocketCount(MotPara.TempBTray);
            if (dgv_TempTrayCode.Rows.Count != countA + countB || _tempTrayHasCode.Length != countA + countB)
            {
                InitTempTrayCodeGrid();     //行列数被重新参数化过，重建行
            }

            Color hasBack = Color.FromArgb(226, 244, 228);   //有码
            Color hasFore = Color.FromArgb(0, 112, 40);
            Color noBack = Color.FromArgb(240, 240, 240);   //无码
            Color noFore = Color.FromArgb(130, 130, 130);

            for (int i = 0; i < dgv_TempTrayCode.Rows.Count; i++)
            {
                DataGridViewRow row = dgv_TempTrayCode.Rows[i];
                if (row.IsNewRow) continue;

                bool isA = i < countA;
                TrayPara tray = isA ? MotPara.TempATray : MotPara.TempBTray;
                int pocket = isA ? i + 1 : i - countA + 1;
                string code = TempTrayPocketCode(tray, pocket);
                bool has = code.Length > 0;

                DataGridViewCell cellNo = row.Cells[0];
                DataGridViewCell cellCode = row.Cells[1];

                //值没变就不写，减少重绘
                if (!Equals(cellCode.Value, code))
                {
                    cellCode.Value = code;
                    cellCode.ToolTipText = has ? code : "无二维码";
                }

                //状态没变就不动样式
                if (_tempTrayGridDirty || _tempTrayHasCode[i] != has)
                {
                    _tempTrayHasCode[i] = has;
                    cellNo.Style.BackColor = has ? hasBack : noBack;
                    cellNo.Style.SelectionBackColor = has ? hasBack : noBack;
                    cellCode.Style.BackColor = has ? hasBack : noBack;
                    cellCode.Style.SelectionBackColor = has ? hasBack : noBack;
                    cellCode.Style.ForeColor = has ? hasFore : noFore;
                    cellCode.Style.SelectionForeColor = has ? hasFore : noFore;
                }
            }

            _tempTrayGridDirty = false;
        }
        #endregion

        private void timer1_Tick(object sender, EventArgs e)
        {

            ShowTrayStatue();
            ShowAllSiloStatue();
            RefreshTempTrayCodeGrid();

            label_Yellow.BackColor = Color.Yellow;
            label_Green.BackColor = Color.Green;
            label_Red.BackColor = Color.Red;
            label_S.BackColor = Color.SandyBrown;

            lab_SiloY.BackColor = Color.Yellow;
            lab_SiloG.BackColor = Color.Green;
            lab_SiloR.BackColor = Color.Red;
            lab_SiloB.BackColor = Color.Blue;
            lab_SiloCy.BackColor = Color.Cyan;




        }
        private void Form_Auto_BarryTray_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < MotPara.TrayParaArry.Length; i++)
            {
                CreateTrayStatueShow(i);
            }
            InitTempTrayCodeGrid();
            RefreshTempTrayCodeGrid();
        }

        private void btNgLensTrayInit_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)
            {
                Form_Main.Instance().ShowMessage("设备正在自动运行中！");
                return;
            }
            if (MessageBox.Show($"需要初始化该数据吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
           // MotPara.NGLens.HomeInitialTrayStatue();
        }

        private void btNgChipTrayInit_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)
            {
                Form_Main.Instance().ShowMessage("设备正在自动运行中！");
                return;
            }
            if (MessageBox.Show($"需要初始化该数据吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            //MotPara.NGChip.HomeInitialTrayStatue();
        }

        private void btNgProTrayInit_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)
            {
                Form_Main.Instance().ShowMessage("设备正在自动运行中！");
                return;
            }

            if (MessageBox.Show($"需要初始化该数据吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            //MotPara.NGPro.HomeInitialTrayStatue();
        }
    }
}
