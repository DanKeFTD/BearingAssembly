using AttachMachine.HardWare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{

 

  public static partial class VisionPara
    {

        //======================= 各算法集合的检测项目名称 =======================
        //每台相机一套独立参数目录: {产品参数根目录}\{相机名}_VisionPara\{检测名}
        //新增算法集合时: 加一组名称数组 + 一个一行的工厂方法即可,读取/保存/UI 都无需改动

        //ATray上/下相机（定位算法 DealPosAlgo）
        public static readonly string[] ATrayCheckNames = new string[]
       {
              "外壳检测",
              "G2镜头检测",
              "G3镜头检测",
        };

        //对应A工位组装G2下相机
        public static readonly string[] AG2DownCheckNames = new string[]
        {
              "G2组装下检测",
        };

        //对应A工位组装G2上相机
        public static readonly string[] AG2UpCheckNames = new string[]
        {
              "G2组装上检测",
        };

        //对应A2涂油检测G2上相机 DealGlauAlgo
        public static readonly string[] AGlueCheckNames = new string[]
        {
              "涂脂上引导",
              "涂脂上检测",
        };

        
        public static readonly string[] ABallInspectNames = new string[]
        {
              "装珠后检测",
        };
        //A工位
        public static readonly string[] AGlueG2CheckNames = new string[]
        {
              "涂脂上引导",
              "涂脂上检测",
        };


        //AB共用
        public static readonly string[] BallFeedCheckNames = new string[]
        {
              "珠子取料前检测",
              "珠子取料后检测",
        };


        //对应B工位上下相机
        public static readonly string[] BTrayCheckNames = new string[]
        {
              "底盖",
              "成品",
              "G3镜头",
        };
        //B工位
        public static readonly string[] BBallInspectNames = new string[]
       {
              "装珠子检引导",
              "装珠后检测",
       };
        //B工位底盖下检测
       public static readonly string[] BCapUpNames = new string[]
       {
              "盖子下引导",
       };
        //B工位底盖上检测
        public static readonly string[] BCapDownNames = new string[]
        {
              "盖子上引导",
        };
        //B工位点胶引导上
        public static readonly string[] BDispensCheckNames = new string[]
        {
              "点胶上引导",
        };

        //B固化检测上相机
        public static readonly string[] BDispensInspectNames = new string[]
        {
              "固化检测上相机",
        };

        //======================= 各算法集合的工厂方法 =======================
        /// <summary>
        /// 统一的算法实例列表构造: StrFuncName 固定为 "{相机名}_VisionPara"(每台相机一套独立参数目录),
        /// CheckName 依次取传入的名称数组,保证界面项与算法实例一一对应。
        /// </summary>
        /// <param name="strCamName">相机名,同时作为参数目录名的一部分</param>
        /// <param name="CheckNames">该算法集合的检测项目名称</param>
        /// <param name="creator">算法实例创建委托,形如 (f, n) => new DealPosAlgo(f, n)</param>
        private static List<VisionAbstract> CreateToolList(string strCamName, string[] CheckNames, Func<string, string, VisionAbstract> creator)
        {
            List<VisionAbstract> ToolList = new List<VisionAbstract>();
            string strFuncName = $"{strCamName}_VisionPara";
            for (int i = 0; i < CheckNames.Length; i++)
            {
                ToolList.Add(creator(strFuncName, CheckNames[i]));
            }
            return ToolList;
        }

        //ATray上相机
        public static List<VisionAbstract> CreateATrayUpToolList(string strCamName)
        {
            return CreateToolList(strCamName, ATrayCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //ATray下相机
        public static List<VisionAbstract> CreateATrayDownToolList(string strCamName)
        {
            return CreateToolList(strCamName, ATrayCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //B工位上相机
        public static List<VisionAbstract> CreateBTrayUpToolList(string strCamName)
        {
            return CreateToolList(strCamName, BTrayCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //B工位下相机
        public static List<VisionAbstract> CreateBTrayDownToolList(string strCamName)
        {
            return CreateToolList(strCamName, BTrayCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //A工位组装G2下相机
        public static List<VisionAbstract> CreateAG2DownToolList(string strCamName)
        {
            return CreateToolList(strCamName, AG2DownCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //A工位组装G2上相机
        public static List<VisionAbstract> CreateAG2UpToolList(string strCamName)
        {
            return CreateToolList(strCamName, AG2UpCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //A2涂油检测(涂胶)
        public static List<VisionAbstract> CreateAGlueToolList(string strCamName)
        {
            return CreateToolList(strCamName, AGlueCheckNames, (f, n) => new DealGlauAlgo(f, n));
        }

        //A珠子取放检测
        public static List<VisionAbstract> CreateABallFeedToolList(string strCamName)
        {
            return CreateToolList(strCamName, BallFeedCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //B珠子取放检测
        public static List<VisionAbstract> CreateBBallFeedToolList(string strCamName)
        {
            return CreateToolList(strCamName, BallFeedCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //A工位组装后装珠检测（DealBallAlgo：珠子引导检测）
        public static List<VisionAbstract> CreateABallInspectToolList(string strCamName)
        {
            return CreateToolList(strCamName, ABallInspectNames, (f, n) => new DealBallAlgo(f, n));
        }

        //A2涂油检测G2上相机（DealGlauAlgo：涂脂引导检测，引导+检测同一个类）
        public static List<VisionAbstract> CreateAGlueG2ToolList(string strCamName)
        {
            return CreateToolList(strCamName, AGlueG2CheckNames, (f, n) => new DealGlauAlgo(f, n));
        }

        //B工位装珠引导+装珠后检测（DealBallAlgo：珠子引导检测，引导+检测同一个类）
        public static List<VisionAbstract> CreateBBallInspectToolList(string strCamName)
        {
            return CreateToolList(strCamName, BBallInspectNames, (f, n) => new DealBallAlgo(f, n));
        }

        //B工位底盖下相机（底盖取放定位引导）
        public static List<VisionAbstract> CreateBCapUpToolList(string strCamName)
        {
            return CreateToolList(strCamName, BCapUpNames, (f, n) => new DealPosAlgo(f, n));
        }

        //B工位底盖上相机（底盖取放定位引导）
        public static List<VisionAbstract> CreateBCapDownToolList(string strCamName)
        {
            return CreateToolList(strCamName, BCapDownNames, (f, n) => new DealPosAlgo(f, n));
        }

        //B工位点胶上相机（DealDispenseAlgo：点胶引导）
        public static List<VisionAbstract> CreateBDispensCheckToolList(string strCamName)
        {
            return CreateToolList(strCamName, BDispensCheckNames, (f, n) => new DealPosAlgo(f, n));
        }

        //B工位固化检测上相机（DealDispenseCheckAlgo：点胶/固化检测）
        public static List<VisionAbstract> CreateBDispensInspectToolList(string strCamName)
        {
            return CreateToolList(strCamName, BDispensInspectNames, (f, n) => new DealDispenseCheckAlgo(f, n));
        }

        //======================= 视觉参数读取 =======================
        /// <summary>
        /// 读取全部相机的视觉参数(每台相机一套独立算法实例,参数互不共享)
        /// 逐台相机调用 CamImageDeal.ReadAllPara,单台失败不影响其它相机。
        /// </summary>
        /// <param name="Path">产品参数根目录</param>
        /// <returns>全部成功返回 true,任一失败返回 false</returns>
        public static bool ReadAllVisionPara(string Path)
        {
            if (MainData.AllCamArryDela == null || MainData.AllCamArryDela.Length == 0)
            {
                Logger.GetInstance().Error("相机算法实例集合为空,视觉参数未读取");
                return false;
            }

            bool bRet = true;
            for (int i = 0; i < MainData.AllCamArryDela.Length; i++)
            {
                CamImageDeal deal = MainData.AllCamArryDela[i];
                if (deal == null)
                {
                    Logger.GetInstance().Error($"第{i + 1}台相机算法实例集合为空,视觉参数未读取");
                    bRet = false;
                    continue;
                }
                if (!deal.ReadAllPara(Path)) bRet = false;
            }
            return bRet;
        }

        /// <summary>
        /// 保存全部相机的视觉参数
        /// </summary>
        /// <param name="Path">产品参数根目录</param>
        /// <returns>全部成功返回 true,任一失败返回 false</returns>
        public static bool WriteAllVisionPara(string Path)
        {
            if (MainData.AllCamArryDela == null || MainData.AllCamArryDela.Length == 0)
            {
                Logger.GetInstance().Error("相机算法实例集合为空,视觉参数未保存");
                return false;
            }

            bool bRet = true;
            for (int i = 0; i < MainData.AllCamArryDela.Length; i++)
            {
                CamImageDeal deal = MainData.AllCamArryDela[i];
                if (deal == null)
                {
                    Logger.GetInstance().Error($"第{i + 1}台相机算法实例集合为空,视觉参数未保存");
                    bRet = false;
                    continue;
                }
                if (!deal.WriteAllPara(Path)) bRet = false;
            }
            return bRet;
        }

        /// <summary>
        /// 读取指定相机下所有算法实例的视觉参数
        /// 实际逻辑已收到 CamImageDeal.ReadAllPara,这里只做入口保留。
        /// </summary>
        /// <param name="deal">相机及其算法实例集合</param>
        /// <param name="Path">产品参数根目录</param>
        /// <returns>全部读取成功返回 true,任一失败返回 false</returns>
        public static bool ReadDealVisionPara(CamImageDeal deal, string Path)
        {
            if (deal == null)
            {
                Logger.GetInstance().Error("算法实例为空,视觉参数未读取");
                return false;
            }
            return deal.ReadAllPara(Path);
        }

        /// <summary>
        /// 读取 ATrayUpCam 相机下所有算法实例的视觉参数
        /// </summary>
        /// <param name="Path">产品参数根目录</param>
        /// <returns>全部读取成功返回 true,任一失败返回 false</returns>
        public static bool ATrayUpVisionPara(string Path)
        {
            try
            {
                return ReadDealVisionPara(MainData.ATrayUpCamDeal, Path);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("ATrayUpCam 视觉参数读取异常;" + ex.Message);
                return false;
            }
        }

        









    }
}
