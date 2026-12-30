using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AttachMachine.MainProcess;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        //料仓供料主流程
        public static AutoStep_SiloFeed[] g_AutoSiloFeed = new AutoStep_SiloFeed[4];       //料仓供料主流程

        // 料仓供料子流程
        public static AutoStep_CheckLyer[] g_SiloAutoCheck = new AutoStep_CheckLyer[4];    //检层子流程
        public static AutoStep_TrayFeed[] g_TrayLoad = new AutoStep_TrayFeed[4];           //上料子流程
        public static AutoStep_TrayFeed[] g_TrayUnLoad = new AutoStep_TrayFeed[4];         //下料子流程

        public static AutoStep_SiloWork[] g_AutoSiloWork = new AutoStep_SiloWork[4];       //上下料板工作并行流程


        // A侧Tray盘供料流程
        public static AutoTrayPickMainStep g_AutoTrayPickStep = AutoTrayPickMainStep.None; //A侧Tray盘供料主流程

        //拍照子流程
        public static AutoStepTrayPhoto g_AutoSubATrayPhoto = AutoStepTrayPhoto.None;       //拍照子流程

        //取料子流程
        public static AutoStepTrayPick g_AutoSubATrayPick =   AutoStepTrayPick.None;        //取料子流程

        //吸头拍照子流程
        public static AutoStepTipPhoto g_AutoSubATipPhoto =   AutoStepTipPhoto.None;        //下方拍照子流程


        public static AutoTipScanMainStep g_AutoTipScanMainStep = AutoTipScanMainStep.None; //A侧吸头扫码主流程

        public static AutoTipScanSubStep g_AutoTipScanSubStep = AutoTipScanSubStep.None;    //A侧吸头扫码子流程

        public static AutoTipThrowSubStep g_AutoTipThrowSubStep = AutoTipThrowSubStep.None; //抛料子流程



        // B侧Tray盘供料流程
        public static AutoBTrayStep g_AutoBTrayStep = AutoBTrayStep.StepWait;                  //B工位Tray盘上下料主流程


        public static AutoTrayPickMainStep g_AutoBCapTrayPickStep = AutoTrayPickMainStep.None; //B侧Tray盘供料子流程

        //B拍照子流程
        public static AutoStepTrayPhoto g_AutoSubBTrayPhoto = AutoStepTrayPhoto.None;          //BTray拍照子流程
        //B取料子流程
        public static AutoStepTrayPick g_AutoSubBCapTrayPick = AutoStepTrayPick.None;          //取料子流程
        //下方拍照子流程
        public static AutoStepTipPhoto g_AutoSubBTipPhoto = AutoStepTipPhoto.None;             //下方拍照子流程



        public static AutoTrayUnloadStep g_AutoBTrayUnloadStep = AutoTrayUnloadStep.None;            //B侧Tray盘下料流程

        public static AutoTempPlatePickStep g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.None; //中转取料子流程


        public static AutoProTrayPutStep g_AutoProTrayPutStep = AutoProTrayPutStep.None;             //成品料盘还料中


        public static AutoTipScanMainStep g_AutoBTipScanMainStep = AutoTipScanMainStep.None; //B侧吸头扫码主流程
        public static AutoTipScanSubStep g_AutoSubBProScan = AutoTipScanSubStep.None;        //B侧夹爪扫码子流程
        public static AutoTipScanSubStep g_AutoSubG3ProScan = AutoTipScanSubStep.None;       //B侧G3扫码子流程


        public static AutoProTrayPhoto g_AutoBProTrayPhoto = AutoProTrayPhoto.None;          //B成品Tray盘拍照流程

        

        public static AutoTaktStep g_AutoTaktStep = AutoTaktStep.StepWait;               //任务分布管理

        public static AutoAtoBFeedStep g_AutoAtoBFeedStep = AutoAtoBFeedStep.StepWait;   //A==》B转移物料(A.B交互步骤)

        // A 侧子工位步骤变量
        public static AutoStationStep g_AutoA1LoadStep = AutoStationStep.StepWait;   //上料
        public static AutoStationStep g_AutoA3GlueStep = AutoStationStep.StepWait;   //涂脂
        public static AutoStationStep g_AutoA4BallStep = AutoStationStep.StepWait;   //装珠子
        public static AutoStationStep g_AutoA5LensStep = AutoStationStep.StepWait;   //G2镜头组装
        public static AutoStationStep g_AutoA6GreaseStep = AutoStationStep.StepWait; //涂脂水


        public static AutoFeedBallStep g_AutoA4FeedBallStep = AutoFeedBallStep.None;

        // B 侧子工位步骤变量
        public static AutoStationStep g_AutoB1LoadUnloadStep = AutoStationStep.StepWait;  //上下料
        public static AutoStationStep g_AutoB2FlipStep = AutoStationStep.StepWait;        //翻转工位
        public static AutoStationStep g_AutoB4BallStep = AutoStationStep.StepWait;        //装珠子工位
        public static AutoStationStep g_AutoB5AssemblyStep = AutoStationStep.StepWait;    //底盖组装工位
        public static AutoStationStep g_AutoB6GreaseStep = AutoStationStep.StepWait;      //点胶工位
        public static AutoStationStep g_AutoB7BakingStep = AutoStationStep.StepWait;      //固化工位
        public static AutoStationStep g_AutoB8FlipStep = AutoStationStep.StepWait;        //翻转工位

        public static AutoStationStep g_AutoGetTempPlate = AutoStationStep.StepWait;

        public static AutoFeedBallStep g_AutoB4FeedBallStep = AutoFeedBallStep.None;



        public static AutoNgPlatePutStep g_AutoNgPlatePutStep = AutoNgPlatePutStep.None;     //NG料盘下料流程
        public static AutoNgPlateFeedStep g_AutoNgPlateFeedStep = AutoNgPlateFeedStep.None;  //NG料盘下料主要流程






        //各工位回零步骤（每个工位独立步骤变量，互不干扰）
        public static StationHomeStep g_A1Home = StationHomeStep.None;
        public static StationHomeStep g_A3Home = StationHomeStep.None;
        public static StationHomeStep g_A4Home = StationHomeStep.None;
        public static StationHomeStep g_A5Home = StationHomeStep.None;
        public static StationHomeStep g_A6Home = StationHomeStep.None;


        public static StationHomeStep g_B1Home = StationHomeStep.None;
        public static StationHomeStep g_B2Home = StationHomeStep.None;
        public static StationHomeStep g_B4Home = StationHomeStep.None;
        public static StationHomeStep g_B5Home = StationHomeStep.None;
        public static StationHomeStep g_B6Home = StationHomeStep.None;
        public static StationHomeStep g_B7Home = StationHomeStep.None;
        public static StationHomeStep g_B8Home = StationHomeStep.None;

        //A7→B3 交接搬运机构（左搬右）回零步骤
        public static StationHomeStep g_AtoBHome = StationHomeStep.None;




        public static void ResetAutoStep()
        {
            int siloindex = 4;
            for (int i = 0; i < siloindex; i++)
            {
                g_AutoSiloFeed[i] = AutoStep_SiloFeed.None;
                g_SiloAutoCheck[i] = AutoStep_CheckLyer.None;
                g_TrayLoad[i] = AutoStep_TrayFeed.None;
                g_TrayUnLoad[i] = AutoStep_TrayFeed.None;
            }
            Logic_ResetSignal_SiloWork();     //料仓交替供料主动流程复位
            Logic_ResetSignal_Rotary();
            Logic_ResetSignal_BTray();        //B侧料盘模块（含中转盘分配）复位

            g_AutoA4FeedBallStep = AutoFeedBallStep.None;   //珠子供料流程
            g_AutoB4FeedBallStep = AutoFeedBallStep.None;

            g_AutoTrayPickStep = AutoTrayPickMainStep.None;
            g_AutoTipScanMainStep = AutoTipScanMainStep.None;

            g_AutoGetTempPlate = AutoStationStep.StepWait;

            //===== 2026-12-29 新增：清料状态机复位（回零 / 急停 / 清料结束都会走到这里，旧状态不残留）=====
            g_AutoClearStep = AutoClearStep.StepWait;

            ResetAuxStationModules();
        }

        /// <summary>
        /// 擦针（A3/A6/B6）、点胶（A3/A6/B6）、对针（A3/A6/B6）三个对象式模块的统一复位。
        /// 由 ResetAutoStep() 调用，所以"急停 / 回零 / 清料"三条路径都会走到，不用各处再补一遍。
        /// </summary>
        /// <remarks>
        /// 两条硬要求（改这里时别破坏）：
        ///   1) 先收尾、后 Reset：Reset() 会把 MotorRunning 清成 false，
        ///      而 StopWipeMotor() 正是靠 MotorRunning 判断"该不该停"，顺序反了电机就停不掉。
        ///   2) 只在 Busy（步骤号 != StepWait）时才去访问参数对象：参数对象是懒加载的
        ///      （如 A3NeedleCleanPara 的 get 里会 CreateA3()），没跑过清洗时不要无谓触发创建。
        /// </remarks>
        private static void ResetAuxStationModules()
        {
            //===== 2026-12-12 修改：整段包一层 try/catch =====
            //  原因：急停时刻轴已经断使能，StopMove()/CylMoveToM() 这类调用是最容易抛异常的场合；
            //        这一段处在 ResetAutoStep 的末尾，一旦抛出会打断复位并往 CheckLogicSignal 冒泡，
            //        结果是"复位没做完"。所以这里出错只记日志，绝不向外抛，保证复位流程走完。
            try
            {
                //------------------------------ 擦针 A3 / A6 / B6 ------------------------------
                if (g_A3NeedleCleanStep.Busy)
                {
                    StopWipeMotor(g_A3NeedleCleanStep, A3NeedleCleanPara);   // 先停擦洗电机（必须早于 Reset）
                    if (A3NeedleCleanPara.OutDispenseStart != null) Logic.SetOutPutOff(A3NeedleCleanPara.OutDispenseStart);
                    CylOpen(A3NeedleCleanPara);                              // 松开针头，避免回零抬 Z 时被布拽
                }
                g_A3NeedleCleanStep.Reset();

                if (g_A6NeedleCleanStep.Busy)
                {
                    StopWipeMotor(g_A6NeedleCleanStep, A6NeedleCleanPara);
                    if (A6NeedleCleanPara.OutDispenseStart != null) Logic.SetOutPutOff(A6NeedleCleanPara.OutDispenseStart);
                    CylOpen(A6NeedleCleanPara);
                }
                g_A6NeedleCleanStep.Reset();

                if (g_B6NeedleCleanStep.Busy)
                {
                    StopWipeMotor(g_B6NeedleCleanStep, B6NeedleCleanPara);
                    if (B6NeedleCleanPara.OutDispenseStart != null) Logic.SetOutPutOff(B6NeedleCleanPara.OutDispenseStart);
                    CylOpen(B6NeedleCleanPara);
                }
                g_B6NeedleCleanStep.Reset();


                g_A3NeedleAlign.Reset();
                g_AutoA3NeedleAlignStep = NeedleAlignStep.StepWait;

                g_A6NeedleAlign.Reset();
                g_AutoA6NeedleAlignStep = NeedleAlignStep.StepWait;

                g_B6NeedleAlign.Reset();
                g_AutoB6NeedleAlignStep = NeedleAlignStep.StepWait;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("擦针/点胶/对针模块复位失败（已忽略，不影响其它复位）", ex);
            }
        }

        public static void SetAutoStartStep()
        {
            int siloindex = 4;
            for (int i = 0; i < siloindex; i++)
            {
                g_AutoSiloFeed[i] = AutoStep_SiloFeed.Step0;
            }

            g_AutoA4FeedBallStep = AutoFeedBallStep.Step0;   //珠子供料流程
            g_AutoB4FeedBallStep = AutoFeedBallStep.Step0;
            g_AutoBTrayStep = AutoBTrayStep.Step0;
            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
            g_AutoTipScanMainStep = AutoTipScanMainStep.Step0;

        }
        /// <summary>
        /// 整体复位（回零完成 / 清料运行）。注意对象模型把这里简化成：
        /// 复位两个转盘 + 复位所有步骤变量 —— 不再需要逐字段列表。
        /// </summary>
        public static void Logic_ResetSignal_Rotary()
        {
            TableA.Reset();
            TableB.Reset();

            g_AutoTaktStep = AutoTaktStep.StepWait;
            g_AutoAtoBFeedStep = AutoAtoBFeedStep.StepWait;
            g_AutoA1LoadStep = AutoStationStep.StepWait;
            g_AutoA3GlueStep = AutoStationStep.StepWait;
            g_AutoA4BallStep = AutoStationStep.StepWait;
            g_AutoA5LensStep = AutoStationStep.StepWait;
            g_AutoA6GreaseStep = AutoStationStep.StepWait;
            g_AutoB1LoadUnloadStep = AutoStationStep.StepWait;
            g_AutoB2FlipStep = AutoStationStep.StepWait;
            g_AutoB4BallStep = AutoStationStep.StepWait;
            g_AutoB5AssemblyStep = AutoStationStep.StepWait;
            g_AutoB6GreaseStep = AutoStationStep.StepWait;
            g_AutoB7BakingStep = AutoStationStep.StepWait;
            g_AutoB8FlipStep = AutoStationStep.StepWait;

            g_AutoA4FeedBallStep = AutoFeedBallStep.None;   //珠子供料流程
            g_AutoB4FeedBallStep = AutoFeedBallStep.None;

            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.None;
            g_AutoProTrayPutStep = AutoProTrayPutStep.None;
        }




        public enum AutoBTrayStep
        {
            None = -2,
            StepWait = -1,      // 空拍：没活干，右搬运归 B1
            Step0 = 0,          // 仲裁：决定走哪一支
            Step10,             // 上料支（底盖）
            Step50,             // 下料支（成品 + G3）
        }
        public enum AutoStep_SiloWork
        {
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step10, Step11, Step12, Step13, Step14,     //上盘工作
            Step20, Step21, Step22, Step23, Step24, Step25, Step26, Step27, Step28,   //下盘工作（等上盘让位+顶升气缸）
        }


        public enum AutoStep_CheckLyer
        {
            Done = -2,
            None = -1,
            Step0 = 0,
            Step1 = 1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,
            Step17,
            Step18,
            Step19,

            StepChekNGStep,
        }

        public enum AutoStep_SiloFeed
        {
            Done = -2,
            None = -1,
            Step0 = 0,
            Step1 = 1,
            WaitTaskStep2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,
            Step17,
            Step18,
            Step19,


            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,

            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,
            Step41,
            Step42,
            Step43,
            Step44,
            Step45,

            Step50,
            Step51,
            Step52,
            Step53,
            Step54,
            Step55,
            Step56,


            Step70,
            Step71,
            Step72,
            Step73,
            Step74,



        }

        public enum AutoStep_TrayFeed
        {
            Done = -2,
            None = -1,
            Step0 = 0,
            Step1 = 1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,
            Step17,
            Step18,
            Step19,

            StepAllFull,
        }


        /// <summary>节拍状态机 —— 决定转盘"转 / 交接 / 等"的唯一心跳。</summary>
        public enum AutoTaktStep
        {
            StepWait = -1,          // 等待全部工位完成
            Step1_HandOffGate = 1,  // 交接闸门：A7/B3 是否有待交接
            Step2_WaitAtoB = 2,      // 等交接机完成
            Step3_IndexTables = 3,   // 双转盘各转 45°
            Step4_IndexTablesMove=4,
            Step4_InPosition ,  
            Step5_RotateData,   // 数据轮转 + 分配任务到各工位(步骤置Step0)
        }

        /// <summary>通用工位步骤机（12 个工）。</summary>
        public enum AutoStationStep
        {
            StepWait = -1,      // 空闲（本拍已完成或空拍跳过）
            Step0 = 0,          // 拍首判断：有料且未做到本站 → 工作；否则回 StepWait
            Step0_1,
            Step1,
            Step2,
            Step3,
            Step3_1,
            Step4,
            Step5,
            Step5_1,
            Step6,
            Step7,
            Step8,
            Step9,
            Step9_1,
            Step10,
            Step11,
            Step11_1,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,
            Step17,
            Step18,
            Step19,
            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,
            Step26,
            Step27,

            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,
            Step36,
            Step37,

            Step40,
            Step41,
            Step42,
            Step43,
            Step44,

            Step50,
            Step51,
            Step52,
            Step53,
            Step54,
            Step55,
            Step56,
            Step57,
            Step58,
            Step59,
            Step60,
            Step61,

            Step70,
            Step71,
            Step72,
           


        }

        /// <summary>交接工位 A7 → B3（只由任务分配流程触发，空闲时完全不动作）。</summary>
        public enum AutoAtoBFeedStep
        {
            StepWait = -1,
            Step0 = 0,       // 被节拍机触发：条件复核 → 移动到 A7 取料位
            Step1,             
            Step2,             
            Step3,            
            Step4,             
            Step5,              
            Step6,              
            Step7,             
            Step8,             
            Step9,             
            Step10,              
            Step11,              
            Step12,              
            Step13,              
            Step14,              
            Step15,              
            Step16,              
            Step30,              // T3 数据转移，完成
        }


        /// <summary>
        /// 珠子自动供料
        /// </summary>
        public enum AutoFeedBallStep
        {
            None=-2,
            Step0 = 0,          
            Step1,
            Step2,
            Step3,
            Step3_1,
            Step3_2,
            Step3_3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step11_1,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,
            Step17,
            Step18,
            Step19,
            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,
        }


        public enum StationHomeStep
        {
            HomeDone = -2,
            None = -1,
            Step0 = 0,
            Step1 = 1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,
            Step17,
            Step18,
            Step19,






        }


        public enum AutoTrayPickMainStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,


            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,
            Step41,
            Step42,
            Step43,
            Step44,

            Step50,
            Step51,
            Step52,
            Step53,
            Step54,
            Step55,
            Step56,


            Step60,
            Step61,
            Step62,
            Step63,
            Step64,
            Step65,
            Step66,


            TipThrowStep70,
            ShellThrowStep71,
            Step72,
            Step73,

            Step75,
            G2ThrowStep76,
            G3ThrowStep77,

            Step80,
            Step81,
            Step82,

        }
       
        public enum AutoStepTrayPhoto
        {
            None = -1,
            Step0 = 0,          // 起步（第一次拍照前要确认三头都在安全高度）
            Step1,              // 找穴位 + 算拍照位置
            Step2,              // XY 移动到拍照位
            Step3,              // 触发上相机拍照
            Step4,              // 等视觉结果
            Step5,              // OK：算取料位置
            Step5_1,            // NG：重拍 / 换穴位
            Step6,              // OK：算取料位置
            Step7,              // OK：算取料位置
            Step8,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step15_1,
            Step20,             // 本盘该料已无可用穴位
            StepSingleDone=80,
            StepDone = 90,      // 本料拍照完成（主流程读走后复位）
            StepAllNgDone = 91, // 本盘该料取不到（主流程报警退盘）
        }

        public enum AutoStepTrayPick
        {
            None = -1,
            Step0 = 0,
            Step0_1,
            Step1,              
            Step2,              
            Step3,              
            Step4,              
            Step5,              
            Step5_1,            
            Step6,             
            Step7,              
            Step8,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step15_1,
            Step20,            
            StepSingleDone = 80,
            StepDone = 90,      
            StepAllNgDone = 91,
        }

        public enum AutoStepTipPhoto
        {
            None = -1,
            Step0 = 0,
            Step0_1,
            Step1,
            Step2,
            Step3,
            Step3_1,
            Step3_2,
            Step3_3,
            Step4,
            Step5,
            Step5_1,
            Step6,
            Step7,
            Step8,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step15_1,
            Step20,
            StepDone = 90,
            StepPhotoNg = 91,




        }


        public enum AutoTipScanMainStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,


            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,
            

        }


        public enum AutoTipScanSubStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,


            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,


        }


        public enum AutoTipThrowSubStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,


            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,


        }



        public enum AutoProTrayPhoto
        {
            None = -1,
            Step0 = 0,          
            Step1,              
            Step2,             
            Step3,              
            Step4,             
            Step5,              
            Step5_1,            
            Step6,             
            Step7,             
            Step8,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step15_1,
            Step20,             
            StepDone = 90,      // 本料拍照完成（主流程读走后复位）
            StepAllNgDone = 91, // 本盘该料取不到（主流程报警退盘）
        }

        public enum AutoTrayUnloadStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step10_1,
            Step10_2,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,


            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,
            Step41,
            Step42,
            Step43,
            Step44,

            Step50,
            Step51,
            Step52,
            Step53,
            Step54,
            Step55,
            Step56,


            Step60,
            Step61,
            Step62,
            Step63,
            Step64,
            Step65,
            Step66,


            TipThrowStep70,
            ShellThrowStep71,
            Step72,
            Step73,

            Step75,
            G2ThrowStep76,
            G3ThrowStep77,

            Step80,
            Step81,
            Step82,

        }



        public enum AutoTempPlatePickStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,


            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,
            Step41,
            Step42,
            Step43,
            Step44,

        }

        public enum AutoNgPlateFeedStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

        }
        public enum AutoNgPlatePutStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step0_1,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,
            StepSingleDone,
            StepAllNgDone,

        }

        public enum AutoProTrayPutStep
        {
            StepDone = -2,
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,


            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,
            Step41,
            Step42,
            Step43,
            Step44,

        }



  






    }
}
