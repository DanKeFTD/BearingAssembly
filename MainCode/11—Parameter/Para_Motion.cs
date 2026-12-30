using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Diagnostics;
using AttachArithmetic;
using System.Runtime.InteropServices;
using Class_hugo;
using HalconDotNet;
using Tool;
using System.IO;
using VisionTool;
namespace AttachMachine
{
    public static class MotPara
    {
        //Tray盘参数
        //壳子Tray

        public static TrayPara AShellTray = new TrayPara(new string[] { "拍照基准点" }, "外壳Tray");
        //镜头Tray
        public static TrayPara ALensTray = new TrayPara(new string[] { "G2拍照基准点", "G3拍照基准点" }, "镜头Tray");

        //中转ATary
        public static TrayPara TempATray = new TrayPara(new string[] { "A侧上料基准点", "B侧下料基准点" }, "A中转盘Tray");

        //中转BTray
        public static TrayPara TempBTray = new TrayPara(new string[] { "A侧上料基准点", "B侧下料基准点" }, "B中转盘Tray");

        //B成品Tray
        public static TrayPara BProTray = new TrayPara(new string[] { "G3下料基准点", "成品下料拍照基准点" }, "B成品Tray");

        //BNg盘Tray
        public static TrayPara BNgTray = new TrayPara(new string[] { "G3下料点", "成品下料基准点" }, "BNg盘Tray");

        //B底盖Tray
        public static TrayPara BCapTray = new TrayPara(new string[] { "拍照基准点" }, "B底盖Tray");

        public static TrayPara[] TrayParaArry = new TrayPara[] { AShellTray, ALensTray, TempATray, TempBTray, BProTray, BNgTray, BCapTray };

        public static TrayPara[] TrayForSiloArry = new TrayPara[] { AShellTray, ALensTray, BProTray, BCapTray }; //料仓对饮的Tray盘;
        //料仓参数 以及送料参数

        public static SiloFeed BoxTray = new SiloFeed("BoxSilo");      //腔体料仓
        public static SiloFeed LensTray = new SiloFeed("LensSilo");    //镜头料仓
        public static SiloFeed OKProTray = new SiloFeed("OKProSilo");  //成品料仓
        public static SiloFeed CapTray = new SiloFeed("CapSilo");      //底盖料仓

        public static SiloFeed[] SiloParaArry = new SiloFeed[] { BoxTray, LensTray, OKProTray, CapTray};

        /// <summary>
        /// 复位的时候料仓初始化（所有料仓）
        /// </summary>
        public static void HomResetSiloWorkStaute()
        {
            for (int i = 0; i < SiloParaArry.Length; i++)
            {
                SiloParaArry[i].InitialSiolData();
            }
        }


        /// <summary>
        /// 复位的时候Tray盘初始化（所有Tray盘）
        /// </summary>
        public static void HomResetTrayWorkStaute()
        {
            for (int i = 0; i < TrayParaArry.Length; i++)
            {
                TrayParaArry[i].InitialTrayData();
            }
        }


        /// <summary>
        /// 读取所有工位参数（数组方式），任一失败输出日志
        /// </summary>
        public static bool ReadStationPara(string strPath)
        {
            //1、四个料仓机械参数
            for (int i = 0; i < SiloParaArry.Length; i++)
            {
                if (!SiloParaArry[i].ReadPara(CPath.TrayParaFolderPath))
                {
                    LogParaReadFail($"料仓[{SiloParaArry[i].MatName}]参数");
                }
            }

            //2、七个Tray盘参数（基准点 + 料盘行列/间距/状态盘）
            for (int i = 0; i < TrayParaArry.Length; i++)
            {
                if (!TrayParaArry[i].ReadPara(CPath.TrayParaFolderPath))
                {
                    LogParaReadFail($"Tray盘[{TrayParaArry[i].MatName}]参数");
                }
            }

            //3、其它独立参数：名称与读取动作一一对应
            //===== 2026-12-24 修改：针头清洗 / 对针工艺参数也并入项目统一读取入口（打开项目时读一次）=====
            //  放在最后：NeedlePara.ReadPara() 里创建清洗参数对象会 RefreshPos() 取 AStaionPos / BStaionPos 的示教位置，
            //  所以必须排在 A/B 转盘工位位置参数之后读。
            string[] otherNames = new string[]{ "系统参数", "延时参数", "A转盘工位位置参数", "B转盘工位位置参数", "料盘取放料Z参数", "针头清洗/对针工艺参数"};
            Func<bool>[] otherReads = new Func<bool>[]
            {
                () => Para_System.ReadPara(strPath),
                () => Para_DelayTime.ReadPara(strPath),
                () => AStaionPos.ReadPara(strPath),
                () => BStaionPos.ReadPara(strPath),
                () => PickPutParaFile.Read(CPath.TrayParaFolderPath),
                () => NeedlePara.ReadPara(),
            };
            for (int i = 0; i < otherReads.Length; i++)
            {
                if (!otherReads[i]())
                {
                    LogParaReadFail(otherNames[i]);
                }
            }

            //保持原行为：参数文件缺失（首次运行）属正常，不因此阻止项目打开
            return true;
        }

        /// <summary>
        /// 参数读取失败：输出日志并提示
        /// </summary>
        private static void LogParaReadFail(string paraName)
        {
            string msg = $"{paraName}-读取失败！";
            Logger.GetInstance().Error(msg);
            Form_Main.Instance().ShowMessage(msg);
        }




        public static bool WriteRCenterPara(string strPath, C_RotateCenter RotatePara)
        {
            try
            {
                string Path = strPath + "\\"+RotatePara.StationMessage + ".txt";
                if (File.Exists(Path) == false)
                {
                    File.Create(Path).Dispose();
                }

                var TempCenterPara = RotatePara.ToSaveJson(Path, true);
                if (TempCenterPara == null)
                {
                    Form_Main.Instance().ShowMessageFront("旋转中心参数保存失败");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessageFront("旋转中心参数保存失败(catch)" + ex.ToString());
                return false;

            }

        }
        public static bool ReadRCenterParaFromFile(ref C_RotateCenter RCenterPara, string TextName, string strPath)
        {
            try
            {
                string Path = strPath +"\\"+ TextName + ".txt";
                var TempNpointPara = JsonHelper.FromJsonPath<C_RotateCenter>(Path);
                if (TempNpointPara == null)
                {
                    //===== 2026-12-27 修改：日志统一改走 Logger.GetInstance()，旧 UpdateProductLog 调用改为 Logger.GetInstance().Error（旧代码保留在下面注释里）=====
                    //Form_Main.Instance().UpdateProductLog($"{RCenterPara.StationMessage}:旋转中心参数读取失败");
                    Logger.GetInstance().Error($"{RCenterPara.StationMessage}:旋转中心参数读取失败");
                    return false;
                }
                RCenterPara = TempNpointPara;
                return true;
            }
            catch (Exception ex)
            {

                //===== 2026-12-27 修改：日志统一改走 Logger.GetInstance()，旧 UpdateProductLog 调用改为 Logger.GetInstance().Error（旧代码保留在下面注释里）=====
                //Form_Main.Instance().UpdateProductLog("旋转中心参数读取失败cach" + ex.ToString());
                Logger.GetInstance().Error("旋转中心参数读取失败cach" + ex.ToString());
                return false;
            }
        }






    }
}
