using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace AttachMachine
{

    /// <summary>
    /// 产品路径全局变量
    /// </summary>
    public class CPath
    {
        public static string LastProductName = "";   //上一次加载项目文件名称

        //============Product项目参数（放在ProjectPara文件里面，如轴速度参数，位置参数，相机硬件参数，视觉算法参数）
        public static string ProductName = "";          //项目名称
        public static string ProductFolderPath = "";    //项目ini文件夹 全路径
       




        public static string AxisParaFilePath = "";             //轴公共参数 文件路径
        public static string StationParaFilePath = "";          //工位参数（包含相机参数，运动参数，延时参数，系统参数）
        public static string ProductionDataPath = "";           //生产数据（包含 。。。。。。。。。。。）
        //public static string RobotMovePara = "";                //机器人机械参数
        public static string RoateParaFilePath = "";            //旋转中心保存路径
                                                                //
        public static string TrayParaFolderPath = "";            //SiloTra盘参数温江

        public static string VisionParaFolderPath = "";         //视觉参数保存路径







    }
}
