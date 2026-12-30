using AttachMachine;
using AttachMachine.HardWare;
using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionTool
{
    //===== 2026-11-26 新增：旋转执行器抽象 =====
    //本机的"旋转"有两类来源，写法却不一样：
    //  ① 真正的 R 轴（LeftCarryR3/R4、RightCarryR1/R3）→ YKAxis，有 MoveAbsPosBaseAuto / GetCurrentPos
    //  ② 大寰电爪的旋转功能（LeftCarryGripperR 等 YKGripperRot）→ **不是 YKAxis**，
    //     没有 GetCurrentPos()，当前位置读 Refresh 后的 AngleDeg（0.1°/字）
    //原来的接口里 AxisR 写成 YKAxis，导致电爪旋转根本套不进去（AShellUpConfig 里只能瞎填一支 Z 轴）。
    //这里统一成 IRotator，标定线程和界面只认这个接口，不再出现 if(是电爪) 的分支。
    public interface IRotator
    {
        /// <summary>显示名（轴名 / 电爪名）</summary>
        string Name { get; }

        /// <summary>当前角度或位置（电爪单位是度）</summary>
        double CurrentPos { get; }

        /// <summary>正常停止（综合到位信号）</summary>
        bool NormalStop { get; }

        /// <summary>处于停止状态</summary>
        bool IsStop { get; }

        /// <summary>在目标位置</summary>
        bool InTargetPos { get; }

        /// <summary>绝对运动到指定位置（电爪单位是度）</summary>
        bool MoveAbs(double pos);

        /// <summary>相对运动（电爪没有相对字，内部换算成"当前角度+增量"走绝对）</summary>
        bool MoveRel(double delta);

        /// <summary>停止</summary>
        bool StopMove();
    }

    /// <summary>R 轴版旋转器（YKAxis）</summary>
    public sealed class AxisRotator : IRotator
    {
        private readonly YKAxis _axis;
        public AxisRotator(YKAxis axis) { _axis = axis; }

        public string Name { get { return _axis == null ? "" : _axis.m_strName; } }
        public double CurrentPos { get { return _axis == null ? 0 : _axis.GetCurrentPos(); } }
        public bool NormalStop { get { return _axis != null && _axis.m_bNormalStop; } }
        public bool IsStop { get { return _axis != null && _axis.m_bStop; } }
        public bool InTargetPos { get { return _axis != null && _axis.m_bInTarPos; } }
        public bool MoveAbs(double pos) { return _axis != null && _axis.MoveAbsPosBaseAuto(pos); }
        public bool MoveRel(double delta) { return _axis != null && _axis.MoveRelPosBaseAuto(delta); }
        public bool StopMove() { return _axis != null && _axis.StopMove(); }
    }

    /// <summary>电爪旋转版旋转器（YKGripperRot，单位 deg）</summary>
    public sealed class GripperRotator : IRotator
    {
        private readonly YKGripperRot _grip;
        public GripperRotator(YKGripperRot grip) { _grip = grip; }

        public string Name { get { return _grip == null ? "" : _grip.m_strName; } }
        public double CurrentPos { get { return _grip == null ? 0 : _grip.AngleDeg; } }
        public bool NormalStop { get { return _grip != null && _grip.m_bNormalStop; } }
        public bool IsStop { get { return _grip != null && _grip.m_bStop; } }
        //电爪没有单独的"在目标位置"信号，到位就是 m_bNormalStop
        public bool InTargetPos { get { return _grip != null && _grip.m_bNormalStop; } }
        public bool MoveAbs(double pos) { return _grip != null && _grip.MoveAbsPosBaseAuto(pos); }
        public bool MoveRel(double delta) { return _grip != null && _grip.MoveAbsPosBaseAuto(CurrentPos + delta); }
        public bool StopMove() { return _grip != null && _grip.StopMove(); }
    }

    /// <summary>
    /// 一个吸头做旋转中心所需的全部依赖（轴 / 相机 / 参数 / 旋转器）
    /// ===== 2026-11-26 修改：补 Para、DisplayName，并把 AxisR:YKAxis 换成 IRotator Rotor =====
    /// 【修改前原文】IRotateeConfig 只有 AxisX/AxisY/AxisZ/AxisR(YKAxis)/Camera，既表达不了
    ///   「电爪旋转不是轴」，也没法让界面拿到参数对象和显示名（只能靠索引硬编码）。
    /// </summary>
    public interface IRotateeConfig
    {
        /// <summary>唯一键（同时是参数文件名，如 LShellR.txt）</summary>
        string StationName { get; }
        /// <summary>界面显示名（下拉 + 表格第2列）</summary>
        string DisplayName { get; }
        YKAxis AxisX { get; }
        YKAxis AxisY { get; }
        YKAxis AxisZ { get; }
        /// <summary>旋转执行器（R 轴或电爪旋转）</summary>
        IRotator Rotor { get; }
        CameraHK Camera { get; }
        C_RotateCenter Para { get; }

        //===== 2026-11-26 新增：真空吸头才有，电爪吸头返回 null（界面据此禁用真空按钮）=====
        /// <summary>吸真空输出</summary>
        YKOutput VacuumOn { get; }
        /// <summary>破真空输出</summary>
        YKOutput VacuumOff { get; }
        /// <summary>真空检知输入</summary>
        YKInput VacuumCheck { get; }
        /// <summary>是否真空吸头（false = 电爪夹取）</summary>
        bool IsVacuumHead { get; }
    }

    //===== 2026-11-26 新增：6 个吸头的配置 =====
    //映射依据（均来自现有流程代码，不是猜的）：
    //  左侧  MainProcess.AutoRun.3.LoadMat.GetHeadZ / GetHeadR：
    //        外壳(Shell) = Z2 + LeftCarryGripperR(电爪)   /  G2 = Z3 + LeftCarryR3  /  G3 = Z4 + LeftCarryR4
    //  右侧  MainProcess.AutoRun.4.UnloadMat：
    //        成品(OK Pro) = Z2 + RightCarryGripperR(电爪) /  底盖(Cap) = Z3 + RightCarryR3  /  G3 = Z1 + RightCarryR1
    //  相机  左侧标定看 ATrayDonwnCam，右侧看 BTrayDownCam（下相机往上看吸头）
    //以后新增/更换吸头只改这里（+ MainData.Object.cs 里补一个参数对象），界面不用动。

    /// <summary>左-外壳夹爪（电爪夹取）</summary>
    public sealed class LeftShellRotateConfig : IRotateeConfig
    {
        public string StationName { get { return "LShellR"; } }
        public string DisplayName { get { return "左-外壳夹爪"; } }
        public YKAxis AxisX { get { return MainData.LeftCarryX; } }
        public YKAxis AxisY { get { return MainData.LeftCarryY; } }
        public YKAxis AxisZ { get { return MainData.LeftCarryZ2; } }
        public IRotator Rotor { get { return new GripperRotator(MainData.LeftCarryGripperR); } }
        public CameraHK Camera { get { return MainData.ATrayDonwnCam; } }
        public C_RotateCenter Para { get { return MainData.LShellRcenter; } }
        public YKOutput VacuumOn { get { return null; } }          //电爪夹取，无真空
        public YKOutput VacuumOff { get { return null; } }
        public YKInput VacuumCheck { get { return null; } }
        public bool IsVacuumHead { get { return false; } }
    }

    /// <summary>左-G2 吸头（R 轴 R3）</summary>
    public sealed class LeftG2RotateConfig : IRotateeConfig
    {
        public string StationName { get { return "LG2R"; } }
        public string DisplayName { get { return "左-G2吸头"; } }
        public YKAxis AxisX { get { return MainData.LeftCarryX; } }
        public YKAxis AxisY { get { return MainData.LeftCarryY; } }
        public YKAxis AxisZ { get { return MainData.LeftCarryZ3; } }
        public IRotator Rotor { get { return new AxisRotator(MainData.LeftCarryR3); } }
        public CameraHK Camera { get { return MainData.ATrayDonwnCam; } }
        public C_RotateCenter Para { get { return MainData.LG2Rcenter; } }
        public YKOutput VacuumOn { get { return MainData.Output_左搬运R3吸真空; } }
        public YKOutput VacuumOff { get { return MainData.Output_左搬运R3破真空; } }
        public YKInput VacuumCheck { get { return MainData.Input_左搬运R3真空检知; } }
        public bool IsVacuumHead { get { return true; } }
    }

    /// <summary>左-G3 镜头吸头（R 轴 R4）</summary>
    public sealed class LeftG3RotateConfig : IRotateeConfig
    {
        public string StationName { get { return "LG3R"; } }
        public string DisplayName { get { return "左-G3吸头"; } }
        public YKAxis AxisX { get { return MainData.LeftCarryX; } }
        public YKAxis AxisY { get { return MainData.LeftCarryY; } }
        public YKAxis AxisZ { get { return MainData.LeftCarryZ4; } }
        public IRotator Rotor { get { return new AxisRotator(MainData.LeftCarryR4); } }
        public CameraHK Camera { get { return MainData.ATrayDonwnCam; } }
        public C_RotateCenter Para { get { return MainData.LG3Rcenter; } }
        public YKOutput VacuumOn { get { return MainData.Output_左搬运R4吸真空; } }
        public YKOutput VacuumOff { get { return MainData.Output_左搬运R4破真空; } }
        public YKInput VacuumCheck { get { return MainData.Input_左搬运R4真空检知; } }
        public bool IsVacuumHead { get { return true; } }
    }

    /// <summary>右-成品夹爪（电爪夹取）</summary>
    public sealed class RightProRotateConfig : IRotateeConfig
    {
        public string StationName { get { return "RProR"; } }
        public string DisplayName { get { return "右-成品夹爪"; } }
        public YKAxis AxisX { get { return MainData.RightCarryX; } }
        public YKAxis AxisY { get { return MainData.RightCarryY; } }
        public YKAxis AxisZ { get { return MainData.RightCarryZ2; } }
        public IRotator Rotor { get { return new GripperRotator(MainData.RightCarryGripperR); } }
        public CameraHK Camera { get { return MainData.BTrayDownCam; } }
        public C_RotateCenter Para { get { return MainData.RProRcenter; } }
        public YKOutput VacuumOn { get { return null; } }          //电爪夹取，无真空
        public YKOutput VacuumOff { get { return null; } }
        public YKInput VacuumCheck { get { return null; } }
        public bool IsVacuumHead { get { return false; } }
    }

    /// <summary>右-底盖吸头（R 轴 R3）</summary>
    public sealed class RightCapRotateConfig : IRotateeConfig
    {
        public string StationName { get { return "RCapR"; } }
        public string DisplayName { get { return "右-底盖吸头"; } }
        public YKAxis AxisX { get { return MainData.RightCarryX; } }
        public YKAxis AxisY { get { return MainData.RightCarryY; } }
        public YKAxis AxisZ { get { return MainData.RightCarryZ3; } }
        public IRotator Rotor { get { return new AxisRotator(MainData.RightCarryR3); } }
        public CameraHK Camera { get { return MainData.BTrayDownCam; } }
        public C_RotateCenter Para { get { return MainData.RCapRcenter; } }
        public YKOutput VacuumOn { get { return MainData.Output_右搬运R3吸真空; } }
        public YKOutput VacuumOff { get { return MainData.Output_右搬运R3破真空; } }
        public YKInput VacuumCheck { get { return MainData.Input_右搬运R3真空检知; } }
        public bool IsVacuumHead { get { return true; } }
    }

    /// <summary>右-G3 镜头吸头（R 轴 R1）</summary>
    public sealed class RightG3RotateConfig : IRotateeConfig
    {
        public string StationName { get { return "RG3R"; } }
        public string DisplayName { get { return "右-G3吸头"; } }
        public YKAxis AxisX { get { return MainData.RightCarryX; } }
        public YKAxis AxisY { get { return MainData.RightCarryY; } }
        public YKAxis AxisZ { get { return MainData.RightCarryZ1; } }
        public IRotator Rotor { get { return new AxisRotator(MainData.RightCarryR1); } }
        public CameraHK Camera { get { return MainData.BTrayDownCam; } }
        public C_RotateCenter Para { get { return MainData.RG3Rcenter; } }
        public YKOutput VacuumOn { get { return MainData.Output_右搬运R1吸真空; } }
        public YKOutput VacuumOff { get { return MainData.Output_右搬运R1破真空; } }
        public YKInput VacuumCheck { get { return MainData.Input_右搬运R1真空检知; } }
        public bool IsVacuumHead { get { return true; } }
    }

    //===== 2026-11-26 新增：配置提供器（与 NpointConfigProvider 同思路）=====
    public interface IRotateConfigProvider
    {
        /// <summary>吸头数量（= 表格行数 = 下拉项数）</summary>
        int Count { get; }
        IRotateeConfig GetConfig(int index);
        IRotateeConfig[] GetAll();
    }

    public class RotateConfigProvider : IRotateConfigProvider
    {
        //注册顺序 = 界面表格行顺序 = 下拉顺序（左3 + 右3）
        private readonly IRotateeConfig[] _configs = new IRotateeConfig[]
        {
            new LeftShellRotateConfig(),
            new LeftG2RotateConfig(),
            new LeftG3RotateConfig(),
            new RightProRotateConfig(),
            new RightCapRotateConfig(),
            new RightG3RotateConfig(),
        };

        public int Count { get { return _configs.Length; } }

        public IRotateeConfig GetConfig(int index)
        {
            if (index < 0 || index >= _configs.Length) return null;
            return _configs[index];
        }

        public IRotateeConfig[] GetAll() { return _configs; }
    }

    //===== 2026-11-26 修改：旧配置类作废（保留原文备查）=====
    //作废原因：①本机没有"镜头夹爪/芯片吸头/成品夹爪"，是 6 支吸头（左3/右3）；
    //          ②AxisR => LeftCarryZ1 是错的：Z1 是右搬运 G3 吸头的升降轴，左搬运 Z1 也不带旋转；
    //            本机夹爪旋转是电爪 YKGripperRot，AxisR:YKAxis 这个抽象本身不成立（已改 IRotator）；
    //          ③只有这一个配置类，无法表达"每个吸头一套轴/相机/参数"。
    //public interface IRotateeConfig
    //{
    //    YKAxis AxisX { get; }
    //    YKAxis AxisY { get; }
    //    YKAxis AxisZ { get; }
    //    YKAxis AxisR { get; }
    //    CameraHK Camera { get; }
    //}
    //public class AShellUpConfig : IRotateeConfig
    //{
    //    public YKAxis AxisX => MainData.LeftCarryX;
    //    public YKAxis AxisY => MainData.LeftCarryY;
    //    public YKAxis AxisZ => MainData.LeftCarryZ2;
    //    public YKAxis AxisR => MainData.LeftCarryZ1;
    //    public CameraHK Camera => MainData.ATrayUpCam;
    //}

    public  class C_RotateCenter
    {
        public C_RotateCenter(string StationStr)
        {
            StationMessage = StationStr;
        }
        public string StationMessage { get; set; } = "";

        /// <summary>界面显示名（下拉/表格第2列，2026-11-26 新增）</summary>
        public string RemarkString { get; set; } = "";

        public string SavePath { get; set; } = "";

        /// <summary>
        /// 拍照位置
        /// </summary>
        public double RPhototX { get; set; } = 0;
        public double RPhototY { get; set; } = 0;
        public double RPhototZ { get; set; } = 0;
        /// <summary>
        /// 吸头中心
        /// </summary>
        public double RCenterX { get; set; } = 0;
        public double RCenterY { get; set; } = 0;

        /// <summary>
        /// 旋转中心
        /// </summary>
        public double RRotateCenterX { get; set; } = 0;
        public double RRotateCenterY { get; set; } = 0;


        public double RPickDX { get; set; } = 0;
        public double RPickDY { get; set; } = 0;
        public double RPickDR { get; set; } = 0;

        /// <summary>
        /// 吸头放料补偿
        /// </summary>
        public double RPutDX { get; set; } = 0;
        public double RPutDY { get; set; } = 0;
        public double RPutkDR { get; set; } = 0;
         
    }

 
}
