using AttachMachine.HardWare;
using HalconDotNet;
using MvCamCtrl.NET;
using System.Threading;
using ViewROI;
using VisionTool;
using MotionCardDll.YK;
using Tool;
using System.Data;
using System.Collections.Generic;
using System;

namespace AttachMachine
{
    public static partial class MainData
    {
        //==================生产数据统计唯一接口================================
        
        public static ProductData ProductOpe = new ProductData();


        //===================旋转中心参数：6 个吸头（2026-11-26 新增）===================
        //StationMessage 同时是参数文件名（CPath.RoateParaFilePath 下 xxx.txt），改名会导致旧参数读不到
        //RemarkString 是界面显示名，与 C_RotateCenter.cs 里各 Config.DisplayName 保持一致
        public static C_RotateCenter LShellRcenter = new C_RotateCenter("LShellR") { RemarkString = "左-外壳夹爪" };  //L2 电爪
        public static C_RotateCenter LG2Rcenter = new C_RotateCenter("LG2R") { RemarkString = "左-G2吸头" };            //Z3 + R3
        public static C_RotateCenter LG3Rcenter = new C_RotateCenter("LG3R") { RemarkString = "左-G3吸头" };            //Z4 + R4
        public static C_RotateCenter RProRcenter = new C_RotateCenter("RProR") { RemarkString = "右-成品夹爪" };        //Z2 电爪
        public static C_RotateCenter RCapRcenter = new C_RotateCenter("RCapR") { RemarkString = "右-底盖吸头" };        //Z3 + R3
        public static C_RotateCenter RG3Rcenter = new C_RotateCenter("RG3R") { RemarkString = "右-G3吸头" };            //Z1 + R1

        /// <summary>旋转中心页面用的 6 个吸头参数（顺序 = 表格行顺序 = 下拉顺序）</summary>
        public static C_RotateCenter[] HeadRotateArry = new C_RotateCenter[6]
        {
            LShellRcenter, LG2Rcenter, LG3Rcenter,
            RProRcenter, RCapRcenter, RG3Rcenter
        };


        //=====================优易控坐标系运动，也就是插补运动：主要用与点胶运动============================
        public static YKGroup YKGroupA3 = new YKGroup(1);
        public static YKGroup YKGroupA6 = new YKGroup(2);
        public static YKGroup YKGroupB6 = new YKGroup(3);
        public static YKGroup[] Group点胶 = new YKGroup[] { YKGroupA3, YKGroupA6, YKGroupB6};





    }

  }
