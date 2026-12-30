using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;
using System.IO;
using System.ComponentModel;
using MyControl;

namespace AttachMachine
{

    public class SiloFeed
    {
        public string MatName { get; set; } = "";                 //料仓名称

        public SiloWorkingPro WorkPro = new SiloWorkingPro();     //工作中的零时参数(不保存)
        //料仓机械参数
        public SiloMovePara MovePar = new SiloMovePara();         //机械参数

        public SiloFeed()
        { }
        public SiloFeed(string Name)
        {
            MatName = Name;
            MovePar.MatName = MatName;
        }
        public bool ReadPara(string strPath)
        {
            try
            {
                MovePar.ReadPara(strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        //检测需要拉取的盘子
        public bool CheckNeedLoadTrayNum()
        {
            for (int i = 0; i < MovePar.SiloNum; i++)
            {
                if (WorkPro.EachLyerStatue[i] == (int)SiloStatueUseControl.SiloStatus.HaveTray)
                {
                    WorkPro.WorkingSiloNum = i;
                    return true;
                }
            }
            return false;
        }

        //检测需要归还的盘子
        public bool CheckNeedBackTrayNum()
        {
            for (int i = 0; i < MovePar.SiloNum; i++)
            {
                if (WorkPro.EachLyerStatue[i] == (int)SiloStatueUseControl.SiloStatus.NoTray)
                {
                    WorkPro.WorkingSiloNum = i;
                    return true;
                }
            }
            return false;
        }

        public void InitialSiolData()
        {
            WorkPro.InitialSiloData();
        }

        
    }


    public class SiloWorkingPro
    {
        //该类包含料仓工作中的状态，以及料盘中的状态(不需要保存)
        public bool bSiloLyserCheckDone { get; set; } = false;                      //料仓检层是否完成

        public int[] EachLyerStatue = new int[8] { 0, 0, 0, 0 , 0, 0, 0, 0 };       //料仓每层状态
        public int WorkingSiloNum { get; set; } = 0;  //当前料仓工作层号

        //public int WrokingMatCount { get; set; } = 0; //当前料仓工作层物料计数
        //public int PhotoNGContNum { get; set; } = 0;  //取料连续拍照NG计数

        /// <summary>
        /// 初始化料仓工作中间(切换新料仓时)
        /// </summary>
        public void  InitialSiloData()
        {
            bSiloLyserCheckDone = false;
            Array.Clear(EachLyerStatue, 0, EachLyerStatue.Length);
            WorkingSiloNum = 0;;
        }


    }
    



    public class SiloMovePara
    {
        //该类包含料仓送料的相关机械参数

        //料仓中每一层的状态
        public enum Enum_LayerStatus : int
        {
            Initial = 0,            //初始化
            Empty = 1,              //检测结果：空
            Working = 2,            //料盘被取走
            WorkDone = 3,           //生产完成
            HaveTray = 4,           //有料盘  
        }

        //代表料盘状态的Color数组
        public static System.Drawing.Color[] vLayerColor = new System.Drawing.Color[]
        {
            System.Drawing.Color.Yellow,    //初始状态                          0
            System.Drawing.Color.Red,       //检测结果：空LayerStatus           1
            System.Drawing.Color.Cyan,      //工作中                            2
            System.Drawing.Color.Green,     //料盘被放回                        3
            System.Drawing.Color.Blue,      //有料盘                            4
        };

        public SiloMovePara()
        {

        }

        public string MatName { get; set; } = "";
        public int SiloNum { get; set; } = 5;
        public double SiloDis { get; set; } = 5.0;
        public double SiloCheckFirstZ { get; set; } = 0;
        public double SiloWaitZ { get; set; } = 0;
        public double SiloFeedOffsetZ { get; set; } = 0;

        public double SiloUpFirstZ { get; set; } = 0;       //上板接料位置
        public double TrayPickUpY { get; set; } = 0;        //取料Y位置
        public double TrayPickWaitUpY { get; set; } = 0;    //取料等待位置
        public double TrayPickWorkUpY { get; set; } = 0;    //料盘工作位

        public double SiloDownFirstZ { get; set; } = 0;       //下板子取料位置
        public double TrayPickDownY { get; set; } = 0;        //取料Y位置
        public double TrayPickWaitDownY { get; set; } = 0;    //取料等待位置
        public double TrayPickWorkDownY { get; set; } = 0;    //料盘工作位

        public bool WritePara(string Path)
        {
            string strPath = Path + "\\" + MatName + ".ini";
            if (File.Exists(strPath) == false)
            {
                File.Create(strPath).Dispose();
            }
            string strSection = "料仓料盘搬运";
            try
            {
                IniOperate.Write(strSection, "SiloNum", SiloNum.ToString(), strPath);
                IniOperate.Write(strSection, "SiloDis", SiloDis.ToString(), strPath);
                IniOperate.Write(strSection, "SiloFirstZ", SiloUpFirstZ.ToString(), strPath);
                IniOperate.Write(strSection, "SiloCheckFirstZ", SiloCheckFirstZ.ToString(), strPath);
                IniOperate.Write(strSection, "SiloWaitZ", SiloWaitZ.ToString(), strPath);
                IniOperate.Write(strSection, "SiloFeedOffsetZ", SiloFeedOffsetZ.ToString(), strPath);

                IniOperate.Write(strSection, "TrayPickY", TrayPickUpY.ToString(), strPath);
                IniOperate.Write(strSection, "TrayPickWaitY", TrayPickWaitUpY.ToString(), strPath);
                IniOperate.Write(strSection, "TrayPickWorkY", TrayPickWorkUpY.ToString(), strPath);

                //下板相关参数
                IniOperate.Write(strSection, "SiloDownFirstZ", SiloDownFirstZ.ToString(), strPath);
                IniOperate.Write(strSection, "TrayPickDownY", TrayPickDownY.ToString(), strPath);
                IniOperate.Write(strSection, "TrayPickWaitDownY", TrayPickWaitDownY.ToString(), strPath);
                IniOperate.Write(strSection, "TrayPickWorkDownY", TrayPickWorkDownY.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string Path)
        {
            string strPath = Path + "\\" + MatName + ".ini";

            string strSection = "料仓料盘搬运";
            try
            {
                SiloNum = IniOperate.Read_int(strSection, "SiloNum", strPath);
                SiloDis = IniOperate.Read_double(strSection, "SiloDis", strPath);
                SiloUpFirstZ = IniOperate.Read_double(strSection, "SiloFirstZ", strPath);
                SiloCheckFirstZ = IniOperate.Read_double(strSection, "SiloCheckFirstZ", strPath);

                SiloWaitZ = IniOperate.Read_double(strSection, "SiloWaitZ", strPath);
                SiloFeedOffsetZ = IniOperate.Read_double(strSection, "SiloFeedOffsetZ", strPath);

                TrayPickUpY = IniOperate.Read_double(strSection, "TrayPickY", strPath);
                TrayPickWaitUpY = IniOperate.Read_double(strSection, "TrayPickWaitY", strPath);
                TrayPickWorkUpY = IniOperate.Read_double(strSection, "TrayPickWorkY", strPath);

                //下板相关参数
                SiloDownFirstZ = IniOperate.Read_double(strSection, "SiloDownFirstZ", strPath);
                TrayPickDownY = IniOperate.Read_double(strSection, "TrayPickDownY", strPath);
                TrayPickWaitDownY = IniOperate.Read_double(strSection, "TrayPickWaitDownY", strPath);
                TrayPickWorkDownY = IniOperate.Read_double(strSection, "TrayPickWorkDownY", strPath);
            }
            catch
            {

            }
            return true;
        }
    }

}
