using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 针头清洗 / 针头对针 两个参数界面共用的小工具。
    ///
    /// 版面控件全部在各自的 *.Designer.cs 里（和 Form_CommSetting 等参数页同一做法），
    /// 所以这里只留三样运行期要用的东西：设计时判断、指示灯、搭建失败提示。
    /// </summary>
    internal static class NeedleUiKit
    {
        /// <summary>
        /// 当前是否运行在 VS 设计器里。
        /// 设计器会执行窗体构造函数，而构造函数里有"读参数文件、绑定工位、起定时器"这些事，
        /// 设计时必须跳过，否则设计视图会读硬件、卡住或直接报错变空白。
        ///
        /// 两道判断：LicenseManager 是标准做法；某些情况下窗体构造早期它还返回 Runtime，
        /// 所以再用宿主进程名兜底（devenv = VS 本体，xdesproc = 设计器预览进程）。
        /// </summary>
        public static bool DesignTime
        {
            get
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;

                try
                {
                    string p = Process.GetCurrentProcess().ProcessName.ToLower();
                    return p == "devenv" || p == "xdesproc";
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>状态指示灯：绿=有效，灰=无效</summary>
        public static void SetLamp(Label lamp, bool on)
        {
            if (lamp == null) return;
            lamp.BackColor = on ? Color.LimeGreen : Color.Gray;
        }

        /// <summary>
        /// 页面搭建失败时，把原因直接写到页面/页签上。
        /// 之前这里只有一个 Logger.Error，结果界面就是一片空白，看不出是"没做"还是"出错了"。
        /// </summary>
        public static void ShowBuildError(Control host, Exception ex)
        {
            try
            {
                if (host == null) return;
                host.Controls.Clear();

                string msg = ex == null ? "未知错误" : ex.Message;

                Label lbl = new Label();
                lbl.AutoSize = false;
                lbl.BackColor = Color.Transparent;
                lbl.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                lbl.ForeColor = Color.Firebrick;
                lbl.Location = new Point(20, 20);
                lbl.Size = new Size(1200, 30);
                lbl.Text = "参数页面初始化失败：" + msg;
                lbl.TextAlign = ContentAlignment.MiddleLeft;
                host.Controls.Add(lbl);

                Label lbl2 = new Label();
                lbl2.AutoSize = false;
                lbl2.BackColor = Color.Transparent;
                lbl2.Font = new Font("微软雅黑", 8.5F);
                lbl2.ForeColor = Color.Gray;
                lbl2.Location = new Point(20, 54);
                lbl2.Size = new Size(1200, 24);
                lbl2.Text = "详细堆栈见日志（错误信息里带【针头…参数窗口初始化失败】那一行）。";
                lbl2.TextAlign = ContentAlignment.MiddleLeft;
                host.Controls.Add(lbl2);
            }
            catch
            {
            }
        }
    }
}
