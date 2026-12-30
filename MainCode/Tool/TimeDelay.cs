using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using Tool;


namespace AttachMachine
{
    public class TimeDelay
    {
        public string m_Name = "";

        public bool m_bFlag = false;
        double startTime = 0;
        double endTime = 0;

        public TimeDelay()
        {

        }

        public TimeDelay(string strName)
        {
            m_Name = strName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Time"></param>
        /// <returns></returns>
        public int getTimeS(ref double Time)
        {
            Time = (Stopwatch.GetTimestamp() * 1.0 / Stopwatch.Frequency);
            return 0;
        }

        /// <summary>
        /// 获取系统当前时间计数
        /// </summary>
        /// <param name="Time"></param>
        /// <returns></returns>
        public int getTimeMs(ref double Time)
        {
            Time = (Stopwatch.GetTimestamp() * 1.0 / Stopwatch.Frequency) * 1000;
            return 0;
        }

        /// <summary>
        /// 返回当前计数 ：以 us 为计数单位
        /// </summary>
        public static double GetCurrentTimeUsStatic()
        {
            return (Stopwatch.GetTimestamp() * 1.0 / Stopwatch.Frequency) * 1000000;
        }

        /// <summary>
        /// 返回当前计数 ：以 ms 为计数单位
        /// </summary>
        public static double GetCurrentTimeMsStatic()
        {
            double Time = (Stopwatch.GetTimestamp() * 1.0 / Stopwatch.Frequency) * 1000;
            return Time;
        }

        public double GetCurrentTimeMs()
        {
            double Time = (Stopwatch.GetTimestamp() * 1.0 / Stopwatch.Frequency) * 1000;
            return Time;
        }

        /// <summary>
        /// 延时器，单位为“毫秒”
        /// </summary>
        /// <param name="msValue">毫秒</param>
        /// <returns></returns>
        public bool DelayMs(double msValue)
        {
            bool bRst = false;
            if (m_bFlag == false)
            {
                m_bFlag = true;
                getTimeMs(ref startTime);
                //if (m_Name == "定时器test1" || m_Name == "定时器test2" || m_Name == "定时器test3")
                //{
                //    //写个日志看看定时器精度
                //    string filenew = Application.StartupPath + "\\Log\\" + "\\TimerLog.ini";
                //    LogOperate.WriteLog(filenew, DateTime.Now.ToString("HH:mm:ss:fff") + " start  " + m_Name);
                //}
            }
            else if (m_bFlag == true)
            {
                getTimeMs(ref endTime);
                if ((endTime - startTime) >= msValue)
                {
                    //if (m_Name == "定时器test1" || m_Name == "定时器test2" || m_Name == "定时器test3")
                    //{
                    //    //写个日志看看定时器精度
                    //    string filenew = Application.StartupPath + "\\Log\\" + "\\TimerLog.ini";
                    //    LogOperate.WriteLog(filenew, DateTime.Now.ToString("HH:mm:ss:fff")+ "  end  " + m_Name );
                    //}

                    m_bFlag = false;
                    bRst = true;
                }
            }
            return bRst;
        }


        /// <summary>
        /// 延时器，单位为“秒”
        /// </summary>
        /// <param name="msValue">秒</param>
        public bool DelayS(double sValue)
        {
            bool bRst = false;
            if (m_bFlag == false)
            {
                m_bFlag = true;
                getTimeS(ref startTime);
                //if (m_Name == "定时器test1" || m_Name == "定时器test2" || m_Name == "定时器test3")
                //{
                //    //写个日志看看定时器精度
                //    string filenew = Application.StartupPath + "\\Log\\" + "\\TimerLog.ini";
                //    LogOperate.WriteLog(filenew, DateTime.Now.ToString("HH:mm:ss:fff") + " start  " + m_Name);
                //}
            }
            else if (m_bFlag == true)
            {
                getTimeS(ref endTime);
                if ((endTime - startTime) >= sValue)
                {
                    //if (m_Name == "定时器test1" || m_Name == "定时器test2" || m_Name == "定时器test3")
                    //{
                    //    //写个日志看看定时器精度
                    //    string filenew = Application.StartupPath + "\\Log\\" + "\\TimerLog.ini";
                    //    LogOperate.WriteLog(filenew, DateTime.Now.ToString("HH:mm:ss:fff")+ "  end  " + m_Name );
                    //}

                    m_bFlag = false;
                    bRst = true;
                }
            }
            return bRst;
        }




        Stopwatch m_stopwatch = new Stopwatch();
        /// <summary>
        /// 延时器
        /// </summary>
        /// <param name="msValue">毫秒</param>
        /// <returns></returns>
        public bool DelayEx(double msValue)
        {
            bool bRst = false;
            if (m_bFlag == false)
            {
                 m_bFlag = true;
                 m_stopwatch.Restart();
                 //m_stopwatch.Start();
            }
            else if (m_bFlag == true)
            {
                if (m_stopwatch.ElapsedMilliseconds>= msValue)
                {
                    //写个日志看看定时器精度
                    string filenew = Application.StartupPath + "\\Log\\" + "\\TimerLog.ini";
                    LogOperate.WriteLog(filenew, m_Name + "  " + m_stopwatch.ElapsedMilliseconds.ToString());

                    //m_stopwatch.Reset();
                    m_stopwatch.Stop();
                    m_bFlag = false;
                    bRst = true;
                }
            }
            return bRst;
        }

        public void ReSet()
        {
            m_bFlag = false;
        }




        public static void  Delay(int ms)
        {
            DateTime Current = DateTime.Now;
            while( DateTime.Now < Current.AddMilliseconds(ms))
            {
                Application.DoEvents();
            }
            return;
        }

     

    }
}
