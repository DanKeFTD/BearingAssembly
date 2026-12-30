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
    public partial class Form_PassWord : DevComponents.DotNetBar.Metro.MetroForm
    {
        public bool ReturnFlag = false;

        public Form_PassWord()
        {
            InitializeComponent();

            txt_PassWord.PasswordChar = '*';   //密码显示为 *
        }

        private void btn_确认_Click(object sender, EventArgs e)
        {
            if(txt_PassWord.Text == "1")
            {
                ReturnFlag = true;
                this.Close();
            }
            else
            {
                ReturnFlag = false;
                MessageBox.Show("密码错误！");
            }
        }
    }
}
