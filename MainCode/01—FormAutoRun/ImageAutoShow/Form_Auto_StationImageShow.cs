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
    public partial class Form_Auto_StationImageShow : DevComponents.DotNetBar.Metro.MetroForm
    {

        public Form_Auto_StationImageShow()
        {

            InitializeComponent();

            MainData.AEndCapDispenCamCamDeal.CheckHW[0] = hAEndCapDispen;
            MainData.AEndCapDispenCamCamDeal.CheckHW[1] = hAEndCapDispen;

            MainData.ABallFeedCheckCamDeal.CheckHW[0] = hABallFeedCheck;
            MainData.ABallFeedCheckCamDeal.CheckHW[1] = hABallFeedDoneCheck;


            MainData.ABallPutCheckCamDeal.CheckHW[0] = hABallPutCheck;

            MainData.AG2PutUpCamDeal.CheckHW[0] = hAG2PutUp;

            MainData.AG2PutDownCamDeal.CheckHW[0] = hAG2PutDown;

            MainData.AG2DispnesCamDeal.CheckHW[0] = hAG2OilGuide;
            MainData.AG2DispnesCamDeal.CheckHW[1] = hAG2OilCheck;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void Form_Auto_BarryTray_Load(object sender, EventArgs e)
        {

        }



    }
}
