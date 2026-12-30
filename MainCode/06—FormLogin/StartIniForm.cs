using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace AttachMachine
{
    public partial class Form_StartIni : DevComponents.DotNetBar.Metro.MetroForm
    {
        public Form_StartIni()
        {
            InitializeComponent();
        }

        private void Form_StartIni_Load(object sender, EventArgs e)
        {
            load_item_name.BackColor = Color.LightBlue;
        }
    }

}