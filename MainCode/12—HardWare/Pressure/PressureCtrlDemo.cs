using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AttachMachine.HardWare;

namespace AttachMachine
{
    class PressureCtrlDemo
    {
        //定义压力传感器串口对象
        public static PressureSensor PressureCtrl = new PressureSensor();

        public string SerialName = "COM2";

        public void PressureCtrlDomeFunction()
        {
            bool ret = false;//控制器返回数据正确性标志位
            string buf = " ";//控制器返回数据（字符串格式）
           //第一步根据串口号打开串口
            if (PressureCtrl.OpenDevice(SerialName) == 0)
            {
                MessageBox.Show("串口打开成功！", "Message", MessageBoxButtons.OKCancel);
            }
            else
            {
                MessageBox.Show("串口打开异常！", "Message", MessageBoxButtons.OKCancel);
            }
            //第二步进行连接是否成功校验（即进行握手）
            PressureCtrl.ShakeHandle();//向控制器发送握手请求命令
            System.Threading.Thread.Sleep(300);//等待控制器返回数据
            ret = PressureCtrl.Read_ShakeHandle(ref buf);//读取控制器返回的数据ret=true表示握手成功，buf为读取出的数据
            if (ret)
            {
                MessageBox.Show("握手成功！", "Message", MessageBoxButtons.OKCancel);
            }
            else
            {
                MessageBox.Show("握手失败！", "Message", MessageBoxButtons.OKCancel);
            }
           //第三步进行压力数据读取
            double Vale = 0.0;
            PressureCtrl.ReadValeOnceSend();//向控制器发送读取压力测量值命令
            System.Threading.Thread.Sleep(300);//等待控制器返回数据
            ret = PressureCtrl.ReadReceiveValeOnce(ref Vale, ref buf);//读取控制器返回的数据ret=true表示读取成功，Vale为读取出的压力大小（单位N），buf为读取出的数据
            if (ret)
            {
                MessageBox.Show("压力值：" + Vale.ToString("0.000") + "N" + "\n" + "压力值：" + (Vale / 9.6 * 1000).ToString("0.000") + "g", 
                    "Message", MessageBoxButtons.OKCancel);
            }
            else
            {
                MessageBox.Show("测量失败！", "Message", MessageBoxButtons.OKCancel);
            }
           //第四步关闭串口
            PressureCtrl.CloseDevice();
        }
    }
}
