using AttachMachine.HardWare;
using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    // 1. 工位配置核心接口（封装所有工位相关参数）
    public interface ISioParaConfig
    {
        SiloMovePara SiloPara { get; }
        //FeedPosPara feedPos { get; }
         YKAxis SiloZ { get; }
         YKAxis UpFeedY { get; }
         YKAxis DownFeedY { get; }

        /// <summary>该料仓对应的上下双头气缸（供参数页嵌入气缸操作UI）</summary>
        DoubleOutPutCylOpe FeedCyl { get; }

        /// <summary>该料仓对应的轴数组（供参数页嵌入自定义轴操作UI）</summary>
        YKAxis[] FeedAxes { get; }
    }
    //装箱参数
    public class ShellSiloPara : ISioParaConfig
    {
        public SiloMovePara SiloPara => MotPara.BoxTray.MovePar;
        public YKAxis SiloZ => MainData.LeftShellZ;
        // 修正：上/下顶升Y轴应分别对应 LeftShellUpY / LeftShellDownY，原代码均误指向 SiloZ
        public YKAxis UpFeedY => MainData.LeftShellUpY;
        public YKAxis DownFeedY => MainData.LeftShellDownY;

        // 外壳料仓：Z / 上顶升Y / 下顶升Y
        public YKAxis[] FeedAxes => new[]
        {
            MainData.LeftShellZ,
            MainData.LeftShellUpY,
            MainData.LeftShellDownY
        };

        // 外壳料仓载板上下气缸
        public DoubleOutPutCylOpe FeedCyl => MainData.DCyl_左外壳载板上下;
    }
    // 镜头料仓（左镜头：LeftLens*，载板上下气缸 DCyl_左镜头载板上下）
    public class LensSiloPara : ISioParaConfig
    {
        public SiloMovePara SiloPara => MotPara.LensTray.MovePar;
        public YKAxis SiloZ => MainData.LeftLensZ;
        public YKAxis UpFeedY => MainData.LeftLensUpY;
        public YKAxis DownFeedY => MainData.LeftLensDownY;

        public YKAxis[] FeedAxes => new[]
        {
            MainData.LeftLensZ,
            MainData.LeftLensUpY,
            MainData.LeftLensDownY
        };

        public DoubleOutPutCylOpe FeedCyl => MainData.DCyl_左镜头载板上下;
    }

    // 成品料仓（右半成品：RightSemi*，载板上下气缸 DCyl_右半成品载板上下）
    public class OKProSiloPara : ISioParaConfig
    {
        public SiloMovePara SiloPara => MotPara.OKProTray.MovePar;
        public YKAxis SiloZ => MainData.RightSemiZ;
        public YKAxis UpFeedY => MainData.RightSemiUpY;
        public YKAxis DownFeedY => MainData.RightSemiDownY;

        public YKAxis[] FeedAxes => new[]
        {
            MainData.RightSemiZ,
            MainData.RightSemiUpY,
            MainData.RightSemiDownY
        };

        public DoubleOutPutCylOpe FeedCyl => MainData.DCyl_右半成品载板上下;
    }

    // 盖子料仓（右后盖：RightBackCover*，载板上下气缸 DCyl_右后盖载板上下）
    public class CapSiloPara : ISioParaConfig
    {
        public SiloMovePara SiloPara => MotPara.CapTray.MovePar;
        public YKAxis SiloZ => MainData.RightBackCoverZ;
        public YKAxis UpFeedY => MainData.RightBackCoverUpY;
        public YKAxis DownFeedY => MainData.RightBackCoverDownY;

        public YKAxis[] FeedAxes => new[]
        {
            MainData.RightBackCoverZ,
            MainData.RightBackCoverUpY,
            MainData.RightBackCoverDownY
        };

        public DoubleOutPutCylOpe FeedCyl => MainData.DCyl_右后盖载板上下;
    }





}
