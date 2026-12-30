using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using System.Threading;

namespace AttachMachine
{
    /// <summary>
    /// 相机标定类
    /// </summary>
    public  class  Caltab
    {
        HCalibData CalibDataID = new HCalibData();//标定句柄

        public HCamPar m_CamPar = null;
        public HPose m_Pose = null;

        string m_strPath = null;

        public Caltab(string strPath)
        {
            m_strPath = strPath;
        }

        /// <summary>
        /// 生成标定文件
        /// </summary>
        /// <param name="XNUM">行数</param>
        /// <param name="YNUM">列数</param>
        /// <param name="MarkDist">圆心距</param>
        /// <param name="Descr">文件路径1</param>
        /// <param name="Ps">文件路径2</param>
        public bool GenCaltab(int XNUM, int YNUM,double MarkDist,double diameterRadio, string strFolderPath)
        {
            try
            {
                if (!Directory.Exists(strFolderPath))
                {
                    Directory.CreateDirectory(strFolderPath);
                }
                //生成 descr 标定板描述文件
                string descr = strFolderPath + "\\Caltab_descr.descr";
                string ps = strFolderPath + "\\Caltab_ps.ps";
                HMisc.GenCaltab(XNUM, YNUM, MarkDist, diameterRadio, descr, ps);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="HW"></param>
        /// <param name="HIMAGE"></param>
        /// <param name="name"></param>
        /// <param name="focus"></param>
        /// <param name="xnum"></param>
        /// <param name="ynum"></param>
        /// <param name="CAMMPARM"></param>
        /// <param name="POSECALIB"></param>
        /// <param name="K"></param>
        public bool CALIB_DATA(HWindow HW, List<HImage> HIMAGE, string name, double focus, double xnum, double ynum, out HTuple CamPar, out HTuple POSECALIB, out double EERO)
        {
            HImage IMG = new HImage();
            HImage IMG1 = new HImage();
            HImage IMG2 = new HImage();
            HImage IMG3 = new HImage();
            HTuple CaltabName = name;
            HRegion calpate = new HRegion();
            HTuple RCoord, CCOord;
            HPose Startpose;   //初始外参

            try
            {
                //创建标定句柄
                CalibDataID.CreateCalibData("calibration_object", 1, 1);
                //选第一张图像为 参考图像
                int W = 0, H = 0;
                IMG = new HImage(HIMAGE[0]);
                IMG.GetImageSize(out W, out H);
                //先定义内参的初始值
                //focus:焦距
                //k值：初始为0
                //Sx ： 像素点水平宽度
                //Sy ： 像素点垂直宽度
                //Cx,Cy : 图像中心点位置
                //NumCol、NumRow ：图像长和宽
                HTuple ht_StartCamPar = new HTuple(new double[]{focus,0, xnum, ynum, W/2, H/2, W, H});
                HCamPar StartCamPar = new HCamPar(ht_StartCamPar);
                CalibDataID.SetCalibDataCamParam(0, "area_scan_division", StartCamPar);
                CalibDataID.SetCalibDataCalibObject(0, CaltabName);
                for (int a = 0; a < HIMAGE.Count; a++)
                {
                    IMG.Dispose();
                    calpate = new HRegion();
                    IMG = new HImage(HIMAGE[a]);
                    IMG.DispObj(HW);

                    //图像预处理
                    IMG1 = IMG.ScaleImageMax();
                    IMG2 = IMG1.Emphasize(7, 7, 1);
                    IMG3 = IMG2.MeanImage(5, 5);

                    //找到标定板位置--------------------未开放参数，维护修改--------------------------//
                    //80,表示标定板圆的最大阈值，比圆实际阈值要设置大一些
                    calpate = IMG3.FindCaltab(CaltabName, 3, 80, 10);
                    HW.SetColor("green");
                    HW.SetDraw("margin");
                    calpate.DispObj(HW);
                    //确定标定点坐标和相机外参------------未开放参数，维护修改--------------------------//
                    //130，表示标定板圆点的直径像素，设置时，要比实际的像素直径大一些   //128, 10, 12, 0.5, 15.0, 130.0
                    RCoord = IMG3.FindMarksAndPose(calpate, name, StartCamPar, 148, 10, 12, 0.9, 15.0, 140.0, out CCOord, out Startpose);
                    HW.SetColor("red");

                    HTuple A = HTuple.TupleGenConst(RCoord.Length, 2.5);
                    HW.DispCircle(RCoord, CCOord, A);
                    CalibDataID.SetCalibDataObservPoints(0, 0, a + 1, RCoord, CCOord, "all", Startpose);
                    Thread.Sleep(500);
                }
                //得到 Erro
                EERO = CalibDataID.CalibrateCameras();
                //得到相机内参
                CamPar = CalibDataID.GetCalibData("camera", 0, "params");
                //得到相机外参
                POSECALIB = CalibDataID.GetCalibData("calib_obj_pose", new HTuple(new int[] {0, 1}), new HTuple("pose"));
                //转化
                m_CamPar = new HCamPar(CamPar);
                m_Pose = new HPose(POSECALIB);
                CalibDataID.Dispose();
                calpate.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                EERO = 0;
                CamPar = null;
                POSECALIB = null;
                CalibDataID.Dispose();
                calpate.Dispose();
                return false;
            }
        }

        /// <summary>
        /// 保存相机内参
        /// </summary>
        /// <param name="name">参数名称</param>
        /// <param name="cameraparam">内参</param>
        /// <param name="k"></param>

        public bool Write_CamPar(string strFolderPath)
        {
            try
            {
                //string basePath = Environment.CurrentDirectory + @"\CAMPAR_file\";
                if (!Directory.Exists(strFolderPath))
                {
                    Directory.CreateDirectory(strFolderPath);
                }
                string strPath = strFolderPath + "\\CamPar.dat";
                m_CamPar.WriteCamPar(strPath);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        /// <summary>
        /// 读取标定参数，返回内参
        /// </summary>
        /// <param name="camname">标定参数名称</param>
        /// <returns></returns>
        public bool Read_CamPar(string strFolderPath)
        {
            try
            {
               // string basePath = Environment.CurrentDirectory + @"\CAMPAR_file\";
                if (!Directory.Exists(strFolderPath))
                {
                    m_CamPar = null;
                    return false;
                }
                m_CamPar = new HCamPar();
                string strPath = strFolderPath + "\\CamPar.dat";
                m_CamPar.ReadCamPar(strPath);
                return true;
            }
            catch (Exception ex)
            {
                m_CamPar = null;
                Class_Log_Imformation.Bug_Imformation(strFolderPath + "标定参数——标定参数读取异常", ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 保存手眼标定，write_pose
        /// </summary>
        /// <param name="HPOSE">手眼标定参数</param>
        /// <param name="camname">参数命名</param>
        /// <param name="k">状态值</param>
        public void Write_Pose(string strFolderPath)
        {
            try
            {
                //string basePath = Environment.CurrentDirectory + @"\POSE_file\";
                if (!Directory.Exists(strFolderPath))
                {
                    Directory.CreateDirectory(strFolderPath);
                }
                string strPath = strFolderPath + "\\Pose.dat";
                m_Pose.WritePose(strPath);
    
            }
            catch (Exception ex)
            {
            }
        }
        /// <summary>
        /// 读取手眼标定参数
        /// </summary>
        /// <param name="camname">参数名称</param>
        /// <returns></returns>
        public bool Read_Pose(string strFolderPath)
        {
            try
            {
                //string basePath = Environment.CurrentDirectory + @"\POSE_file\";
                if (!Directory.Exists(strFolderPath))
                {
                    m_Pose = null;
                    return false;
                }
                string strPath = strFolderPath + "\\Pose.dat";
                m_Pose.ReadPose(strPath);
                return true;
            }
            catch (Exception ex)
            {
                m_Pose = null;
                Class_Log_Imformation.Bug_Imformation("手眼标定参数——手眼标定参数读取异常", ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 手眼标定
        /// </summary>
        /// <param name="WX">实际坐标X</param>
        /// <param name="WY">实际坐标Y</param>
        /// <param name="WZ">实际坐标Z</param>
        /// <param name="IR">图像坐标R</param>
        /// <param name="IW">图像坐标C</param>
        /// <param name="camerparam">相机内参</param>
        /// <returns></returns>
        public HPose Vector_to_pose(HTuple WX, HTuple WY, HTuple WZ, HTuple IR, HTuple IC)
        {
            try
            {
                HTuple m_hvError = null;
                HPose POSE = null;
                POSE = HImage.VectorToPose(WX, WY, WZ, IR, IC, m_CamPar, "iterative", "error", out m_hvError);
                return POSE;
            }
            catch (Exception ex)
            {
                Class_Log_Imformation.Bug_Imformation("手眼标定——手眼标定异常", ex.ToString());
                return null;
            }
        }

        /// <summary>
        /// 坐标转换
        /// </summary>
        /// <param name="Camerparam">相机内参</param>
        /// <param name="Pose">手眼标定系数</param>
        /// <param name="R">像素坐标R</param>
        /// <param name="C">像素坐标C</param>
        /// <param name="Scale">维数：默认值【1】</param>
        /// <param name="x">输出物理坐标X</param>
        /// <param name="y">输出物理坐标Y</param>
        public void P_W(HTuple Camerparam, HPose Pose, HTuple R, HTuple C, HTuple Scale, out HTuple x, out HTuple y)
        {
            try
            {
                HOperatorSet.ImagePointsToWorldPlane(Camerparam, Pose, R, C, Scale, out x, out y);
            }
            catch (Exception ex)
            {
                x = -1;
                y = -1;
                Class_Log_Imformation.Bug_Imformation("坐标转换——坐标转换异常", ex.ToString());
            }
        }

    }


    /// <summary>
    /// 软件运行日志工作类
    /// </summary>
    class Class_Log_Imformation
    {

        /// <summary>
        /// 运行日志保存路径
        /// </summary>
        static string path_Root = Environment.CurrentDirectory + @"\Log_Imformation\" + DateTime.Now.ToShortDateString() + @"\";


        /// <summary>
        /// Bug记录方法
        /// </summary>
        /// <param name="bug_Location">出现Bug的位置</param>
        /// <param name="message_EX">Bug的详细信息</param>
        public static void Bug_Imformation(string bug_Location, string message_EX)
        {
            try
            {
                // 出现Bug的时间
                string bug_Time = DateTime.Now.ToLocalTime().ToString();
                // Bug_Imformation文件保存路径
                if (!Directory.Exists(path_Root))
                {
                    Directory.CreateDirectory(path_Root);
                }
                string path_Bug_Imformation = path_Root + "Bug_Imformation.txt";
                //if (!File.Exists(path_Bug_Imformation))
                //{
                //    File.Create(path_Bug_Imformation);
                //}
                // 需要保存的信息
                string string_Imformation = "【" + bug_Time + "】" + bug_Location + "：" + message_EX;
                // 调用信息写入方法
                WriteImforation(path_Bug_Imformation, string_Imformation);

            }
            catch (Exception)
            {

            }
        }


        /// <summary>
        /// 软件操作日志记录方法
        /// </summary>
        /// <param name="log_Location">机构动作处</param>
        /// <param name="message_Move">机构详细动作信息</param>
        public static void Log_Imformation(string log_Location, string message_Move)
        {
            try
            {
                // 出现Log的时间
                string log_Time = DateTime.Now.ToLocalTime().ToString();
                // Log_Imformation文件保存路径
                string path_Log_Imformation = path_Root + "Log_Imformation.txt";
                if (!Directory.Exists(path_Root))
                {
                    Directory.CreateDirectory(path_Root);
                }
                //if (!File.Exists(path_Log_Imformation))
                //{
                //    File.Create(path_Log_Imformation);
                //}
                // 需要保存的信息
                string string_Imformation = "【" + log_Time + "】" + log_Location + "：" + message_Move;
                // 调用信息写入方法
                WriteImforation(path_Log_Imformation, string_Imformation);

            }
            catch (Exception)
            {

            }
        }


        /// <summary>
        /// 关闭软件时保存当日已经生产数量
        /// </summary>
        /// <param name="str_Number"></param>
        public static void Log_Save_ProductNumber(string str_Number)
        {
            try
            {
                // 出现Log的时间
                string log_Time = DateTime.Now.ToLocalTime().ToString();
                // Log_Imformation文件保存路径
                string path_Log_Imformation = path_Root + "Log_ProductNumber.txt";
                if (!Directory.Exists(path_Root))
                {
                    Directory.CreateDirectory(path_Root);
                }
                //if (!File.Exists(path_Log_Imformation))
                //{
                //    File.Create(path_Log_Imformation);
                //}
                // 需要保存的信息
                string string_Imformation = "【" + log_Time + "】" + "软件关闭时今日生产数量" + "：" + str_Number;
                // 信息写入
                FileStream fileStream = new FileStream(path_Log_Imformation, FileMode.Create, FileAccess.Write);
                StreamWriter streamWriter = new StreamWriter(fileStream);
                streamWriter.WriteLine(string_Imformation);
                streamWriter.Flush();
                streamWriter.Close();
                fileStream.Close();

            }
            catch (Exception)
            {

            }
        }


        /// <summary>
        /// 打开软件时读取当日已经生产数量
        /// </summary>
        /// <param name="str_Number"></param>
        public static int Log_Read_ProductNumber()
        {
            try
            {
                // Log_Imformation文件保存路径
                string path_Log_Imformation = path_Root + "Log_ProductNumber.txt";
                if (!Directory.Exists(path_Root))
                {
                    Directory.CreateDirectory(path_Root);
                }
                if (!File.Exists(path_Log_Imformation))
                {
                    File.Create(path_Log_Imformation).Dispose();
                }
                string str_Message = File.ReadAllText(path_Log_Imformation);
                string[] array_String = str_Message.Split('：');
                if (array_String[0].Equals(""))
                {
                    return 0;
                }
                return Convert.ToInt32(array_String[array_String.Length - 1]);
            }
            catch (Exception)
            {
                return 0;
            }
        }


        /// <summary>
        /// 信息写入文件方法
        /// </summary>
        /// <param name="path">写入文件路径</param>
        /// <param name="string_Imforation">写入的信息</param>
        private static void WriteImforation(string path, string string_Imforation)
        {
            try
            {
                FileStream fileStream = new FileStream(path, FileMode.Append, FileAccess.Write);
                StreamWriter streamWriter = new StreamWriter(fileStream);
                streamWriter.WriteLine(string_Imforation);
                streamWriter.Flush();
                streamWriter.Close();
                fileStream.Close();
            }
            catch (Exception)
            {

            }


        }

    }
}
