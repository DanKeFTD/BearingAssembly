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
    public partial class Form_Auto_TrayImageShow : DevComponents.DotNetBar.Metro.MetroForm
    {

        public Form_Auto_TrayImageShow()
        {
            InitializeComponent();
                                          
     
            MainData.ATrayUpCamDeal.CheckHW[0] = hATrayUpShell;         //左 外壳  上相机
            MainData.ATrayUpCamDeal.CheckHW[1] = hATrayUpG2;            //左 G2镜头 上相机
            MainData.ATrayUpCamDeal.CheckHW[2] = hATrayUpG3;            //左 G3镜头 上相机

            MainData.ATrayDonwCamDeal.CheckHW[0] = hATrayDownShell;     //左 外壳  下相机
            MainData.ATrayDonwCamDeal.CheckHW[1] = hATrayDownG2;        //左 G2镜头 下相机
            MainData.ATrayDonwCamDeal.CheckHW[2] = hATrayDownG3;        //左 G3镜头 下相机

            MainData.BTrayUpCamDeal.CheckHW[0] = hBTrayUpCap;           //右 底盖   上相机
            MainData.BTrayUpCamDeal.CheckHW[1] = hBTrayUpProduct;       //右 成品   上相机
            MainData.BTrayUpCamDeal.CheckHW[2] = hBTrayUpG3;            //右 G3镜头 上相机

            MainData.BTrayDonwCamDeal.CheckHW[0] = hBTrayDownCap;       //右 底盖   下相机
            MainData.BTrayDonwCamDeal.CheckHW[1] = hBTrayDownProduct;   //右 成品   下相机
            MainData.BTrayDonwCamDeal.CheckHW[2] = hBTrayDownG3;        //右 G3镜头 下相机
          
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void Form_Auto_BarryTray_Load(object sender, EventArgs e)
        {

        }



    }
}
