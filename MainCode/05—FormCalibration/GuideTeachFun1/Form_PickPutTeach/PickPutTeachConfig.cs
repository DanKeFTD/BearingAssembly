using AttachMachine.HardWare;
using AttachMachine.VisionTool;
using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    //===== 2026-12-06 修改：接口补 3 个成员，把 4 个示教项全部配置化（旧接口成员一个没动）=====
    //【修改前原文】interface 只有 TrayPara / AxisX / AxisY / AxisZ / TipAxisR / UpPoint / DownPoint
    //              / UpDownRalte / UpCamDeal / DownCamDeal / PickPutPara / BasePhotoIndex / VisionIndex
    //              / DownPhotoX / DownPhotoY / DownImageX / DownImageY
    // 新增原因（对应确认结论 D2 / 下拍照Z / 下拍照Z轴）：
    //   ① TipGripperR：外壳的 R 是电爪旋转（YKGripperRot），不是 YKAxis，旧接口根本表达不了，
    //      旧实现只能在 TipAxisR 里"瞎填"一支 Z/R 轴糊过去。
    //   ② AxisDownZ  ：下相机拍照 Z 用的轴。旧窗体里 TipDownAxisZ 一直没人赋值，
    //      点"Z拍照位 / Z零位"直接空引用（异常被 catch 吞掉，界面上没有任何反应）。
    //   ③ DownPhotoZ ：下相机拍照高度。旧窗体里恒为 0，等于"下相机拍照 Z 永远是零位"。
    public interface IPickPutTeachParaConfig
    {

        TrayPara TrayPara { get; }

        YKAxis AxisX { get; }
        YKAxis AxisY { get; }
        YKAxis AxisZ { get; }

        YKAxis TipAxisR { get; }

        /// <summary>电爪旋转（只有外壳头有，其余返回 null）</summary>
        YKGripperRot TipGripperR { get; }

        /// <summary>下相机拍照 Z 轴（取料示教时就是该吸头自己的 Z 轴）</summary>
        YKAxis AxisDownZ { get; }

        C_NpointPara UpPoint { get; }
        C_NpointPara DownPoint { get; }
        UpAndDownRealteion UpDownRalte { get; }

        CamImageDeal UpCamDeal { get; }
        CamImageDeal DownCamDeal { get; }

        PickPutTrayPara PickPutPara { get; }


        int BasePhotoIndex { get; }  //拍照基准点index
        int VisionIndex { get; }     //视觉参数Index

        double DownPhotoX { get; }
        double DownPhotoY { get; }
        /// <summary>下相机拍照高度（取放料页的 Feed/UnFeedDownPhotoZ）</summary>
        double DownPhotoZ { get; }
        double DownImageX { get; }
        double DownImageY { get; }



    }

    //===== 2026-12-06 新增：两个小工具，供下面 4 个配置类共用 =====

    /// <summary>
    /// 下相机拍照位在 APickPutPara 数组里的下标。
    /// 依据：PickPutPara.cs 的类注释
    ///   上料三头 0~2 = 1号夹爪(外壳) / 2号G2吸头 / 3号G3吸头
    ///   下料三头 0~2 = 1号G3吸头   / 2号夹爪(成品) / 3号盖子吸嘴(底盖)
    /// </summary>
    internal static class TeachPickNozzleIndex
    {
        public const int FeedShell = 0;     //上料 1号夹爪（外壳）
        public const int FeedG2 = 1;        //上料 2号G2吸头
        public const int FeedG3 = 2;        //上料 3号G3吸头

        public const int UnFeedG3 = 0;      //下料 G3吸嘴（底盖）
        public const int UnFeedPro = 1;     //下料 Prp吸嘴（底盖）
        public const int UnFeedCap = 2;     //下料 3号盖子吸嘴（底盖）

    }

    internal static class TeachPickHelper
    {
        /// <summary>安全取数组下标：数组为 null 或越界返回 0，示教页一进来不会因为参数没读过就崩</summary>
        public static double At(double[] arValue, int idx)
        {
            if (arValue == null || idx < 0 || idx >= arValue.Length) return 0;
            return arValue[idx];
        }
    }

    //===== 2026-12-06 修改：修正外壳的 Z 轴 / R 轴，并补齐新成员 =====
    //【修改前原文】public YKAxis AxisZ => MainData.LeftCarryZ3;
    //             public YKAxis TipAxisR => MainData.LeftCarryR3;
    // 依据 MainProcess.AutoRun.3.LoadMat.cs 的 GetHeadZ / GetHeadR（与 C_RotateCenter.cs 的
    // LeftShellRotateConfig 一致，两处独立印证）：
    //   外壳 = Z2 + 左搬运电爪R（电爪旋转，不是 R 轴）；G2 = Z3+R3；G3 = Z4+R4
    // 旧写法把 G2 的 Z3/R3 当成了外壳，示教页上一操作就会动到 G2 的轴。
    public sealed class AShellTeachPick : IPickPutTeachParaConfig
    {

        public TrayPara TrayPara => MotPara.AShellTray;

        public YKAxis AxisX => MainData.LeftCarryX;

        public YKAxis AxisY => MainData.LeftCarryY;

        //public YKAxis AxisZ => MainData.LeftCarryZ3;    //2026-12-06 修改前原文（那是 G2 的 Z）
        public YKAxis AxisZ => MainData.LeftCarryZ1;

        public YKAxis AxisDownZ => MainData.LeftCarryZ2;

        //public YKAxis TipAxisR => MainData.LeftCarryR3;  //2026-12-06 修改前原文（那是 G2 的 R）
        public YKAxis TipAxisR => null;                                 //外壳没有 R 轴
        public YKGripperRot TipGripperR => MainData.LeftCarryGripperR;   //外壳靠电爪旋转

        public C_NpointPara UpPoint => MainData.ATrayUpNpoint;
        public C_NpointPara DownPoint => MainData.ATrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.ATrayUpDonwPara;

        public CamImageDeal UpCamDeal => MainData.ATrayUpCamDeal;
        public CamImageDeal DownCamDeal => MainData.ATrayDonwCamDeal;

        public PickPutTrayPara PickPutPara => MainData.TPickShellFromTray;

        public int BasePhotoIndex => 0;
        public int VisionIndex => 0;        //ATrayCheckNames[0] = 外壳检测
        public double DownPhotoX => MainData.LShellRcenter.RPhototX;
        public double DownPhotoY => MainData.LShellRcenter.RPhototY;
        public double DownPhotoZ => TeachPickHelper.At(APickPutPara.FeedDownPhotoZ, TeachPickNozzleIndex.FeedShell);
        public double DownImageX => MainData.LShellRcenter.RRotateCenterX;
        public double DownImageY => MainData.LShellRcenter.RRotateCenterY;

        
    }

    //===== 2026-12-06 新增：取 G2 示教（左搬运 Z3 + R3，从左镜头盘取，基准点 0）=====
    public sealed class ALensG2TeachPick : IPickPutTeachParaConfig
    {
        public TrayPara TrayPara => MotPara.ALensTray;

        public YKAxis AxisX => MainData.LeftCarryX;
        public YKAxis AxisY => MainData.LeftCarryY;
        public YKAxis AxisZ => MainData.LeftCarryZ1;
        public YKAxis AxisDownZ => MainData.LeftCarryZ3;

        public YKAxis TipAxisR => MainData.LeftCarryR3;
        public YKGripperRot TipGripperR => null;        //G2 是真 R 轴，不是电爪

        public C_NpointPara UpPoint => MainData.ATrayUpNpoint;
        public C_NpointPara DownPoint => MainData.ATrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.ATrayUpDonwPara;

        public CamImageDeal UpCamDeal => MainData.ATrayUpCamDeal;
        public CamImageDeal DownCamDeal => MainData.ATrayDonwCamDeal;

        public PickPutTrayPara PickPutPara => MainData.TPickG2FromTray;

        public int BasePhotoIndex => 0;     //ALensTray.BasePosList[0] = "G2拍照基准点"
        public int VisionIndex => 1;        //ATrayCheckNames[1] = G2镜头检测
        public double DownPhotoX => MainData.LG2Rcenter.RPhototX;
        public double DownPhotoY => MainData.LG2Rcenter.RPhototY;
        public double DownPhotoZ => TeachPickHelper.At(APickPutPara.FeedDownPhotoZ, TeachPickNozzleIndex.FeedG2);
        public double DownImageX => MainData.LG2Rcenter.RRotateCenterX;
        public double DownImageY => MainData.LG2Rcenter.RRotateCenterY;
    }

    //===== 2026-12-06 新增：取 G3 示教（左搬运 Z4 + R4，从左镜头盘取，基准点 1）=====
    public sealed class ALensG3TeachPick : IPickPutTeachParaConfig
    {
        public TrayPara TrayPara => MotPara.ALensTray;

        public YKAxis AxisX => MainData.LeftCarryX;
        public YKAxis AxisY => MainData.LeftCarryY;
        public YKAxis AxisZ => MainData.LeftCarryZ1;
        public YKAxis AxisDownZ => MainData.LeftCarryZ4;
        public YKAxis TipAxisR => MainData.LeftCarryR4;
        public YKGripperRot TipGripperR => null;

        public C_NpointPara UpPoint => MainData.ATrayUpNpoint;
        public C_NpointPara DownPoint => MainData.ATrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.ATrayUpDonwPara;

        public CamImageDeal UpCamDeal => MainData.ATrayUpCamDeal;
        public CamImageDeal DownCamDeal => MainData.ATrayDonwCamDeal;

        public PickPutTrayPara PickPutPara => MainData.TPickG3FromTray;

        //G3 和 G2 共用 ALensTray，靠基准点区分：GetBaseIdx() 里 G3 取 1
        public int BasePhotoIndex => 1;     //ALensTray.BasePosList[1] = "G3拍照基准点"
        public int VisionIndex => 2;        //ATrayCheckNames[2] = G3镜头检测
        public double DownPhotoX => MainData.LG3Rcenter.RPhototX;
        public double DownPhotoY => MainData.LG3Rcenter.RPhototY;
        public double DownPhotoZ => TeachPickHelper.At(APickPutPara.FeedDownPhotoZ, TeachPickNozzleIndex.FeedG3);
        public double DownImageX => MainData.LG3Rcenter.RRotateCenterX;
        public double DownImageY => MainData.LG3Rcenter.RRotateCenterY;
    }

    //===== 2026-12-06 新增：取底盖示教（右搬运 Z3 + R3，B 底盖盘，基准点 0）=====
    // 注意：VisionIndex 按确认结论取 0（命名口径 BTrayCheckNames[0] = "底盖"）。
    //       运行时代码 MainProcess.AutoRun.4.UnloadMat 里拍底盖用的是 ToolList[2]（注释还写着 [0]），
    //       两处不一致，属单独待查项，本页先按命名口径 0。
    public sealed class BCapTeachPick : IPickPutTeachParaConfig
    {
        public TrayPara TrayPara => MotPara.BCapTray;

        public YKAxis AxisX => MainData.RightCarryX;
        public YKAxis AxisY => MainData.RightCarryY;
        public YKAxis AxisZ => MainData.RightCarryZ4;
        public YKAxis AxisDownZ => MainData.RightCarryZ3;

        public YKAxis TipAxisR => MainData.RightCarryR3;
        public YKGripperRot TipGripperR => null;

        public C_NpointPara UpPoint => MainData.BTrayUpNpoint;
        public C_NpointPara DownPoint => MainData.BTrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.BTrayUpDonwPara;

        public CamImageDeal UpCamDeal => MainData.BTrayUpCamDeal;
        public CamImageDeal DownCamDeal => MainData.BTrayDonwCamDeal;

        public PickPutTrayPara PickPutPara => MainData.TPickCapFromTray;

        public int BasePhotoIndex => 0;     //BCapTray.BasePosList[0] = "拍照基准点"
        public int VisionIndex => 0;        //BTrayCheckNames[0] = "底盖"
        public double DownPhotoX => MainData.RCapRcenter.RPhototX;
        public double DownPhotoY => MainData.RCapRcenter.RPhototY;
        //===== 2026-12-18 修改：下料三头的拍照Z 已挪到 [BPickPutPara] 段（旧行保留在下面注释里）=====
        //public double DownPhotoZ => TeachPickHelper.At(APickPutPara.UnFeedDownPhotoZ, TeachPickNozzleIndex.UnFeedCap);
        public double DownPhotoZ => TeachPickHelper.At(BPickPutPara.UnFeedDownPhotoZ, TeachPickNozzleIndex.UnFeedCap);
        public double DownImageX => MainData.RCapRcenter.RRotateCenterX;
        public double DownImageY => MainData.RCapRcenter.RRotateCenterY;
    }
    public sealed class BProTeachPut : IPickPutTeachParaConfig
    {
        public TrayPara TrayPara => MotPara.BProTray;

        public YKAxis AxisX => MainData.RightCarryX;
        public YKAxis AxisY => MainData.RightCarryY;
        public YKAxis AxisZ => MainData.RightCarryZ4;
        public YKAxis AxisDownZ => MainData.RightCarryZ3;

        public YKAxis TipAxisR => null;
        public YKGripperRot TipGripperR => MainData.RightCarryGripperR;

        public C_NpointPara UpPoint => MainData.BTrayUpNpoint;
        public C_NpointPara DownPoint => MainData.BTrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.BTrayUpDonwPara;

        public CamImageDeal UpCamDeal => MainData.BTrayUpCamDeal;
        public CamImageDeal DownCamDeal => MainData.BTrayDonwCamDeal;

        public PickPutTrayPara PickPutPara => MainData.TPutProToTray;

        public int BasePhotoIndex => 1;     
        public int VisionIndex => 1;       
        public double DownPhotoX => MainData.RProRcenter.RPhototX;
        public double DownPhotoY => MainData.RProRcenter.RPhototY;
        public double DownPhotoZ => TeachPickHelper.At(BPickPutPara.UnFeedDownPhotoZ, TeachPickNozzleIndex.UnFeedPro);
        public double DownImageX => MainData.RProRcenter.RRotateCenterX;
        public double DownImageY => MainData.RProRcenter.RRotateCenterY;
    }


    public sealed class BG3TeachPut : IPickPutTeachParaConfig
    {
        public TrayPara TrayPara => MotPara.BProTray;

        public YKAxis AxisX => MainData.RightCarryX;
        public YKAxis AxisY => MainData.RightCarryY;
        public YKAxis AxisZ => MainData.RightCarryZ4;
        public YKAxis AxisDownZ => MainData.RightCarryZ3;

        public YKAxis TipAxisR => MainData.RightCarryR1;
        public YKGripperRot TipGripperR => null;

        public C_NpointPara UpPoint => MainData.BTrayUpNpoint;
        public C_NpointPara DownPoint => MainData.BTrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.BTrayUpDonwPara;

        public CamImageDeal UpCamDeal => MainData.BTrayUpCamDeal;
        public CamImageDeal DownCamDeal => MainData.BTrayDonwCamDeal;

        public PickPutTrayPara PickPutPara => MainData.TPutG3ToTray;

        public int BasePhotoIndex => 0;    
        public int VisionIndex => 2;        
        public double DownPhotoX => MainData.RG3Rcenter.RPhototX;
        public double DownPhotoY => MainData.RG3Rcenter.RPhototY;
        //===== 2026-12-18 修改：同上，下料侧读 BPickPutPara =====
        //public double DownPhotoZ => TeachPickHelper.At(APickPutPara.UnFeedDownPhotoZ, TeachPickNozzleIndex.UnFeedG3);
        public double DownPhotoZ => TeachPickHelper.At(BPickPutPara.UnFeedDownPhotoZ, TeachPickNozzleIndex.UnFeedG3);
        public double DownImageX => MainData.RG3Rcenter.RRotateCenterX;
        public double DownImageY => MainData.RG3Rcenter.RRotateCenterY;
    }

    // 2. 工位配置提供器接口（封装「索引→配置」的获取逻辑）
    public interface IPickPutTeachConfigProvider
    {
        IPickPutTeachParaConfig GetConfig(int workstationIndex);
    }

    public class PickPutConfigProvider : IPickPutTeachConfigProvider
    {
        // 注册「工位索引→配置类型」的映射（核心：新增工位只需修改此处）
        //===== 2026-12-06 修改：由只有 {0} 补全成 4 个，与 MainData.TeachParArry 顺序一一对应 =====
        //【修改前原文】{0, typeof(AShellTeachPick)},   //只有一项，切到 1/2/3 时 GetConfig 返回 null
        // 顺序 = TeachParArry = { TPickShellFromTray, TPickG2FromTray, TPickG3FromTray, TPickCapFromTray }
        private readonly Dictionary<int, Type> _configMap = new Dictionary<int, Type>
       {
        {0, typeof(AShellTeachPick)},       //取壳子示教
        {1, typeof(ALensG2TeachPick)},      //取G2示教
        {2, typeof(ALensG3TeachPick)},      //取G3示教
        {3, typeof(BCapTeachPick)},         //取底盖示教
        {4, typeof(BProTeachPut)},         //取底盖示教
        {5, typeof(BG3TeachPut)},         //取底盖示教

        
       };

        /// <summary>工位数（下拉项数 / 表格行数都用它，不再拿 TeachParArry.Length 硬套下标）</summary>
        public int Count { get { return _configMap.Count; } }

        // 根据索引获取配置实例
        public IPickPutTeachParaConfig GetConfig(int workstationIndex)
        {
            if (!_configMap.TryGetValue(workstationIndex, out Type configType))
            {
                // 容错：返回空或抛异常，根据业务需求调整
                return null;
            }
            // 创建配置实例（简单版：直接反射创建，进阶版可结合DI容器）
            return (IPickPutTeachParaConfig)Activator.CreateInstance(configType);
        }
    }
  
}
