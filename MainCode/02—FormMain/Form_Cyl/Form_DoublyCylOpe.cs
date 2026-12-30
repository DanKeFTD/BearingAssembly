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
    public partial class Form_DoublyCylOpe : DevComponents.DotNetBar.Metro.MetroForm
    {
        //该UI为气缸基准UI,气缸操作对象，显示UI

        public DoubleOutPutCylOpe CylOpe = null;
        public string Name="";
        
        public Form_DoublyCylOpe(DoubleOutPutCylOpe _CylOpe,string _Name)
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
                btn_CylOutPutM.Text = CylOpe.InputMString;
                btn_CylOutPutO.Text = CylOpe.InputOString;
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
                if (CylOpe.OutPutO.Value && !CylOpe.OutPutM.Value)
                {
                    btn_CylOutPutO.BackColor = Color.LightGreen;
                }
                else
                {
                    btn_CylOutPutO.BackColor = Color.Silver;
                }

                if (!CylOpe.OutPutO.Value && CylOpe.OutPutM.Value)
                {
                    btn_CylOutPutM.BackColor = Color.LightGreen;
                }
                else 
                {
                    btn_CylOutPutM.BackColor = Color.Silver;
                }
            }
            catch (Exception ex)
            {

            }

        }

        private void btn_CylOutPutO_Click(object sender, EventArgs e)
        {
            Logic.SetOutPutOn(CylOpe.OutPutO);
            Logic.SetOutPutOff(CylOpe.OutPutM);


        }

        private void btn_CylOutPutM_Click(object sender, EventArgs e)
        {
            Logic.SetOutPutOn(CylOpe.OutPutM);
            Logic.SetOutPutOff(CylOpe.OutPutO);
        }
    }


}
