using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;
using MotionCardDll.YK;
using System.Windows.Controls;
using System.Windows.Forms;
using YKCat2;

namespace AttachMachine
{
    public class AStaionPos
    {
      

        public static A1FeedPos A1Feed = new A1FeedPos();  //A1上料工位上料

        public static A3GluePos A3Glue = new A3GluePos();  //A3涂脂检测工位

        public static A4BallPos A4Ball = new A4BallPos();  //A4装珠子工位

        public static A5LensPos A5Lens = new A5LensPos();  //A5组装镜头

        public static A6GreasePos A6Grease = new A6GreasePos();     //A6组装涂脂工位

        public static AToBMovePos AToBMove = new AToBMovePos();  //A转盘到B转盘搬移工位


        public static double GripLeftWaitZ { get; set; } = 0;             //等待位置Z

        public static double G2TipWaitZ { get; set; } = 0;

        public static double LensTipWaitZ { get; set; } = 0;

        public static double LensTipPutTempZ { get; set; } = 0;


        public static double GripLeftSafeZ { get; set; } = 0;          //左外壳夹爪(LeftCarryZ2)安全高度Z
        public static double G2TipSafeZ { get; set; } = 0;             //左G2吸头(LeftCarryZ3)安全高度Z
        public static double LensTipSafeZ { get; set; } = 0;           //左镜片吸头(LeftCarryZ4)安全高度Z

        public static bool WritePara(string strPath)
        {
            try
            {
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "AStaionPos";
                IniOperate.Write(strSection, "GripLeftWaitZ", GripLeftWaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "G2TipWaitZ", G2TipWaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "LensTipWaitZ", LensTipWaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "LensTipPutTempZ", LensTipPutTempZ.ToString(), strPath);
                //===== 2026-12-18 新增：左搬运三个吸头的 Z 安全高度 =====
                IniOperate.Write(strSection, "GripLeftSafeZ", GripLeftSafeZ.ToString(), strPath);
                IniOperate.Write(strSection, "G2TipSafeZ", G2TipSafeZ.ToString(), strPath);
                IniOperate.Write(strSection, "LensTipSafeZ", LensTipSafeZ.ToString(), strPath);

                A1Feed.WritePara(strPath);
                A3Glue.WritePara(strPath);
                A4Ball.WritePara(strPath);
                A5Lens.WritePara(strPath);
                A6Grease.WritePara(strPath);
                AToBMove.WritePara(strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public static bool ReadPara(string strPath)
        {
            try
            {
                string strSection = "AStaionPos";
                GripLeftWaitZ = IniOperate.Read_double(strSection, "GripLeftWaitZ", strPath);
                G2TipWaitZ = IniOperate.Read_double(strSection, "G2TipWaitZ", strPath);
                LensTipWaitZ = IniOperate.Read_double(strSection, "LensTipWaitZ", strPath);
                LensTipPutTempZ = IniOperate.Read_double(strSection, "LensTipPutTempZ", strPath);
                //===== 2026-12-18 新增：左搬运三个吸头的 Z 安全高度（旧 ini 没有这三个键，读不到返回 0）=====
                GripLeftSafeZ = IniOperate.Read_double(strSection, "GripLeftSafeZ", strPath);
                G2TipSafeZ = IniOperate.Read_double(strSection, "G2TipSafeZ", strPath);
                LensTipSafeZ = IniOperate.Read_double(strSection, "LensTipSafeZ", strPath);

                A1Feed.ReadPara(strPath);
                A3Glue.ReadPara(strPath);
                A4Ball.ReadPara(strPath);
                A5Lens.ReadPara(strPath);
                A6Grease.ReadPara(strPath);
                AToBMove.ReadPara(strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 只写公共参数（GripLeftWaitZ / G2TipWaitZ / LensTipWaitZ / LensTipPutTempZ），不动 A1~A6 各工位参数。
        /// A/B 公共参数窗口（Form_ABCommonPara）保存时用它：避免把别的页面上"改了还没保存"的工位参数一起写进 ini。
        /// </summary>
        public static bool WriteCommonPara(string strPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strPath))
                {
                    return false;
                }
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "AStaionPos";
                bool bOk = IniOperate.WriteEx(strSection, "GripLeftWaitZ", GripLeftWaitZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "G2TipWaitZ", G2TipWaitZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "LensTipWaitZ", LensTipWaitZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "LensTipPutTempZ", LensTipPutTempZ.ToString(), strPath);
                //===== 2026-12-18 新增：左搬运三个吸头的 Z 安全高度（公共参数页保存时一起落盘）=====
                bOk &= IniOperate.WriteEx(strSection, "GripLeftSafeZ", GripLeftSafeZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "G2TipSafeZ", G2TipSafeZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "LensTipSafeZ", LensTipSafeZ.ToString(), strPath);
                return bOk;
            }
            catch
            {
                return false;
            }
        }

    }

    public class A1FeedPos
    {
        public double ShellPutX { get; set; } = 0;            //外壳放料位置X
        public double ShellPutY { get; set; } = 0;            //外壳放料位置Y
        public double ShellPutZ { get; set; } = 0;            //外壳放料位置Z

        public double ShellPutR { get; set; } = 0;            //壳子放料角度

        public double ShellOpenPos { get; set; } = 0;         //夹爪打开位置
        public double ShellClosePos { get; set; } = 0;        //夹爪闭合位置


        public double G2PutX { get; set; } = 0;
        public double G2PutY { get; set; } = 0;
        public double G2PutZ { get; set; } = 0;
        public double G2PutR { get; set; } = 0;
        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "A1FeedPos";
                IniOperate.Write(strSection, "ShellPutX", ShellPutX.ToString(), strPath);
                IniOperate.Write(strSection, "ShellPutY", ShellPutY.ToString(), strPath);
                IniOperate.Write(strSection, "ShellPutZ", ShellPutZ.ToString(), strPath);
                IniOperate.Write(strSection, "ShellPutR", ShellPutR.ToString(), strPath);
                IniOperate.Write(strSection, "ShellOpenPos", ShellOpenPos.ToString(), strPath);
                IniOperate.Write(strSection, "ShellClosePos", ShellClosePos.ToString(), strPath);
                IniOperate.Write(strSection, "G2PutX", G2PutX.ToString(), strPath);
                IniOperate.Write(strSection, "G2PutY", G2PutY.ToString(), strPath);
                IniOperate.Write(strSection, "G2PutZ", G2PutZ.ToString(), strPath);
                IniOperate.Write(strSection, "G2PutR", G2PutR.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "A1FeedPos";
                ShellPutX = IniOperate.Read_double(strSection, "ShellPutX", strPath);
                ShellPutY = IniOperate.Read_double(strSection, "ShellPutY", strPath);
                ShellPutZ = IniOperate.Read_double(strSection, "ShellPutZ", strPath);
                ShellPutR = IniOperate.Read_double(strSection, "ShellPutR", strPath);
                ShellOpenPos = IniOperate.Read_double(strSection, "ShellOpenPos", strPath);
                ShellClosePos = IniOperate.Read_double(strSection, "ShellClosePos", strPath);
                G2PutX = IniOperate.Read_double(strSection, "G2PutX", strPath);
                G2PutY = IniOperate.Read_double(strSection, "G2PutY", strPath);
                G2PutZ = IniOperate.Read_double(strSection, "G2PutZ", strPath);
                G2PutR = IniOperate.Read_double(strSection, "G2PutR", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

    }


    public class A3GluePos
    {
        public double WaitZ { get; set; } = 0;                   //安全/等待高度Z（0 = 最高位，见 HomeA3）

        public double CleanNeedleX { get; set; } = 0;            //针头清洗位置X
        public double CleanNeedleY { get; set; } = 0;            //针头清洗位置Y
        public double CleanNeedleZ { get; set; } = 0;            //针头清洗位置Z（插入擦洗块深度）

        public double CalbNeedleX { get; set; } = 0;             //针头校验（对针）位置X
        public double CalbNeedleY { get; set; } = 0;             //针头校验（对针）位置Y
        public double CalbNeedleZ { get; set; } = 0;             //针头校验（对针）安全高度Z


        public double UpPhotoX { get; set; } = 0;                //涂脂检测拍照位X（AEndCapDispenCam 视场内）
        public double UpPhotoY { get; set; } = 0;                //涂脂检测拍照位Y
        public double UpPhotoZ { get; set; } = 0;                //涂脂检测拍照位Z（对焦高度）


        public List<MeasurePointPara> HighMeasureList = new List<MeasurePointPara>();

        public A3GluePos()
        {
            //===== 2026-12-19 修改：DisLineList 的构造填充已去掉（旧代码保留在下面注释里）=====
//            for (int i = 0; i < 10; i++)
//            {
//                LinePos TempLienPos = new LinePos();
//                DisLineList.Add(TempLienPos);
//            }
            for (int i = 0; i < 10; i++)
            {
                MeasurePointPara TempHightMeasurePos = new MeasurePointPara();
                HighMeasureList.Add(TempHightMeasurePos);
            }
        }
        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "A3GluePos";
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleX", CleanNeedleX.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleY", CleanNeedleY.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleZ", CleanNeedleZ.ToString(), strPath);

                IniOperate.Write(strSection, "CalbNeedleX", CalbNeedleX.ToString(), strPath);
                IniOperate.Write(strSection, "CalbNeedleY", CalbNeedleY.ToString(), strPath);
                IniOperate.Write(strSection, "CalbNeedleZ", CalbNeedleZ.ToString(), strPath);

                IniOperate.Write(strSection, "UpPhotoX", UpPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoY", UpPhotoY.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoZ", UpPhotoZ.ToString(), strPath);

                for (int i = 0; i < HighMeasureList.Count; i++)
                {
                    HighMeasureList[i].WritePara("A3GluePos_HighMeasure" + (i + 1), strPath);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "A3GluePos";
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                CleanNeedleX = IniOperate.Read_double(strSection, "CleanNeedleX", strPath);
                CleanNeedleY = IniOperate.Read_double(strSection, "CleanNeedleY", strPath);
                CleanNeedleZ = IniOperate.Read_double(strSection, "CleanNeedleZ", strPath);
                CalbNeedleX = IniOperate.Read_double(strSection, "CalbNeedleX", strPath);
                CalbNeedleY = IniOperate.Read_double(strSection, "CalbNeedleY", strPath);
                CalbNeedleZ = IniOperate.Read_double(strSection, "CalbNeedleZ", strPath);
                //MeasureX = IniOperate.Read_double(strSection, "MeasureX", strPath);
                //MeasureY = IniOperate.Read_double(strSection, "MeasureY", strPath);
                //MeasureZ = IniOperate.Read_double(strSection, "MeasureZ", strPath);
                UpPhotoX = IniOperate.Read_double(strSection, "UpPhotoX", strPath);
                UpPhotoY = IniOperate.Read_double(strSection, "UpPhotoY", strPath);
                UpPhotoZ = IniOperate.Read_double(strSection, "UpPhotoZ", strPath);

                //===== 2026-12-19 修改：DisLineList 的 ini 读入循环已去掉（旧代码保留在下面注释里）=====
//                for (int i = 0; i < DisLineList.Count; i++)
//                {
//                    DisLineList[i].ReadPara("A3GluePos_Line" + (i + 1), strPath);
//                }
                //===== 2026-12-19 新增：读 10 个测高点参数（旧 ini 没有 HighMeasure 小节时读不到返回默认值 0/false，不影响升级）=====
                for (int i = 0; i < HighMeasureList.Count; i++)
                {
                    HighMeasureList[i].ReadPara("A3GluePos_HighMeasure" + (i + 1), strPath);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

    }


    public class MeasurePointPara
    {

        public bool UseMeasure { get; set; }
        public double MeasureX { get; set; } = 0;             //测量点
        public double MeasureY { get; set; } = 0;
        public double MeasureZ { get; set; } = 0;
        public double BaseMeasureZ { get; set; } = 0;        //测量基准值
        public double MeasureZLimit { get; set; } = 0;       //测测量偏差值

        //===== 2026-12-19 新增：测高点 INI 读写 + "是否示教"判断（写法与 LinePos.WritePara/ReadPara/IsTaught 一致）=====
        /// <summary>
        /// 写本测高点的全部参数（启用、测高 X/Y/Z、基准值、偏差值）。
        /// 与 ReadPara 一一对应：以后加参数两边一起加，避免"界面上改了、重启就丢"。
        /// </summary>
        public bool WritePara(string strSection, string strPath)
        {
            try
            {
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                IniOperate.Write(strSection, "UseMeasure", UseMeasure.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureX", MeasureX.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureY", MeasureY.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureZ", MeasureZ.ToString(), strPath);
                IniOperate.Write(strSection, "BaseMeasureZ", BaseMeasureZ.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureZLimit", MeasureZLimit.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 读本测高点的全部参数。旧 ini 里没有 HighMeasure 小节时，Read_double 返回 0、Read_bool 返回 false，
        /// 等同于"未启用 / 未示教"，不影响旧文件升级。
        /// </summary>
        public bool ReadPara(string strSection, string strPath)
        {
            try
            {
                UseMeasure = IniOperate.Read_bool(strSection, "UseMeasure", strPath);
                MeasureX = IniOperate.Read_double(strSection, "MeasureX", strPath);
                MeasureY = IniOperate.Read_double(strSection, "MeasureY", strPath);
                MeasureZ = IniOperate.Read_double(strSection, "MeasureZ", strPath);
                BaseMeasureZ = IniOperate.Read_double(strSection, "BaseMeasureZ", strPath);
                MeasureZLimit = IniOperate.Read_double(strSection, "MeasureZLimit", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 本测高点是否"填过"：X/Y/Z 全 0 视为没示教（与 LinePos.IsTaught 同一约定）。
        /// 流程里用它做防撞保护，避免空数据把轴开到 0 位。
        /// </summary>
        public bool IsTaught
        {
            get
            {
                return !(Math.Abs(MeasureX) < 1e-6 && Math.Abs(MeasureY) < 1e-6 && Math.Abs(MeasureZ) < 1e-6);
            }
        }
    }

    public class A4BallPos
    {
        public double PickX { get; set; } = 0;            //珠子取料位置X
        public double PickZ { get; set; } = 0;            //珠子取料位置Z
        public double WaitZ { get; set; } = 0;            //珠子取料Z等待位

        public double PutX { get; set; } = 0;               //珠子放料位置X
        public double PutZ { get; set; } = 0;               //珠子放料位置Z

        public double FeedPhotoAvoidX { get; set; } = 0;    //拍照避让位置

        public double CheckPhotoX { get; set; } = 0;        //珠子组装检测位置X

        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "A4BallPos";
                IniOperate.Write(strSection, "PickX", PickX.ToString(), strPath);
                IniOperate.Write(strSection, "PickZ", PickZ.ToString(), strPath);
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "PutX", PutX.ToString(), strPath);
                IniOperate.Write(strSection, "PutZ", PutZ.ToString(), strPath);
                IniOperate.Write(strSection, "FeedPhotoAvoidX", FeedPhotoAvoidX.ToString(), strPath);
                IniOperate.Write(strSection, "CheckPhotoX", CheckPhotoX.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "A4BallPos";
                PickX = IniOperate.Read_double(strSection, "PickX", strPath);
                PickZ = IniOperate.Read_double(strSection, "PickZ", strPath);
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                PutX = IniOperate.Read_double(strSection, "PutX", strPath);
                PutZ = IniOperate.Read_double(strSection, "PutZ", strPath);
                FeedPhotoAvoidX = IniOperate.Read_double(strSection, "FeedPhotoAvoidX", strPath);
                CheckPhotoX = IniOperate.Read_double(strSection, "CheckPhotoX", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

    }

    public class A5LensPos
    {

        public double PickX { get; set; } = 0;            //G2取料位置X
        public double PickWaitY { get; set; } = 0;       //G2取料等待位置Y
        public double PickY { get; set; } = 0;            //G2取料位置Y
        public double PickZ { get; set; } = 0;            //G2取料位置Z

        public double WaitZ { get; set; } = 0;            //G2取料等待位置Z


        public double DownPhotoX { get; set; } = 0;       //下方拍照位置
        public double DownPhotoY { get; set; } = 0;            
        public double DownPhotoZ { get; set; } = 0;

        public double UpPhotoX { get; set; } = 0;        //上方拍照位置
        public double UpPhotoY { get; set; } = 0;
        public double UpPhotoZ { get; set; } = 0;


        public double PutOffsetX { get; set; } = 0;            //放料补偿
        public double PutOffsetY { get; set; } = 0;            //放料补偿

        public double PutZ { get; set; } = 0;            //放料位置Z

        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "A5LensPos";
                IniOperate.Write(strSection, "PickX", PickX.ToString(), strPath);
                IniOperate.Write(strSection, "PickWaitY", PickWaitY.ToString(), strPath);
                IniOperate.Write(strSection, "PickY", PickY.ToString(), strPath);
                IniOperate.Write(strSection, "PickZ", PickZ.ToString(), strPath);
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "DownPhotoX", DownPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "DownPhotoY", DownPhotoY.ToString(), strPath);
                IniOperate.Write(strSection, "DownPhotoZ", DownPhotoZ.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoX", UpPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoY", UpPhotoY.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoZ", UpPhotoZ.ToString(), strPath);
                IniOperate.Write(strSection, "PutOffsetX", PutOffsetX.ToString(), strPath);
                IniOperate.Write(strSection, "PutOffsetY", PutOffsetY.ToString(), strPath);
                IniOperate.Write(strSection, "PutZ", PutZ.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "A5LensPos";
                PickX = IniOperate.Read_double(strSection, "PickX", strPath);
                PickWaitY = IniOperate.Read_double(strSection, "PickWaitY", strPath);
                PickY = IniOperate.Read_double(strSection, "PickY", strPath);
                PickZ = IniOperate.Read_double(strSection, "PickZ", strPath);
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                DownPhotoX = IniOperate.Read_double(strSection, "DownPhotoX", strPath);
                DownPhotoY = IniOperate.Read_double(strSection, "DownPhotoY", strPath);
                DownPhotoZ = IniOperate.Read_double(strSection, "DownPhotoZ", strPath);
                UpPhotoX = IniOperate.Read_double(strSection, "UpPhotoX", strPath);
                UpPhotoY = IniOperate.Read_double(strSection, "UpPhotoY", strPath);
                UpPhotoZ = IniOperate.Read_double(strSection, "UpPhotoZ", strPath);
                PutOffsetX = IniOperate.Read_double(strSection, "PutOffsetX", strPath);
                PutOffsetY = IniOperate.Read_double(strSection, "PutOffsetY", strPath);
                PutZ = IniOperate.Read_double(strSection, "PutZ", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }


    }

    public class A6GreasePos
    {

 
        public double WaitZ { get; set; } = 0;         
        public double CalbNeedleX { get; set; } = 0;            //针头校验位置X
        public double CalbNeedleY { get; set; } = 0;           
        public double CalbNeedleZ { get; set; } = 0;          


        public double CleanNeedleX { get; set; } = 0;           //针头清洗位置
        public double CleanNeedleY { get; set; } = 0;
        public double CleanNeedleZ { get; set; } = 0;

        public double MeasureX { get; set; } = 0;                 //测高位置
        public double MeasureY { get; set; } = 0;
        public double MeasureZ { get; set; } = 0;

        public double UpPhotoX { get; set; } = 0;                //上方拍照位置
        //public double UpPhotoY { get; set; } = 0;
        public double UpPhotoZ { get; set; } = 0;

        public double DispenseZ { get; set; } = 0;               //点胶参数

        //===== 2026-12-19 新增：参考 A3GluePos 补 10 个测高点参数（A6GreasePos 原先没有，页面上用列表配置）=====
        public List<MeasurePointPara> HighMeasureList = new List<MeasurePointPara>();

        public A6GreasePos()
        {
            //===== 2026-12-19 修改：DisLineList 的构造填充已去掉（旧代码保留在下面注释里）=====
//            for (int i = 0; i < 10; i++)
//            {
//                LinePos TempLienPos = new LinePos();
//                DisLineList.Add(TempLienPos);
//            }
            //===== 2026-12-19 新增：预留 10 个测高点（写法同 A3GluePos）=====
            for (int i = 0; i < 10; i++)
            {
                MeasurePointPara TempHightMeasurePos = new MeasurePointPara();
                HighMeasureList.Add(TempHightMeasurePos);
            }
        }

        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "A6GreasePos";
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "CalbNeedleX", CalbNeedleX.ToString(), strPath);
                IniOperate.Write(strSection, "CalbNeedleY", CalbNeedleY.ToString(), strPath);
                IniOperate.Write(strSection, "CalbNeedleZ", CalbNeedleZ.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleX", CleanNeedleX.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleY", CleanNeedleY.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleZ", CleanNeedleZ.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureX", MeasureX.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureY", MeasureY.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureZ", MeasureZ.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoX", UpPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoZ", UpPhotoZ.ToString(), strPath);
                IniOperate.Write(strSection, "DispenseZ", DispenseZ.ToString(), strPath);
                //===== 2026-12-19 修改：DisLineList 的 ini 写出循环已去掉（旧代码保留在下面注释里）=====
//                for (int i = 0; i < DisLineList.Count; i++)
//                {
//                    DisLineList[i].WritePara("A6GreasePos_Line" + (i + 1), strPath);
//                }
                //===== 2026-12-19 新增：10 个测高点参数落盘（每点一个小节 A6GreasePos_HighMeasure1..10，写法同 A3GluePos）=====
                for (int i = 0; i < HighMeasureList.Count; i++)
                {
                    HighMeasureList[i].WritePara("A6GreasePos_HighMeasure" + (i + 1), strPath);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "A6GreasePos";
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                CalbNeedleX = IniOperate.Read_double(strSection, "CalbNeedleX", strPath);
                CalbNeedleY = IniOperate.Read_double(strSection, "CalbNeedleY", strPath);
                CalbNeedleZ = IniOperate.Read_double(strSection, "CalbNeedleZ", strPath);
                CleanNeedleX = IniOperate.Read_double(strSection, "CleanNeedleX", strPath);
                CleanNeedleY = IniOperate.Read_double(strSection, "CleanNeedleY", strPath);
                CleanNeedleZ = IniOperate.Read_double(strSection, "CleanNeedleZ", strPath);
                MeasureX = IniOperate.Read_double(strSection, "MeasureX", strPath);
                MeasureY = IniOperate.Read_double(strSection, "MeasureY", strPath);
                MeasureZ = IniOperate.Read_double(strSection, "MeasureZ", strPath);
                UpPhotoX = IniOperate.Read_double(strSection, "UpPhotoX", strPath);
                UpPhotoZ = IniOperate.Read_double(strSection, "UpPhotoZ", strPath);
                DispenseZ = IniOperate.Read_double(strSection, "DispenseZ", strPath);
                //===== 2026-12-19 修改：DisLineList 的 ini 读入循环已去掉（旧代码保留在下面注释里）=====
//                for (int i = 0; i < DisLineList.Count; i++)
//                {
//                    DisLineList[i].ReadPara("A6GreasePos_Line" + (i + 1), strPath);
//                }
                //===== 2026-12-19 新增：读 10 个测高点参数（旧 ini 没有 HighMeasure 小节时读不到返回默认值 0/false）=====
                for (int i = 0; i < HighMeasureList.Count; i++)
                {
                    HighMeasureList[i].ReadPara("A6GreasePos_HighMeasure" + (i + 1), strPath);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }


    }

    public class AToBMovePos
    {
     
        public double PickX { get; set; } = 0;            //取料位置X
        public double PickY{ get; set; } = 0;           
        public double PickR{ get; set; } = 0;           

        public double GripOpenPos { get; set; } = 0;      //电夹爪张开位
        public double GripClosePos { get; set; } = 0;     //电夹爪闭合位

        public double PutX { get; set; } = 0;            //放料位置
        public double PutY { get; set; } = 0;
        public double PutR  { get; set; } = 0;

        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "AToBMovePos";
                IniOperate.Write(strSection, "PickX", PickX.ToString(), strPath);
                IniOperate.Write(strSection, "PickY", PickY.ToString(), strPath);
                IniOperate.Write(strSection, "PickR", PickR.ToString(), strPath);
                IniOperate.Write(strSection, "GripOpenPos", GripOpenPos.ToString(), strPath);
                IniOperate.Write(strSection, "GripClosePos", GripClosePos.ToString(), strPath);
                IniOperate.Write(strSection, "PutX", PutX.ToString(), strPath);
                IniOperate.Write(strSection, "PutY", PutY.ToString(), strPath);
                IniOperate.Write(strSection, "PutR", PutR.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "AToBMovePos";
                PickX = IniOperate.Read_double(strSection, "PickX", strPath);
                PickY = IniOperate.Read_double(strSection, "PickY", strPath);
                PickR = IniOperate.Read_double(strSection, "PickR", strPath);
                GripOpenPos = IniOperate.Read_double(strSection, "GripOpenPos", strPath);
                GripClosePos = IniOperate.Read_double(strSection, "GripClosePos", strPath);
                PutX = IniOperate.Read_double(strSection, "PutX", strPath);
                PutY = IniOperate.Read_double(strSection, "PutY", strPath);
                PutR = IniOperate.Read_double(strSection, "PutR", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

    }





    public class BStaionPos
    {
 

        public static B1FeedPos B1Feed = new B1FeedPos();  //B1上料工位上料

        public static B2FilpPos B2Filp = new B2FilpPos();  //B2翻转工位


        public static B4BallPos B4Ball = new B4BallPos();              //B4装珠子工位

        public static B5AssemblyPos B5Assembly = new B5AssemblyPos();  //B5组装底盖


        public static B6GreasePos B6Grease = new B6GreasePos();        //B6组装涂胶工位

        public static B8FilpPos B8Filp = new B8FilpPos();        //B7旋转工位



        public static double GripWaitZ { get; set; } = 0;              //等待位置Z

        public static double LensTipWaitZ { get; set; } = 0;

        public static double CapTipWaitZ { get; set; } = 0;

        public static double LensTipPutTempZ { get; set; } = 0;

        public static double CurTime { get; set; } = 10;               //固化工站-固化时间

        //===== 2026-12-18 新增：右搬运三个吸头 Z 轴的「安全高度」 =====
        //  MainProcess.CanRightCarryAutoRun 用它判断右搬运机构能不能自动运行：
        //  三个吸头 Z 都要高于各自的安全高度才放行。现场在「A/B 转盘公共参数」页示教/修改，存 BStaionPos 小节。
        public static double GripSafeZ { get; set; } = 0;              //右成品夹爪(RightCarryZ2)安全高度Z
        public static double LensTipSafeZ { get; set; } = 0;           //右镜片吸头(RightCarryZ1)安全高度Z
        public static double CapTipSafeZ { get; set; } = 0;            //右底盖吸头(RightCarryZ3)安全高度Z

        public static bool WritePara(string strPath)
        {
            try
            {
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "BStaionPos";
                IniOperate.Write(strSection, "GripWaitZ", GripWaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "LensTipWaitZ", LensTipWaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "CapTipWaitZ", CapTipWaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "LensTipPutTempZ", LensTipPutTempZ.ToString(), strPath);
                IniOperate.Write(strSection, "CurTime", CurTime.ToString(), strPath);
                //===== 2026-12-18 新增：右搬运三个吸头的 Z 安全高度 =====
                IniOperate.Write(strSection, "GripSafeZ", GripSafeZ.ToString(), strPath);
                IniOperate.Write(strSection, "LensTipSafeZ", LensTipSafeZ.ToString(), strPath);
                IniOperate.Write(strSection, "CapTipSafeZ", CapTipSafeZ.ToString(), strPath);

                B1Feed.WritePara(strPath);
                B2Filp.WritePara(strPath);
                B4Ball.WritePara(strPath);
                B5Assembly.WritePara(strPath);
                B6Grease.WritePara(strPath);
                B8Filp.WritePara(strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public static bool ReadPara(string strPath)
        {
            try
            {
                string strSection = "BStaionPos";
                GripWaitZ = IniOperate.Read_double(strSection, "GripWaitZ", strPath);
                LensTipWaitZ = IniOperate.Read_double(strSection, "LensTipWaitZ", strPath);
                CapTipWaitZ = IniOperate.Read_double(strSection, "CapTipWaitZ", strPath);
                LensTipPutTempZ = IniOperate.Read_double(strSection, "LensTipPutTempZ", strPath);
                CurTime = IniOperate.Read_double(strSection, "CurTime", strPath);
                //===== 2026-12-18 新增：右搬运三个吸头的 Z 安全高度（旧 ini 没有这三个键，读不到返回 0）=====
                GripSafeZ = IniOperate.Read_double(strSection, "GripSafeZ", strPath);
                LensTipSafeZ = IniOperate.Read_double(strSection, "LensTipSafeZ", strPath);
                CapTipSafeZ = IniOperate.Read_double(strSection, "CapTipSafeZ", strPath);

                B1Feed.ReadPara(strPath);
                B2Filp.ReadPara(strPath);
                B4Ball.ReadPara(strPath);
                B5Assembly.ReadPara(strPath);
                B6Grease.ReadPara(strPath);
                B8Filp.ReadPara(strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 只写公共参数（GripWaitZ / LensTipWaitZ / CapTipWaitZ / LensTipPutTempZ / CurTime），不动 B1~B8 各工位参数。
        /// A/B 公共参数窗口（Form_ABCommonPara）保存时用它：避免把别的页面上"改了还没保存"的工位参数一起写进 ini。
        /// </summary>
        public static bool WriteCommonPara(string strPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strPath))
                {
                    return false;
                }
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "BStaionPos";
                bool bOk = IniOperate.WriteEx(strSection, "GripWaitZ", GripWaitZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "LensTipWaitZ", LensTipWaitZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "CapTipWaitZ", CapTipWaitZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "LensTipPutTempZ", LensTipPutTempZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "CurTime", CurTime.ToString(), strPath);
                //===== 2026-12-18 新增：右搬运三个吸头的 Z 安全高度（公共参数页保存时一起落盘）=====
                bOk &= IniOperate.WriteEx(strSection, "GripSafeZ", GripSafeZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "LensTipSafeZ", LensTipSafeZ.ToString(), strPath);
                bOk &= IniOperate.WriteEx(strSection, "CapTipSafeZ", CapTipSafeZ.ToString(), strPath);
                return bOk;
            }
            catch
            {
                return false;
            }
        }

    }


    public class B1FeedPos
    {

        public double OKProPickX { get; set; } = 0;        //成品取料位置
        public double OKProPickY { get; set; } = 0;        
        public double OKProPickZ { get; set; } = 0;       
        public double OKProPickR { get; set; } = 0;      


        public double CapPutX { get; set; } = 0;            //底盖放料位置X
        public double CapPutY { get; set; } = 0;            //底盖放料位置Y
        public double CapPutZ { get; set; } = 0;            //底盖放料位置Z
        public double CapPutR { get; set; } = 0;            //底盖放料角度R

        public double GripOpenPos { get; set; } = 0;        //夹爪打开位置
        public double GripClosePos { get; set; } = 0;       //夹爪闭合位置


        public double G2PutX { get; set; } = 0;
        public double G2PutY { get; set; } = 0;
        public double G2PutZ { get; set; } = 0;
        public double G2PutR { get; set; } = 0;
        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "B1FeedPos";
                IniOperate.Write(strSection, "OKProPickX", OKProPickX.ToString(), strPath);
                IniOperate.Write(strSection, "OKProPickY", OKProPickY.ToString(), strPath);
                IniOperate.Write(strSection, "OKProPickZ", OKProPickZ.ToString(), strPath);
                IniOperate.Write(strSection, "OKProPickR", OKProPickR.ToString(), strPath);
                IniOperate.Write(strSection, "CapPutX", CapPutX.ToString(), strPath);
                IniOperate.Write(strSection, "CapPutY", CapPutY.ToString(), strPath);
                IniOperate.Write(strSection, "CapPutZ", CapPutZ.ToString(), strPath);
                IniOperate.Write(strSection, "CapPutR", CapPutR.ToString(), strPath);
                IniOperate.Write(strSection, "GripOpenPos", GripOpenPos.ToString(), strPath);
                IniOperate.Write(strSection, "GripClosePos", GripClosePos.ToString(), strPath);
                IniOperate.Write(strSection, "G2PutX", G2PutX.ToString(), strPath);
                IniOperate.Write(strSection, "G2PutY", G2PutY.ToString(), strPath);
                IniOperate.Write(strSection, "G2PutZ", G2PutZ.ToString(), strPath);
                IniOperate.Write(strSection, "G2PutR", G2PutR.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "B1FeedPos";
                OKProPickX = IniOperate.Read_double(strSection, "OKProPickX", strPath);
                OKProPickY = IniOperate.Read_double(strSection, "OKProPickY", strPath);
                OKProPickZ = IniOperate.Read_double(strSection, "OKProPickZ", strPath);
                OKProPickR = IniOperate.Read_double(strSection, "OKProPickR", strPath);
                CapPutX = IniOperate.Read_double(strSection, "CapPutX", strPath);
                CapPutY = IniOperate.Read_double(strSection, "CapPutY", strPath);
                CapPutZ = IniOperate.Read_double(strSection, "CapPutZ", strPath);
                CapPutR = IniOperate.Read_double(strSection, "CapPutR", strPath);
                GripOpenPos = IniOperate.Read_double(strSection, "GripOpenPos", strPath);
                GripClosePos = IniOperate.Read_double(strSection, "GripClosePos", strPath);
                G2PutX = IniOperate.Read_double(strSection, "G2PutX", strPath);
                G2PutY = IniOperate.Read_double(strSection, "G2PutY", strPath);
                G2PutZ = IniOperate.Read_double(strSection, "G2PutZ", strPath);
                G2PutR = IniOperate.Read_double(strSection, "G2PutR", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

    }
    public class B2FilpPos
    {

        public double WaitZ { get; set; } = 0;      //待料Z
        public double GetMatZ { get; set; } = 0;    //接料Z
        public double PutZ { get; set; } = 0;       //放料Z


        public double CylDelay { get; set; } = 1.5;   //气缸动作延时
        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "B2FilpPos";
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "GetMatZ", GetMatZ.ToString(), strPath);
                IniOperate.Write(strSection, "PutZ", PutZ.ToString(), strPath);
                IniOperate.Write(strSection, "CylDelay", CylDelay.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "B2FilpPos";
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                GetMatZ = IniOperate.Read_double(strSection, "GetMatZ", strPath);
                PutZ = IniOperate.Read_double(strSection, "PutZ", strPath);
                CylDelay = IniOperate.Read_double(strSection, "CylDelay", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }



    }

    public class B4BallPos
    {

        public double PickX { get; set; } = 0;            //珠子取料位置X
        public double PickZ { get; set; } = 0;            //珠子取料位置Z
        public double WaitZ { get; set; } = 0;            //珠子取料Z等待位

        public double PutX { get; set; } = 0;            //珠子放料位置X
        public double PutZ { get; set; } = 0;            //珠子放料位置Z

        public double FeedPhotoAvoidX { get; set; } = 0;  //拍照避让位置

        public double CheckPhotoX { get; set; } = 0;      //珠子组装检测位置X
        public double CheckPhotoZ { get; set; } = 0;      //珠子组装检测位置Z


        public double GuidPhotoX { get; set; } = 0;        //引导拍照位置X
        public double GuidPhotoZ { get; set; } = 0;        //引导拍照位置
        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "B4BallPos";
                IniOperate.Write(strSection, "PickX", PickX.ToString(), strPath);
                IniOperate.Write(strSection, "PickZ", PickZ.ToString(), strPath);
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "PutX", PutX.ToString(), strPath);
                IniOperate.Write(strSection, "PutZ", PutZ.ToString(), strPath);
                IniOperate.Write(strSection, "FeedPhotoAvoidX", FeedPhotoAvoidX.ToString(), strPath);
                IniOperate.Write(strSection, "CheckPhotoX", CheckPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "CheckPhotoZ", CheckPhotoZ.ToString(), strPath);
                IniOperate.Write(strSection, "GuidPhotoX", GuidPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "GuidPhotoZ", GuidPhotoZ.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "B4BallPos";
                PickX = IniOperate.Read_double(strSection, "PickX", strPath);
                PickZ = IniOperate.Read_double(strSection, "PickZ", strPath);
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                PutX = IniOperate.Read_double(strSection, "PutX", strPath);
                PutZ = IniOperate.Read_double(strSection, "PutZ", strPath);
                FeedPhotoAvoidX = IniOperate.Read_double(strSection, "FeedPhotoAvoidX", strPath);
                CheckPhotoX = IniOperate.Read_double(strSection, "CheckPhotoX", strPath);
                CheckPhotoZ = IniOperate.Read_double(strSection, "CheckPhotoZ", strPath);
                GuidPhotoX = IniOperate.Read_double(strSection, "GuidPhotoX", strPath);
                GuidPhotoZ = IniOperate.Read_double(strSection, "GuidPhotoZ", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }



    }
    public class B5AssemblyPos
    {

        public double WaitZ { get; set; } = 0;               //等待位置

        public double CapPickX { get; set; } = 0;            //底盖取料位置
        public double CapPickY { get; set; } = 0;            
        public double CapPickR { get; set; } = 0;            
        public double CapPickZ { get; set; } = 0;


        public double DownPhotoX { get; set; } = 0;           //下方拍照位置
        public double DownPhotoY { get; set; } = 0;          
        public double DownPhotoR { get; set; } = 0;          
        public double DownPhotoZ { get; set; } = 0;


        public double UpPhotoX { get; set; } = 0;            //上方拍照位置
        public double UpPhotoY { get; set; } = 0;
        public double UpPhotoZ { get; set; } = 0;


        public double PutOffsetX { get; set; } = 0;                 //放料位置
        public double PutOffsetY { get; set; } = 0;  
        public double PutZ { get; set; } = 0;  
        public double PutOffsetR { get; set; } = 0;


        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "B5AssemblyPos";
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "CapPickX", CapPickX.ToString(), strPath);
                IniOperate.Write(strSection, "CapPickY", CapPickY.ToString(), strPath);
                IniOperate.Write(strSection, "CapPickR", CapPickR.ToString(), strPath);
                IniOperate.Write(strSection, "CapPickZ", CapPickZ.ToString(), strPath);
                IniOperate.Write(strSection, "DownPhotoX", DownPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "DownPhotoY", DownPhotoY.ToString(), strPath);
                IniOperate.Write(strSection, "DownPhotoR", DownPhotoR.ToString(), strPath);
                IniOperate.Write(strSection, "DownPhotoZ", DownPhotoZ.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoX", UpPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoY", UpPhotoY.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoZ", UpPhotoZ.ToString(), strPath);
                IniOperate.Write(strSection, "PutOffsetX", PutOffsetX.ToString(), strPath);
                IniOperate.Write(strSection, "PutOffsetY", PutOffsetY.ToString(), strPath);
                IniOperate.Write(strSection, "PutZ", PutZ.ToString(), strPath);
                IniOperate.Write(strSection, "PutOffsetR", PutOffsetR.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "B5AssemblyPos";
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                CapPickX = IniOperate.Read_double(strSection, "CapPickX", strPath);
                CapPickY = IniOperate.Read_double(strSection, "CapPickY", strPath);
                CapPickR = IniOperate.Read_double(strSection, "CapPickR", strPath);
                CapPickZ = IniOperate.Read_double(strSection, "CapPickZ", strPath);
                DownPhotoX = IniOperate.Read_double(strSection, "DownPhotoX", strPath);
                DownPhotoY = IniOperate.Read_double(strSection, "DownPhotoY", strPath);
                DownPhotoR = IniOperate.Read_double(strSection, "DownPhotoR", strPath);
                DownPhotoZ = IniOperate.Read_double(strSection, "DownPhotoZ", strPath);
                UpPhotoX = IniOperate.Read_double(strSection, "UpPhotoX", strPath);
                UpPhotoY = IniOperate.Read_double(strSection, "UpPhotoY", strPath);
                UpPhotoZ = IniOperate.Read_double(strSection, "UpPhotoZ", strPath);
                PutOffsetX = IniOperate.Read_double(strSection, "PutOffsetX", strPath);
                PutOffsetY = IniOperate.Read_double(strSection, "PutOffsetY", strPath);
                PutZ = IniOperate.Read_double(strSection, "PutZ", strPath);
                PutOffsetR = IniOperate.Read_double(strSection, "PutOffsetR", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }


    }


    public class B6GreasePos
    {


        public double WaitZ { get; set; } = 0;
        public double CalbNeedleX { get; set; } = 0;            //针头校验位置X
        public double CalbNeedleY { get; set; } = 0;
        public double CalbNeedleZ { get; set; } = 0;


        public double CleanNeedleX { get; set; } = 0;           //针头清洗位置
        public double CleanNeedleY { get; set; } = 0;
        public double CleanNeedleZ { get; set; } = 0;

        public double MeasureX { get; set; } = 0;                 //测高位置
        public double MeasureY { get; set; } = 0;
        public double MeasureZ { get; set; } = 0;

        public double UpPhotoX { get; set; } = 0;                 //上方拍照位置
        public double UpPhotoZ { get; set; } = 0;

        public double DispenseZ { get; set; } = 0;                //点胶参数


        //===== 2026-12-19 新增：参考 A3GluePos 补 10 个测高点参数（B6GreasePos 原先没有，页面上用列表配置）=====
        public List<MeasurePointPara> HighMeasureList = new List<MeasurePointPara>();

        public B6GreasePos()
        {
            //===== 2026-12-19 修改：DisLineList 的构造填充已去掉（旧代码保留在下面注释里）=====
//            for (int i = 0; i < 10; i++)
//            {
//                LinePos TempLienPos = new LinePos();
//                DisLineList.Add(TempLienPos);
//            }
            //===== 2026-12-19 新增：预留 10 个测高点（写法同 A3GluePos）=====
            for (int i = 0; i < 10; i++)
            {
                MeasurePointPara TempHightMeasurePos = new MeasurePointPara();
                HighMeasureList.Add(TempHightMeasurePos);
            }
        }
        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "B6GreasePos";
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "CalbNeedleX", CalbNeedleX.ToString(), strPath);
                IniOperate.Write(strSection, "CalbNeedleY", CalbNeedleY.ToString(), strPath);
                IniOperate.Write(strSection, "CalbNeedleZ", CalbNeedleZ.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleX", CleanNeedleX.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleY", CleanNeedleY.ToString(), strPath);
                IniOperate.Write(strSection, "CleanNeedleZ", CleanNeedleZ.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureX", MeasureX.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureY", MeasureY.ToString(), strPath);
                IniOperate.Write(strSection, "MeasureZ", MeasureZ.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoX", UpPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "UpPhotoZ", UpPhotoZ.ToString(), strPath);
                IniOperate.Write(strSection, "DispenseZ", DispenseZ.ToString(), strPath);
                //===== 2026-12-19 修改：DisLineList 的 ini 写出循环已去掉（旧代码保留在下面注释里）=====
//                for (int i = 0; i < DisLineList.Count; i++)
//                {
//                    DisLineList[i].WritePara("B6GreasePos_Line" + (i + 1), strPath);
//                }
                //===== 2026-12-19 新增：10 个测高点参数落盘（每点一个小节 B6GreasePos_HighMeasure1..10，写法同 A3GluePos）=====
                for (int i = 0; i < HighMeasureList.Count; i++)
                {
                    HighMeasureList[i].WritePara("B6GreasePos_HighMeasure" + (i + 1), strPath);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "B6GreasePos";
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                CalbNeedleX = IniOperate.Read_double(strSection, "CalbNeedleX", strPath);
                CalbNeedleY = IniOperate.Read_double(strSection, "CalbNeedleY", strPath);
                CalbNeedleZ = IniOperate.Read_double(strSection, "CalbNeedleZ", strPath);
                CleanNeedleX = IniOperate.Read_double(strSection, "CleanNeedleX", strPath);
                CleanNeedleY = IniOperate.Read_double(strSection, "CleanNeedleY", strPath);
                CleanNeedleZ = IniOperate.Read_double(strSection, "CleanNeedleZ", strPath);
                MeasureX = IniOperate.Read_double(strSection, "MeasureX", strPath);
                MeasureY = IniOperate.Read_double(strSection, "MeasureY", strPath);
                MeasureZ = IniOperate.Read_double(strSection, "MeasureZ", strPath);
                UpPhotoX = IniOperate.Read_double(strSection, "UpPhotoX", strPath);
                UpPhotoZ = IniOperate.Read_double(strSection, "UpPhotoZ", strPath);
                DispenseZ = IniOperate.Read_double(strSection, "DispenseZ", strPath);
                //===== 2026-12-19 修改：DisLineList 的 ini 读入循环已去掉（旧代码保留在下面注释里）=====
//                for (int i = 0; i < DisLineList.Count; i++)
//                {
//                    DisLineList[i].ReadPara("B6GreasePos_Line" + (i + 1), strPath);
//                }
                //===== 2026-12-19 新增：读 10 个测高点参数（旧 ini 没有 HighMeasure 小节时读不到返回默认值 0/false）=====
                for (int i = 0; i < HighMeasureList.Count; i++)
                {
                    HighMeasureList[i].ReadPara("B6GreasePos_HighMeasure" + (i + 1), strPath);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
    }

    public class B8FilpPos
    {


        public double WaitZ { get; set; } = 0;

        public double PickX { get; set; } = 0;            //夹取物料的位置
        public double PickY { get; set; } = 0;
        public double PickZ { get; set; } = 0;

        public double GripPickR { get; set; } = 0;        //电夹爪取料R
        public double GripOpenPos { get; set; } = 0;      //电抓打开位置
        public double GripClosePos { get; set; } = 0;     //电抓闭合位置

        public double GripPutR { get; set; } = 0;        //电夹爪放料R(旋转)
        public double PutX { get; set; } = 0;            //旋转后的放料位置
        public double PutY { get; set; } = 0;
        public double PutZ { get; set; } = 0;
        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = "B8FilpPos";
                IniOperate.Write(strSection, "WaitZ", WaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "PickX", PickX.ToString(), strPath);
                IniOperate.Write(strSection, "PickY", PickY.ToString(), strPath);
                IniOperate.Write(strSection, "PickZ", PickZ.ToString(), strPath);
                IniOperate.Write(strSection, "GripPickR", GripPickR.ToString(), strPath);
                IniOperate.Write(strSection, "GripOpenPos", GripOpenPos.ToString(), strPath);
                IniOperate.Write(strSection, "GripClosePos", GripClosePos.ToString(), strPath);
                IniOperate.Write(strSection, "GripPutR", GripPutR.ToString(), strPath);
                IniOperate.Write(strSection, "PutX", PutX.ToString(), strPath);
                IniOperate.Write(strSection, "PutY", PutY.ToString(), strPath);
                IniOperate.Write(strSection, "PutZ", PutZ.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2;
                string strSection = "B8FilpPos";
                WaitZ = IniOperate.Read_double(strSection, "WaitZ", strPath);
                PickX = IniOperate.Read_double(strSection, "PickX", strPath);
                PickY = IniOperate.Read_double(strSection, "PickY", strPath);
                PickZ = IniOperate.Read_double(strSection, "PickZ", strPath);
                GripPickR = IniOperate.Read_double(strSection, "GripPickR", strPath);
                GripOpenPos = IniOperate.Read_double(strSection, "GripOpenPos", strPath);
                GripClosePos = IniOperate.Read_double(strSection, "GripClosePos", strPath);
                GripPutR = IniOperate.Read_double(strSection, "GripPutR", strPath);
                PutX = IniOperate.Read_double(strSection, "PutX", strPath);
                PutY = IniOperate.Read_double(strSection, "PutY", strPath);
                PutZ = IniOperate.Read_double(strSection, "PutZ", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }


    }

}
