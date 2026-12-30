using AttachMachine.HardWare;
using MotionCardDll.YK;
using System;
using System.Collections.Generic;

namespace AttachMachine
{

    // 1. 工位配置核心接口（封装所有工位相关参数）
    public interface IWorkstationConfig
    {
        // 原Form中需要赋值的参数
        CameraHK Cam { get; }
        TrayPara _TrayPara { get; }
        YKAxis AxisX { get; }
        YKAxis AxisY { get; }
        YKAxis AxisZ { get; }
    }
    // 2. 工位配置提供器接口（封装「索引→配置」的获取逻辑）
    public interface IWorkstationConfigProvider
    {
        IWorkstationConfig GetConfig(int workstationIndex);
    }

    //// A1TrayPara（对应case 0）
    public class AShellTrayPara : IWorkstationConfig
    {
        public CameraHK Cam => MainData.ATrayUpCam;
        public TrayPara _TrayPara => MotPara.AShellTray; 
        public YKAxis AxisX => MainData.LeftCarryX;
        public YKAxis AxisY => MainData.LeftCarryY;
        public YKAxis AxisZ => MainData.LeftCarryZ1;
    }

    public class ALensTrayPara : IWorkstationConfig
    {
        public CameraHK Cam => MainData.ATrayUpCam;
        public TrayPara _TrayPara => MotPara.ALensTray;
        public YKAxis AxisX => MainData.LeftCarryX;
        public YKAxis AxisY => MainData.LeftCarryY;
        public YKAxis AxisZ => MainData.LeftCarryZ1;
    }

    public class TempATrayPara : IWorkstationConfig
    {
        public CameraHK Cam=>null;
        public TrayPara _TrayPara => MotPara.TempATray;
        public YKAxis AxisX => MainData.LeftCarryX;
        public YKAxis AxisY => MainData.LeftCarryY;
        public YKAxis AxisZ => MainData.LeftCarryZ4;
    }

    public class TempBTrayPara : IWorkstationConfig
    {
        public CameraHK Cam => null;
        public TrayPara _TrayPara => MotPara.TempBTray;
        public YKAxis AxisX => MainData.LeftCarryX;
        public YKAxis AxisY => MainData.LeftCarryY;
        public YKAxis AxisZ => MainData.LeftCarryZ4;
    }
    public class BProTray : IWorkstationConfig
    {
        public CameraHK Cam => MainData.BTrayUpCam;
        public TrayPara _TrayPara => MotPara.BProTray;
        public YKAxis AxisX => MainData.RightCarryX;
        public YKAxis AxisY => MainData.RightCarryY;
        public YKAxis AxisZ => MainData.RightCarryZ4;
    }

    public class BNgTray : IWorkstationConfig
    {
        public CameraHK Cam => MainData.BTrayUpCam;
        public TrayPara _TrayPara => MotPara.BNgTray;
        public YKAxis AxisX => MainData.RightCarryX;
        public YKAxis AxisY => MainData.RightCarryY;
        public YKAxis AxisZ => MainData.RightCarryZ4;
    }
    public class BCapTray : IWorkstationConfig
    {
        public CameraHK Cam => MainData.BTrayUpCam;
        public TrayPara _TrayPara => MotPara.BCapTray;
        public YKAxis AxisX => MainData.RightCarryX;
        public YKAxis AxisY => MainData.RightCarryY;
        public YKAxis AxisZ => MainData.RightCarryZ4;
    }

    public class DefaultWorkstationConfigProvider : IWorkstationConfigProvider
    {
        // 注册「工位索引→配置类型」的映射（核心：新增工位只需修改此处）
        private readonly Dictionary<int, Type> _configMap = new Dictionary<int, Type>
    {
        {0, typeof(AShellTrayPara)},
        {1, typeof(ALensTrayPara) },
        {2, typeof(TempATrayPara)},
        {3, typeof(TempBTrayPara)},
        {4, typeof(BProTray)},
        {5, typeof(BNgTray)},
        {6, typeof(BCapTray)},
    };
        // 根据索引获取配置实例
        public IWorkstationConfig GetConfig(int workstationIndex)
        {
            if (!_configMap.TryGetValue(workstationIndex, out Type configType))
            {
                // 容错：返回空或抛异常，根据业务需求调整
                return null;
            }

            // 创建配置实例（简单版：直接反射创建，进阶版可结合DI容器）
            return (IWorkstationConfig)Activator.CreateInstance(configType);
        }
    }


}
