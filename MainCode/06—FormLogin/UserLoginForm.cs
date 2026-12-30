using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using System.IO;
using Tool;

namespace AttachMachine
{
    public partial class UserLoginForm : DevComponents.DotNetBar.Metro.MetroForm
    {
        public static RegisterForm wdRegister ;//注册框

        public UserLoginForm()
        {
            InitializeComponent();
            UserLeveLB.SelectedIndex = 0;
        }

        private void UserLoginButton_Click(object sender, EventArgs e)
        {
            //if (!wdRegister.CanUse)
            //{
            //    Form_Main.Instance().form_AutoRun.ShowMessage("软件未注册！请先注册！");
            //    return;
            //}

            string PassWord = null;
            switch (UserLeveLB.SelectedIndex)
            {
                case 0:
                    {
                        try
                        {
                            PassWord =IniOperate.Read_string("Operator", "PassWord", Application.StartupPath + "\\User\\UserLogin.ini");
                            string[] PW = PassWord.Split(',');
                            byte[] array = new byte[PW.Length - 1];
                            for (int i = 0; i < PW.Length - 1; i++)
                            {
                                array[i] = (byte)Convert.ToInt32(PW[i]);
                            }
                            PassWord = System.Text.Encoding.ASCII.GetString(array);
                            if (PassWordTB.Text == PassWord)
                            {
                                MainData.UserLogSetForm((int)User.UserLevelEnum.Operator);
                                Logger.GetInstance().Info("操作权限登录成功！");
                                { 
                                    User.UserLevel = (int)User.UserLevelEnum.Operator; MessageBox.Show("登陆成功！");
                                    PassWordTB.Text = "";
                                    NewPassWordTB.Text = "";
                                    this.Close();
                                   
                                }
                            }
                            else
                            {
                                Logger.GetInstance().Error("操作权限登录失败！");
                                Form_Main.Instance().ShowMessage("密码错误!");
                            }
                        }
                        catch
                        {
                            Logger.GetInstance().Error("操作权限登录失败catch！");
                        }
                    }
                    break;
                case 1:
                    {
                        try
                        {
                            PassWord = IniOperate.Read_string("ProcessEngineer", "PassWord", Application.StartupPath + "\\User\\UserLogin.ini");
                            string[] PW = PassWord.Split(',');
                            byte[] array = new byte[PW.Length - 1];
                            for (int i = 0; i < PW.Length - 1; i++)
                            {
                                array[i] = (byte)Convert.ToInt32(PW[i]);
                            }
                            PassWord = System.Text.Encoding.ASCII.GetString(array);
                            if (PassWordTB.Text == PassWord)
                            {

                                MainData.UserLogSetForm((int)User.UserLevelEnum.ProcessEngineer);
                                Logger.GetInstance().Info("工程权限登录成功！");
                                { User.UserLevel = (int)User.UserLevelEnum.ProcessEngineer; MessageBox.Show("登陆成功！");
                                    PassWordTB.Text = "";
                                    NewPassWordTB.Text = "";
                                    this.Close(); }
                            }
                            else
                            {
                                Logger.GetInstance().Error("工程权限登录失败！");
                                Form_Main.Instance().ShowMessage("密码错误!");
                            }
                        }
                        catch
                        {
                            Logger.GetInstance().Error("工艺工程权限登录失败catch！");
                        }
                    }
                    break;
                case 2:
                    {
                        try
                        {
                            PassWord = IniOperate.Read_string("EquipEngineer", "PassWord", Application.StartupPath + "\\User\\UserLogin.ini");
                            string[] PW = PassWord.Split(',');
                            byte[] array = new byte[PW.Length - 1];
                            for (int i = 0; i < PW.Length - 1; i++)
                            {
                                array[i] = (byte)Convert.ToInt32(PW[i]);
                            }
                            PassWord = System.Text.Encoding.ASCII.GetString(array);
                            if (PassWordTB.Text == PassWord)
                            {

                                MainData.UserLogSetForm((int)User.UserLevelEnum.EquipEngineer);
                                Logger.GetInstance().Info("设备工程权限登录成功！");
                                { User.UserLevel = (int)User.UserLevelEnum.EquipEngineer; MessageBox.Show("登陆成功！");
                                    PassWordTB.Text = "";
                                    NewPassWordTB.Text = "";
                                    this.Close(); }
                            }
                            else
                            {
                                Logger.GetInstance().Error("工程权限登录失败！");
                                Form_Main.Instance().ShowMessage("密码错误!");
                            }
                        }
                        catch
                        {
                            Logger.GetInstance().Error("工程权限登录失败catch！");
                        }
                    }
                    break;
                case 3:
                    {

                        try
                        {
                            PassWord = IniOperate.Read_string("Manager", "PassWord",Application.StartupPath + "\\User\\UserLogin.ini");
                            string[] PW = PassWord.Split(',');
                            byte[] array = new byte[PW.Length - 1];
                            for (int i = 0; i < PW.Length - 1; i++)
                            {
                                array[i] = (byte)Convert.ToInt32(PW[i]);
                            }
                            PassWord = System.Text.Encoding.ASCII.GetString(array);
                            if (PassWordTB.Text == PassWord)
                            {
                                MainData.UserLogSetForm((int)User.UserLevelEnum.Manager);
                                Logger.GetInstance().Info("管理权限登录成功！");
                                { User.UserLevel = (int)User.UserLevelEnum.Manager; MessageBox.Show("登陆成功！");
                                    PassWordTB.Text = "";
                                    NewPassWordTB.Text = "";
                                    this.Close(); }
                            }
                            else
                            {
                                Logger.GetInstance().Error("管理权限登录失败！");
                                Form_Main.Instance().ShowMessage("密码错误!");
                            }
                        }
                        catch
                        {
                            Logger.GetInstance().Error("管理权限登录失败catch！");
                        }
                    }
                    break;
                default:
                    Form_Main.Instance().ShowMessage("请选择用户等级类型!");
                    Logger.GetInstance().Info("请选择用户等级类型！");
                    break;
            }
            if (User.UserLevel < 1)
            {
                NewUserBT.Enabled = false;
                NewPassWordTB.Enabled = false;
            }
            else
            {
                NewUserBT.Enabled = true;
                NewPassWordTB.Enabled = true;
            }
            if (User.UserLevel >= 0)
            {
                //Form_Main.Instance().OpenFileButton.Enabled = true;
               //Form_Main.Instance().form_AutoRun.HomeButton.Enabled = true;
            }
        }

        private void NewUserBT_Click(object sender, EventArgs e)
        {
            if (NewPassWordTB.Text != "")
            {
                switch (UserLeveLB.SelectedIndex)
                {
                    case 0:
                        if (User.UserLevel > 0)
                        {
                            byte[] array = System.Text.Encoding.ASCII.GetBytes(NewPassWordTB.Text.Trim());
                            string str = null;
                            for (int i = 0; i < array.Length; i++)
                            {
                                int asciicode = (int)(array[i]);
                                str += Convert.ToString(asciicode) + ",";
                            }
                            IniOperate.Write("Operator", "PassWord", str, Application.StartupPath + "\\User\\UserLogin.ini");
                            MessageBox.Show("密码注册成功");
                            Logger.GetInstance().Info("操作权限密码修改成功！");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("当前用户权限不足！");
                        }
                        break;
                    case 1:
                        if (User.UserLevel == 1|| User.UserLevel >= 3)
                        {
                            byte[] array = System.Text.Encoding.ASCII.GetBytes(NewPassWordTB.Text.Trim());
                            string str = null;
                            for (int i = 0; i < array.Length; i++)
                            {
                                int asciicode = (int)(array[i]);
                                str += Convert.ToString(asciicode) + ",";
                            }
                            IniOperate.Write("ProcessEngineer", "PassWord", str, Application.StartupPath + "\\User\\UserLogin.ini");
                            MessageBox.Show("密码注册成功");
                            Logger.GetInstance().Info("工程权限密码修改成功！");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("当前用户权限不足！");
                        }
                        break;
                    case 2:
                        if (User.UserLevel == 2 || User.UserLevel >= 3)
                        {
                            byte[] array = System.Text.Encoding.ASCII.GetBytes(NewPassWordTB.Text.Trim());
                            string str = null;
                            for (int i = 0; i < array.Length; i++)
                            {
                                int asciicode = (int)(array[i]);
                                str += Convert.ToString(asciicode) + ",";
                            }
                            IniOperate.Write("EquipEngineer", "PassWord", str, Application.StartupPath + "\\User\\UserLogin.ini");
                            MessageBox.Show("密码注册成功");
                            //===== 2026-12-27 修改：日志统一改走 Logger.GetInstance()，旧 UpdateProductLog 调用改为 Logger.GetInstance().Info（旧代码保留在下面注释里）=====
                            //Form_Main.Instance().UpdateProductLog("管理权限密码修改成功！");
                            Logger.GetInstance().Info("管理权限密码修改成功！");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("当前用户权限不足！");
                        }
                        break;
                    case 3:
                        if (User.UserLevel >= 3)
                        {
                            byte[] array = System.Text.Encoding.ASCII.GetBytes(NewPassWordTB.Text.Trim());
                            string str = null;
                            for (int i = 0; i < array.Length; i++)
                            {
                                int asciicode = (int)(array[i]);
                                str += Convert.ToString(asciicode) + ",";
                            }
                            IniOperate.Write("Manager", "PassWord", str, Application.StartupPath + "\\User\\UserLogin.ini");
                            MessageBox.Show("密码注册成功");
                            Logger.GetInstance().Info("管理权限密码修改成功！");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("当前用户权限不足！");
                        }
                        break;
                    default:
                        MessageBox.Show("请选择用户！");
                        break;
                }
            }
            else
            {
                MessageBox.Show("密码不能为空，请输入密码！");
            }
        }

        private void btn_Set_Click(object sender, EventArgs e)
        {
            //wdRegister.TopMost = true;
            //wdRegister.ShowDialog();       //
        }

        private void UserLoginForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (Directory.Exists(Application.StartupPath + "\\User") == false)
                {
                    Directory.CreateDirectory(Application.StartupPath + "\\User");
                }

                if (File.Exists(Application.StartupPath + "\\User\\UserLogin.ini") == false)
                {
                    File.Create(Application.StartupPath + "\\User\\UserLogin.ini").Dispose();

                    byte[] array = System.Text.Encoding.ASCII.GetBytes("ope123456");
                    string str = null;
                    for (int i = 0; i < array.Length; i++)
                    {
                        int asciicode = (int)(array[i]);
                        str += Convert.ToString(asciicode) + ",";
                    }
                    string s = System.Text.Encoding.ASCII.GetString(array);//这里的array就是存放ASCII的byte数组
                    IniOperate.Write("Operator", "PassWord", str, Application.StartupPath + "\\User\\UserLogin.ini");
                    array = System.Text.Encoding.ASCII.GetBytes("eng123456");
                    str = null;
                    for (int i = 0; i < array.Length; i++)
                    {
                        int asciicode = (int)(array[i]);
                        str += Convert.ToString(asciicode) + ",";
                    }
                    IniOperate.Write("Engineer", "PassWord", str, Application.StartupPath + "\\User\\UserLogin.ini");

                    array = System.Text.Encoding.ASCII.GetBytes("man123456");
                    str = null;
                    for (int i = 0; i < array.Length; i++)
                    {
                        int asciicode = (int)(array[i]);
                        str += Convert.ToString(asciicode) + ",";
                    }
                    IniOperate.Write("Manager", "PassWord", str, Application.StartupPath + "\\User\\UserLogin.ini");
                }

            }
            catch { }
            if (User.UserLevel < 1)
            {
                NewUserBT.Enabled = false;
                NewPassWordTB.Enabled = false;
            }
            else
            {
                NewUserBT.Enabled = true;
                NewPassWordTB.Enabled = true;
            }
        }

        private void ExitLoginBtn_Click(object sender, EventArgs e)
        {
            User.UserLevel = -99;
        }
    }
}