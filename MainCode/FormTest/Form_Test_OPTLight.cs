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
    public partial class Form_Test_OPTLight : DevComponents.DotNetBar.Metro.MetroForm
    {
        private OPTControllerAPI OPTController = null;

        public Form_Test_OPTLight()
        {
            OPTController = new OPTControllerAPI();

            InitializeComponent();

            slider1.Minimum = 0;
            slider1.Maximum = 255;
            slider2.Minimum = 0;
            slider2.Maximum = 255;
            slider3.Minimum = 0;
            slider3.Maximum = 255;
            slider4.Minimum = 0;
            slider4.Maximum = 255;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool bRet = false;
            if (button1.Text == "光源连接")
            {
                string serialPortName = "COM1";

                bRet = OPTController.OpenLightController(serialPortName);
            }
            else if (button1.Text == "光源断开")
            {
                bRet = OPTController.CloseLightController();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int[] channel = { 1, 2 }; 
            OPTController.TurnOnMultiChannel(channel,2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int[] channel = { 1, 2 };
            OPTController.TurnOffMultiChannel(channel, 2);
        }

        private void slider1_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                int Value = slider1.Value;
                OPTController.SetIntensity(1, Value);
            }
            catch
            {

            }
        }

        private void slider2_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                int Value = slider2.Value;
                OPTController.SetIntensity(2, Value);
            }
            catch
            {

            }
        }

        private void slider3_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                int Value = slider3.Value;
                OPTController.SetIntensity(3, Value);
            }
            catch
            {

            }
        }

        private void slider4_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                int Value = slider4.Value;
                OPTController.SetIntensity(4, Value);
            }
            catch
            {

            }
        }



    }
}
