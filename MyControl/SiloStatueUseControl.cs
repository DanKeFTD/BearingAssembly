using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyControl
{
    public partial class SiloStatueUseControl : UserControl
    {
        public SiloStatueUseControl()
        {
            InitializeComponent();
        }

        public static System.Drawing.Color[] vStatueCloor = new System.Drawing.Color[]
        {
            (Color.Yellow),        //初始状态
            (Color.Lime),          //有料盘
            (Color.Red),           //无料盘
            (Color.Green),         //料板生产完
            (Color.Blue),          //料盘选择
            (Color.Cyan),          //料盘工作中
        };

        public enum SiloStatus : byte
        {
            [Description("初始状态")]
            Init = 0,
            [Description("有料盘")]
            HaveTray = 1,
            [Description("无料盘")]
            NoTray = 2,
            [Description("生产完成")]
            WorkDone = 3,
            [Description("料盘选择")]
            TraySelect = 4,
            [Description("料盘工作中")]
            Working = 5,
        };

        public void ShowSiloStatueColor(int[] status)
        {
            if (status.Length > 8) return;
            this.label1.BackColor = vStatueCloor[status[0]];
            this.label2.BackColor = vStatueCloor[status[1]];
            this.label3.BackColor = vStatueCloor[status[2]];
            this.label4.BackColor = vStatueCloor[status[3]];
            this.label5.BackColor = vStatueCloor[status[4]];
            this.label6.BackColor = vStatueCloor[status[5]];
            this.label7.BackColor = vStatueCloor[status[6]];
            this.label8.BackColor = vStatueCloor[status[7]];
        }




    }
}
