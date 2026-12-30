using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine
{
    public partial class InputPassworld : Form
    {
        private TextBox passwordTextBox;
        private Button okButton;
        private Button cancelButton;

        public string Password
        {
            get { return passwordTextBox.Text; }
        }

        public InputPassworld()
        {
            this.Text = "输入管理者密码";
            this.Size = new System.Drawing.Size(300, 150);

            Label label = new Label();
            label.Text = "请输入密码：";
            label.Location = new System.Drawing.Point(20, 20);
            this.Controls.Add(label);

            passwordTextBox = new TextBox();
            passwordTextBox.Location = new System.Drawing.Point(20, 50);
            passwordTextBox.Size = new System.Drawing.Size(250, 20);
            passwordTextBox.PasswordChar = '*';
            this.Controls.Add(passwordTextBox);

            okButton = new Button();
            okButton.Text = "确定";
            okButton.Location = new System.Drawing.Point(20, 90);
            okButton.Click += OkButton_Click;
            this.Controls.Add(okButton);

            cancelButton = new Button();
            cancelButton.Text = "取消";
            cancelButton.Location = new System.Drawing.Point(150, 90);
            cancelButton.Click += CancelButton_Click;
            this.Controls.Add(cancelButton);
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }

}
