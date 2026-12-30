using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace MotionCardDll
{
    public abstract class IMotionCard
    {
        public Int32 m_Mode;
        public Int32 m_CardId;//Card 号
        public string m_CardName;
        public Int32 m_StartAxisID;
        public Int32 m_TotalAxisNum;


        public IMotionCard()
        {
            m_Mode = 0;
            m_CardId = -1;
            m_CardName = "";
            m_StartAxisID = -1;
            m_TotalAxisNum = -1;
        }

        public IMotionCard(Int32 Mode, Int32 BoardId, string CardName, Int32 StartAxisID, Int32 TotalAxisNum)
        {
            m_Mode = Mode;
            m_CardId = BoardId;
            m_CardName = CardName;
            m_StartAxisID = StartAxisID;
            m_TotalAxisNum = TotalAxisNum;
        }

        /// <summary>
        /// 初始化运动控制卡PCI_20408C,PCI_8258
        /// </summary>
        /// <param name="Mode">连接模式：0自动，1自动</param>
        /// <param name="BoardId">板卡ID：0,1,2,3,4,。。。。。</param>
        /// <param name="Card_Name">板卡名称：204,208,8254,8258</param>
        /// <param name="StartAxisID">起始轴号</param>
        /// <param name="TotalAxisNum">全部轴数量</param>
        /// <param name="strPath">文件路径</param>
        /// <returns></returns>
        public abstract bool MotionCardInitial(string strPath);


        /// <summary>
        /// 初始化运动控制卡EMX100
        /// </summary>
        /// <returns></returns>
        //public abstract bool EMXInitial();
    }

    public  abstract class IAxis
    {
        public Int32 m_AxisID = -1;
        public string m_strName = "";
        public double m_Scale = 10;               //轴比例系数：？？Pulse/mm
        public int m_AxisType = 0;             //0:开环      1：闭环

        //需要保存的数据
        //轴参数默认值：新增轴 / ini 缺项时统一兜底，界面“应用默认参数”按钮也取这里
        public const double DEF_AccTime = 0.05;            //加速时间 (单位:秒)
        public const double DEF_DecTime = 0.05;            //减速时间 (单位:秒)
        public const double DEF_ManualRunSpeed = 30;       //手动速度 mm/s
        public const double DEF_AutoRunSpeed = 100;        //自动速度 mm/s
        public const double DEF_MaxSpeed = 300;            //最大速度 mm/s
        public const double DEF_MaxJerk = 10000;           //最大变加速度
        public const double DEF_AllowDeviation = 0.015;    //允许偏差 mm

        public double m_AccTime = DEF_AccTime;              //加速度时间 (单位:秒)
        public double m_DecTime = DEF_DecTime;		         //减速度时间
        public double m_AutoRunSpeed = DEF_AutoRunSpeed;    //自动运行速度 mm/s
        public double m_ManualRunSpeed = DEF_ManualRunSpeed;//手动运行速度 mm/s
        public double m_JogSpeed = 1.0;	             //点动速度 mm/s
        public double m_SPELPos = 2000;		         //软负极限
        public double m_SNELPos = -2000;	       	 //软正极限
        public double m_SpeedScale = 0.5;	       	 //速度比例系数

        //。。。。

        public double m_VS = 0.0;                 //启动速度mm/s
        public double m_VE = 0.0;                 //停止速度mm/s

        public double m_MaxSpeed = 2000;          //最大速度 mm/s 
        public double m_MaxJogSpeed = 500;		  //Jog最大速度mm/s

        public double m_NowPosMm = 0.0;          //轴 当前位置
        public double m_CommandPosMm = 0.0;      //轴 指令位置
        public double m_TarPosMm = 0.0;          //轴 目标位置
        public double m_AllowDeviation = DEF_AllowDeviation;  //允许偏差

        public int m_AlmNo = -1;                    //报警代码
        public int m_EncoderMode = 0;               //解码模式

        public double m_HomeHighSpeed = 50;  //回零高速    mm/s
        public double m_HomeLowSpeed = 5;    //回零低速（回零反找速度）  mm/s
        public ushort m_HomeMode = 0;    //回零方式
        public uint m_HomeDir;     //回零方向
        public double m_HomeOffset;  //回零偏移  mm/s
        public double m_HomeAccTime = 0.05;    //回零加速时间
        public double m_HomeDecTime = 0.05;    //回零减速时间

        ////Motion IO Status 
        public bool ALM = false;     //0报警
        public bool PEL = false;     //1硬件正限位异常  false：未碰到  true：碰到极限
        public bool NEL = false;     //2硬件软限位异常
        public bool ORG = false;     //3硬件原点      
        public bool EMG = false;     //4急停信号
        public bool EZ = false;      //5 Z向信号
        public bool INP = false;     //6到位信号
        public bool SVON = false;    //7使能  
        public bool SPEL = false;    //11软正限位
        public bool SNEL = false;    //12软负限位

        //回零完成标志
        public bool m_bHomeDone = false;         //标志位：回零完成
        //外部逻辑中使用
        public bool m_bStop = false;             //停止状态 ：停止中
        public bool m_bNormalStop = false;       //停止状态 ：根据MotionStatus的信号综合得出,且为“正常停止信号”

        public bool m_bInTarPos = false;         //标志位：在目标位置(带 m_bNormalStop 状态)
        public bool m_bInZeroPos = false;        //标志位：在零位置(带 m_bNormalStop 状态)
        public bool m_bInCommandPos = false;     //标志位：在指令位置(带 m_bNormalStop 状态)


        public bool OldAlarm = false;   //记录旧的状态信号，用于计算上升沿
        public bool OldSvOn = true;
        public bool OldPEL = false;
        public bool OldNEL = false;
        public bool OldSPEL = false;
        public bool OldSNEL = false;

        //定义常量
        public const int SOn = 1;
        public const int SOff = 0;

        public IAxis()
        { }

        public IAxis(int nAxisID)
        {
            m_AxisID = nAxisID;
            m_MaxSpeed = 2000;
            m_MaxJogSpeed = 200;
            m_VS = 0.0;
            m_VE = 0.0;
        }


        /// <summary>
        /// 设置参数到板卡
        /// </summary>
        public abstract bool SetParaToCard();

        /// <summary>
        /// 从板卡读取参数
        /// </summary>
        /// <returns></returns>
        public abstract bool GetParaFromCard();



        /// <summary>
        /// 绝对运动：基于自动速度
        /// </summary>
        /// <param name="TargetPosMm"></param>
        /// <returns></returns>
        public abstract bool MoveAbsPosBaseAuto(double TargetPosMm);

        /// <summary>
        /// 相对运动：基于自动速度
        /// </summary>
        /// <param name="Distance"></param>
        /// <returns></returns>
        public abstract bool MoveRelPosBaseAuto(double Distance);

        /// <summary>
        /// 绝对运动：基于手动速度
        /// </summary>
        /// <param name="TargetPosMm"></param>
        /// <returns></returns>
        public abstract bool MoveAbsPosBaseManual(double TargetPosMm);

        /// <summary>
        /// 相对运动：基于手动速度
        /// </summary>
        /// <param name="Distance"></param>
        /// <returns></returns>
        public abstract bool MoveRelPosBaseManual(double Distance);

        /// <summary>
        /// 设置轴当前位置
        /// </summary>
        /// <param name="PosMm"></param>
        /// <returns></returns>
        public abstract bool SetPosition(double PosMm);

        /// <summary>
        /// 获取轴的当前位置
        /// </summary>
        /// <returns></returns>
        public abstract double GetCurrentPos();

        /// <summary>
        /// 获取轴的目标位置
        /// </summary>
        /// <returns></returns>
        public abstract double GetTargetPos();

        /// <summary>
        /// 停止
        /// </summary>
        /// <returns></returns>
        public abstract bool StopMove();

        /// <summary>
        /// 急停
        /// </summary>
        /// <returns></returns>
        public abstract bool EMGStop();

        /// <summary>
        /// 伺服 使能
        /// </summary>
        /// <returns></returns>
        public abstract bool ServoOn();

        /// <summary>
        /// 伺服 掉使能
        /// </summary>
        /// <returns></returns>
        public abstract bool ServoOff();

        /// <summary>
        /// 回零
        /// </summary>
        /// <returns></returns>
        public abstract bool HomeMove();

        /// <summary>
        /// 获取轴的IO状态
        /// </summary>
        /// <returns></returns>
        public abstract bool GetIOStatus();

        /// <summary>
        /// 获取轴的当前运行状态
        /// </summary>
        /// <returns></returns>
        public abstract bool GetStatus();

        /// <summary>
        /// 获取正限位（硬限位、软限位）的上升沿信号
        /// </summary>
        /// <returns></returns>
        public abstract bool GetPELRise();

        /// <summary>
        /// 获取负限位（硬限位、软限位）的上升沿信号
        /// </summary>
        /// <returns></returns>
        public abstract bool GetNELRise();

        /// <summary>
        /// 获取报警信号的上升沿信号
        /// </summary>
        /// <returns></returns>
        public abstract bool GetAlarmRise();

        /// <summary>
        /// 获取 使能信号 的下降沿信号
        /// </summary>
        /// <returns></returns>
        public abstract bool GetSvOnFall();

        /// <summary>
        ///  软限位 失能
        /// </summary>
        /// <returns></returns>
        public abstract bool DisableSoftLimit();

        /// <summary>
        /// 软限位 使能
        /// </summary>
        /// <returns></returns>
        public abstract bool EnableSoftLimit();

        /// <summary>
        /// 清除轴的停止原因
        /// </summary>
        /// <returns></returns>
        public abstract bool ResetAxisStopReason();

        /// <summary>
        /// 读取轴的速度，位置参数
        /// </summary>
        /// <param name="strpath"></param>
        /// <returns></returns>
        public abstract bool ReadPara(string strpath);

        /// <summary>
        /// 保存轴的速度，位置参数
        /// </summary>
        /// <param name="strpath"></param>
        /// <returns></returns>
        public abstract bool WritePara(string strpath);
    }

    public abstract class IInput
    {
        public IInput()
        {

        }

        public abstract int ReadInput();
    }

    public abstract class IOutput
    {
        protected int m_CardId = -1;

        //定义常量
        public const int OutputOn = 1;
        public const int OutputOff = 0;

        public IOutput()
        {

        }

        public abstract bool WriteOutputOn();
        public abstract bool WriteOutputOff();
        public abstract int ReadOutput();
    }

    public abstract class ITrig
    {
        
        public ITrig()
        {

        }

        /// <summary>
        /// 手动触发
        /// </summary>
        public abstract void ManualTriger();
        
        /// <summary>
        /// 获取触发次数
        /// </summary>
        /// <param name="trgCnt"></param>
        /// <returns></returns>
        public abstract bool GetTrigerCnt(ref Int32 trgCnt);

        /// <summary>
        /// 复位触发计数
        /// </summary>
        /// <param name="boardID">卡号</param>
        /// <param name="ch">触发输出通道</param>
        /// <returns></returns>
        public abstract bool ResetTrigerCnt();

    }

    public abstract class IBufferMove
    {
        public Int32 m_BufID = -1;

        public IBufferMove()
        { }


        //点表运动参数设置
        /// <summary>
        /// 点表运动参数设置
        /// </summary>
        /// <param name="BoardID">轴号</param>
        /// <param name="BufID">两组点表BufferID</param>
        /// <param name="dimension">几维插补最多六轴</param>
        /// <param name="PosArr">压入点表的点数</param>
        /// <param name="Ve">结束速度</param>
        /// <param name="Vm">最大速度</param>
        /// <param name="Acc">加速度</param>
        /// <param name="Dec">减速度</param>
        /// <returns></returns>
        public abstract bool MotionSetMoveBuf(Int32 dimension, ref Int32[] PosArr, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn);
        // 点表使能
        /// <summary>
        /// 贴合点表参数设置
        /// </summary>
        /// <param name="dimension"></param>
        /// <param name="axisArr"></param>
        /// <param name="Vs"></param>
        /// <param name="Sfactor"></param>
        /// <returns></returns>
        public abstract bool MotionEnbleBuffer(Int32 dimension, ref Int32[] AxisArr, Int32 Vs, double Sfactor);
        //点表运动开始
        /// <summary>
        ///点表运动开始
        /// </summary>
        /// <param name="BufID">两组点表buffid</param>
        /// <returns></returns>
        public abstract bool MotionBufMoveStart();
        //获取点表状态
        /// <summary>
        /// 获取点表状态
        /// </summary>
        /// <param name="BoardID">卡号</param>
        /// <param name="BufID">两组点表buffid</param>
        /// <param name="status">点表运动状态</param>
        /// <param name="usgSpace">点表buff已用的空间buffer</param>
        /// <returns></returns>
        public abstract bool MotionBufWorkDone(ref Int32 status, ref Int32 usgSpace);
        //停止点表运动
        /// <summary>
        /// 停止点表运动
        /// </summary>
        /// <param name="BoardID">卡号</param>
        /// <param name="BufID">两组点表运动Buffid</param>
        /// <returns></returns>
        public abstract bool MotionBufMoveStop();

        //重置BufferMove
        public abstract bool ResetBuf();


        //已知圆心和角度进行点表参设设置
        /// <summary>
        /// 已知圆心和角度进行点表参设设置
        /// </summary>
        /// <param name="BoardID"></param>
        /// <param name="BufID"></param>
        /// <param name="Angle"></param>
        /// <param name="CenterY"></param>
        /// <param name="CenterX"></param>
        /// <param name="PosArr"></param>
        /// <param name="Ve"></param>
        /// <param name="Vm"></param>
        /// <param name="Acc"></param>
        /// <param name="Dec"></param>
        /// <param name="IsOutput"></param>
        /// <param name="doChannel"></param>
        /// <param name="doOn"></param>
        /// <returns></returns>
        public abstract bool Arc2MotionSetMoveBuf(ref Int32[] AxisArr, double IAngle, double CenterY, double CenterX, ref Int32[] PosArr, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn);
        //已知圆心和终止点，圆弧插补
        /// <summary>
        /// 已知圆心和终止点，圆弧插补
        /// </summary>
        /// <param name="IAngle"></param>
        /// <param name="CenterY"></param>
        /// <param name="CenterX"></param>
        /// <param name="EndX"></param>
        /// <param name="EndY"></param>
        /// <param name="Dir"></param>
        /// <param name="PosArr"></param>
        /// <param name="Ve"></param>
        /// <param name="Vm"></param>
        /// <param name="Acc"></param>
        /// <param name="Dec"></param>
        /// <param name="IsOutput"></param>
        /// <param name="doChannel"></param>
        /// <param name="doOn"></param>
        /// <returns></returns>
        /// ref Int32[] PosArr
        public abstract bool A2CEMotionSetMoveBuf(ref Int32[] AxisArr, double CenterY, double CenterX, ref Int32[] PosArr, Int32 Dir, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn);
        //点胶点表运动功能并进行相关参数设置
        /// <summary>
        /// 点胶点表运动功能并进行相关参数设置
        /// </summary>
        /// <param name="BoardID">卡号</param>
        /// <param name="BufID">两组点表buffId</param>
        /// <param name="dimension">几维插补</param>
        /// <param name="axisArr">点的数组</param>
        /// <param name="Vs">点表运动的起始速度</param>
        /// <param name="Sfactor">S速度因子</param>
        /// <param name="BlendDist">混合距离</param>
        /// <returns></returns>
        public abstract int DispenseMotionSetEnbleBuffer(Int32 dimension, ref Int32[] axisArr, Int32 Vs, double Sfactor, double BlendDist);

    }

    public class IniOperate
    {
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string defVal, StringBuilder retVal, int size, string filePath);
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);


        /// <summary>
        /// 读取,返回值string
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key"> 键名 </param>
        /// <param name="path"> 路径</param>
        /// <returns></returns>
        public static string Read_string(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            return temp.ToString();
        }
        /// <summary>
        /// 读取,返回值bool
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public static bool Read_bool(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            return Convert.ToBoolean(temp.ToString());
        }
        /// <summary>
        /// 读取,返回值int
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public static int Read_int(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            return Convert.ToInt16(temp.ToString());
        }
        /// <summary>
        /// 读取,返回值double
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public static double Read_double(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            return Convert.ToDouble(temp.ToString());
        }

        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名 </param>
        /// <param name="value">键值</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public static int Write(string section, string key, string value, string filePath)
        {
            long Ret = WritePrivateProfileString(section, key, value, filePath);
            return (int)Ret;
        }


    }
}
