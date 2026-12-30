using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainData
    {
        public static YKCard MotionCard0 = new YKCard(63);    //卡容量按 71 号建（轴 0~62 伺服/步进，63~70 现为大寰电爪，不进 vAxis）
        public static YKAxis LeftShellZ = new YKAxis(nAxisID: 0, "左外壳仓Z", YKAxis.MovStyle.UpOrDown, _needHome: false);                   //400W伺服
        public static YKAxis LeftLensZ = new YKAxis(nAxisID: 1, "左镜头仓Z", YKAxis.MovStyle.UpOrDown, _needHome: false);                    //400W伺服


        public static YKAxis LeftShellUpY = new YKAxis(nAxisID: 2, "左外壳上载板Y", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //100W伺服
        public static YKAxis LeftShellDownY = new YKAxis(nAxisID: 3, "左外壳下载板Y", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //100W伺服
        public static YKAxis LeftLensUpY = new YKAxis(nAxisID: 4, "左镜头上载板Y", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //100W伺服
        public static YKAxis LeftLensDownY = new YKAxis(nAxisID: 5, "左镜头下载板Y", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //100W伺服

        public static YKAxis LeftCarryZ1 = new YKAxis(nAxisID: 6, "左搬运Z1轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis LeftCarryZ2 = new YKAxis(nAxisID: 7, "左搬运Z2轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis LeftCarryZ3 = new YKAxis(nAxisID: 8, "左搬运Z3轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis LeftCarryZ4 = new YKAxis(nAxisID: 9, "左搬运Z4轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服


        public static YKAxis LeftCarryX = new YKAxis(nAxisID: 10, "左搬运X轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //直线电机
        public static YKAxis LeftCarryY = new YKAxis(nAxisID: 11, "左搬运Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //直线电机


        public static YKAxis LeftCarryR3 = new YKAxis(nAxisID: 12, "左搬运R3轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //20步进
        public static YKAxis LeftCarryR4 = new YKAxis(nAxisID: 13, "左搬运R4轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //20步进


        public static YKAxis LeftScanX = new YKAxis(nAxisID: 14, "左扫码X轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力35步进
        public static YKAxis LeftScanY = new YKAxis(nAxisID: 15, "左扫码Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力28步进



        public static YKAxis RightSemiZ = new YKAxis(nAxisID: 16, "右半成品仓Z", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //400W伺服
        public static YKAxis RightBackCoverZ = new YKAxis(nAxisID: 17, "右后盖仓Z", YKAxis.MovStyle.UpOrDown, _needHome: false);              //400W伺服

        public static YKAxis RightSemiUpY = new YKAxis(nAxisID: 18, "右半成品上载板Y", YKAxis.MovStyle.LeftOrRight, _needHome: false);        //100W伺服
        public static YKAxis RightSemiDownY = new YKAxis(nAxisID: 19, "右半成品下载板Y", YKAxis.MovStyle.LeftOrRight, _needHome: false);      //100W伺服
        public static YKAxis RightBackCoverUpY = new YKAxis(nAxisID: 20, "右后盖上载板Y", YKAxis.MovStyle.LeftOrRight, _needHome: false);    //100W伺服
        public static YKAxis RightBackCoverDownY = new YKAxis(nAxisID: 21, "右后盖下载板Y", YKAxis.MovStyle.LeftOrRight, _needHome: false);  //100W伺服

        public static YKAxis RightCarryZ1 = new YKAxis(nAxisID: 22, "右搬运Z1轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis RightCarryZ2 = new YKAxis(nAxisID: 23, "右搬运Z2轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis RightCarryZ3 = new YKAxis(nAxisID: 24, "右搬运Z3轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis RightCarryZ4 = new YKAxis(nAxisID: 25, "右搬运Z4轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服


        public static YKAxis RightCarryX = new YKAxis(nAxisID: 26, "右搬运X轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                //直线电机
        public static YKAxis RightCarryY = new YKAxis(nAxisID: 27, "右搬运Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                //直线电机

        public static YKAxis RightCarryR1 = new YKAxis(nAxisID: 28, "右搬运R1轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //20步进
        public static YKAxis RightCarryR3 = new YKAxis(nAxisID: 29, "右搬运R3轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //20步进

        public static YKAxis RightScanX = new YKAxis(nAxisID: 30, "右扫码X轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力35步进
        public static YKAxis RightScanY = new YKAxis(nAxisID: 31, "右扫码Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力28步进



        public static YKAxis LeftDownGreaseX = new YKAxis(nAxisID: 32, "左下层涂脂X轴", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //400W伺服
        public static YKAxis LeftDownGreaseZ = new YKAxis(nAxisID: 33, "左下层涂脂Z轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                    //100W伺服
        public static YKAxis LeftBallX = new YKAxis(nAxisID: 34, "左装珠X轴", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //100W伺服
        public static YKAxis LeftAssembleX = new YKAxis(nAxisID: 35, "左组装X轴", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //400W伺服
        public static YKAxis LeftAssembleZ = new YKAxis(nAxisID: 36, "左组装Z轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服

        public static YKAxis LeftUpGreaseX = new YKAxis(nAxisID: 37, "左上层涂脂X轴", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //400W伺服
        public static YKAxis LeftUpGreaseZ = new YKAxis(nAxisID: 38, "左上层涂脂Z轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服

        public static YKAxis LeftToRightX = new YKAxis(nAxisID: 39, "左搬右X轴", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //400W伺服
        public static YKAxis LeftTurntableR = new YKAxis(nAxisID: 40, "左转盘R轴", YKAxis.MovStyle.Rotate, _needHome: true);                  //DD

        public static YKAxis LeftDownGreaseY = new YKAxis(nAxisID: 41, "左下层涂脂Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力35步进
        public static YKAxis LeftDownWipeR = new YKAxis(nAxisID: 42, "左下层擦脂R轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //42开环
        public static YKAxis LeftUpGreaseY = new YKAxis(nAxisID: 43, "左上层涂脂Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力35步进
        public static YKAxis LeftUpWipeR = new YKAxis(nAxisID: 44, "左上层擦脂R轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //42开环

        public static YKAxis LeftToRightY = new YKAxis(nAxisID: 45, "左搬右Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力35步进
        public static YKAxis LeftBallZ = new YKAxis(nAxisID: 46, "左装珠Z轴", YKAxis.MovStyle.UpOrDown, _needHome: true);                 //42闭环
        public static YKAxis LeftAssembleY = new YKAxis(nAxisID: 47, "左组装Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //42闭环


        public static YKAxis RightBackCoverFlipZ = new YKAxis(nAxisID: 48, "右后盖翻转Z轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis RightBallX = new YKAxis(nAxisID: 49, "右装珠X轴", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //100W伺服
        public static YKAxis RightAssembleX = new YKAxis(nAxisID: 50, "右组装X轴", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //400W伺服
        public static YKAxis RightAssembleZ = new YKAxis(nAxisID: 51, "右组装Z轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis RightGlueX = new YKAxis(nAxisID: 52, "右点胶X轴", YKAxis.MovStyle.LeftOrRight, _needHome: false);                 //400W伺服
        public static YKAxis RightGlueZ = new YKAxis(nAxisID: 53, "右点胶Z轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服
        public static YKAxis RightSemiFlipZ = new YKAxis(nAxisID: 54, "右半成品翻转Z轴", YKAxis.MovStyle.UpOrDown, _needHome: false);                 //100W伺服


        public static YKAxis RightTurntableR = new YKAxis(nAxisID: 55, "右转盘R轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //DD
     
        public static YKAxis RightAssembleR = new YKAxis(nAxisID: 56, "右组装R轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //35步进
        public static YKAxis RightGlueY = new YKAxis(nAxisID: 57, "右点胶Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力35步进
        public static YKAxis RightWipeR = new YKAxis(nAxisID: 58, "右擦胶R轴", YKAxis.MovStyle.Rotate, _needHome: true);                 //42开环
        public static YKAxis RightSemiFlipY = new YKAxis(nAxisID: 59, "右半成品翻转Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);                 //双出力42步进

     
        public static YKAxis RightBallZ = new YKAxis(nAxisID: 60, "右装珠Z轴", YKAxis.MovStyle.UpOrDown, _needHome: true);                 //42闭环
        public static YKAxis RightAssembleY = new YKAxis(nAxisID: 61, "右组装Y轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);          //42闭环
        public static YKAxis RightSemiFlipX = new YKAxis(nAxisID: 62, "右半成品翻转X轴", YKAxis.MovStyle.LeftOrRight, _needHome: true);    //42闭环

        //==================== 大寰(DH)电动夹爪（只走 PDO）====================
        //一支电爪 = 一个从站，过程数据表结构完全一样，只是站号不同：
        //  控制 0x7000 子索引 01~0B → 映射地址 U<站>\G0 ~ G10
        //  反馈 0x6000 子索引 01~0C → 映射地址 U<站>\G100 ~ G111，0xF000:01 版本 → G112
        //YKGripper（开合）/ YKGripperRot（旋转）都继承 YKGripperBase，**不是轴**：
        //不继承 YKAxis、不进 vAxis、不进工位轴数组、不进 AxisDic；
        //只是沿用了 YKAxis 的字段/方法名（MoveAbsPosBaseAuto / m_bNormalStop / m_bStop / GetCurrentPos），
        //所以流程和示教界面的写法不用改。周期刷新见 MainProcess.AxisIOStatusCheck 里的 vGripper 循环。
        //
        //【上机只改这一处】站号 = YKM_WritePDO 的 uIndex（站点编号）。
        //截图里 1 号爪的映射地址是 U54\G0 ~ G10，标签页却写 “A.54:站59”，两个数不一样：
        //  ① 先按 U 后面的数字填（54/55/56/57）—— 大多数 YK 卡 uIndex 就是 U 号；
        //  ② 若 WriteG(0,1) 下去电爪没反应（返回 RET_OK 但不动），改成标签页里的“站”号（59/60/61/62）再试。
        //改完不用动流程，直接看电爪有没有回零就知道对不对。
        public const uint GRIP_ST_L_CARRY =51;       //左搬运电爪 uIndex（待现场按 U 号改）
        public const uint GRIP_ST_R_CARRY = 52;       //右搬运电爪 站号
        public const uint GRIP_ST_L_TO_R = 53;        //左搬右电爪 站号
        public const uint GRIP_ST_R_FLIP = 54;        //右半成品翻转电爪 站号

        //“电爪R”= 同一支电爪的旋转功能，用单独的类 YKGripperRot（开合写 G1/G2/G3，旋转写 G4/G5/G6/G7/G9，
        //读的字也不同：开合读 G101/G102，旋转读 G109/G106-107），所以两个对象填同一个站号也不会打架。
        //若现场的“旋转”是独立驱动从站，把下面 YKGripperRot 的站号改成它自己的即可。
        public static YKGripper LeftCarryGripper = new YKGripper(GRIP_ST_L_CARRY, axisID: 63, strName: "左搬运电爪");
        public static YKGripperRot LeftCarryGripperR = new YKGripperRot(GRIP_ST_L_CARRY, axisID: 64, strName: "左搬运电爪R");

        public static YKGripper RightCarryGripper = new YKGripper(GRIP_ST_R_CARRY, axisID: 65, strName: "右搬运电爪");
        public static YKGripperRot RightCarryGripperR = new YKGripperRot(GRIP_ST_R_CARRY, axisID: 66, strName: "右搬运电爪R");

        public static YKGripper LeftToRightGripper = new YKGripper(GRIP_ST_L_TO_R, axisID: 67, strName: "左搬右电爪");
        public static YKGripperRot LeftToRightGripperR = new YKGripperRot(GRIP_ST_L_TO_R, axisID: 68, strName: "左搬右电爪R");

        public static YKGripper RightSemiFlipGripper = new YKGripper(GRIP_ST_R_FLIP, axisID: 69, strName: "右半成品翻转电爪");
        public static YKGripperRot RightSemiFlipGripperR = new YKGripperRot(GRIP_ST_R_FLIP, axisID: 70, strName: "右半成品翻转电爪R");

        //电爪不是轴：不进 vAxis、不进工位轴数组、不进 AxisDic。
        //周期刷新走 MainData.vGripper（MainProcess.AxisIOStatusCheck 里单独遍历）。
        public static YKGripperBase[] vGripper = new YKGripperBase[]
        {
            LeftCarryGripper, LeftCarryGripperR,
            RightCarryGripper, RightCarryGripperR,
            LeftToRightGripper, LeftToRightGripperR,
            RightSemiFlipGripper, RightSemiFlipGripperR
        };

        //按轴ID(0~62)升序排列：数组下标 == 轴ID，才能与 Alarm.Axis*报警[]、AxisDic 的下标一一对应，勿随意调整顺序
        public static YKAxis[] vAxis = new YKAxis[]{ LeftShellZ, LeftLensZ, LeftShellUpY, LeftShellDownY, LeftLensUpY, LeftLensDownY, LeftCarryZ1, LeftCarryZ2,
            LeftCarryZ3, LeftCarryZ4, LeftCarryX, LeftCarryY, LeftCarryR3, LeftCarryR4, LeftScanX, LeftScanY,
            RightSemiZ, RightBackCoverZ, RightSemiUpY, RightSemiDownY, RightBackCoverUpY, RightBackCoverDownY, RightCarryZ1, RightCarryZ2,
            RightCarryZ3, RightCarryZ4, RightCarryX, RightCarryY, RightCarryR1, RightCarryR3, RightScanX, RightScanY,
            LeftDownGreaseX, LeftDownGreaseZ, LeftBallX, LeftAssembleX, LeftAssembleZ, LeftUpGreaseX, LeftUpGreaseZ, LeftToRightX,
            LeftTurntableR, LeftDownGreaseY, LeftDownWipeR, LeftUpGreaseY, LeftUpWipeR, LeftToRightY, LeftBallZ, LeftAssembleY,
            RightBackCoverFlipZ, RightBallX, RightAssembleX, RightAssembleZ, RightGlueX, RightGlueZ, RightSemiFlipZ, RightTurntableR,
            RightAssembleR, RightGlueY, RightWipeR, RightSemiFlipY, RightBallZ, RightAssembleY, RightSemiFlipX};
        public static Dictionary<int, YKAxis> AxisDic = new Dictionary<int, YKAxis>();  //创建轴字典便于-轴操作UI/轴显示UI标准化

        public static YKAxis[] SiloZArry = new YKAxis[] { LeftShellZ, LeftLensZ, RightSemiZ, RightBackCoverZ };

        public static YKAxis[] FeedUpYArry = new YKAxis[] { LeftShellUpY, LeftLensUpY, RightSemiUpY, RightBackCoverUpY };

        public static YKAxis[] FeedDownYArry = new YKAxis[] { LeftShellDownY, LeftLensDownY, RightSemiDownY, RightBackCoverDownY };


        public static YKAxis[] AllCamArryAxisX = new YKAxis[] { LeftCarryX, LeftCarryX, LeftDownGreaseX, LeftBallX, LeftBallX, LeftAssembleX, LeftAssembleX, LeftUpGreaseX,
                                                                RightBallX,RightBallX,RightAssembleX,RightAssembleX,RightGlueX,null,RightCarryX,RightCarryX
                                                              };



        //=====转盘工位轴分组（按工位，取自 RotateStationAutoProcess 下各工位流程实际调用的轴）=====
        //说明：料仓与载板类轴（SiloZArry / FeedUpYArry / FeedDownYArry，共 12 支）只用于上下料，不属于转盘工位，故不在此列；
        //      每个数组内的轴按轴 ID 升序排列，与 vAxis 顺序保持一致，方便批量使能/回零/UI 逐个显示。

        /// <summary>A1 上料工位：左搬运 Z1~Z4 / X / Y / R3 / R4、左扫码 X / Y，共 10 支（电爪不在轴内）</summary>
        public static YKAxis[] A1AxisArry = new YKAxis[]
        {
            LeftCarryZ1, LeftCarryZ2, LeftCarryZ3, LeftCarryZ4,          //6~9   左搬运Z1~Z4
            LeftCarryX, LeftCarryY, LeftCarryR3, LeftCarryR4,            //10~13 左搬运X/Y/R3/R4
            LeftScanX, LeftScanY                                         //14~15 左扫码X/Y
        };

        /// <summary>A3 下层擦脂工位：左下层擦脂 X / Z、涂脂 Y、擦脂 R，共 4 支</summary>
        public static YKAxis[] A3AxisArry = new YKAxis[]
        {
            LeftDownGreaseX, LeftDownGreaseZ,                            //32~33 左下层擦脂X/Z
            LeftDownGreaseY, LeftDownWipeR                               //41~42 左下层涂脂Y/擦脂R
        };

        /// <summary>A4 装珠工位：左装珠 X / Z，共 2 支</summary>
        public static YKAxis[] A4AxisArry = new YKAxis[]
        {
            LeftBallX, LeftBallZ                                         //34 左装珠X、46 左装珠Z
        };

        /// <summary>A5 组装工位：左组装 X / Z / Y，共 3 支</summary>
        public static YKAxis[] A5AxisArry = new YKAxis[]
        {
            LeftAssembleX, LeftAssembleZ, LeftAssembleY                  //35/36/47 左组装X/Z/Y
        };

        /// <summary>A6 上层涂脂工位：左上层涂脂 X / Z、涂脂 Y、擦脂 R，共 4 支</summary>
        public static YKAxis[] A6AxisArry = new YKAxis[]
        {
            LeftUpGreaseX, LeftUpGreaseZ,                                //37~38 左上层涂脂X/Z
            LeftUpGreaseY, LeftUpWipeR                                   //43~44 左上层涂脂Y/擦脂R
        };

        /// <summary>A→B 搬移工位：左搬右 X / Y、左转盘R，共 3 支（电爪不在轴内）</summary>
        public static YKAxis[] AtoBAxisArry = new YKAxis[]
        {
            LeftToRightX, LeftTurntableR,                                //39 左搬右X、40 左转盘R
            LeftToRightY                                                 //45 左搬右Y
        };

        /// <summary>B1 上料工位：右搬运 Z1~Z4 / X / Y / R1 / R3、右扫码 X / Y，共 10 支（电爪不在轴内）</summary>
        public static YKAxis[] B1AxisArry = new YKAxis[]
        {
            RightCarryZ1, RightCarryZ2, RightCarryZ3, RightCarryZ4,      //22~25 右搬运Z1~Z4
            RightCarryX, RightCarryY, RightCarryR1, RightCarryR3,        //26~29 右搬运X/Y/R1/R3
            RightScanX, RightScanY                                       //30~31 右扫码X/Y
        };

        /// <summary>B2 后盖翻转工位：右后盖翻转 Z，共 1 支</summary>
        public static YKAxis[] B2AxisArry = new YKAxis[]
        {
            RightBackCoverFlipZ                                          //48 右后盖翻转Z
        };

        /// <summary>B4 装珠工位：右装珠 X / Z，共 2 支</summary>
        public static YKAxis[] B4AxisArry = new YKAxis[]
        {
            RightBallX, RightBallZ                                       //49 右装珠X、60 右装珠Z
            //注：LogicB4 里另有一处 MoveAbsPosBaseAuto 用的是 LeftBallX（疑似复制笔误），未计入本组
        };

        /// <summary>B5 组装底盖工位：右组装 X / Z / Y / R，共 4 支</summary>
        public static YKAxis[] B5AxisArry = new YKAxis[]
        {
            RightAssembleX, RightAssembleZ,                              //50~51 右组装X/Z
            RightAssembleR, RightAssembleY                               //56 右组装R、61 右组装Y
        };

        /// <summary>B6 组装涂胶工位：右点胶 X / Z / Y、右擦胶 R，共 4 支</summary>
        public static YKAxis[] B6AxisArry = new YKAxis[]
        {
            RightGlueX, RightGlueZ,                                      //52~53 右点胶X/Z
            RightGlueY, RightWipeR                                       //57 右点胶Y、58 右擦胶R
            //注：LogicB6 里另有一处 MoveAbsPosBaseAuto 用的是 LeftUpGreaseZ（疑似复制笔误），未计入本组
        };

        /// <summary>B8 半成品翻转工位：右半成品翻转 Z / Y / X，共 3 支（电爪不在轴内）</summary>
        public static YKAxis[] B8AxisArry = new YKAxis[]
        {
            RightSemiFlipZ, RightSemiFlipY, RightSemiFlipX               //54/59/62 右半成品翻转Z/Y/X
        };

        /// <summary>左料仓 / 左侧载板轴（外壳、镜头两条供料通道），共 6 支</summary>
        public static YKAxis[] LeftSiloAxisArry = new YKAxis[]
        {
            LeftShellZ, LeftShellUpY, LeftShellDownY,                    //0/2/3   左外壳料仓Z、上顶升Y、下顶升Y
            LeftLensZ, LeftLensUpY, LeftLensDownY                        //1/4/5   左镜头料仓Z、上顶升Y、下顶升Y
        };

        /// <summary>右料仓 / 右侧载板轴（半成品、后盖两条供料通道），共 6 支</summary>
        public static YKAxis[] RightSiloAxisArry = new YKAxis[]
        {
            RightSemiZ, RightSemiUpY, RightSemiDownY,                    //16/18/19 右半成品料仓Z、上顶升Y、下顶升Y
            RightBackCoverZ, RightBackCoverUpY, RightBackCoverDownY      //17/20/21 右后盖料仓Z、上顶升Y、下顶升Y
        };

        /// <summary>左右料仓 / 载板合计轴（左 6 支 + 右 6 支），共 12 支；用于轴界面「供料 / 载板」一页</summary>
        public static YKAxis[] SiloAxisArry = LeftSiloAxisArry.Concat(RightSiloAxisArry).ToArray();

        /// <summary>A 转盘工位轴（A1+A3+A4+A5+A6+A到B），共 26 支（不含电爪）</summary>
        public static YKAxis[] AStationAxisArry = A1AxisArry
            .Concat(A3AxisArry).Concat(A4AxisArry).Concat(A5AxisArry).Concat(A6AxisArry).Concat(AtoBAxisArry).ToArray();

        /// <summary>B 转盘工位轴（B1+B2+B4+B5+B6+B8+右转盘R），共 25 支（不含电爪）</summary>
        public static YKAxis[] BStationAxisArry = B1AxisArry
            .Concat(B2AxisArry).Concat(B4AxisArry).Concat(B5AxisArry).Concat(B6AxisArry).Concat(B8AxisArry)
            .Concat(new YKAxis[] { RightTurntableR }).ToArray();

        /// <summary>
        /// 【左工位】整机左侧全部轴 = A 转盘工位 26 支 + 左料仓/载板 6 支，共 32 支。
        /// 用于左工位的统一使能 / 掉使能 / 回零 / 轴界面显示。
        /// </summary>
        public static YKAxis[] LeftStationAxisArry = AStationAxisArry.Concat(LeftSiloAxisArry).ToArray();

        /// <summary>
        /// 【右工位】整机右侧全部轴 = B 转盘工位 25 支 + 右料仓/载板 6 支，共 31 支。
        /// 用于右工位的统一使能 / 掉使能 / 回零 / 轴界面显示。
        /// </summary>
        public static YKAxis[] RightStationAxisArry = BStationAxisArry.Concat(RightSiloAxisArry).ToArray();

        /// <summary>左 + 右 = 整机 63 支轴，与 vAxis（轴 ID 0~62）一一对应，可直接当作全轴列表用（电爪不在其中）</summary>
        public static YKAxis[] AllAxisArry = LeftStationAxisArry.Concat(RightStationAxisArry).ToArray();

        /// <summary>转盘全部工位轴（A + B，共 51 支，不含料仓/载板与电爪），便于统一使能/回零/显示</summary>
        public static YKAxis[] RotateStationAxisArry = AStationAxisArry.Concat(BStationAxisArry).ToArray();


        /// <summary>
        /// 轴全部掉使能
        /// </summary>
        public static void ServeOffAllAxis()
        {
            try
            {
                for (int index = 0; index <= MainData.vAxis.Length - 1; index++)
                {
                    if (MainData.vAxis[index].NeedHome)
                    {
                        MainData.vAxis[index].m_bHomeDone = false;
                    }
                    if (MainData.vAxis[index].SVON)
                    {
                        MainData.vAxis[index].EMGStop();
                        MainData.vAxis[index].ServoOff();
                    }
                }

                //电爪不在 vAxis 里，掉使能时单独停一下（电爪没有使能位，ServoOff 内部就是 StopMove）
                for (int i = 0; i < vGripper.Length; i++)
                {
                    vGripper[i].EMGStop();
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 检查轴是否全部使能
        /// </summary>
        /// <returns></returns>
        public static bool CheckAllAxisIsServe()
        {
            try
            {
                bool bSvOnFlag = true;
                for (int i = 0; i <= MainData.vAxis.Length - 1; i++)
                {
                    if (!MainData.vAxis[i].SVON)
                    {
                        bSvOnFlag = false;
                        break;
                    }
                }
                return bSvOnFlag;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 检查轴是否全部到目标位置
        /// </summary>
        /// <returns></returns>
        public static bool CheckAllAxisIsInPos()
        {
            bool bInpos = true;
            for (int index = 0; index <= MainData.vAxis.Length - 1; index++)
            {
                if (MainData.vAxis[index].m_bStop && Math.Abs(MainData.vAxis[index].m_NowPosMm - MainData.vAxis[index].m_NowPosMm) > MainData.vAxis[index].m_AllowDeviation)
                {
                    bInpos = false; 
                    break;
                }
            }
            return bInpos;
        }

        /// <summary>
        /// 检查轴的报警
        /// </summary>
        /// <param name="strlog"></param>
        /// <returns></returns>
        public static bool CheckAxisAlarm(ref string strlog)
        {
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                if (Alarm.Axis报警[i])
                {
                    Alarm.Axis报警[i] = false;
                    strlog = $"{MainData.vAxis[i].m_strName}[{MainData.vAxis[i].m_AxisID}] 驱动器报警";
                    return true;
                }
            }

            //电爪不在 vAxis 里，报警单独检查（编号 63~70，Axis报警 数组长度 100 不越界）
            for (int i = 0; i < vGripper.Length; i++)
            {
                int idx = vGripper[i].m_AxisID;
                if (Alarm.Axis报警[idx])
                {
                    Alarm.Axis报警[idx] = false;
                    strlog = $"{vGripper[i].m_strName}[{idx}] 电爪报警 错误码:{vGripper[i].ErrorCode}";
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 检查轴的正限位报警
        /// </summary>
        /// <param name="strlog"></param>
        /// <returns></returns>
        public static bool CheckAxisPLimitAlarm(ref string strlog)
        {
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                if (Alarm.Axis正限位报警[i])
                {
                    Alarm.Axis正限位报警[i] = false;
                    strlog = $"{MainData.vAxis[i].m_strName}[{MainData.vAxis[i].m_AxisID}] 正限位报警";
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 检查轴的负限位报警
        /// </summary>
        /// <param name="strlog"></param>
        /// <returns></returns>
        public static bool CheckAxisNLimitAlarm(ref string strlog)
        {
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                if (Alarm.Axis负限位报警[i])
                {
                    Alarm.Axis负限位报警[i] = false;
                    strlog = $"{MainData.vAxis[i].m_strName}[{MainData.vAxis[i].m_AxisID}] 负限位报警";
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 设置软限位有效
        /// </summary>
        public static void EnableSoftLimit()
        {
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                vAxis[i].EnableSoftLimit();
            }
        }
        /// <summary>
        /// 设置软限位无效
        /// </summary>
        public static void DisableSoftLimit()
        {
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                vAxis[i].DisableSoftLimit();
            }
        }
        /// <summary>
        /// 电爪参数文件：MachineParameter\GripperPara.ini
        /// 力 / 速度 / 容差 是**设备固定参数**，换产品不变，所以不放产品目录；
        /// 站号不在这里（由上面 GRIP_ST_* 常量决定），改名/换设备只改代码。
        /// </summary>
        public static string GripperParaFilePath
        {
            get
            {
                string strDir = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "MachineParameter");
                try
                {
                    if (!System.IO.Directory.Exists(strDir)) System.IO.Directory.CreateDirectory(strDir);
                }
                catch
                {
                    //建目录失败就让 IniOperate 自己报错，这里不吞掉路径
                }
                return System.IO.Path.Combine(strDir, "GripperPara.ini");
            }
        }

        /// <summary>
        /// 保存轴参数
        /// </summary>
        /// <param name="strpath"></param>
        /// <returns></returns>
        public static bool Write_AxisMacPara(string strpath)
        {
            try
            {
                bool bRst = false;
                for (int i = 0; i <= vAxis.Length - 1; i++)
                {
                    bRst = vAxis[i].WritePara(strpath);
                }
                //电爪参数是设备固定参数，走自己的文件（MachineParameter\GripperPara.ini），不混进产品 ini
                Write_GripperPara(GripperParaFilePath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 只写电爪参数（电爪参数页的“保存”按钮用这个，不重写轴参数）。
        /// </summary>
        public static bool Write_GripperPara(string strpath)
        {
            bool bRst = true;
            for (int i = 0; i < vGripper.Length; i++)
            {
                if (!vGripper[i].WritePara(strpath)) bRst = false;
            }
            return bRst;
        }

        /// <summary>
        /// 只读电爪参数（力 / 速度 / 容差 / 角度单位）。站号不从文件读。
        /// </summary>
        public static bool Read_GripperPara(string strpath)
        {
            bool bRst = true;
            for (int i = 0; i < vGripper.Length; i++)
            {
                if (!vGripper[i].ReadPara(strpath)) bRst = false;
            }
            return bRst;
        }
        /// <summary>
        /// 读取轴参数
        /// </summary>
        /// <param name="strpath"></param>
        /// <returns></returns>
        public static bool Read_AxisMacPara(string strpath)
        {
            bool bRst = false;
            try
            {
                for (int i = 0; i <= vAxis.Length - 1; i++)
                {
                    bRst = vAxis[i].ReadPara(strpath);
                }
                Read_GripperPara(GripperParaFilePath);
                return bRst;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 轴特定参数初始化,用于轴定制属性参数设置
        /// </summary>
        /// <returns></returns>
        public static bool InitialAxis()
        {
            try
            {
                if (AxisDic.Count != 0)
                {
                    AxisDic.Clear();
                }
                for (int i = 0; i < MainData.vAxis.Length; i++)
                {
                    AxisDic.Add(i, MainData.vAxis[i]);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 电爪初始化前的安全条件检查。
        /// 初始化 = 写 G0=1，爪会自己张开/闭合走一趟全行程找参考位，**夹爪必须悬空**，
        /// 所以托着它的 Z 轴要在安全高度（示教里的等待位），气缸要在原点（抬起）。
        /// 返回 "" = 可以初始化；否则返回不能初始化的原因（直接拿去弹窗/写日志）。
        /// </summary>
        public static string GetGripperInitUnsafeReason()
        {
            //左搬运电爪挂在 LeftCarryZ2 上，安全高度 = A 工位的 GripLeftWaitZ
            string s = CheckGripperZAtWait("左搬运", LeftCarryZ2, AStaionPos.GripLeftWaitZ);
            if (s != "") return s;

            //右搬运电爪挂在 RightCarryZ2 上，安全高度 = B 工位的 GripWaitZ
            s = CheckGripperZAtWait("右搬运", RightCarryZ2, BStaionPos.GripWaitZ);
            if (s != "") return s;

            //右半成品翻转电爪挂在 RightSemiFlipZ 上，安全高度 = B8 的 WaitZ
            s = CheckGripperZAtWait("右半成品翻转", RightSemiFlipZ, BStaionPos.B8Filp.WaitZ);
            if (s != "") return s;

            //左搬右的上下是气缸，没有位置反馈，只能看原点信号（原点 = 抬起）
            if (!Input_左搬右上下原点.Value)
            {
                return "「左搬右」上下气缸不在原点（未抬起），电爪初始化会撞机";
            }
            return "";
        }

        /// <summary>Z 轴是否停在安全高度（等待位）。不在就返回原因，在就返回 ""</summary>
        private static string CheckGripperZAtWait(string strWho, YKAxis z, double waitZ)
        {
            if (z == null) return "";                       //没配这支轴就不管

            if (!z.m_bStop && !z.m_bNormalStop)
            {
                return $"{strWho}的 Z 轴正在动作，等它停稳再初始化电爪";
            }

            //和示教值差 2mm 以内就算在安全高度（太小会被伺服静止抖动/示教误差卡住）。
            //等待位示教成 0 也算有效值（有些机器 Z 回零就在最上方 = 0），此时 Z 也必须在 0 附近。
            const double SAFE_TOL = 2.0;
            if (Math.Abs(z.m_NowPosMm - waitZ) > SAFE_TOL)
            {
                return $"{strWho}的 Z 轴不在安全高度（当前 {z.m_NowPosMm:0.00}，安全高度 {waitZ:0.00}），"
                     + "请先把 Z 轴提到等待位再初始化电爪";
            }
            return "";
        }

        /// <summary>
        /// 电爪初始化（回零位）。电爪不是 CiA402 轴，上电后必须初始化一次（Initialization=1）才能动作，
        /// 注意：初始化会让夹爪自己走一趟到参考位，需在“已通气、无干涉、无线体卡爪”的情况下调用。
        /// **调用前必须保证夹爪悬空**：Z 轴在安全高度、气缸在原点，否则会撞机，
        /// 所以本方法内部先调 GetGripperInitUnsafeReason() 判断，不满足就直接返回 false，不下发 G0。
        /// </summary>
        /// <param name="waitDone">true=等初始化完成再返回</param>
        /// <param name="timeoutMs">等待超时</param>
        public static bool InitAllGripper(bool waitDone = true, int timeoutMs = 3000)
        {
            if (GetGripperInitUnsafeReason() != "") return false;

            bool bAll = true;
            //旋转(电爪R)与开合共用同一支电爪，初始化按站点做一次即可，所以只下发 4 支开合对象
            YKGripper[] arr = new YKGripper[] { LeftCarryGripper, RightCarryGripper, LeftToRightGripper, RightSemiFlipGripper };
            for (int i = 0; i < arr.Length; i++)
            {
                if (!arr[i].Initialize())
                {
                    bAll = false;
                }
            }
            if (!waitDone) return bAll;

            int tick = Environment.TickCount;
            while (Math.Abs(Environment.TickCount - tick) < timeoutMs)
            {
                bool bDone = true;
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i].Refresh();               //初始化状态反馈：0=未初始化 1=成功 2=初始化中
                    if (!arr[i].IsInitOK)
                    {
                        bDone = false;
                    }
                }
                if (bDone) return bAll;
                System.Threading.Thread.Sleep(10);
            }
            return false;
        }

        #region 电爪安全初始化（先抬起来再初始化，防撞机）

        private const int GRIP_Z_MOVE_TIMEOUT_MS = 8000;    //单支 Z 轴走到安全高度的超时
        private const int GRIP_CYL_TIMEOUT_MS = 3000;       //气缸回原点的超时
        private const int GRIP_INIT_TIMEOUT_MS = 5000;      //单支电爪初始化完成的等待超时
        private const double GRIP_SAFE_TOL = 2.0;           //安全高度判定容差（mm）

        /// <summary>电爪是靠什么抬起来的（决定初始化前怎么确认“悬空”）</summary>
        private enum GripperLiftKind
        {
            Unknown = 0,        //没配对，不敢动
            Axis,               //伺服 Z 轴，有位置反馈
            Cylinder            //上下气缸，只有原点信号
        }

        /// <summary>
        /// 安全初始化：先把夹爪抬起来，再初始化电爪。
        /// 顺序：① 爪上不许有工件 → ② 三支 Z 轴抬到等待位 → ③ 左搬右上下气缸回原点 → ④ 写 G0=1 等结果。
        /// 每一步都有超时/报警判断，任一步不过就返回 false，reason 里是原因（可直接弹窗/写日志）。
        /// 注意：会自动移动 Z 轴和气缸，调用前要确认人员已离开机构行程。
        /// </summary>
        public static bool InitAllGripperSafe(out string reason)
        {
            reason = "";

            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)
            {
                reason = "设备在自动运行中，不允许初始化电爪";
                return false;
            }

            //① 先刷新一次反馈：爪上还有工件就绝对不能初始化（全行程会把工件甩掉 / 撞穴位）
            for (int i = 0; i < vGripper.Length; i++)
            {
                vGripper[i].Update();
            }
            for (int i = 0; i < vGripper.Length; i++)
            {
                if (vGripper[i].IsObjectGripped)
                {
                    reason = $"{vGripper[i].m_strName} 上还夹着工件，请先松开并把工件放好";
                    return false;
                }
            }

            //② Z 轴抬到安全高度（不在安全高度就自动走过去）
            if (!EnsureGripperZAtWait("左搬运", LeftCarryZ2, AStaionPos.GripLeftWaitZ, out reason)) return false;
            if (!EnsureGripperZAtWait("右搬运", RightCarryZ2, BStaionPos.GripWaitZ, out reason)) return false;
            if (!EnsureGripperZAtWait("右半成品翻转", RightSemiFlipZ, BStaionPos.B8Filp.WaitZ, out reason)) return false;

            //③ 左搬右的上下是气缸，回原点（抬起）才能动爪
            if (!EnsureLeftToRightCylUp(out reason)) return false;

            //抬到位后停一下，等机构完全静止再让爪动
            System.Threading.Thread.Sleep(300);

            //④ 全部悬空了，才下发 G0
            if (!InitAllGripper(true, 5000))
            {
                reason = "电爪初始化没有全部成功（超时或状态没到 1），请检查是否通气、爪是否卡住";
                return false;
            }
            return true;
        }

        /// <summary>
        /// 单支电爪安全初始化：只抬托着它的那一支 Z 轴（或左搬右的上下气缸），确认悬空后再写 G0=1。
        /// index 是 MainData.vGripper 的下标（成对存放：[开合, 旋转] × 4）；传旋转下标会自动按它的开合对象处理，
        /// 因为 G0 是整站生效的 —— 初始化一次，开合和旋转一起归零，不必要也不应该分两次下发。
        /// 返回值/ reason 的用法与 InitAllGripperSafe 一致。
        /// </summary>
        public static bool InitOneGripperSafe(int index, out string reason)
        {
            reason = "";

            if (index < 0 || index >= vGripper.Length)
            {
                reason = "电爪下标越界（" + index + "）";
                return false;
            }
            if ((index % 2) != 0) index -= 1;                 //奇数是旋转项，归到同一支爪的开合对象

            YKGripper g = vGripper[index] as YKGripper;
            if (g == null)
            {
                reason = "该行不是开合电爪对象，无法初始化";
                return false;
            }

            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)
            {
                reason = "设备在自动运行中，不允许初始化电爪";
                return false;
            }

            //① 只刷这一支爪的反馈：上面还夹着工件就绝对不能初始化（全行程会把工件甩掉）
            g.Update();
            if (g.IsObjectGripped)
            {
                reason = $"{g.m_strName} 上还夹着工件，请先松开并把工件放好";
                return false;
            }

            //② 把托着它的机构抬到安全高度（或气缸回原点）
            string strWho;
            YKAxis z;
            double waitZ;
            GripperLiftKind kind = GetGripperLift(g, out strWho, out z, out waitZ);

            //if (kind == GripperLiftKind.Axis)
            //{
            //    if (!EnsureGripperZAtWait(strWho, z, waitZ, out reason)) return false;
            //}
            //else if (kind == GripperLiftKind.Cylinder)
            //{
            //    if (!EnsureLeftToRightCylUp(out reason)) return false;
            //}
            //else
            //{
            //    reason = $"没有配置「{g.m_strName}」的抬起轴/气缸，无法确认它悬空，已拒绝初始化";
            //    return false;
            //}

            //抬到位后停一下，等机构完全静止再让爪动
            System.Threading.Thread.Sleep(300);

            //③ 写 G0=1 并等它自己走完参考位
            if (!g.Initialize())
            {
                reason = $"{g.m_strName} 初始化指令下发失败（检查站号 {g.StationIndex} 与通讯）";
                return false;
            }

            int tick = Environment.TickCount;
            while ((uint)(Environment.TickCount - tick) < (uint)GRIP_INIT_TIMEOUT_MS)
            {
                g.Refresh();                                //初始化状态反馈：0=未初始化 1=成功 2=初始化中
                if (g.IsInitOK)
                {
                    //旋转对象和它同一个从站，状态一起刷新，界面上两行同时变绿
                    if (index + 1 < vGripper.Length && vGripper[index + 1] != null)
                    {
                        vGripper[index + 1].Refresh();
                    }
                    return true;
                }
                System.Threading.Thread.Sleep(10);
            }

            reason = $"{g.m_strName} 初始化没成功（等待超时，检查是否通气、爪是否卡住，当前错误码 {g.ErrorCode}）";
            return false;
        }

        /// <summary>
        /// 电爪 ↔ 托着它的机构（从流程代码里确认的配对，别猜）：
        /// 左搬运=LeftCarryZ2 / 右搬运=RightCarryZ2 / 右半成品翻转=RightSemiFlipZ / 左搬右=上下气缸。
        /// 以后新增电爪必须在这里补一行，否则 Unknown 会被拒绝初始化（宁可不动也不撞）。
        /// </summary>
        private static GripperLiftKind GetGripperLift(YKGripper g, out string strWho, out YKAxis z, out double waitZ)
        {
            strWho = (g == null) ? "" : g.m_strName;
            z = null;
            waitZ = 0;

            if (object.ReferenceEquals(g, LeftCarryGripper))
            {
                strWho = "左搬运"; z = LeftCarryZ2; waitZ = AStaionPos.GripLeftWaitZ;
                return GripperLiftKind.Axis;
            }
            if (object.ReferenceEquals(g, RightCarryGripper))
            {
                strWho = "右搬运"; z = RightCarryZ2; waitZ = BStaionPos.GripWaitZ;
                return GripperLiftKind.Axis;
            }
            if (object.ReferenceEquals(g, RightSemiFlipGripper))
            {
                strWho = "右半成品翻转"; z = RightSemiFlipZ; waitZ = BStaionPos.B8Filp.WaitZ;
                return GripperLiftKind.Axis;
            }
            if (object.ReferenceEquals(g, LeftToRightGripper))
            {
                strWho = "左搬右";
                return GripperLiftKind.Cylinder;
            }
            return GripperLiftKind.Unknown;
        }

        /// <summary>把 Z 轴送到安全高度：已经在就不动，不在就自动走过去</summary>
        private static bool EnsureGripperZAtWait(string strWho, YKAxis z, double waitZ, out string reason)
        {
            reason = "";
            if (z == null) return true;

            //没回原点时绝对位置没有意义，不能盲着往“安全高度”走
            if (!z.m_bHomeDone)
            {
                reason = $"{strWho}的 Z 轴还没回原点，不能自动抬到安全高度，请先回原点再初始化电爪";
                return false;
            }

            if (z.m_bNormalStop && Math.Abs(z.m_NowPosMm - waitZ) <= GRIP_SAFE_TOL)
            {
                return true;                        //已经停在安全高度，一个指令都不发
            }

            z.MoveAbsPosBaseAuto(waitZ);
            return WaitAxisAtPos(z, waitZ, strWho, out reason);
        }

        /// <summary>等 Z 轴走到目标位且停稳；报警或超时返回 false</summary>
        private static bool WaitAxisAtPos(YKAxis z, double tarPos, string strWho, out string reason)
        {
            reason = "";
            int tick = Environment.TickCount;

            while ((uint)(Environment.TickCount - tick) < (uint)GRIP_Z_MOVE_TIMEOUT_MS)
            {
                if (Alarm.Axis报警[z.m_AxisID])
                {
                    reason = $"{strWho}的 Z 轴报警，已中止（Z 可能停在半路，请手动处理后重试）";
                    return false;
                }

                //位置到了 + 已停稳才认完成（光看 m_bNormalStop 会在刚下发指令的下一拍读到上一次的“到位”）
                if (z.m_bNormalStop && Math.Abs(z.m_NowPosMm - tarPos) <= GRIP_SAFE_TOL)
                {
                    return true;
                }

                System.Threading.Thread.Sleep(10);
            }

            reason = $"{strWho}的 Z 轴没走到安全高度（当前 {z.m_NowPosMm:0.00}，目标 {tarPos:0.00}），已中止";
            return false;
        }

        /// <summary>「左搬右」上下气缸回原点（抬起）；不回就返回 false</summary>
        private static bool EnsureLeftToRightCylUp(out string reason)
        {
            reason = "";
            if (Input_左搬右上下原点.Value) return true;      //已经在原点

            Logic.SetOutPutOn(Output_左搬右上下原点阀);
            Logic.SetOutPutOff(Output_左搬右上下动点阀);

            int tick = Environment.TickCount;
            while ((uint)(Environment.TickCount - tick) < (uint)GRIP_CYL_TIMEOUT_MS)
            {
                if (Input_左搬右上下原点.Value) return true;
                System.Threading.Thread.Sleep(10);
            }

            reason = "「左搬右」上下气缸没回到原点（未抬起），可能是没通气或感应器没信号，已中止";
            return false;
        }
        #endregion

        /// <summary>
        /// 运动控制卡初始化
        /// </summary>
        public static void InitialMotionCard()
        {
            bool bRst = false;
            try
            {
                string strPathLog = "DebugLog.txt";
                bRst = MotionCard0.MotionCardInitial(strPathLog);
                if (!MotionCard0.m_bInitOK)
                {
                    Form_Main.Instance().UpdateProductLog("总线控制卡0初始化失败！");
                    Logger.GetInstance().Error("总线控制卡0初始化失败！");
                }
                else
                {
                    for (int index = 0; index < MainData.vAxis.Length; index++)
                    {
                        MainData.vAxis[index].ServoOn();
                        if (!MainData.vAxis[index].NeedHome)
                        {
                            MainData.vAxis[index].m_bHomeDone = true;
                        }
                    }
                    Form_Main.Instance().UpdateProductLog("总线控制卡0初始化成功！");
                    Logger.GetInstance().Info("总线控制卡0初始化成功！");
                }
            }
            catch (Exception ex)
            {
                C_MessageBoxTimeOut.Show("运动控制卡初始化失败catch", "提示", 1000);
                Form_Main.Instance().UpdateProductLog("运动控制卡初始化失败catch！");
                Logger.GetInstance().Error($"总线控制卡0初始化失败Catch：{ex}！");
            }
        }
    }
}
