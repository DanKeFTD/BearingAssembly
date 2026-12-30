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
    public partial class RegisterForm: DevComponents.DotNetBar.Metro.MetroForm
    {
        public bool CanUse = false;//标志位：设备是否可以使用 
        public bool Locked = false;//机器被锁定 
        public int AllowDay = -1;//机器允许使用天数
        public int LeaveDay = -1;//剩余天数
        public DateTime WriteTime = DateTime.Now;//进入定时器的次数，防止太频繁
        public RegisterForm()
        {
            InitializeComponent();
            RefreshRight();

            if (LeaveDay < 3)
            {
                MessageBox.Show("软件使用期限仅剩" + LeaveDay.ToString() + "天！ 请尽快注册", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
            }
        }

//        /******************加密解密案例*****************/
//        #define C1 1
//        #define C2 2
//        CString  EnCrypt(CString S, WORD key)
//{
//    CString Result, str;
//    int i, j;
//    Result = S;
//    for (i = 0; i < S.GetLength(); i++)
//    {
//        Result.SetAt(i, S.GetAt(i) ^ (key >> 8));
//        key = ((BYTE)Result.GetAt(i) + key)*C1 + C2;
//    }

//    S = Result;
//    Result.Empty();
//    for (i = 0; i < S.GetLength(); i++)
//    {
//        j = (BYTE)S.GetAt(i);
//        str = "12";
//        str.SetAt(0, 65 + j / 26);
//        str.SetAt(1, 65 + j % 26);
//        Result += str;
//    }
//    return Result;
//}

//        CString  DeCrypt(CString S, WORD key)
//{
//    int i, j;
//    CString Result, str;
//    Result.Empty();
//    for (i = 0; i < S.GetLength() / 2; i++)
//    {
//        j = ((BYTE)S.GetAt(2 * i) - 65) * 26;
//        j += ((BYTE)S.GetAt(2 * i + 1) - 65);
//        str = "1";
//        str.SetAt(0, j);
//        Result += str;
//    }
//    S = Result;
//    for (i = 0; i < S.GetLength(); i++)
//    {
//        Result.SetAt(i, (BYTE)S.GetAt(i) ^ (key >> 8));
//        key = ((BYTE)S.GetAt(i) + key)*C1 + C2;
//    }
//    return Result;
//}
//        ————————————————
//        版权声明：本文为CSDN博主「斑图不巫」的原创文章，遵循 CC 4.0 BY-SA 版权协议，转载请附上原文出处链接及本声明。
//        原文链接：https://blog.csdn.net/danjuan123/article/details/52325198
//         /******************加密解密案例*****************/

        private string ComputerVerificationCodeOld(string MachineSerialNo, Int64 AllowDay, Int64 StartDate)
        {
            Int64 CreateKey = 20208888 + (AllowDay * StartDate * StartDate);
            byte[] SerialNo = ASCIIEncoding.ASCII.GetBytes(MachineSerialNo);
            byte[] Result = new byte[SerialNo.Length];

            const int C1 = 6;
            const int C2 = 8;

            int SerialNoSum = 0;
            for (int i = 0; i < SerialNo.Length; i++)
            {
                SerialNoSum += (int)SerialNo[i];
            }

            SerialNoSum = SerialNoSum * SerialNoSum;
            for (int i = 0; i < SerialNo.Length; i++)
            {
                Int64 Tmp = SerialNo[i] ^ (CreateKey >> 8) & 0x7F | 0x20;//异或运算   
                if (Tmp < 33) Tmp = 33;  //限制字符
                if (Tmp > 126) Tmp = 126;

                Result[i] = (byte)Tmp;
                CreateKey = (Result[i] + CreateKey) * C1 + C2 + SerialNoSum;
            }

            string str = System.Text.Encoding.ASCII.GetString(Result);

            return str;
        }
        private string ComputerVerificationCode(string MachineSerialNo, Int64 AllowDay, Int64 StartDate)
        {
            Int64 CreateKey = 20208888 + (AllowDay * StartDate * StartDate);
            byte[] SerialNo = ASCIIEncoding.ASCII.GetBytes(MachineSerialNo);
            byte[] Result = new byte[SerialNo.Length];

            const int C1 = 6;
            const int C2 = 8;

            int SerialNoSum = 0;
            for (int i = 0; i < SerialNo.Length; i++)
            {
                SerialNoSum += (int)SerialNo[i];
            }

            SerialNoSum = SerialNoSum * SerialNoSum;


            byte[] vUseChar = new byte[35];
            for (int i = 0; i < 10; i++)
            {
                vUseChar[i] = (byte)('0' + i);
            }
            for (int i = 'A'; i < 'O'; i++)
            {
                vUseChar[i - 'A' + 10] = (byte)(i);
            }

            for (int i = 'O' + 1; i <= 'Z'; i++)
            {
                vUseChar[i - 'A' + 9] = (byte)(i);
            }

            for (int i = 0; i < SerialNo.Length; i++)
            {
                Int64 Tmp = SerialNo[i] ^ (CreateKey >> 8) & 0x7F | 0x20;//异或运算   
                //if (Tmp < 33) Tmp = 33;  //限制字符
                //if (Tmp > 126) Tmp = 126;
                Tmp = Tmp % 35;

                Result[i] = vUseChar[Tmp];
                CreateKey = (Result[i] + CreateKey) * C1 + C2 + SerialNoSum;
            }

            string str = System.Text.Encoding.ASCII.GetString(Result);

            return str;
        }

        private void OnLoad(object sender, EventArgs e)
        {
            //string MachineSerialNo = MainData.DetectCam.m_sSerNum;//直接使用相机的序列号
            //MachineSerialNoTB.Text = MachineSerialNo;
        }

        //检查授权变化
        private void RefreshRight()
        {
            CanUse = false;
            //string MachineSerialNo = Computer.GetCpuID();
            string MachineSerialNo = "";//MainData.TipACam.m_sSerNum;//直接使用相机的序列号
            MachineSerialNoTB.Text = MachineSerialNo;

            /*********************检测是否授权**********************/
            string TimeStart = RegistryOp.GetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeStart");
            if (TimeStart == null || TimeStart == "")
            {
                Form_Main.Instance().ShowMessage("没有注册使用时间，请与厂家联系！");
                return;
            }

            int Year = Convert.ToInt32(TimeStart.Substring(0, 4));
            int Month = Convert.ToInt32(TimeStart.Substring(4, 2));
            int Day = Convert.ToInt32(TimeStart.Substring(6, 2));

            StartTimeTB.Text = Year.ToString() + "年 " + Month.ToString() + "月 " + Day.ToString() + "日 ";
            int nStartTime = Year * 10000 + Month * 100 + Day;
            DateTime UseStart = new DateTime(Year, Month, Day);
            TimeSpan UseSpan = DateTime.Now - UseStart;

            string[] KeyName = { "Key14", "Key30", "Key60", "Key90", "Key180", "KeyEver" };
            int[] VeriDay = { 14, 30, 60, 90, 180, 36500 };
            AllowDay = -1;
            for (int i = KeyName.Length - 1; i >= 0; i--)
            {
                string KeyReg = RegistryOp.GetRegistryValue("SOFTWARE\\Intel\\Machine", KeyName[i]);
                if (KeyReg == null || KeyReg == "") continue;

                //对照注册码，看是否正确
                string Key = ComputerVerificationCode(MachineSerialNo, VeriDay[i], nStartTime);
                if (Key == KeyReg)
                {
                    AllowDay = VeriDay[i];
                    break;
                }
            }

            if (AllowDay < 0)
            {
                //读取用户自定义
                string UserDay = RegistryOp.GetRegistryValue("SOFTWARE\\Intel\\Machine", "UserDay");
                string UserKey = RegistryOp.GetRegistryValue("SOFTWARE\\Intel\\Machine", "UserKey");
                if (UserDay != null && UserDay != "" && UserKey != null && UserKey != "")
                {
                    int TmpDay = System.Convert.ToInt32(UserDay);
                    //对照注册码，看是否正确
                    string Key = ComputerVerificationCode(MachineSerialNo, TmpDay, nStartTime);
                    if (Key == UserKey)
                    {
                        AllowDay = TmpDay;
                    }
                }
            }

            AllowTimeTB.Text = AllowDay.ToString() + " 天 ";

            //剩余天数
            LeaveDay = AllowDay - UseSpan.Days;
            LeaveTimeTB.Text = LeaveDay.ToString() + " 天 ";

            CanUse = LeaveDay >= 0;//是否可以使用

            string Lock = RegistryOp.GetRegistryValue("SOFTWARE\\Intel\\Machine", "Lock");
            if (Lock != null && Lock != "")
            {
                CanUse = false;
                Locked = true;
                LeaveDay = -1;
                LeaveTimeTB.Text = LeaveDay.ToString() + " 天 ";

                MessageBox.Show("机器被锁定，请与厂家联系！", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                return;
            }
        }
        private void RegisterBT_Click(object sender, EventArgs e)
        {
            int nStartTime = DateTime.Now.Year * 10000 + DateTime.Now.Month * 100 + DateTime.Now.Day;
            string[] KeyName = { "Key14", "Key30", "Key60", "Key90", "Key180", "KeyEver" };
            int[] VeriDay = { 14, 30, 60, 90, 180, 36500 };

            string Lock = RegistryOp.GetRegistryValue("SOFTWARE\\Intel\\Machine", "Lock");
            if (Lock != null && Lock != "")
            {
                if( !(!cbUser.Checked && DayLB.SelectedIndex == KeyName.Length) )
                {
                    CanUse = false;
                    Locked = true;
                    LeaveDay = -1;
                    LeaveTimeTB.Text = LeaveDay.ToString() + " 天 ";

                    MessageBox.Show("机器被锁定，请与厂家联系！", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    return;
                }
            }

            //用户自定义时长
            if (cbUser.Checked)
            {
                //自定义天数
                int RegiDay = (int)(dInUserDay.Value + 0.1);
                string KeyRegi = ComputerVerificationCode(MachineSerialNoTB.Text, RegiDay, nStartTime);
                if (KeyTB.Text == KeyRegi)
                {
                    RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "UserDay", RegiDay.ToString());
                    RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "UserKey", KeyRegi);

                    //修改注册时间
                    string RegTimeStart = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00");
                    RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeStart", RegTimeStart);

                    string TimeRecent2 = RegTimeStart + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00");
                    RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeRecent", TimeRecent2);

                    //”自定义时长“注册成功，清除”选择时长“数据
                    for (int i = KeyName.Length - 1; i >= 0; i--)
                    {
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", KeyName[i],"");
                    }
                    RefreshRight();
                    MessageBox.Show("注册成功！", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                }
                else
                {
                    MessageBox.Show("注册码错误！请联系厂商！", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);                 
                }
                return;
            }
            else
            {
                int KeyIndex = DayLB.SelectedIndex;
                if (KeyIndex == -1)
                {
                    MessageBox.Show("请先选择注册天数!", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    return;
                }

                //永久
                if (KeyIndex < KeyName.Length)
                {
                    string KeyRegi = ComputerVerificationCode(MachineSerialNoTB.Text, VeriDay[KeyIndex], nStartTime);
                    //RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", KeyName[KeyIndex], KeyRegi);
                    if (KeyTB.Text == KeyRegi)
                    {
                        //修改期限
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", KeyName[KeyIndex], KeyTB.Text);

                        //修改注册时间
                        string RegTimeStart = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00");
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeStart", RegTimeStart);

                        string TimeRecent2 = RegTimeStart + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00");
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeRecent", TimeRecent2);

                        //”选择时长“注册成功，清除”自定义时长“数据
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "UserDay", "");
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "UserKey", "");
                        RefreshRight();
                        MessageBox.Show("注册成功！", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    }
                    else
                    {
                        MessageBox.Show("注册码错误！请联系厂商！", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    }

                    return;
                }
                //解锁
                else if (KeyIndex == KeyName.Length)
                {
                    //解锁,需要保证根据不同的日期，解锁的日期也不一样
                    string KeyRegi = ComputerVerificationCode(MachineSerialNoTB.Text, nStartTime, nStartTime);
                    if (KeyTB.Text == KeyRegi)
                    {
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "Lock", "");
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeStart", "");//需要重新注册时间

                        string RegTimeStart = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00");
                        string TimeRecent2 = RegTimeStart + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00");
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeRecent", TimeRecent2);
                        RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeRecent", TimeRecent2);
                        RefreshRight();
                        MessageBox.Show("解锁成功！", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    }
                    else
                    {
                        MessageBox.Show("解锁码错误！请联系厂商！", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    }

                    return;
                }
            }

        }

        //记录最近时间
        public bool RegisterRecentTime()
        {
            TimeSpan UseSpan = DateTime.Now - WriteTime;
            if (UseSpan.TotalMinutes < -5)
            {
                //非法修改时间
                RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "Lock", "Lock");
                CanUse = false;
                return false;
            }
            else if (UseSpan.TotalMinutes < 5)
            {
                //不进行记录
                return true;
            }
            WriteTime = DateTime.Now; 

            string TimeRecent = RegistryOp.GetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeRecent");
            if (TimeRecent == null || TimeRecent == "") TimeRecent = "202001010000";

            int Year = Convert.ToInt32(TimeRecent.Substring(0, 4));
            int Month = Convert.ToInt32(TimeRecent.Substring(4, 2));
            int Day = Convert.ToInt32(TimeRecent.Substring(6, 2));
            int Hour = Convert.ToInt32(TimeRecent.Substring(8, 2));
            int Min = Convert.ToInt32(TimeRecent.Substring(10, 2));
            DateTime Recent = new DateTime(Year, Month, Day, Hour, Min, 0);
            TimeSpan Span = DateTime.Now - Recent;
            if (Span.TotalSeconds < 0)
            {
                //非法修改时间
                RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "Lock", "Lock");
                CanUse = false;
                return false;
            }
            else if (Span.TotalSeconds > 60)//一分钟记录一次
            {
                string TimeRecent2 = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00")
                    + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00");
                RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeRecent", TimeRecent2);

                RefreshRight();
            }

            if (!CanUse)
            {
                RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "TimeStart", "");//需要重新注册时间

                string[] KeyName = { "Key14", "Key30", "Key60", "Key90", "Key180", "KeyEver" };//需要重新注册期限
                for (int i = KeyName.Length - 1; i >= 0; i--)
                {
                    RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", KeyName[i], "");
                }

                RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "UserDay", "");

                RegistryOp.SetRegistryValue("SOFTWARE\\Intel\\Machine", "UserKey", "");
            }
            return true;
        }
        private void OnMouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (MessageBox.Show("机器编号复制到粘贴板", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification)
                != DialogResult.OK)
            {
                return;
            }

            Clipboard.SetDataObject(MachineSerialNoTB.Text);
        }

        private void cbUser_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
