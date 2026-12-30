using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine
{
    public partial class Form_CylOpe : DevComponents.DotNetBar.Metro.MetroForm
    {
        //该UI为气缸基准UI,气缸操作对象，显示UI

        public OutPutCylOpe CylOpe = null;
        public string Name="";
        
        public Form_CylOpe(OutPutCylOpe _CylOpe,string _Name)
        {
            InitializeComponent();
            CylOpe = _CylOpe;
            Name = _Name;
            InitialUI();
        }

        public void InitialUI()
        {
            try
            {
                group_Name.Text = Name;
                lab_动点.Visible = CylOpe.UseInputM ? true : false;
                lab_原点.Visible = CylOpe.UseInputO ? true : false;

                lab_动点.Text = CylOpe.InputMString + "(动点)";
                lab_原点.Text = CylOpe.InputOString + "(原点)";
                btn_CylOutPut.Text = Name;
            }
            catch (Exception ex)
            {
                Debug.Print("{Name}操作初始化失败");
               
            }
            
        }

        public void ShowStatue()
        {
            try
            {
                lab_动点.SymbolColor = CylOpe.InputM.Value ? Color.LightGreen : Color.Gray;
                lab_原点.SymbolColor = CylOpe.InputO.Value ? Color.LightGreen : Color.Gray;
                btn_CylOutPut.BackColor = CylOpe.OutPutO.Value ? Color.LightGreen : Color.Silver;
            }
            catch (Exception ex)
            {

               
            }

        }

        private void btn_CylOutPut_Click(object sender, EventArgs e)
        {
            if (CylOpe.OutPutO.Value == false)
            {
                Logic.SetOutPutOn(CylOpe.OutPutO);
            }
            else
            {
                Logic.SetOutPutOff(CylOpe.OutPutO);
            }
        }
    }


}
