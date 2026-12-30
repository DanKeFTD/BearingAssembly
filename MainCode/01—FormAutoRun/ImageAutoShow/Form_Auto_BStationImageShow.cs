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
    public partial class Form_Auto_BStationImageShow : DevComponents.DotNetBar.Metro.MetroForm
    {

        public Form_Auto_BStationImageShow()
        {

            InitializeComponent();

            MainData.BBallFeedCheckCamDeal.CheckHW[0] = hBBallFeedCheck;
            MainData.BBallFeedCheckCamDeal.CheckHW[1] = hBBallFeedDoneCheck;

            MainData.BBallPutCheckCamDeal.CheckHW[0] = hBBallPutCheck;
            MainData.BBallPutCheckCamDeal.CheckHW[1] = hBBallPutGuide;

            MainData.BTopCapUpCamDeal.CheckHW[0] = hBTopCapUp;
            MainData.BTopCapDownCamDeal.CheckHW[0] = hBTopCapDown;

            MainData.BDispenseCamDeal.CheckHW[0] = hBDispense;
            MainData.BCrueInspectCamDeal.CheckHW[0] = hBCrueInspect;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

      



    }
}
