using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        //本文件是整机自动流程的总入口，只有一个自动流程：AutoRunFuntion() —— 每个扫描周期按下面顺序把各流程跑一遍
        //    1、料仓上下料主流程   Logic_SiloFeed(0~3)     检层 → 拉盘上料 → 还盘下料（左0/1=外壳/镜头，右2/3=成品/底盖）
        //    2、工作盘上下料流程   Logic_SiloWork(0~3)     把备好的上盘/下盘送到工作位，做完再退回等待位
        //    3、Tray盘取料主流程   Logic_TrayPickMain      外壳 + G2/G3 镜头：拍照定位 → 取料 → 下相机 → 抛料
        //    4、吸头扫码主流程     Logic_ATipScanMain      运动中扫码：R 轴转一圈读码（不占节拍）
        //    5、B侧料盘上下料流程  Logic_BTrayWork         底盖上料 + 成品/G3 下料
        //    6、转盘工位总流程     Logic_RotaryStationEntry 节拍机 + A/B 双转盘 12 个工位 + 交接机
        //    7、珠子供料流程       Logic_AutoA4FeedBall / Logic_AutoB4FeedBall
        //===== 2026-12-07 整理：补充自动流程注释（仅加注释，未改动任何代码）=====

        /// <summary>
        /// 整机自动流程总入口：每扫描周期由主循环调用一次，按固定顺序调用各自动流程。
        /// 所有流程都是"每拍跑一遍、自己判条件"的写法：没活干就内部直接 return，不会互相等待。
        /// </summary>
        public static void AutoRunFuntion()
        {
            try
            {
                //===============================左工位上下料流程=======================================
                //左工位料仓上下料流程（原有供料流程，不改动：检层/拉盘/还盘）
                Logic_SiloFeed(0, ref MotPara.BoxTray);
                Logic_SiloFeed(1, ref MotPara.LensTray);

                //左工位负责工作上下盘的分配
                Logic_SiloWork(0, ref MotPara.BoxTray);
                Logic_SiloWork(1, ref MotPara.LensTray);

                Logic_ATrayPickMain();         //左工位料盘取料流程
                Logic_ATipScanMain();          //左工位扫码被动流程-取料流程触发

                //===============================右工位上下料流程=======================================
                //右工位料仓上下料流程（原有供料流程，不改动：检层/拉盘/还盘）
                Logic_SiloFeed(2, ref MotPara.OKProTray);
                Logic_SiloFeed(3, ref MotPara.CapTray);

                //右工位负责工作上下盘的分配
                Logic_SiloWork(2, ref MotPara.OKProTray);
                Logic_SiloWork(3, ref MotPara.CapTray);

                Logic_BTrayMainWork();         //右工位Tray盘料盘上下流程   (底盖料盘取料/成品料盘下料)
                Logic_BTipScanMain();          //右工位扫码被动流程-成品料从穴位取完料触发

                Logic_NGTrayFeedMainStep();     //NG盘下料主流程

                //===============================转盘工位流程=======================================
                Logic_RotaryStationEntry();      //转盘主动流程

                Logic_AutoA4FeedBall();          //珠子供料主动流程

                Logic_AutoB4FeedBall();          //珠子供料主动流程

                //===== 2026-12-29 新增：清料（结束生产）状态机（放最后跑，看的是本拍所有流程跑完后的状态）=====
                Logic_AutoClearOut();            //清料流程：停左料 → 等排空 → 退 4 仓料盘 → 待复位
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("AutoAttach" + err.ToString());
            }
        }




        public static bool CheckZSafeforXYRMove(YKAxis Axis)
        {
            try
            {

                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
                        
        
        
        
        
        }






    }

}
