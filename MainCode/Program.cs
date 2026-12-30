using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;

using Tool;

namespace AttachMachine
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {

                // =========================================
                // 【第一步：必须放在最前面！设置异常捕获模式】
                // =========================================
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

                // =========================================
                // 【第二步：全局异常拦截（唯一生效的）】
                // =========================================
                // UI线程异常拦截
                Application.ThreadException += (s, e) =>
                {
                    // 只要是 EndAccept 异常，直接吃掉
                    if (e.Exception.TargetSite?.Name == "EndAccept")
                        return;

                    // 其他异常走你原来的处理逻辑
                    Application_ThreadException(s, e);
                };
                // 非UI线程/线程池异常拦截（你的错误就是这里抛的）
                AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                {
                    var ex = e.ExceptionObject as Exception;
                    // 只要是 EndAccept 异常，直接吃掉
                    if (ex?.TargetSite?.Name == "EndAccept")
                        return;

                    // 其他异常走你原来的处理逻辑
                    CurrentDomain_UnhandledException(s, e);
                };

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                ////处理未捕获的异常
                //Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                ////处理UI线程的异常
                //Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
                ////处理非UI线程的异常
                //AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

                glExitApp = true;
                Application.Run(new Form_Main());
            }
            catch
            {
                throw;
            }
        }

        //标志位：应用程序是否可以退出
        static bool glExitApp = false;

        //处理非UI线程的异常
        static void CurrentDomain_UnhandledException(object sender ,UnhandledExceptionEventArgs e)
        {
            Write软件运行异常日志("\r\n" + "非UI线程异常");
            Write软件运行异常日志("CurrentDomain_UnhandledException：    具体原因：" + e.ExceptionObject.ToString());
            Write软件运行异常日志("IsTerminationg:" + e.IsTerminating.ToString());
            //获取未处理的异常对象
            Write软件运行异常日志(e.ExceptionObject.ToString());

            while(true)
            {
                if(glExitApp)
                {
                    Write软件运行异常日志("退出软件");
                    return;
                }
                System.Threading.Thread.Sleep(2000);
            }
        }

        //处理UI线程的异常
        static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Write软件运行异常日志("\r\n" + "UI线程异常");   //换行
            Write软件运行异常日志("Application_ThreadException：    具体原因：" + e.Exception.Message);
            //获取已发生的异常
            Write软件运行异常日志(e.Exception.ToString());
        }

        public static void Write软件运行异常日志(string strException)
        {
            //一级文件夹
            string str一级文件夹 = Para_System.strPath_保存日志路径;
            if (Directory.Exists(str一级文件夹) == false)
            {
                Directory.CreateDirectory(str一级文件夹);
            }
            //二级文件夹
            string str二级文件夹 = Para_System.strPath_保存日志路径 + "\\软件运行异常日志";
            if (Directory.Exists(str二级文件夹) == false)
            {
                Directory.CreateDirectory(str二级文件夹);
            }
            string strFilePathDate = str二级文件夹 + "\\" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Day.ToString() + ".ini";
            if (File.Exists(strFilePathDate) == false)
            {
                File.Create(strFilePathDate).Dispose();
            }

            string strLog = DateTime.Now.ToString("HH:mm:ss") + " >> " + strException;
            LogOperate.WriteLog(strFilePathDate, strLog);
        }
    }
}