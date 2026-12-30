using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using MvCamCtrl.NET;
using AttachMachine.HardWare;
using Tool;
using System.Data;
using MotionCardDll.YK;

namespace AttachMachine
{
    public static partial class Machine
    {
        //该类为机器固定参数类：路径声明，参数读取，
        /// <summary>
        /// 读取所有参数文件
        /// 只有主目录不存在时才返回失败，其他错误继续执行
        /// </summary>
        /// <returns>主目录存在则返回true，否则返回false</returns>
        public static bool ReadMachinePara()
        {
            bool isSuccess = true; // 记录整体状态，仅主目录错误会改为false
            try
            {
                // 1. 检查机器参数主目录 - 只有这里不存在才返回失败
                if (!CheckDirectoryExists(MachineParaFolder, "MachineParameter文件夹"))
                {
                    return false; // 主目录不存在，直接返回失败
                }
                // 2. 读取标定参数（三级目录）- 失败不返回，继续执行
                if (!ReadCalibratePara())
                {
                    isSuccess = false; // 记录错误状态但继续执行
                }
                // 3. 读取输入信号参数
                if (!ReadInputPara())
                {
                    isSuccess = false;
                }
                // 4. 读取相机配置参数以及像素比例相关参数
                if (!MainData.ReadCameraParameters())
                {
                    isSuccess = false;
                }
                ////2---------扫码枪固定参数文件路径
                if (!MainData.ReadScanInfroFromDB())
                {
                    Form_Main.Instance().ShowMessage("扫码枪信息 读取失败！");
                    Environment.Exit(0);
                }
                // 6. 读取上次关机的项目名
                if (!ReadLastProductInfo())
                {
                    isSuccess = false;
                }
                return isSuccess;
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage($"参数读取异常: {ex.Message}");
                return false;
            }
        }

        #region 私有方法
        /// <summary>
        /// 检查目录是否存在
        /// </summary>
        private static bool CheckDirectoryExists(string directoryPath, string description)
        {
            if (!Directory.Exists(directoryPath))
            {
                Form_Main.Instance().ShowMessage($"缺少 {description}！\n路径: {directoryPath}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// 检查文件是否存在
        /// </summary>
        private static bool CheckFileExists(string filePath, string description)
        {
            if (!File.Exists(filePath))
            {
                Form_Main.Instance().ShowMessage($"缺少 {description}！\n路径: {filePath}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// 读取标定参数
        /// </summary>
        private static bool ReadCalibratePara()
        {
            if (!CheckDirectoryExists(CalibrateParaFileFolder, "设备标定参数文件夹CalibratePara"))
                return false;

            if (!MainData.ReadMachineParaFromFile(CalibrateParaFileFolder))
            {
                Form_Main.Instance().ShowMessage("CalibratePara 设备标定参数 读取失败！");
                return false;
            }
            return true;
        }

        /// <summary>
        /// 读取输入信号参数
        /// </summary>
        private static bool ReadInputPara()
        {
            if (!CheckFileExists(InputParaFilePath, "Input参数配置文件"))
                return false;

            if (!YKInput.ReadPara(InputParaFilePath))
            {
                Form_Main.Instance().ShowMessage("Input参数读取失败！");
                Form_Main.Instance().UpdateProductLog("Input参数读取失败！");
                Logger.GetInstance().Error("Input参数读取失败");
                return false;
            }
            return true;
        }


        /// <summary>
        /// 读取上次加载产品信息
        /// </summary>
        private static bool ReadLastProductInfo()
        {
            if (!CheckFileExists(LastProductFilePath, "最近一次项目名称文件LastProduct"))
                return false;

            if (!ReadLastProduct())
            {
                Form_Main.Instance().ShowMessage("最近一次项目名称 LastProduct 读取失败！");
                return false;
            }
            return true;
        }
        public static bool ReadLastProduct()
        {
            try
            {
                string strSection1 = "LastProduct";
                CPath.LastProductName = IniOperate.Read_string(strSection1, "LastProductName", Machine.LastProductFilePath);

                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

 







    }
}
