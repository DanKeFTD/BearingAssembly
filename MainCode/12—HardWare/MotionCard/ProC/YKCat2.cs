
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;


namespace YKCat2
{
	#region 数据类型
	#endregion

	#region 结构体定义
	/// <summary>
	/// 函数返回值定义
	/// </summary>
    public enum RetCode
    {
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        RET_OK = 0, 
        
        /// <summary>
        /// 实时服务进程启动失败
        /// </summary>
        [Description("实时服务进程启动失败")]
        RET_LOAD = 1, 
        
        /// <summary>
        /// 未和ProR连接成功
        /// </summary>
        [Description("未和ProR连接成功")]
        RET_SYS = 2, 
        
        /// <summary>
        /// 实时服务共享内存打开失败
        /// </summary>
        [Description("实时服务共享内存打开失败")]
        RET_RUNTIME = 3, 
        
        /// <summary>
        /// 和控制台连接失败，检查ProR是否已经打开
        /// </summary>
        [Description("和控制台连接失败，检查ProR是否已经打开")]
        RET_CONSOLE = 4, 
        
        /// <summary>
        /// 文件(YKCat2.dll)校验出错。文件可能损坏，重新安装ProCon
        /// </summary>
        [Description("文件(YKCat2.dll)校验出错。文件可能损坏，重新安装ProCon")]
        RET_CRC = 5, 
        
        /// <summary>
        /// 网关超时,已废弃
        /// </summary>
        [Description("网关超时,已废弃")]
        RET_GW_TIMOUT = 6, 
        
        /// <summary>
        /// 多语言文件加载错误
        /// </summary>
        [Description("多语言文件加载错误")]
        RET_TEXT = 7, 
        
        /// <summary>
        /// 授权权限不够，在ProR中可查看授权列表信息。
        /// </summary>
        [Description("授权权限不够，在ProR中可查看授权列表信息。")]
        RET_LIC = 8, 
        
        /// <summary>
        /// 字符串中存在中文字符。日志文件/实时程序文件中不能含有中文字符。
        /// </summary>
        [Description("字符串中存在中文字符。日志文件/实时程序文件中不能含有中文字符。")]
        RET_CHN = 9, 
        
        /// <summary>
        /// 实时系统没有启动
        /// </summary>
        [Description("实时系统没有启动")]
        RET_RTOS = 10, 
        
        /// <summary>
        /// 系统对齐错误，从安装目录更新库文件(.h .dll)到应用程序
        /// </summary>
        [Description("系统对齐错误，从安装目录更新库文件(.h .dll)到应用程序")]
        RET_SYS_ALIGN = 11, 
        
        /// <summary>
        /// Runtime已经退出或者重启，请重新连接
        /// </summary>
        [Description("Runtime已经退出或者重启，请重新连接")]
        RET_EXIT = 12, 
        
        /// <summary>
        /// 主站节点未启用
        /// </summary>
        [Description("主站节点未启用")]
        RET_NODE_ENA = 13, 
        
        /// <summary>
        /// 加载实时程序失败
        /// </summary>
        [Description("加载实时程序失败")]
        RET_NOTIME = 14, 
        
        /// <summary>
        /// 指定节点未运行
        /// </summary>
        [Description("指定节点未运行")]
        RET_NODE_BCD = 15, 
        
        /// <summary>
        /// 输入参数非法
        /// </summary>
        [Description("输入参数非法")]
        RET_PARA = 16, 
        
        /// <summary>
        /// 不支持的功能
        /// </summary>
        [Description("不支持的功能")]
        RET_FUN = 17, 
        
        /// <summary>
        /// 内存分配失败
        /// </summary>
        [Description("内存分配失败")]
        RET_DYNC_MALLOC = 18, 
        
        /// <summary>
        /// 系统冷复位后需重启应用程序
        /// </summary>
        [Description("系统冷复位后需重启应用程序")]
        RET_COLD_ERR = 19, 
        
        /// <summary>
        /// 非法的浮点数
        /// </summary>
        [Description("非法的浮点数")]
        RET_INVALID_DOUBLE = 20, 
        
        /// <summary>
        /// 使用了不用版本的API库，更新ProCon时请同步更新YKCat2.dll到运行程序目录下
        /// </summary>
        [Description("使用了不用版本的API库，更新ProCon时请同步更新YKCat2.dll到运行程序目录下")]
        RET_API_VER = 21, 
        
        /// <summary>
        /// 总线未初始化完成，在ProR中查看总线日志及当前报警。
        /// </summary>
        [Description("总线未初始化完成，在ProR中查看总线日志及当前报警。")]
        RET_EBUS = 100, 
        
        /// <summary>
        /// SDO列表溢出
        /// </summary>
        [Description("SDO列表溢出")]
        RET_SDO_OV = 101, 
        
        /// <summary>
        /// SDO 站号非法
        /// </summary>
        [Description("SDO 站号非法")]
        RET_SDO_U = 102, 
        
        /// <summary>
        /// SDO 对象字典不存在或者不可读写
        /// </summary>
        [Description("SDO 对象字典不存在或者不可读写")]
        RET_SDO_OD = 103, 
        
        /// <summary>
        /// 轴正在使用中
        /// </summary>
        [Description("轴正在使用中")]
        RET_BUSY = 200, 
        
        /// <summary>
        /// 驱动器未使能
        /// </summary>
        [Description("驱动器未使能")]
        RET_READY = 201, 
        
        /// <summary>
        /// 已经到硬限位
        /// </summary>
        [Description("已经到硬限位")]
        RET_LIMIT_H = 202, 
        
        /// <summary>
        /// 已经到软限位
        /// </summary>
        [Description("已经到软限位")]
        RET_LIMIT_S = 203, 
        
        /// <summary>
        /// 轴序号不存在
        /// </summary>
        [Description("轴序号不存在")]
        RET_AXIS_INDEX = 204, 
        
        /// <summary>
        /// 已废弃
        /// </summary>
        [Description("已废弃")]
        RET_ADVANCE = 205, 
        
        /// <summary>
        /// 运动模式不匹配
        /// </summary>
        [Description("运动模式不匹配")]
        RET_MODE_MISMATCH = 206, 
        
        /// <summary>
        /// 此功能需要轴切换成CSP模式
        /// </summary>
        [Description("此功能需要轴切换成CSP模式")]
        RET_CIA_CSP = 207, 
        
        /// <summary>
        /// 连续运动缓冲区内无数据
        /// </summary>
        [Description("连续运动缓冲区内无数据")]
        RET_CONTI_DATA = 300, 
        
        /// <summary>
        /// 单轴连续运动缓冲区溢出
        /// </summary>
        [Description("单轴连续运动缓冲区溢出")]
        RET_CONTI_OV = 301, 
        
        /// <summary>
        /// 主轴模式已启用，禁用此功能
        /// </summary>
        [Description("主轴模式已启用，禁用此功能")]
        RET_FOLLOW_MASTER = 302, 
        
        /// <summary>
        /// 凸轮主轴位置要求单调增加
        /// </summary>
        [Description("凸轮主轴位置要求单调增加")]
        RET_CAM_MPOS = 303, 
        
        /// <summary>
        /// 联动轴不在同一个主站内
        /// </summary>
        [Description("联动轴不在同一个主站内")]
        RET_NODE_UNI = 304, 
        
        /// <summary>
        /// 坐标系已初始化
        /// </summary>
        [Description("坐标系已初始化")]
        RET_CRD_INIT = 400, 
        
        /// <summary>
        /// 坐标系未初始化
        /// </summary>
        [Description("坐标系未初始化")]
        RET_CRD_DEINIT = 401, 
        
        /// <summary>
        /// 坐标系轴序号重复
        /// </summary>
        [Description("坐标系轴序号重复")]
        RET_CRD_REPEAT = 402, 
        
        /// <summary>
        /// 坐标系运行中
        /// </summary>
        [Description("坐标系运行中")]
        RET_CRD_ACTIVE = 403, 
        
        /// <summary>
        /// 坐标系缓冲区已满，缓冲区容量4096
        /// </summary>
        [Description("坐标系缓冲区已满，缓冲区容量4096")]
        RET_CRD_FULL = 404, 
        
        /// <summary>
        /// 坐标系内的轴有报警
        /// </summary>
        [Description("坐标系内的轴有报警")]
        RET_CRD_AXIS = 405, 
        
        /// <summary>
        /// 坐标系有报警
        /// </summary>
        [Description("坐标系有报警")]
        RET_CRD_WARN = 406, 
        
        /// <summary>
        /// 坐标系内的轴处于单轴运行模式
        /// </summary>
        [Description("坐标系内的轴处于单轴运行模式")]
        RET_CRD_SINGLE = 407, 
        
        /// <summary>
        /// 坐标系绑定的轴需要在CSP模式下
        /// </summary>
        [Description("坐标系绑定的轴需要在CSP模式下")]
        RET_CRD_CSP = 408, 
        
        /// <summary>
        /// 坐标系外轴和内部轴重合
        /// </summary>
        [Description("坐标系外轴和内部轴重合")]
        RET_CRD_REPEAT2 = 409, 
        
        /// <summary>
        /// 坐标系暂停中
        /// </summary>
        [Description("坐标系暂停中")]
        RET_CRD_PAUSE = 410, 
        
        /// <summary>
        /// 有相对指令不支持暂停模式
        /// </summary>
        [Description("有相对指令不支持暂停模式")]
        RET_CRD_INC = 411, 
        
        /// <summary>
        /// 坐标系正在减速停止
        /// </summary>
        [Description("坐标系正在减速停止")]
        RET_CRD_STOPPING = 412, 
        
        /// <summary>
        /// 龙门从轴不能加在轴列表中
        /// </summary>
        [Description("龙门从轴不能加在轴列表中")]
        RET_CRD_GANTRY = 413, 
        
        /// <summary>
        /// 在螺距补偿禁用状态下更新配置
        /// </summary>
        [Description("在螺距补偿禁用状态下更新配置")]
        RET_PITCH_ENA = 500, 
        
        /// <summary>
        /// 螺距补偿和2D补偿不能同时启用
        /// </summary>
        [Description("螺距补偿和2D补偿不能同时启用")]
        RET_PITCH_REPEAT = 501, 
        
        /// <summary>
        /// 补偿值大于了间距的20%
        /// </summary>
        [Description("补偿值大于了间距的20%")]
        RET_PITCH_DATA = 502, 
        
        /// <summary>
        /// 禁止在伺服Ready下启用/禁用机械补偿
        /// </summary>
        [Description("禁止在伺服Ready下启用/禁用机械补偿")]
        RET_PITCH_DRV = 503, 
        
        /// <summary>
        /// 补偿功能已启用，禁用此功能
        /// </summary>
        [Description("补偿功能已启用，禁用此功能")]
        RET_COMPENSATION = 504, 
        
        /// <summary>
        /// 位置比较器缓冲区队列已满，在空闲数量大于0时写入比较数据
        /// </summary>
        [Description("位置比较器缓冲区队列已满，在空闲数量大于0时写入比较数据")]
        RET_QUENE_OV = 600, 
        
        /// <summary>
        /// 固定模式的位置比较器，开始比较后不能再写入数据
        /// </summary>
        [Description("固定模式的位置比较器，开始比较后不能再写入数据")]
        RET_QUENE_FIX = 601, 
        
        /// <summary>
        /// 元件类型错误
        /// </summary>
        [Description("元件类型错误")]
        RET_ELEM_TYPE = 700, 
        
        /// <summary>
        /// 元件序号错误
        /// </summary>
        [Description("元件序号错误")]
        RET_ELEM_INDEX = 701, 
        
        /// <summary>
        /// 元件内存错误
        /// </summary>
        [Description("元件内存错误")]
        RET_ELEM_MEM = 702, 
        
        /// <summary>
    /// 自定义算法缓冲区溢出
    /// </summary>
        [Description("自定义算法缓冲区溢出")]
        RET_UMOTION_OV = 750
    };

	/// <summary>
	/// 系统定义
	/// </summary>
    public enum SysDefine
    {
        /// <summary>
        /// 魔数
        /// </summary>
        [Description("魔数")]
        MAGIC_FLAG = 0x13575A5A
    };

	/// <summary>
	/// 主站选择
	/// </summary>
    public enum YKM_NODE
    {
        /// <summary>
        /// 主站A
        /// </summary>
        [Description("主站A")]
        ECAT_A = 0, 
        
        /// <summary>
        /// 主站B
        /// </summary>
        [Description("主站B")]
        ECAT_B = 1, 
        
        /// <summary>
        /// 主站C
        /// </summary>
        [Description("主站C")]
        ECAT_C = 2, 
        
        /// <summary>
        /// 主站D
        /// </summary>
        [Description("主站D")]
        ECAT_D = 3, 
        
        /// <summary>
        /// 节点E
        /// </summary>
        [Description("节点E")]
        NODE_E = 4, 
        
        /// <summary>
        /// 节点F
        /// </summary>
        [Description("节点F")]
        NODE_F = 5, 
        
        /// <summary>
        /// 节点G
        /// </summary>
        [Description("节点G")]
        NODE_G = 6, 
        
        /// <summary>
        /// 节点H
        /// </summary>
        [Description("节点H")]
        NODE_H = 7
    };

	/// <summary>
	/// 轴物理层类型
	/// </summary>
    public enum YKM_AxisPhy
    {
        /// <summary>
        /// 虚拟轴
        /// </summary>
        [Description("虚拟轴")]
        VIRTUAL = 0, 
        
        /// <summary>
        /// 总线轴
        /// </summary>
        [Description("总线轴")]
        ETHERCAT = 1, 
        
        /// <summary>
        /// 脉冲轴
        /// </summary>
        [Description("脉冲轴")]
        PULSE = 2
    };

	/// <summary>
	/// 运动错误代码
	/// </summary>
    public enum YKM_MC_ERROR
    {
        /// <summary>
        /// 无错误
        /// </summary>
        [Description("无错误")]
        MC_ERROR_OK = 0, 
        
        /// <summary>
        /// 通道不存在
        /// </summary>
        [Description("通道不存在")]
        MC_ERROR_CH = 1, 
        
        /// <summary>
        /// 轴未上电
        /// </summary>
        [Description("轴未上电")]
        MC_ERROR_READY = 2, 
        
        /// <summary>
        /// 硬限位
        /// </summary>
        [Description("硬限位")]
        MC_ERROR_LIMIT_HADR = 3, 
        
        /// <summary>
        /// 软限位
        /// </summary>
        [Description("软限位")]
        MC_ERROR_LIMIT_SOFT = 4, 
        
        /// <summary>
        /// 位置跟随误差过大
        /// </summary>
        [Description("位置跟随误差过大")]
        MC_ERROR_FOLLOW = 5, 
        
        /// <summary>
        /// 规划完成后，反馈位置在指定时间(默认3秒)内未到达指定范围内
        /// </summary>
        [Description("规划完成后，反馈位置在指定时间(默认3秒)内未到达指定范围内")]
        MC_ERROR_INP = 6, 
        
        /// <summary>
        /// 规划器超时
        /// </summary>
        [Description("规划器超时")]
        MC_PLANNER_1 = 7, 
        
        /// <summary>
        /// CSP给定速度异常
        /// </summary>
        [Description("CSP给定速度异常")]
        MC_ERROR_VEL = 8, 
        
        /// <summary>
        /// 驱动器发生报警
        /// </summary>
        [Description("驱动器发生报警")]
        MC_ERROR_DRVWARN = 9, 
        
        /// <summary>
        /// 驱动器PP模式发生错误
        /// </summary>
        [Description("驱动器PP模式发生错误")]
        MC_ERROR_DRVPP = 10, 
        
        /// <summary>
        /// 驱动器回原时发生错误6041.13=1
        /// </summary>
        [Description("驱动器回原时发生错误6041.13=1")]
        MC_ERROR_DRVHM = 11, 
        
        /// <summary>
        /// 驱动器控制模式不匹配
        /// </summary>
        [Description("驱动器控制模式不匹配")]
        MC_ERROR_MODE = 13, 
        
        /// <summary>
        /// 从轴已停止
        /// </summary>
        [Description("从轴已停止")]
        MC_ERROR_SLAVE_STOP = 14, 
        
        /// <summary>
        /// 转矩相关寄存器未加入到PDO中
        /// </summary>
        [Description("转矩相关寄存器未加入到PDO中")]
        MC_ERROR_TORQUE_PDO = 15, 
        
        /// <summary>
        /// 轴停止:YKM_SetStopConfig设置的DI输入有效
        /// </summary>
        [Description("轴停止:YKM_SetStopConfig设置的DI输入有效")]
        MC_ERROR_DI = 19, 
        
        /// <summary>
        /// 系统停止或热复位导致轴停止
        /// </summary>
        [Description("系统停止或热复位导致轴停止")]
        MC_ERROR_SYS = 20, 
        
        /// <summary>
        /// 回原点过程中，在指定距离内未找到限位开关
        /// </summary>
        [Description("回原点过程中，在指定距离内未找到限位开关")]
        MC_ERROR_HOME_LIMIT = 30, 
        
        /// <summary>
        /// 回原点过程中，在指定距离内未找到原点开关
        /// </summary>
        [Description("回原点过程中，在指定距离内未找到原点开关")]
        MC_ERROR_HOME_HOME = 31, 
        
        /// <summary>
        /// 回原点过程中，在指定距离内未找到探针
        /// </summary>
        [Description("回原点过程中，在指定距离内未找到探针")]
        MC_ERROR_HOME_PROBE = 32, 
        
        /// <summary>
        /// 35/37模式，不能在限位位置回原
        /// </summary>
        [Description("35/37模式，不能在限位位置回原")]
        MC_ERROR_HOME_3537 = 33, 
        
        /// <summary>
        /// 异常碰限位停止
        /// </summary>
        [Description("异常碰限位停止")]
        MC_ERROR_HOME_STOP1 = 34, 
        
        /// <summary>
        /// 正在运动中不能切换模式
        /// </summary>
        [Description("正在运动中不能切换模式")]
        MC_ERROR_MODE_ACTIVE = 35, 
        
        /// <summary>
        /// 轨迹运动错误
        /// </summary>
        [Description("轨迹运动错误")]
        MC_ERROR_PATH = 40, 
        
        /// <summary>
        /// 圆参数错误
        /// </summary>
        [Description("圆参数错误")]
        MC_ERROR_CIR = 41, 
        
        /// <summary>
        /// 坐标系中的轴有报警
        /// </summary>
        [Description("坐标系中的轴有报警")]
        MC_ERROR_CRD_AXIS = 42, 
        
        /// <summary>
        /// 坐标系内轴序号错误
        /// </summary>
        [Description("坐标系内轴序号错误")]
        MC_ERROR_CRD_AINDEX = 43, 
        
        /// <summary>
        /// 坐标系中的轴已在外部启动
        /// </summary>
        [Description("坐标系中的轴已在外部启动")]
        MC_ERROR_CRD_ACTIVE1 = 44, 
        
        /// <summary>
        /// 坐标系中的轴未到位
        /// </summary>
        [Description("坐标系中的轴未到位")]
        MC_ERROR_CRD_INPOS = 45, 
        
        /// <summary>
        /// 坐标系中的输出轴已经启动
        /// </summary>
        [Description("坐标系中的输出轴已经启动")]
        MC_ERROR_CRD_ACTIVE2 = 46, 
        
        /// <summary>
        /// 坐标系中辅助XY输出多次启用
        /// </summary>
        [Description("坐标系中辅助XY输出多次启用")]
        MC_ERROR_CRD_REPEAT = 47, 
        
        /// <summary>
        /// 坐标系中的轴未使能
        /// </summary>
        [Description("坐标系中的轴未使能")]
        MC_ERROR_CRD_READY = 48, 
        
        /// <summary>
        /// 坐标系编号无效
        /// </summary>
        [Description("坐标系编号无效")]
        MC_ERROR_CRD_INVALID = 49, 
        
        /// <summary>
        /// 坐标系轴已到限位
        /// </summary>
        [Description("坐标系轴已到限位")]
        MC_ERROR_CRD_LIMIT = 50, 
        
        /// <summary>
        /// 坐标系附加轴初始位置偏差过大
        /// </summary>
        [Description("坐标系附加轴初始位置偏差过大")]
        MC_ERROR_CRD_ADDI_POS = 51, 
        
        /// <summary>
        /// 需要开启CNC扩展坐标系选项
        /// </summary>
        [Description("需要开启CNC扩展坐标系选项")]
        MC_ERROR_CRD_CNC_EXT = 52, 
        
        /// <summary>
        /// 龙门轴编号配置错误
        /// </summary>
        [Description("龙门轴编号配置错误")]
        MC_ERROR_CRD_GANTRY_INDEX = 53, 
        
        /// <summary>
        /// CNC最多支持6个坐标系
        /// </summary>
        [Description("CNC最多支持6个坐标系")]
        MC_ERROR_CRD_CNC_NUM = 54, 
        
        /// <summary>
        /// 脉冲轴探针未配置
        /// </summary>
        [Description("脉冲轴探针未配置")]
        MC_PLS_PROBE_CONFIG = 60, 
        
        /// <summary>
        /// 二维补偿变化量超过了最高速度
        /// </summary>
        [Description("二维补偿变化量超过了最高速度")]
        MC_PITCH2D_VEL = 70, 
        
    };

	/// <summary>
	/// 运动曲线
	/// </summary>
    public enum YKM_MotionCurveType
    {
        /// <summary>
        /// S形
        /// </summary>
        [Description("S形")]
        YKM_MOTION_CURVE_S7 = 0, 
        
        /// <summary>
        /// 梯形
        /// </summary>
        [Description("梯形")]
        YKM_MOTION_CURVE_T7 = 1, 
        
        /// <summary>
        /// 5阶S形(未实现)
        /// </summary>
        [Description("5阶S形(未实现)")]
        YKM_MOTION_CURVE_SP = 1
    };

	/// <summary>
	/// 开关配置
	/// </summary>
    public enum YKM_SwitchType
    {
        /// <summary>
        /// 未设置
        /// </summary>
        [Description("未设置")]
        YKM_Switch_NONE = 0, 
        
        /// <summary>
        /// COE对象字典(总线轴专用)
        /// </summary>
        [Description("COE对象字典(总线轴专用)")]
        YKM_Switch_COE_REG = 1, 
        
        /// <summary>
        /// 全局IO编号
        /// </summary>
        [Description("全局IO编号")]
        YKM_Switch_GLOBAL_DIO = 2, 
        
        /// <summary>
        /// 本地IO编号(本地脉冲卡专用)
        /// </summary>
        [Description("本地IO编号(本地脉冲卡专用)")]
        YKM_Switch_LOCAL_DIO = 3, 
        
        /// <summary>
        /// 位置偏差(总线轴专用)
        /// </summary>
        [Description("位置偏差(总线轴专用)")]
        YKM_Switch_POSITION_ERROR = 4
    };

	/// <summary>
	/// 语言选择
	/// </summary>
    public enum YKM_LANGUAGE
    {
        /// <summary>
        /// 中文
        /// </summary>
        [Description("中文")]
        LNG_CHN = 0, 
        
    };

	/// <summary>
	/// 缓冲模式
	/// </summary>
    public enum YKM_BufferMode
    {
        /// <summary>
        /// 无效
        /// </summary>
        [Description("无效")]
        YKM_ABORTING = 0x0000, 
        
        /// <summary>
        /// 缓冲
        /// </summary>
        [Description("缓冲")]
        YKM_BUFFERED = 0x0001, 
        
        /// <summary>
        /// 以低速平滑
        /// </summary>
        [Description("以低速平滑")]
        YKM_BLENDING_LOW = 0x0002, 
        
        /// <summary>
        /// 以前段速平滑
        /// </summary>
        [Description("以前段速平滑")]
        YKM_BLENDING_PREV = 0x0003, 
        
        /// <summary>
        /// 以后段速平滑
        /// </summary>
        [Description("以后段速平滑")]
        YKM_BLENDING_NEXT = 0x0004, 
        
        /// <summary>
        /// 以高速平滑
        /// </summary>
        [Description("以高速平滑")]
        YKM_BLENDING_HIGH = 0x0005
    };

	/// <summary>
	/// 过渡方式
	/// </summary>
    public enum YKM_TransitionMode
    {
        /// <summary>
        /// 无约束
        /// </summary>
        [Description("无约束")]
        YKM_TRANS_NONE = 0x0000, 
        
        /// <summary>
        /// 弃用 启动速度约束
        /// </summary>
        [Description("弃用 启动速度约束")]
        YKM_START_VELOCITY = 0x0001, 
        
        /// <summary>
        /// 弃用 固定速度约束
        /// </summary>
        [Description("弃用 固定速度约束")]
        YKM_CONSTANT_VELOCITY = 0x0002, 
        
        /// <summary>
        /// 拐角距离
        /// </summary>
        [Description("拐角距离")]
        YKM_CORNER_DISTANCE = 0x0003, 
        
        /// <summary>
        /// 最大拐角误差
        /// </summary>
        [Description("最大拐角误差")]
        YKM_MAX_CORNER_DEVIATION = 0x0004, 
        
        /// <summary>
        /// 最大路径偏移
        /// </summary>
        [Description("最大路径偏移")]
        YKM_MAX_PATH_DEVIATION = 0x0005
    };

	/// <summary>
	/// 圆弧辅助点模式
	/// </summary>
    public enum YKM_CircularAuxMode
    {
        /// <summary>
        /// 指定圆弧上一点
        /// </summary>
        [Description("指定圆弧上一点")]
        YKM_CIRCULAR_BORDER = 0x0000, 
        
        /// <summary>
        /// 指定圆心
        /// </summary>
        [Description("指定圆心")]
        YKM_CIRCULAR_CENTER = 0x0001, 
        
    };

	/// <summary>
	/// 圆弧路径选择
	/// </summary>
    public enum YKM_CircularPathChoice
    {
        /// <summary>
        /// 顺时针，圆心模式使用
        /// </summary>
        [Description("顺时针，圆心模式使用")]
        YKM_CIRCULAR_CLOCKWISE = 0x0000, 
        
        /// <summary>
        /// 逆时针，圆心模式使用
        /// </summary>
        [Description("逆时针，圆心模式使用")]
        YKM_CIRCULAR_COUNTERCLOCKWISE = 0x0001, 
        
        /// <summary>
        /// 辅助点指定，辅助点模式使用
        /// </summary>
        [Description("辅助点指定，辅助点模式使用")]
        YKM_CIRCULAR_DEFINED_BY_AUX_POINT = 0x0002
    };

	/// <summary>
	/// 运动方向
	/// </summary>
    public enum YKM_DIRECTION
    {
        /// <summary>
        /// 未运动
        /// </summary>
        [Description("未运动")]
        YKM_DIRECTION_NONE = 0x0000, 
        
        /// <summary>
        /// 正方向运动
        /// </summary>
        [Description("正方向运动")]
        YKM_DIRECTION_POSITIVE = 0x0001, 
        
        /// <summary>
        /// 负方向运动
        /// </summary>
        [Description("负方向运动")]
        YKM_DIRECTION_NEGATIVE = 0x0002
    };

	/// <summary>
	/// 坐标系类型
	/// </summary>
    public enum YKM_GroupSystem
    {
        /// <summary>
        /// 轴坐标系
        /// </summary>
        [Description("轴坐标系")]
        YKM_COORDINATE_ACS = 0x0000, 
        
        /// <summary>
        /// XYR
        /// </summary>
        [Description("XYR")]
        YKM_COORDINATE_XYR = 0x0001, 
        
    };

	/// <summary>
	/// 回原点方式
	/// </summary>
    public enum YKM_HOME_MODE
    {
        /// <summary>
        /// 未定义
        /// </summary>
        [Description("未定义")]
        HOME_MODE_00 = 0, 
        
        /// <summary>
        /// 离开负限位后，第一个探针标记回原
        /// </summary>
        [Description("离开负限位后，第一个探针标记回原")]
        HOME_MODE_01 = 1, 
        
        /// <summary>
        /// 离开正限位后，第一个探针标记回原
        /// </summary>
        [Description("离开正限位后，第一个探针标记回原")]
        HOME_MODE_02 = 2, 
        
        /// <summary>
        /// 离开原点开关后，第一个探针标记回原(正向原点开关)
        /// </summary>
        [Description("离开原点开关后，第一个探针标记回原(正向原点开关)")]
        HOME_MODE_03 = 3, 
        
        /// <summary>
        /// 接触原点开关后，第一个探针标记回原(正向原点开关)
        /// </summary>
        [Description("接触原点开关后，第一个探针标记回原(正向原点开关)")]
        HOME_MODE_04 = 4, 
        
        /// <summary>
        /// 离开原点开关后，第一个探针标记回原(负向原点开关)
        /// </summary>
        [Description("离开原点开关后，第一个探针标记回原(负向原点开关)")]
        HOME_MODE_05 = 5, 
        
        /// <summary>
        /// 接触原点开关后，第一个探针标记回原(负向原点开关)
        /// </summary>
        [Description("接触原点开关后，第一个探针标记回原(负向原点开关)")]
        HOME_MODE_06 = 6, 
        
        /// <summary>
        /// 离开原点开关的负边沿后，第一个探针标记回原，初始正向运动
        /// </summary>
        [Description("离开原点开关的负边沿后，第一个探针标记回原，初始正向运动")]
        HOME_MODE_07 = 7, 
        
        /// <summary>
        /// 接触原点开关的负边沿后，第一个探针标记回原，初始正向运动
        /// </summary>
        [Description("接触原点开关的负边沿后，第一个探针标记回原，初始正向运动")]
        HOME_MODE_08 = 8, 
        
        /// <summary>
        /// 接触原点开关的正边沿后，第一个探针标记回原，初始正向运动
        /// </summary>
        [Description("接触原点开关的正边沿后，第一个探针标记回原，初始正向运动")]
        HOME_MODE_09 = 9, 
        
        /// <summary>
        /// 离开原点开关的正边沿后，第一个探针标记回原，初始正向运动
        /// </summary>
        [Description("离开原点开关的正边沿后，第一个探针标记回原，初始正向运动")]
        HOME_MODE_10 = 10, 
        
        /// <summary>
        /// 离开原点开关的正边沿后，第一个探针标记回原，初始负向运动
        /// </summary>
        [Description("离开原点开关的正边沿后，第一个探针标记回原，初始负向运动")]
        HOME_MODE_11 = 11, 
        
        /// <summary>
        /// 接触原点开关的正边沿后，第一个探针标记回原，初始负向运动
        /// </summary>
        [Description("接触原点开关的正边沿后，第一个探针标记回原，初始负向运动")]
        HOME_MODE_12 = 12, 
        
        /// <summary>
        /// 接触原点开关的负边沿后，第一个探针标记回原，初始负向运动
        /// </summary>
        [Description("接触原点开关的负边沿后，第一个探针标记回原，初始负向运动")]
        HOME_MODE_13 = 13, 
        
        /// <summary>
        /// 离开原点开关的负边沿后，第一个探针标记回原，初始负向运动
        /// </summary>
        [Description("离开原点开关的负边沿后，第一个探针标记回原，初始负向运动")]
        HOME_MODE_14 = 14, 
        
        /// <summary>
        /// 未实现
        /// </summary>
        [Description("未实现")]
        HOME_MODE_15 = 0, 
        
        /// <summary>
        /// 未实现
        /// </summary>
        [Description("未实现")]
        HOME_MODE_16 = 0, 
        
        /// <summary>
        /// 负限位下降沿
        /// </summary>
        [Description("负限位下降沿")]
        HOME_MODE_17 = 17, 
        
        /// <summary>
        /// 正限位下降沿
        /// </summary>
        [Description("正限位下降沿")]
        HOME_MODE_18 = 18, 
        
        /// <summary>
        /// 原点开关下降沿回原(正向原点开关)
        /// </summary>
        [Description("原点开关下降沿回原(正向原点开关)")]
        HOME_MODE_19 = 19, 
        
        /// <summary>
        /// 原点开关上升沿回原(正向原点开关)
        /// </summary>
        [Description("原点开关上升沿回原(正向原点开关)")]
        HOME_MODE_20 = 20, 
        
        /// <summary>
        /// 原点开关下降沿回原(负向原点开关)
        /// </summary>
        [Description("原点开关下降沿回原(负向原点开关)")]
        HOME_MODE_21 = 21, 
        
        /// <summary>
        /// 原点开关上升沿回原(负向原点开关)
        /// </summary>
        [Description("原点开关上升沿回原(负向原点开关)")]
        HOME_MODE_22 = 22, 
        
        /// <summary>
        /// 原点开关负边下降沿回原，初始正向运动
        /// </summary>
        [Description("原点开关负边下降沿回原，初始正向运动")]
        HOME_MODE_23 = 23, 
        
        /// <summary>
        /// 原点开关负边上升沿回原，初始正向运动
        /// </summary>
        [Description("原点开关负边上升沿回原，初始正向运动")]
        HOME_MODE_24 = 24, 
        
        /// <summary>
        /// 原点开关正边上升沿回原，初始正向运动
        /// </summary>
        [Description("原点开关正边上升沿回原，初始正向运动")]
        HOME_MODE_25 = 25, 
        
        /// <summary>
        /// 原点开关正边下降沿回原，初始正向运动
        /// </summary>
        [Description("原点开关正边下降沿回原，初始正向运动")]
        HOME_MODE_26 = 26, 
        
        /// <summary>
        /// 原点开关正边下降沿回原，初始负向运动
        /// </summary>
        [Description("原点开关正边下降沿回原，初始负向运动")]
        HOME_MODE_27 = 27, 
        
        /// <summary>
        /// 原点开关正边上升沿回原，初始负向运动
        /// </summary>
        [Description("原点开关正边上升沿回原，初始负向运动")]
        HOME_MODE_28 = 28, 
        
        /// <summary>
        /// 原点开关负边上升沿回原，初始负向运动
        /// </summary>
        [Description("原点开关负边上升沿回原，初始负向运动")]
        HOME_MODE_29 = 29, 
        
        /// <summary>
        /// 原点开关负边下降沿回原，初始负向运动
        /// </summary>
        [Description("原点开关负边下降沿回原，初始负向运动")]
        HOME_MODE_30 = 30, 
        
        /// <summary>
        /// 未实现
        /// </summary>
        [Description("未实现")]
        HOME_MODE_31 = 0, 
        
        /// <summary>
        /// 未实现
        /// </summary>
        [Description("未实现")]
        HOME_MODE_32 = 0, 
        
        /// <summary>
        /// 负向找探针
        /// </summary>
        [Description("负向找探针")]
        HOME_MODE_33 = 33, 
        
        /// <summary>
        /// 正向找探针
        /// </summary>
        [Description("正向找探针")]
        HOME_MODE_34 = 34, 
        
        /// <summary>
        /// 当前位置为原点
        /// </summary>
        [Description("当前位置为原点")]
        HOME_MODE_35 = 35, 
        
        /// <summary>
        /// 未实现
        /// </summary>
        [Description("未实现")]
        HOME_MODE_36 = 0, 
        
        /// <summary>
        /// 当前位置为原点
        /// </summary>
        [Description("当前位置为原点")]
        HOME_MODE_37 = 37
    };

	/// <summary>
	/// 编码器模式
	/// </summary>
    public enum YKM_ENCODER_MODE
    {
        /// <summary>
        /// 脉冲+方向
        /// </summary>
        [Description("脉冲+方向")]
        ENCODER_MODE_PD = 0, 
        
        /// <summary>
        /// 正反脉冲
        /// </summary>
        [Description("正反脉冲")]
        ENCODER_MODE_PN = 1, 
        
        /// <summary>
        /// 正交模式
        /// </summary>
        [Description("正交模式")]
        ENCODER_MODE_AB4 = 2
    };

	/// <summary>
	/// 比较器模式
	/// </summary>
    public enum YKM_COMPARE_MODE
    {
        /// <summary>
        /// 未设置
        /// </summary>
        [Description("未设置")]
        COMPARE_MODE_NONE = 0, 
        
        /// <summary>
        /// 固定位置
        /// </summary>
        [Description("固定位置")]
        COMPARE_MODE_FIX = 1, 
        
        /// <summary>
        /// 线性模式
        /// </summary>
        [Description("线性模式")]
        COMPARE_MODE_LINE = 2, 
        
        /// <summary>
        /// 先进先出
        /// </summary>
        [Description("先进先出")]
        COMPARE_MODE_FIFO = 3
    };

	/// <summary>
	/// 输入信号触发模式
	/// </summary>
    public enum YKM_TrigMode
    {
        /// <summary>
        /// 不启用
        /// </summary>
        [Description("不启用")]
        YKM_TRIGMODE_NONE = 0, 
        
        /// <summary>
        /// 上升沿
        /// </summary>
        [Description("上升沿")]
        YKM_TRIGMODE_UPEDGE = 1, 
        
        /// <summary>
        /// 下降沿
        /// </summary>
        [Description("下降沿")]
        YKM_TRIGMODE_DOWNEDGE = 2, 
        
        /// <summary>
        /// 高电平
        /// </summary>
        [Description("高电平")]
        YKM_TRIGMODE_HGIHLEVEL = 3, 
        
        /// <summary>
        /// 低电平
        /// </summary>
        [Description("低电平")]
        YKM_TRIGMODE_LOWLEVEL = 4, 
        
    };

	/// <summary>
	/// 示波器触发模式
	/// </summary>
    public enum YKM_TrigOSCType
    {
        /// <summary>
        /// 自由运行
        /// </summary>
        [Description("自由运行")]
        YKM_OSC_FREE = 0, 
        
        /// <summary>
        /// 手动触发
        /// </summary>
        [Description("手动触发")]
        YKM_OSC_MANUAL = 1, 
        
        /// <summary>
        /// 上升沿
        /// </summary>
        [Description("上升沿")]
        YKM_OSC_UPEDGE = 2, 
        
        /// <summary>
        /// 下降沿
        /// </summary>
        [Description("下降沿")]
        YKM_OSC_DOWNEDGE = 3, 
        
        /// <summary>
        /// 高电平
        /// </summary>
        [Description("高电平")]
        YKM_OSC_HIGHLEVEL = 4, 
        
        /// <summary>
        /// 低电平
        /// </summary>
        [Description("低电平")]
        YKM_OSC_LOWLEVEL = 5, 
        
        /// <summary>
        /// 沿变化
        /// </summary>
        [Description("沿变化")]
        YKM_OSC_UPDOWN = 6
    };

	/// <summary>
	/// 示波器监控对象类型
	/// </summary>
    public enum YKM_OscItemType
    {
        /// <summary>
        /// 轴数据
        /// </summary>
        [Description("轴数据")]
        YKM_OSCITEM_AXIS = 0, 
        
        /// <summary>
        /// 对象字典，适用总线驱动器
        /// </summary>
        [Description("对象字典，适用总线驱动器")]
        YKM_OSCITEM_OD = 1, 
        
        /// <summary>
        /// UG寄存器，适用总线驱动器
        /// </summary>
        [Description("UG寄存器，适用总线驱动器")]
        YKM_OSCITEM_UG = 2, 
        
        /// <summary>
        /// 数字输入
        /// </summary>
        [Description("数字输入")]
        YKM_OSCITEM_DI = 3, 
        
        /// <summary>
        /// 数字输出
        /// </summary>
        [Description("数字输出")]
        YKM_OSCITEM_DO = 4, 
        
        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
        YKM_OSCITEM_ELEM = 5, 
        
        /// <summary>
        /// 系统信息
        /// </summary>
        [Description("系统信息")]
        YKM_OSCITEM_SYS = 6, 
        
        /// <summary>
        /// 坐标系信息
        /// </summary>
        [Description("坐标系信息")]
        YKM_OSCITEM_CRD = 7, 
        
        /// <summary>
        /// 两轴组合信息
        /// </summary>
        [Description("两轴组合信息")]
        YKM_OSCITEM_AXIS2 = 8
    };

	/// <summary>
	/// 轴信息采样数据类型
	/// </summary>
    public enum YKM_AxisItemType
    {
        /// <summary>
        /// 规划速度
        /// </summary>
        [Description("规划速度")]
        YKM_SAMPLE_CMD_VEL = 0, 
        
        /// <summary>
        /// 实际速度
        /// </summary>
        [Description("实际速度")]
        YKM_SAMPLE_ACT_VEL = 1, 
        
        /// <summary>
        /// 规划位置  
        /// </summary>
        [Description("规划位置")]
        YKM_SAMPLE_CMD_POS = 2, 
        
        /// <summary>
        /// 实际位置
        /// </summary>
        [Description("实际位置")]
        YKM_SAMPLE_ACT_POS = 3, 
        
        /// <summary>
        /// 给定转矩
        /// </summary>
        [Description("给定转矩")]
        YKM_SAMPLE_CMD_TQ = 4, 
        
        /// <summary>
        /// 实际转矩
        /// </summary>
        [Description("实际转矩")]
        YKM_SAMPLE_ACT_TQ = 5, 
        
        /// <summary>
        /// Active信号
        /// </summary>
        [Description("Active信号")]
        YKM_SAMPLE_ACTIVE = 6, 
        
        /// <summary>
        /// Done信号
        /// </summary>
        [Description("Done信号")]
        YKM_SAMPLE_DONE = 7, 
        
        /// <summary>
        /// 硬件原点开关
        /// </summary>
        [Description("硬件原点开关")]
        YKM_SAMPLE_HOME = 8, 
        
        /// <summary>
        /// 硬件正限位
        /// </summary>
        [Description("硬件正限位")]
        YKM_SAMPLE_HD_POSITIVE = 9, 
        
        /// <summary>
        /// 硬件负限位
        /// </summary>
        [Description("硬件负限位")]
        YKM_SAMPLE_HD_NEGATIVE = 10, 
        
        /// <summary>
        /// 软件正限位
        /// </summary>
        [Description("软件正限位")]
        YKM_SAMPLE_SOFT_POSITIVE = 11, 
        
        /// <summary>
        /// 软件负限位
        /// </summary>
        [Description("软件负限位")]
        YKM_SAMPLE_SOFT_NEGATIVE = 12, 
        
        /// <summary>
        /// 驱动器Ready
        /// </summary>
        [Description("驱动器Ready")]
        YKM_SAMPLE_POWER_ON = 13, 
        
        /// <summary>
        /// 反馈到位1
        /// </summary>
        [Description("反馈到位1")]
        YKM_SAMPLE_INPOS1 = 14, 
        
        /// <summary>
        /// 反馈到位2
        /// </summary>
        [Description("反馈到位2")]
        YKM_SAMPLE_INPOS2 = 15, 
        
        /// <summary>
        /// 反馈到位3
        /// </summary>
        [Description("反馈到位3")]
        YKM_SAMPLE_INPOS3 = 16, 
        
        /// <summary>
        /// 反馈到位4
        /// </summary>
        [Description("反馈到位4")]
        YKM_SAMPLE_INPOS4 = 17, 
        
        /// <summary>
        /// 反馈到位5
        /// </summary>
        [Description("反馈到位5")]
        YKM_SAMPLE_INPOS5 = 18, 
        
        /// <summary>
        /// 反馈到位6
        /// </summary>
        [Description("反馈到位6")]
        YKM_SAMPLE_INPOS6 = 19, 
        
        /// <summary>
        /// 机械补偿量
        /// </summary>
        [Description("机械补偿量")]
        YKM_SAMPLE_PITCH = 20, 
        
        /// <summary>
        /// 位置跟随误差
        /// </summary>
        [Description("位置跟随误差")]
        YKM_SAMPLE_POS_LAG = 21, 
        
        /// <summary>
        /// 控制模式
        /// </summary>
        [Description("控制模式")]
        YKM_SAMPLE_COE_MODE = 22, 
        
        /// <summary>
        /// 用户测试值
        /// </summary>
        [Description("用户测试值")]
        YKM_SAMPLE_USER_TEST = 23, 
        
        /// <summary>
        /// 剩余的规划周期数
        /// </summary>
        [Description("剩余的规划周期数")]
        YKM_SAMPLE_REMAIN_CMD = 24, 
        
        /// <summary>
        /// 和主轴的规划位置偏差
        /// </summary>
        [Description("和主轴的规划位置偏差")]
        YKM_SAMPLE_GANTRY_CMDERR = 25, 
        
        /// <summary>
        /// 和主轴的实际位置偏差
        /// </summary>
        [Description("和主轴的实际位置偏差")]
        YKM_SAMPLE_GANTRY_ACTERR = 26, 
        
        /// <summary>
        /// 规划加速度
        /// </summary>
        [Description("规划加速度")]
        YKM_SAMPLE_CMD_ACC = 27, 
        
        /// <summary>
        /// 规划变加速度
        /// </summary>
        [Description("规划变加速度")]
        YKM_SAMPLE_CMD_JERK = 28, 
        
        /// <summary>
        /// 同步运动合成速度
        /// </summary>
        [Description("同步运动合成速度")]
        YKM_SAMPLE_SYNC_VEL = 29, 
        
        /// <summary>
        /// 同步运动合成加速度
        /// </summary>
        [Description("同步运动合成加速度")]
        YKM_SAMPLE_SYNC_ACC = 30, 
        
    };

	/// <summary>
	/// 轴跟随信息
	/// </summary>
    public enum YKM_AxisFollowType
    {
        /// <summary>
        /// 规划位置
        /// </summary>
        [Description("规划位置")]
        YKM_FOLLOW_CMD_POS = 0, 
        
        /// <summary>
        /// 实际位置
        /// </summary>
        [Description("实际位置")]
        YKM_FOLLOW_ACT_POS = 1
    };

	/// <summary>
	/// 轴位置比较模式
	/// </summary>
    public enum YKM_AxisCmpType
    {
        /// <summary>
        /// 规划位置
        /// </summary>
        [Description("规划位置")]
        YKM_CMP_CMD_POS = 0, 
        
        /// <summary>
        /// 实际位置
        /// </summary>
        [Description("实际位置")]
        YKM_CMP_ACT_POS = 1
    };

	/// <summary>
	/// 坐标系跟随信息
	/// </summary>
    public enum YKM_AxisGroupType
    {
        /// <summary>
        /// 进给速度
        /// </summary>
        [Description("进给速度")]
        YKM_FOLLOW_CRD_FEED = 0, 
        
    };

	/// <summary>
	/// 系统信息采样数据类型
	/// </summary>
    public enum YKM_SysItemType
    {
        /// <summary>
        /// 运动周期抖动(us单位)
        /// </summary>
        [Description("运动周期抖动(us单位)")]
        YKM_SYS_ITEM_MOTICK = 0, 
        
        /// <summary>
        /// 当前同步抖动(us单位)
        /// </summary>
        [Description("当前同步抖动(us单位)")]
        YKM_SYS_DC_JITTER = 1, 
        
        /// <summary>
        /// DC调节量
        /// </summary>
        [Description("DC调节量")]
        YKM_SYS_DC_ADJUST = 2, 
        
        /// <summary>
        /// CPU频率
        /// </summary>
        [Description("CPU频率")]
        YKM_SYS_CPU_FREQ = 3, 
        
        /// <summary>
        /// YKGROUP负载率(us单位)
        /// </summary>
        [Description("YKGROUP负载率(us单位)")]
        YKM_PAYLOAD_KMO1 = 4, 
        
        /// <summary>
        /// YKGROUP负载率(us单位)
        /// </summary>
        [Description("YKGROUP负载率(us单位)")]
        YKM_PAYLOAD_KMO2 = 5, 
        
        /// <summary>
        /// CNC负载率(us单位)
        /// </summary>
        [Description("CNC负载率(us单位)")]
        YKM_PAYLOAD_CNC = 6, 
        
        /// <summary>
        /// 总负载率(us单位)
        /// </summary>
        [Description("总负载率(us单位)")]
        YKM_PAYLOAD_ALL = 7, 
        
        /// <summary>
        /// 厂家调试用
        /// </summary>
        [Description("厂家调试用")]
        YKM_SYS_TEST1 = 8
    };

	/// <summary>
	/// 运动模式，总线轴专用
	/// </summary>
    public enum YKM_CIA402Mode
    {
        /// <summary>
        /// 轮廓位置模式(PP)
        /// </summary>
        [Description("轮廓位置模式(PP)")]
        YKM_CIA402_MODE_PP = 1, 
        
        /// <summary>
        /// 轮廓速度模式(PV)
        /// </summary>
        [Description("轮廓速度模式(PV)")]
        YKM_CIA402_MODE_PV = 3, 
        
        /// <summary>
        /// 转矩模式(TQ)
        /// </summary>
        [Description("转矩模式(TQ)")]
        YKM_CIA402_MODE_TQ = 4, 
        
        /// <summary>
        /// 回原模式(HM)
        /// </summary>
        [Description("回原模式(HM)")]
        YKM_CIA402_MODE_HM = 6, 
        
        /// <summary>
        /// 周期位置模式(CSP)
        /// </summary>
        [Description("周期位置模式(CSP)")]
        YKM_CIA402_MODE_CSP = 8
    };

	/// <summary>
	/// 跟随方式
	/// </summary>
    public enum YKM_FollowMode
    {
        /// <summary>
        /// 比例跟随
        /// </summary>
        [Description("比例跟随")]
        YKM_FOLLOW_SCALE = 0, 
        
        /// <summary>
        /// 加减速跟随
        /// </summary>
        [Description("加减速跟随")]
        YKM_FOLLOW_ACC = 1
    };

	/// <summary>
	/// 凸轮曲线
	/// </summary>
    public enum YKM_CamCurve
    {
        /// <summary>
        /// 多项式
        /// </summary>
        [Description("多项式")]
        YKM_FOLLOW_POLY = 0, 
        
        /// <summary>
        /// 样条
        /// </summary>
        [Description("样条")]
        YKM_FOLLOW_SPLINE = 1
    };

	/// <summary>
	/// 双轴混合模式
	/// </summary>
    public enum YKM_CombineMode
    {
        /// <summary>
        /// 加法
        /// </summary>
        [Description("加法")]
        YKM_COMBINE_ADD = 0, 
        
        /// <summary>
        /// 减法
        /// </summary>
        [Description("减法")]
        YKM_COMBINE_SUB = 1, 
        
        /// <summary>
        /// 合成距离
        /// </summary>
        [Description("合成距离")]
        YKM_COMBINE_DIST = 10, 
        
        /// <summary>
        /// 合成圆,弧度单位
        /// </summary>
        [Description("合成圆,弧度单位")]
        YKM_COMBINE_CIRCLE = 11
    };

	/// <summary>
	/// 总线节点配置内容
	/// </summary>
    public enum YKM_EBUS_ITEM
    {
        /// <summary>
        /// 移除节点(总线上未连实物)  值定义 0=不移除 非0=移除
        /// </summary>
        [Description("移除节点(总线上未连实物)  值定义 0=不移除 非0=移除")]
        YKM_EBUS_REMOVE = 1, 
        
        /// <summary>
        /// 站点启用(总线上有实物并通电) 值定义0=禁用 非0=启用
        /// </summary>
        [Description("站点启用(总线上有实物并通电) 值定义0=禁用 非0=启用")]
        YKM_EBUS_ENABLE = 2, 
        
        /// <summary>
        /// 制造商ID，只读
        /// </summary>
        [Description("制造商ID，只读")]
        YKM_EBUS_VID = 10, 
        
        /// <summary>
        /// 产品ID，只读
        /// </summary>
        [Description("产品ID，只读")]
        YKM_EBUS_PID = 11, 
        
        /// <summary>
        /// 序号最大值
        /// </summary>
        [Description("序号最大值")]
        YKM_EBUS_MAX = 16
    };

	/// <summary>
	/// 数据类型
	/// </summary>
    public enum YKM_DATA_TYPE
    {
        /// <summary>
        /// 8位有符号
        /// </summary>
        [Description("8位有符号")]
        YKM_INT8 = 0, 
        
        /// <summary>
        /// 8位无符号
        /// </summary>
        [Description("8位无符号")]
        YKM_UINT8 = 1, 
        
        /// <summary>
        /// 16位有符号
        /// </summary>
        [Description("16位有符号")]
        YKM_INT16 = 2, 
        
        /// <summary>
        /// 16无符号
        /// </summary>
        [Description("16无符号")]
        YKM_UINT16 = 3, 
        
        /// <summary>
        /// 32位有符号
        /// </summary>
        [Description("32位有符号")]
        YKM_INT32 = 4, 
        
        /// <summary>
        /// 32位无符号
        /// </summary>
        [Description("32位无符号")]
        YKM_UINT32 = 5, 
        
    };

	/// <summary>
	/// CNC速度曲线类型
	/// </summary>
    public enum YKM_CNC_SlopeType
    {
        /// <summary>
        /// 正弦平方
        /// </summary>
        [Description("正弦平方")]
        YKM_CNC_SIN2 = 0, 
        
        /// <summary>
        /// 两段式
        /// </summary>
        [Description("两段式")]
        YKM_CNC_STEP = 1, 
        
        /// <summary>
        /// T型
        /// </summary>
        [Description("T型")]
        YKM_CNC_TRAPEZ = 2, 
        
        /// <summary>
        /// HSC 需支持HSC功能
        /// </summary>
        [Description("HSC 需支持HSC功能")]
        YKM_CNC_HSC = 3
    };

	/// <summary>
	/// HSC_Serface平滑圆弧优化类型
	/// </summary>
    public enum YKM_HSC_CirMode
    {
        /// <summary>
        /// 圆弧轮廓平滑(default)
        /// </summary>
        [Description("圆弧轮廓平滑(default)")]
        YKM_HSCS_CIRMODE_CONTOUR = 0, 
        
        /// <summary>
        /// 圆周运动无轮廓平滑
        /// </summary>
        [Description("圆周运动无轮廓平滑")]
        YKM_HSCS_CIRMODE_NOCONTOUR = 1, 
        
        /// <summary>
        /// 圆弧轮廓平滑+长路径圆优化
        /// </summary>
        [Description("圆弧轮廓平滑+长路径圆优化")]
        YKM_HSCS_CIRMODE_CONTOUR_LONG = 2
    };

	/// <summary>
	/// CNC
	/// </summary>
    public enum YKM_CNC_BOOLType
    {
        /// <summary>
        /// FALSE
        /// </summary>
        [Description("FALSE")]
        YKM_CNC_FALSE = 0, 
        
        /// <summary>
        /// TRUE
        /// </summary>
        [Description("TRUE")]
        YKM_CNC_TRUE = 1
    };

	/// <summary>
	/// HSC_Surface平滑变加速监控类型
	/// </summary>
    public enum YKM_CNC_CheckJerkType
    {
        /// <summary>
        /// 不监控(default)
        /// </summary>
        [Description("不监控(default)")]
        YKM_CNC_CHECKJERK_NO = 0, 
        
        /// <summary>
        /// 几何曲线监控
        /// </summary>
        [Description("几何曲线监控")]
        YKM_CNC_CHECKJERK_GEOMERTRIC = 1, 
        
        /// <summary>
        /// 非线性曲线监控
        /// </summary>
        [Description("非线性曲线监控")]
        YKM_CNC_CHECKJERK_NOLIEAR = 2
    };

	/// <summary>
	/// M/H辅助功能相对过渡段执行时间类型
	/// </summary>
    public enum YKM_CNC_ActionType
    {
        /// <summary>
        /// 平滑轮廓中(default)
        /// </summary>
        [Description("平滑轮廓中(default)")]
        YKM_CNC_ACTION_INTER = 0, 
        
        /// <summary>
        /// 平滑轮廓前
        /// </summary>
        [Description("平滑轮廓前")]
        YKM_CNC_ACTION_PRE = 1, 
        
        /// <summary>
        /// 平滑轮廓后
        /// </summary>
        [Description("平滑轮廓后")]
        YKM_CNC_ACTION_POST = 2
    };

	/// <summary>
	/// Akima样条过渡切向类型
	/// </summary>
    public enum YKM_CNC_ASplineTransTYPE
    {
        /// <summary>
        /// 算法自动计算(default)
        /// </summary>
        [Description("算法自动计算(default)")]
        YKM_ASPL_TRANS_AUTO = 0, 
        
        /// <summary>
        /// 前后段切向自动
        /// </summary>
        [Description("前后段切向自动")]
        YKM_ASPL_TRANS_TANGENTIAL = 1, 
        
        /// <summary>
        /// 用户设置
        /// </summary>
        [Description("用户设置")]
        YKM_ASPL_TRANS_USER = 2
    };

	/// <summary>
	/// 力控保压时间控制模式
	/// </summary>
    public enum YKM_FixStopKeepMode
    {
        /// <summary>
        /// CNC
        /// </summary>
        [Description("CNC")]
        YKM_FIXSTOP_KEEP_CNC = 0, 
        
        /// <summary>
        /// API控制
        /// </summary>
        [Description("API控制")]
        YKM_FIXSTOP_KEEP_API = 1
    };

	/// <summary>
	/// 力控状态
	/// </summary>
    public enum YKM_FixStopStatus
    {
        /// <summary>
        /// 未启动
        /// </summary>
        [Description("未启动")]
        YKM_FIXSTOP_STATUS_NONE = 0, 
        
        /// <summary>
        ///        力控停止中
        /// </summary>
        [Description("力控停止中")]
        YKM_FIXSTOP_STATUS_WORK = 1, 
        
        /// <summary>
        ///        力保持
        /// </summary>
        [Description("力保持")]
        YKM_FIXSTOP_STATUS_KEEP = 2, 
        
        /// <summary>
        ///        力控停止失败
        /// </summary>
        [Description("力控停止失败")]
        YKM_FIXSTOP_STATUS_FAIL = 3
    };

	/// <summary>
	/// 门型抬升方向
	/// </summary>
    public enum YKM_LiftingDirType
    {
        /// <summary>
        /// 正向
        /// </summary>
        [Description("正向")]
        YKM_LIFT_DIR_UP = 0, 
        
        /// <summary>
        ///        负向
        /// </summary>
        [Description("负向")]
        YKM_LIFT_DIR_DOWN = 1
    };

	/// <summary>
	/// 门型抬升移动位置模式
	/// </summary>
    public enum YKM_LiftingIncType
    {
        /// <summary>
        /// 绝对
        /// </summary>
        [Description("绝对")]
        YKM_LIFT_INC_ABS = 0, 
        
        /// <summary>
        ///        相对
        /// </summary>
        [Description("相对")]
        YKM_LIFT_DIR_REL = 1
    };

	/// <summary>
	/// 前馈权重设置模式
	/// </summary>
    public enum YKM_FeedForwardType
    {
        /// <summary>
        /// 所有轴权重100%
        /// </summary>
        [Description("所有轴权重100%")]
        YKM_FFORWARD_ALL = 0, 
        
        /// <summary>
        ///        按轴设置
        /// </summary>
        [Description("按轴设置")]
        YKM_FFORWARD_AXIS = 1
    };

	/// <summary>
	/// CNC坐标系类型
	/// </summary>
    public enum YKM_CrdSys_Type
    {
        /// <summary>
        /// 编程坐标系
        /// </summary>
        [Description("编程坐标系")]
        YKM_SYS_CS = 0, 
        
        /// <summary>
        /// 旋转坐标系
        /// </summary>
        [Description("旋转坐标系")]
        YKM_SYS_ROTATION = 1, 
        
        /// <summary>
        /// 工件坐标系
        /// </summary>
        [Description("工件坐标系")]
        YKM_SYS_ACS = 2, 
        
        /// <summary>
        /// 效应器坐标系
        /// </summary>
        [Description("效应器坐标系")]
        YKM_SYS_ECS = 3, 
        
        /// <summary>
        /// 机械坐标系
        /// </summary>
        [Description("机械坐标系")]
        YKM_SYS_MCS = 4, 
        
        /// <summary>
        /// 定向工具坐标系
        /// </summary>
        [Description("定向工具坐标系")]
        YKM_SYS_ORI_CS = 5
    };

	/// <summary>
	/// 偏移量类型
	/// </summary>
    public enum YKM_CrdOffset_Type
    {
        /// <summary>
        /// 预设偏移量
        /// </summary>
        [Description("预设偏移量")]
        YKM_CRD_OFFSET_PRESETS = 0, 
        
        /// <summary>
        /// 参考点偏移量
        /// </summary>
        [Description("参考点偏移量")]
        YKM_CRD_OFFSET_REFERENCE = 1, 
        
        /// <summary>
        /// 零点偏移量
        /// </summary>
        [Description("零点偏移量")]
        YKM_CRD_OFFSET_ZEROS = 2, 
        
        /// <summary>
        /// 工具几何补偿偏移量
        /// </summary>
        [Description("工具几何补偿偏移量")]
        YKM_CRD_OFFSET_TOOL_GEO_COMPENSATION = 3, 
        
        /// <summary>
        /// 工具长度补偿偏移量
        /// </summary>
        [Description("工具长度补偿偏移量")]
        YKM_CRD_OFFSET_TOOL_LENGTH_COMPENSATION = 4, 
        
        /// <summary>
        /// 钳位偏移量
        /// </summary>
        [Description("钳位偏移量")]
        YKM_CRD_OFFSET_CLAMP = 5
    };

	/// <summary>
	/// 动态坐标系主坐标系接口类型
	/// </summary>
    public enum YKM_CrdDynamicMasterType
    {
        /// <summary>
        /// PLC输出
        /// </summary>
        [Description("PLC输出")]
        YKM_CRD_DYNAMIC_INTERFACE_PLC = 0, 
        
        /// <summary>
        /// DYN_CS
        /// </summary>
        [Description("DYN_CS")]
        YKM_CRD_DYNAMIC_INTERFACE_CNC_DYNCS = 1, 
        
        /// <summary>
        /// TRACK_CS
        /// </summary>
        [Description("TRACK_CS")]
        YKM_CRD_DYNAMIC_INTERFACE_CNC_TRACKCS = 2
    };

	/// <summary>
	/// 振动保护模式
	/// </summary>
    public enum YKM_VibrationGuardMode
    {
        /// <summary>
        /// 非对称模式1
        /// </summary>
        [Description("非对称模式1")]
        YKM_VIB_GUARD_ASYMMETRICAL_MODE1 = 0, 
        
        /// <summary>
        /// 非对称模式2
        /// </summary>
        [Description("非对称模式2")]
        YKM_VIB_GUARD_ASYMMETRICAL_MODE2 = 1, 
        
        /// <summary>
        /// 非对称模式3
        /// </summary>
        [Description("非对称模式3")]
        YKM_VIB_GUARD_ASYMMETRICAL_MODE3 = 2, 
        
        /// <summary>
        /// 对称模式
        /// </summary>
        [Description("对称模式")]
        YKM_VIB_GUARD_SYMMETRICAL_MODE = 3
    };

	/// <summary>
	/// 距离控制开启模式
	/// </summary>
    public enum YKM_DistControlOnMode
    {
        /// <summary>
        /// 指定位置开启
        /// </summary>
        [Description("指定位置开启")]
        YKM_DIST_CONTROL_ON = 0, 
        
        /// <summary>
        /// 指定距离开启
        /// </summary>
        [Description("指定距离开启")]
        YKM_DIST_CONTROL_ON_CONST_DIST = 1, 
        
        /// <summary>
        /// 无反馈指定位置开启
        /// </summary>
        [Description("无反馈指定位置开启")]
        YKM_DIST_CONTROL_DRYRUN = 2, 
        
        /// <summary>
        /// 无反馈指定距离开启
        /// </summary>
        [Description("无反馈指定距离开启")]
        YKM_DIST_CONTROL_DRYRUN_CONST_DIST = 3
    };

	/// <summary>
	/// 距离控制滤波器
	/// </summary>
    public enum YKM_FilterType
    {
        /// <summary>
        /// 滑动均值滤波(滤波周期4)
        /// </summary>
        [Description("滑动均值滤波(滤波周期4)")]
        YKM_DEFAULT = 0, 
        
        /// <summary>
        /// 滑动均值滤波
        /// </summary>
        [Description("滑动均值滤波")]
        YKM_MOVING_AVERAGE = 1, 
        
        /// <summary>
        /// 低通
        /// </summary>
        [Description("低通")]
        YKM_LOWPASS = 2, 
        
        /// <summary>
        /// 卡尔曼滤波(均值滤波预测)
        /// </summary>
        [Description("卡尔曼滤波(均值滤波预测)")]
        YKM_KALMAN_MA = 3, 
        
        /// <summary>
        /// 指数加权均值滤波
        /// </summary>
        [Description("指数加权均值滤波")]
        YKM_EXPO_MEAN = 4, 
        
        /// <summary>
        /// 卡尔曼滤波(指数加权平均滤波预测)
        /// </summary>
        [Description("卡尔曼滤波(指数加权平均滤波预测)")]
        YKM_KALMAN_EXPO = 5
    };

	/// <summary>
	/// CNC等待类型
	/// </summary>
    public enum YKM_CNCWaitType
    {
        /// <summary>
        /// 延时等待
        /// </summary>
        [Description("延时等待")]
        YKM_WAIT_CNC = 0, 
        
        /// <summary>
        /// API控制等待
        /// </summary>
        [Description("API控制等待")]
        YKM_WAIT_API = 1
    };

	/// <summary>
	/// CNC等待状态
	/// </summary>
    public enum YKM_CNCWaitStatusType
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        YKM_WAIT_IDEL = 0, 
        
        /// <summary>
        /// 等待中
        /// </summary>
        [Description("等待中")]
        YKM_WAIT_BUSY = 1
    };

	/// <summary>
	/// 传送带跟随状态
	/// </summary>
    public enum YKM_ThroughfeedStatusType
    {
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        YKM_THROUGHFEED_SYNC_IDEL = 0, 
        
        /// <summary>
        /// 跟随运动中
        /// </summary>
        [Description("跟随运动中")]
        YKM_THROUGHFEED_SYNC_BUSY = 1
    };

	/// <summary>
	/// 系统错误类型
	/// </summary>
    public enum YKM_SYSTEM_ERROR
    {
        /// <summary>
        /// 无错误
        /// </summary>
        [Description("无错误")]
        YKM_ERR_APP_NONE = 0, 
        
        /// <summary>
        /// 配置文件版本太高
        /// </summary>
        [Description("配置文件版本太高")]
        YKM_ERR_ECAT_VER = 1, 
        
        /// <summary>
        /// 配置文件格式不对
        /// </summary>
        [Description("配置文件格式不对")]
        YKM_ERR_ECAT_CFG = 2, 
        
        /// <summary>
        /// 配置文件不存在
        /// </summary>
        [Description("配置文件不存在")]
        YKM_ERR_ECAT_NONE = 3, 
        
        /// <summary>
        /// 实时系统基准不正确
        /// </summary>
        [Description("实时系统基准不正确")]
        YKM_ERR_CLK_BASE = 5, 
        
        /// <summary>
        /// DC周期发生变化
        /// </summary>
        [Description("DC周期发生变化")]
        YKM_ERR_DC_CYCLE = 6, 
        
        /// <summary>
        /// 网络没有链接
        /// </summary>
        [Description("网络没有链接")]
        YKM_ERR_APP_CHK_NIC = 10, 
        
        /// <summary>
        /// 从站数量不匹配
        /// </summary>
        [Description("从站数量不匹配")]
        YKM_ERR_APP_CHKNUM = 11, 
        
        /// <summary>
        /// 脉冲卡配置版本过低
        /// </summary>
        [Description("脉冲卡配置版本过低")]
        YKM_ERR_CARD_VER1 = 14, 
        
        /// <summary>
        /// 脉冲卡配置版本过高
        /// </summary>
        [Description("脉冲卡配置版本过高")]
        YKM_ERR_CARD_VER2 = 15, 
        
        /// <summary>
        /// 非ECAT数据帧
        /// </summary>
        [Description("非ECAT数据帧")]
        YKM_ERR_LINK_ECAT = 16, 
        
        /// <summary>
        /// 125us周期不支持总线和脉冲混用
        /// </summary>
        [Description("125us周期不支持总线和脉冲混用")]
        YKM_ERR_DC_125US = 17, 
        
        /// <summary>
        /// 脉冲卡固件版本过低
        /// </summary>
        [Description("脉冲卡固件版本过低")]
        YKM_ERR_BRD_VER = 26, 
        
        /// <summary>
        /// 和DC主站失去同步
        /// </summary>
        [Description("和DC主站失去同步")]
        YKM_ERR_DC_SHIFT = 40, 
        
        /// <summary>
        /// PDO通讯有错误,链路已断开
        /// </summary>
        [Description("PDO通讯有错误,链路已断开")]
        YKM_ERR_DISCONNECT = 41, 
        
        /// <summary>
        /// 授权权限不够
        /// </summary>
        [Description("授权权限不够")]
        YKM_ERR_DOG = 42, 
        
        /// <summary>
        /// 本地脉冲卡初始化失败，解决后请手动清除本警告
        /// </summary>
        [Description("本地脉冲卡初始化失败，解决后请手动清除本警告")]
        YKM_ERR_BRD_INIT = 43, 
        
        /// <summary>
        /// 有从站未处理数据帧
        /// </summary>
        [Description("有从站未处理数据帧")]
        YKM_ERR_PDO_WKC = 45, 
        
        /// <summary>
        /// 基础运动库初始化失败
        /// </summary>
        [Description("基础运动库初始化失败")]
        YKM_ERR_APP_INIT_K = 53, 
        
        /// <summary>
        /// CNC运动库初始化失败
        /// </summary>
        [Description("CNC运动库初始化失败")]
        YKM_ERR_APP_INIT_I = 54, 
        
        /// <summary>
        /// NOTIME++库初始化失败
        /// </summary>
        [Description("NOTIME++库初始化失败")]
        YKM_ERR_APP_NOTIME = 55, 
        
        /// <summary>
        /// 应用程序断开
        /// </summary>
        [Description("应用程序断开")]
        YKM_ERR_APP_TIMEOUT = 71, 
        
        /// <summary>
        /// 系统配置发生变化，请执行热复位命令
        /// </summary>
        [Description("系统配置发生变化，请执行热复位命令")]
        YKM_ERR_APP_HDCHANGE = 72, 
        
        /// <summary>
        /// 实时系统节点B未启用
        /// </summary>
        [Description("实时系统节点B未启用")]
        YKM_ERR_NODEB_ENA = 73, 
        
        /// <summary>
        /// 实时系统节点C未启用
        /// </summary>
        [Description("实时系统节点C未启用")]
        YKM_ERR_NODEC_ENA = 74, 
        
        /// <summary>
        /// 实时系统节点D未启用
        /// </summary>
        [Description("实时系统节点D未启用")]
        YKM_ERR_NODED_ENA = 75, 
        
        /// <summary>
        /// 主站B服务加载失败
        /// </summary>
        [Description("主站B服务加载失败")]
        YKM_ERR_NODEB_FAIL = 76, 
        
        /// <summary>
        /// 主站C服务加载失败
        /// </summary>
        [Description("主站C服务加载失败")]
        YKM_ERR_NODEC_FAIL = 77, 
        
        /// <summary>
        /// 主站D服务加载失败
        /// </summary>
        [Description("主站D服务加载失败")]
        YKM_ERR_NODED_FAIL = 78, 
        
        /// <summary>
        /// 脉冲轴发送队列溢出
        /// </summary>
        [Description("脉冲轴发送队列溢出")]
        YKM_ERR_PLS_OVERFLOW = 80, 
        
        /// <summary>
        /// 脉冲轴频率超限制
        /// </summary>
        [Description("脉冲轴频率超限制")]
        YKM_ERR_PLS_MAX = 81, 
        
        /// <summary>
        /// 脉冲卡配置发生变化
        /// </summary>
        [Description("脉冲卡配置发生变化")]
        YKM_ERR_APP_BRDCHANGE = 82, 
        
        /// <summary>
        /// 配置文件读取失败
        /// </summary>
        [Description("配置文件读取失败")]
        YKM_ERR_FILE_READ = 90
    };

	/// <summary>
	/// 从站错误类型
	/// </summary>
    public enum YKM_SLAVE_ERROR
    {
        /// <summary>
        /// 非法的PDO数据类型
        /// </summary>
        [Description("非法的PDO数据类型")]
        YKM_ERR_APP_PDO_DTYPE = 3, 
        
        /// <summary>
        /// PDO配置不完整
        /// </summary>
        [Description("PDO配置不完整")]
        YKM_ERR_APP_PDO = 4, 
        
        /// <summary>
        /// 制造商ID不匹配
        /// </summary>
        [Description("制造商ID不匹配")]
        YKM_ERR_APP_VID = 12, 
        
        /// <summary>
        /// 产品ID不匹配
        /// </summary>
        [Description("产品ID不匹配")]
        YKM_ERR_APP_PID = 13, 
        
        /// <summary>
        /// 切换到Init状态失败
        /// </summary>
        [Description("切换到Init状态失败")]
        YKM_ERR_APP_TO_INIT = 20, 
        
        /// <summary>
        /// 切换到PreOP状态失败
        /// </summary>
        [Description("切换到PreOP状态失败")]
        YKM_ERR_APP_TO_PREOP = 21, 
        
        /// <summary>
        /// 切换到SafeOP状态失败
        /// </summary>
        [Description("切换到SafeOP状态失败")]
        YKM_ERR_APP_TO_SAFEOP = 22, 
        
        /// <summary>
        /// 切换到OP状态失败
        /// </summary>
        [Description("切换到OP状态失败")]
        YKM_ERR_APP_TO_OP = 23, 
        
        /// <summary>
        /// 驱动器运动模式切换失败
        /// </summary>
        [Description("驱动器运动模式切换失败")]
        YKM_ERR_APP_MC_MODE = 24, 
        
        /// <summary>
        /// SDO队列访问出错
        /// </summary>
        [Description("SDO队列访问出错")]
        YKM_ERR_APP_SDO = 32, 
        
        /// <summary>
        /// SDO读写队列溢出
        /// </summary>
        [Description("SDO读写队列溢出")]
        YKM_ERR_APP_SDO_OVER = 33, 
        
        /// <summary>
        /// SDO写对象字典数据失败
        /// </summary>
        [Description("SDO写对象字典数据失败")]
        YKM_ERR_APP_SDO_WRITE = 30, 
        
        /// <summary>
        /// SDO读对象字典数据失败
        /// </summary>
        [Description("SDO读对象字典数据失败")]
        YKM_ERR_APP_SDO_READ = 31, 
        
        /// <summary>
        /// 驱动器电机上电失败
        /// </summary>
        [Description("驱动器电机上电失败")]
        YKM_ERR_APP_PWRON = 50, 
        
        /// <summary>
        /// 驱动器报警复位失败
        /// </summary>
        [Description("驱动器报警复位失败")]
        YKM_ERR_APP_RST = 51, 
        
        /// <summary>
        /// 驱动器发生报警
        /// </summary>
        [Description("驱动器发生报警")]
        YKM_ERR_APP_DRVW = 52, 
        
        /// <summary>
        /// 访问不存在的从站
        /// </summary>
        [Description("访问不存在的从站")]
        YKM_ERR_APP_NUM = 60, 
        
        /// <summary>
        /// 从站已经断线
        /// </summary>
        [Description("从站已经断线")]
        YKM_ERR_OFFLINE = 70
    };

	/// <summary>
	/// 连接错误类型
	/// </summary>
    public enum YKM_LINK_ERROR
    {
        /// <summary>
        /// 无错误
        /// </summary>
        [Description("无错误")]
        YKM_ERR_LINK_NONE = 0, 
        
        /// <summary>
        /// 有帧未处理
        /// </summary>
        [Description("有帧未处理")]
        YKM_ERR_LINK_WKC = 1, 
        
        /// <summary>
        /// 帧发送失败
        /// </summary>
        [Description("帧发送失败")]
        YKM_ERR_LINK_SEND = 2, 
        
        /// <summary>
        /// 帧接收失败        
        /// </summary>
        [Description("帧接收失败")]
        YKM_ERR_LINK_REV = 3, 
        
        /// <summary>
        /// 读AL寄存器出错
        /// </summary>
        [Description("读AL寄存器出错")]
        YKM_ERR_LINK_READREG = 4
    };

	/// <summary>
	/// 插补模式指定
	/// </summary>
    public enum YKM_INTERPOLATION_MODE
    {
        /// <summary>
        /// 按合成方式运行
        /// </summary>
        [Description("按合成方式运行")]
        YKM_COMBINE = 0, 
        
        /// <summary>
        /// 按轴限制运行
        /// </summary>
        [Description("按轴限制运行")]
        YKM_AxisLimit = 1, 
        
    };

	/// <summary>
	/// 输出行为
	/// </summary>
    public enum OutputState
    {
        /// <summary>
        /// 保持当前状态
        /// </summary>
        [Description("保持当前状态")]
        YKM_OUTPUT_KEEP = 0, 
        
        /// <summary>
        /// 置位
        /// </summary>
        [Description("置位")]
        YKM_OUTPUT_HIHG = 1, 
        
        /// <summary>
        /// 复位
        /// </summary>
        [Description("复位")]
        YKM_OUTPUT_LOW = 2
    };

	/// <summary>
	/// 3坐标值
	/// </summary>
	public struct YKM_POINT3
	{
        /// <summary>
        /// X坐标
        /// </summary>
        [Description("X坐标")]
		public double x;

        /// <summary>
        /// Y坐标
        /// </summary>
        [Description("Y坐标")]
		public double y;

        /// <summary>
        /// Z坐标
        /// </summary>
        [Description("Z坐标")]
		public double z;
	} 

	/// <summary>
	/// 开关配置
	/// </summary>
	public struct YKM_SwitchConfig
	{
        /// <summary>
        /// 输入类型
        /// </summary>
        [Description("输入类型")]
		public YKM_SwitchType type;

        /// <summary>
        /// 类型为YKM_Switch_COE_REG表示60FD的bit序号，类型为YKM_Switch_GLOBAL_DI表示DI字节编号
        /// </summary>
        [Description("类型为YKM_Switch_COE_REG表示60FD的bit序号，类型为YKM_Switch_GLOBAL_DI表示DI字节编号")]
		public UInt32 byteOffset;

        /// <summary>
        /// 类型为YKM_Switch_COE_REG时无效，类型为YKM_Switch_GLOBAL_DI表示DI位偏移(0~7)
        /// </summary>
        [Description("类型为YKM_Switch_COE_REG时无效，类型为YKM_Switch_GLOBAL_DI表示DI位偏移(0~7)")]
		public UInt32 bitOffset;

        /// <summary>
        /// 1=逻辑取反
        /// </summary>
        [Description("1=逻辑取反")]
		public UInt32 inv;

        /// <summary>
        /// 位置偏差,正数有效,YKM_Switch_POSITION_ERROR模式有效
        /// </summary>
        [Description("位置偏差,正数有效,YKM_Switch_POSITION_ERROR模式有效")]
		public double position_error;

        /// <summary>
        /// 偏差保持时间(毫秒单位),YKM_Switch_POSITION_ERROR模式有效
        /// </summary>
        [Description("偏差保持时间(毫秒单位),YKM_Switch_POSITION_ERROR模式有效")]
		public UInt32 hold_time;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res0;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 探针配置
	/// </summary>
	public struct YKM_ProbeConfig
	{
        /// <summary>
        /// 输入类型
        /// </summary>
        [Description("输入类型")]
		public YKM_SwitchType type;

        /// <summary>
        /// 类型为YKM_Switch_COE_REG时：0=z相  1=ext1  2=ext2，类型为YKM_Switch_GLOBAL_DI表示DI字节编号
        /// </summary>
        [Description("类型为YKM_Switch_COE_REG时：0=z相  1=ext1  2=ext2，类型为YKM_Switch_GLOBAL_DI表示DI字节编号")]
		public UInt32 byteOffset;

        /// <summary>
        /// 类型为YKM_Switch_COE_REG时无效 类型为YKM_Switch_GLOBAL_DI表示DI位偏移(0~7)
        /// </summary>
        [Description("类型为YKM_Switch_COE_REG时无效 类型为YKM_Switch_GLOBAL_DI表示DI位偏移(0~7)")]
		public UInt32 bitOffset;

        /// <summary>
        /// 0=上升沿 1=下降沿; 对Z相无效
        /// </summary>
        [Description("0=上升沿 1=下降沿; 对Z相无效")]
		public UInt32 edge;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 轴停止信号配置，信号有效时运动轴自动减速停止
	/// </summary>
	public struct YKM_StopConfig
	{
        /// <summary>
        /// DI全局编号: 字节序号
        /// </summary>
        [Description("DI全局编号: 字节序号")]
		public UInt32 byteOffset;

        /// <summary>
        /// DI全局编号: 位偏移(0~7)
        /// </summary>
        [Description("DI全局编号: 位偏移(0~7)")]
		public UInt32 bitOffset;

        /// <summary>
        /// 触发模式
        /// </summary>
        [Description("触发模式")]
		public YKM_TrigMode mode;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 系统配置
	/// </summary>
	public struct YKM_SysConfig
	{
        /// <summary>
        /// 配置的轴数量
        /// </summary>
        [Description("配置的轴数量")]
		public UInt32 config_axis_num;

        /// <summary>
        /// 数字输入组数量
        /// </summary>
        [Description("数字输入组数量")]
		public UInt32 config_input_size;

        /// <summary>
        /// 数字输出组数量
        /// </summary>
        [Description("数字输出组数量")]
		public UInt32 config_output_size;

        /// <summary>
        /// 硬件序列号
        /// </summary>
        [Description("硬件序列号")]
		public UInt32 dog_serial_number;

        /// <summary>
        /// 轴授权数量
        /// </summary>
        [Description("轴授权数量")]
		public UInt32 dog_axis_num;

        /// <summary>
        /// 轴使用数量
        /// </summary>
        [Description("轴使用数量")]
		public UInt32 dog_axis_used;

        /// <summary>
        /// 凸轮授权数量
        /// </summary>
        [Description("凸轮授权数量")]
		public UInt32 dog_ecam_num;

        /// <summary>
        /// 凸轮使用数量
        /// </summary>
        [Description("凸轮使用数量")]
		public UInt32 dog_ecam_used;

        /// <summary>
        /// 视觉授权标记
        /// </summary>
        [Description("视觉授权标记")]
		public UInt32 dog_vision_num;

        /// <summary>
        /// 视觉使用标记
        /// </summary>
        [Description("视觉使用标记")]
		public UInt32 dog_vision_used;

        /// <summary>
        /// PLC授权标记
        /// </summary>
        [Description("PLC授权标记")]
		public UInt32 dog_plc_num;

        /// <summary>
        /// PLC使用标记
        /// </summary>
        [Description("PLC使用标记")]
		public UInt32 dog_plc_used;

        /// <summary>
        /// 可视化授权标记
        /// </summary>
        [Description("可视化授权标记")]
		public UInt32 dog_hmi_num;

        /// <summary>
        /// 可视化使用标记
        /// </summary>
        [Description("可视化使用标记")]
		public UInt32 dog_hmi_used;

        /// <summary>
        /// 实时通讯授权标记
        /// </summary>
        [Description("实时通讯授权标记")]
		public UInt32 dog_comm_num;

        /// <summary>
        /// 实时通讯使用标记
        /// </summary>
        [Description("实时通讯使用标记")]
		public UInt32 dog_comm_used;

        /// <summary>
        /// CAD授权标记
        /// </summary>
        [Description("CAD授权标记")]
		public UInt32 dog_cad_num;

        /// <summary>
        /// CAD使用标记
        /// </summary>
        [Description("CAD使用标记")]
		public UInt32 dog_cad_used;

        /// <summary>
        /// 坐标系授权数量
        /// </summary>
        [Description("坐标系授权数量")]
		public UInt32 dog_crd_num;

        /// <summary>
        /// 坐标系使用数量
        /// </summary>
        [Description("坐标系使用数量")]
		public UInt32 dog_crd_used;

        /// <summary>
        /// ECAT从站授权
        /// </summary>
        [Description("ECAT从站授权")]
		public UInt32 dog_ecslave_num;

        /// <summary>
        /// ECAT从站使用标记
        /// </summary>
        [Description("ECAT从站使用标记")]
		public UInt32 dog_ecslave_used;

        /// <summary>
        /// NoTime授权
        /// </summary>
        [Description("NoTime授权")]
		public UInt32 dog_dotNetRT_num;

        /// <summary>
        /// NoTime使用标记
        /// </summary>
        [Description("NoTime使用标记")]
		public UInt32 dog_dotNetRT_used;

        /// <summary>
        /// 硬件授权日期管理标记
        /// </summary>
        [Description("硬件授权日期管理标记")]
		public UInt32 dog_date_flag;

        /// <summary>
        /// 硬件授权到期时间:年
        /// </summary>
        [Description("硬件授权到期时间:年")]
		public UInt32 dog_date_year;

        /// <summary>
        /// 硬件授权到期时间:月
        /// </summary>
        [Description("硬件授权到期时间:月")]
		public UInt32 dog_date_month; 

        /// <summary>
        /// 硬件授权到期时间:日
        /// </summary>
        [Description("硬件授权到期时间:日")]
		public UInt32 dog_date_day;

        /// <summary>
        /// 授权错误标记，可在ProR中查看详细信息 0=无错误
        /// </summary>
        [Description("授权错误标记，可在ProR中查看详细信息 0=无错误")]
		public UInt32 dog_err;

        /// <summary>
        /// 弃用
        /// </summary>
        [Description("弃用")]
		public UInt32 axis_advance;

        /// <summary>
        /// 弃用
        /// </summary>
        [Description("弃用")]
		public UInt32 axis_advance_a;

        /// <summary>
        /// 弃用
        /// </summary>
        [Description("弃用")]
		public UInt32 axis_advance_b;

        /// <summary>
        /// 弃用
        /// </summary>
        [Description("弃用")]
		public UInt32 axis_advance_c;

        /// <summary>
        /// 弃用
        /// </summary>
        [Description("弃用")]
		public UInt32 axis_advance_d;

        /// <summary>
        /// 主站B启用标记
        /// </summary>
        [Description("主站B启用标记")]
		public UInt32 nodeb_ena;

        /// <summary>
        /// 主站C启用标记
        /// </summary>
        [Description("主站C启用标记")]
		public UInt32 nodec_ena;

        /// <summary>
        /// 主站D启用标记
        /// </summary>
        [Description("主站D启用标记")]
		public UInt32 noded_ena;

        /// <summary>
        /// 软件模式PSO通道数量
        /// </summary>
        [Description("软件模式PSO通道数量")]
		public UInt32 soft_pos_num;

        /// <summary>
        /// 坐标系总数量
        /// </summary>
        [Description("坐标系总数量")]
		public UInt32 group_num;

        /// <summary>
        /// 坐标系最大支持的缓冲区数量
        /// </summary>
        [Description("坐标系最大支持的缓冲区数量")]
		public UInt32 group_item_num;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 数字输入配置
	/// </summary>
	public struct YKM_DigitalInput
	{
        /// <summary>
        /// 字节偏移
        /// </summary>
        [Description("字节偏移")]
		public UInt32 byte_offset;

        /// <summary>
        /// 位偏移
        /// </summary>
        [Description("位偏移")]
		public UInt32 bit_offset;

        /// <summary>
        /// 滤波时间
        /// </summary>
        [Description("滤波时间")]
		public UInt32 filter_tim;

        /// <summary>
        /// 有效值
        /// </summary>
        [Description("有效值")]
		public UInt32 value;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 启用
        /// </summary>
        [Description("启用")]
		public UInt32 enable;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;
	} 

	/// <summary>
	/// 数字输出配置
	/// </summary>
	public struct YKM_DigitalOutput
	{
        /// <summary>
        /// 字节偏移
        /// </summary>
        [Description("字节偏移")]
		public UInt32 byte_offset;

        /// <summary>
        /// 位偏移
        /// </summary>
        [Description("位偏移")]
		public UInt32 bit_offset;

        /// <summary>
        /// 输出有效值
        /// </summary>
        [Description("输出有效值")]
		public UInt32 value;

        /// <summary>
        /// 启用
        /// </summary>
        [Description("启用")]
		public UInt32 enable;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;
	} 

	/// <summary>
	/// windows蓝屏后的行为
	/// </summary>
	public struct YKM_BlueScreen
	{
        /// <summary>
        /// 停止所有轴
        /// </summary>
        [Description("停止所有轴")]
		public UInt32 stop_axis;

        /// <summary>
        /// 关闭所有IO
        /// </summary>
        [Description("关闭所有IO")]
		public UInt32 close_output;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 启用
        /// </summary>
        [Description("启用")]
		public UInt32 enable;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;
	} 

	/// <summary>
	/// 全局配置信息
	/// </summary>
	public struct YKM_GlobalProfile
	{
        /// <summary>
        /// windows蓝屏后的行为
        /// </summary>
        [Description("windows蓝屏后的行为")]
		public YKM_BlueScreen windows_crash;

        /// <summary>
        /// 急停输入1
        /// </summary>
        [Description("急停输入1")]
		public YKM_DigitalInput emg_stop_input1;

        /// <summary>
        /// 急停输入2
        /// </summary>
        [Description("急停输入2")]
		public YKM_DigitalInput emg_stop_input2;

        /// <summary>
        /// 急停输入3
        /// </summary>
        [Description("急停输入3")]
		public YKM_DigitalInput emg_stop_input3;

        /// <summary>
        /// 急停输入4
        /// </summary>
        [Description("急停输入4")]
		public YKM_DigitalInput emg_stop_input4;

        /// <summary>
        /// 急停输入5
        /// </summary>
        [Description("急停输入5")]
		public YKM_DigitalInput emg_stop_input5;

        /// <summary>
        /// 急停输入6
        /// </summary>
        [Description("急停输入6")]
		public YKM_DigitalInput emg_stop_input6;

        /// <summary>
        /// 急停输入7
        /// </summary>
        [Description("急停输入7")]
		public YKM_DigitalInput emg_stop_input7;

        /// <summary>
        /// 急停输入8
        /// </summary>
        [Description("急停输入8")]
		public YKM_DigitalInput emg_stop_input8;

        /// <summary>
        /// 急停输出1
        /// </summary>
        [Description("急停输出1")]
		public YKM_DigitalOutput emg_stop_output1;

        /// <summary>
        /// 急停输出2
        /// </summary>
        [Description("急停输出2")]
		public YKM_DigitalOutput emg_stop_output2;

        /// <summary>
        /// 急停输出3
        /// </summary>
        [Description("急停输出3")]
		public YKM_DigitalOutput emg_stop_output3;

        /// <summary>
        /// 急停输出4
        /// </summary>
        [Description("急停输出4")]
		public YKM_DigitalOutput emg_stop_output4;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26, res27, res28, res29, res30;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36, res37, res38, res39, res40;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46, res57, res58, res59, res60;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res61, res62, res63, res64, res65, res66, res67, res68, res69, res70;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res71, res72, res73, res74, res75, res76, res77, res78, res79, res80;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res81, res82, res83, res84, res85, res86, res87, res88, res89, res90;
	} 

	/// <summary>
	/// 全局状态信息
	/// </summary>
	public struct YKM_GlobalStatus
	{
        /// <summary>
        /// windows蓝屏状态 0=未蓝屏 其他=蓝屏
        /// </summary>
        [Description("windows蓝屏状态 0=未蓝屏 其他=蓝屏")]
		public UInt32 window_blue;

        /// <summary>
        /// 软件急停信号状态
        /// </summary>
        [Description("软件急停信号状态")]
		public UInt32 emg_stop_soft;

        /// <summary>
        /// 急停输入1状态
        /// </summary>
        [Description("急停输入1状态")]
		public UInt32 emg_stop_input1;

        /// <summary>
        /// 急停输入2状态
        /// </summary>
        [Description("急停输入2状态")]
		public UInt32 emg_stop_input2;

        /// <summary>
        /// 急停输入3状态
        /// </summary>
        [Description("急停输入3状态")]
		public UInt32 emg_stop_input3;

        /// <summary>
        /// 急停输入4状态
        /// </summary>
        [Description("急停输入4状态")]
		public UInt32 emg_stop_input4;

        /// <summary>
        /// 急停输入5状态
        /// </summary>
        [Description("急停输入5状态")]
		public UInt32 emg_stop_input5;

        /// <summary>
        /// 急停输入6状态
        /// </summary>
        [Description("急停输入6状态")]
		public UInt32 emg_stop_input6;

        /// <summary>
        /// 急停输入7状态
        /// </summary>
        [Description("急停输入7状态")]
		public UInt32 emg_stop_input7;

        /// <summary>
        /// 急停输入8状态
        /// </summary>
        [Description("急停输入8状态")]
		public UInt32 emg_stop_input8;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26, res27, res28, res29, res30;
	} 

	/// <summary>
	/// 总线实时信息
	/// </summary>
	public struct YKM_BusInfo
	{
        /// <summary>
        /// 0:正在初始化 1:完全运行中
        /// </summary>
        [Description("0:正在初始化 1:完全运行中")]
		public UInt32 running;

        /// <summary>
        /// 系统最小负载(us)
        /// </summary>
        [Description("系统最小负载(us)")]
		public Int32 min_payload;

        /// <summary>
        /// 系统最大负载(us)
        /// </summary>
        [Description("系统最大负载(us)")]
		public Int32 max_payload;

        /// <summary>
        /// 系统当前负载(us)
        /// </summary>
        [Description("系统当前负载(us)")]
		public Int32 cur_payload;

        /// <summary>
        /// 最小DC偏移(us)
        /// </summary>
        [Description("最小DC偏移(us)")]
		public Int32 min_shift;

        /// <summary>
        /// 最大DC偏移(us)
        /// </summary>
        [Description("最大DC偏移(us)")]
		public Int32 max_shift;

        /// <summary>
        /// 当前DC偏移(us)
        /// </summary>
        [Description("当前DC偏移(us)")]
		public Int32 cur_shift;

        /// <summary>
        /// 配置的从站数量，包含未启用站点和移除站点
        /// </summary>
        [Description("配置的从站数量，包含未启用站点和移除站点")]
		public UInt32 config_num;

        /// <summary>
        /// 配置中未移除的从站数量
        /// </summary>
        [Description("配置中未移除的从站数量")]
		public UInt32 enable_num;

        /// <summary>
        /// 实际检测到的从站数量
        /// </summary>
        [Description("实际检测到的从站数量")]
		public UInt32 active_num;

        /// <summary>
        /// 总线初始化流程状态
        /// </summary>
        [Description("总线初始化流程状态")]
		public UInt32 ecat_reset_phase;

        /// <summary>
        /// 调试用1
        /// </summary>
        [Description("调试用1")]
		public UInt32 debug1;

        /// <summary>
        /// 授权错误状态
        /// </summary>
        [Description("授权错误状态")]
		public UInt32 dog_status;

        /// <summary>
        /// 调试用2
        /// </summary>
        [Description("调试用2")]
		public UInt32 debug2;

        /// <summary>
        /// PLC复位流程状态
        /// </summary>
        [Description("PLC复位流程状态")]
		public UInt32 plc_reset_phase;

        /// <summary>
        /// 调试用3
        /// </summary>
        [Description("调试用3")]
		public UInt32 debug3;

        /// <summary>
        /// 帧丢失计数
        /// </summary>
        [Description("帧丢失计数")]
		public UInt32 lost_frames;

        /// <summary>
        /// WKC丢失帧计数
        /// </summary>
        [Description("WKC丢失帧计数")]
		public UInt32 lost_wkc;

        /// <summary>
        /// 节点启动状态 0:未启用 1=已启用
        /// </summary>
        [Description("节点启动状态 0:未启用 1=已启用")]
		public UInt32 node_enable;

        /// <summary>
        /// 节点激活标记 0:未激活 其它:已激活
        /// </summary>
        [Description("节点激活标记 0:未激活 其它:已激活")]
		public UInt32 node_active;

        /// <summary>
        /// 同步周期，单位us
        /// </summary>
        [Description("同步周期，单位us")]
		public UInt32 dc_cycle;

        /// <summary>
        /// 掉线的从站数量
        /// </summary>
        [Description("掉线的从站数量")]
		public UInt32 offline_num;

        /// <summary>
        /// 每us中CPU的Tick数量
        /// </summary>
        [Description("每us中CPU的Tick数量")]
		public ulong cpu_ticks;

        /// <summary>
        /// KMO1最大负载(us)
        /// </summary>
        [Description("KMO1最大负载(us)")]
		public Int32 max_kmo1_payload;

        /// <summary>
        /// KMO1当前负载(us)
        /// </summary>
        [Description("KMO1当前负载(us)")]
		public Int32 cur_kmo1_payload;

        /// <summary>
        /// KMO2最大负载(us)
        /// </summary>
        [Description("KMO2最大负载(us)")]
		public Int32 max_kmo2_payload;

        /// <summary>
        /// KMO2当前负载(us)
        /// </summary>
        [Description("KMO2当前负载(us)")]
		public Int32 cur_kmo2_payload;

        /// <summary>
        /// CNC最大负载(us)
        /// </summary>
        [Description("CNC最大负载(us)")]
		public Int32 max_cnc_payload;

        /// <summary>
        /// CNC当前负载(us)
        /// </summary>
        [Description("CNC当前负载(us)")]
		public Int32 cur_cnc_payload;

        /// <summary>
        /// 心跳计数，每个运动周期加1
        /// </summary>
        [Description("心跳计数，每个运动周期加1")]
		public ulong heart_tick;

        /// <summary>
        /// 系统错误类型
        /// </summary>
        [Description("系统错误类型")]
		public YKM_SYSTEM_ERROR sys_error_type;

        /// <summary>
        /// 系统层错误代码1
        /// </summary>
        [Description("系统层错误代码1")]
		public UInt32 sys_error_code1;

        /// <summary>
        /// 系统层错误代码2
        /// </summary>
        [Description("系统层错误代码2")]
		public UInt32 sys_error_code2;

        /// <summary>
        /// 链路层错误类型
        /// </summary>
        [Description("链路层错误类型")]
		public YKM_LINK_ERROR link_error_type;

        /// <summary>
        /// 链路层错误代码1
        /// </summary>
        [Description("链路层错误代码1")]
		public UInt32 link_error_code1;

        /// <summary>
        /// 链路层错误代码2
        /// </summary>
        [Description("链路层错误代码2")]
		public UInt32 link_error_code2;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 总线从站状态
	/// </summary>
	public struct YKM_SlaveStatus
	{
        /// <summary>
        /// 0x130寄存器当前值
        /// </summary>
        [Description("0x130寄存器当前值")]
		public UInt16 esc_status;

        /// <summary>
        /// 前面板ID
        /// </summary>
        [Description("前面板ID")]
		public UInt16 station_id;

        /// <summary>
        /// 时钟偏差 0x920寄存器
        /// </summary>
        [Description("时钟偏差 0x920寄存器")]
		public Int32 clock_offset;

        /// <summary>
        /// 错误类型
        /// </summary>
        [Description("错误类型")]
		public YKM_SLAVE_ERROR app_type;

        /// <summary>
        /// 错误代码
        /// </summary>
        [Description("错误代码")]
		public UInt32 app_code;

        /// <summary>
        /// COE访问错误的主索引(高16位)和子索引(低16位)
        /// </summary>
        [Description("COE访问错误的主索引(高16位)和子索引(低16位)")]
		public UInt32 coe_type;

        /// <summary>
        /// COE标准错误代码
        /// </summary>
        [Description("COE标准错误代码")]
		public UInt32 coe_code;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 al_res;

        /// <summary>
        /// AL寄存器的值(0x130)锁存值
        /// </summary>
        [Description("AL寄存器的值(0x130)锁存值")]
		public UInt32 al_code;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// PDO缓冲区状态
	/// </summary>
	public struct YKM_PDOBufferStatus
	{
        /// <summary>
        /// 0=禁用 1=启用
        /// </summary>
        [Description("0=禁用 1=启用")]
		public UInt32 enable;

        /// <summary>
        /// 缓冲区深度
        /// </summary>
        [Description("缓冲区深度")]
		public UInt32 depth;

        /// <summary>
        /// 缓冲区头指针
        /// </summary>
        [Description("缓冲区头指针")]
		public UInt32 head;

        /// <summary>
        /// 缓冲区尾指针
        /// </summary>
        [Description("缓冲区尾指针")]
		public UInt32 tail;

        /// <summary>
        /// 缓冲区空闲数量
        /// </summary>
        [Description("缓冲区空闲数量")]
		public UInt32 idel;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 系统心跳，每周期加1
        /// </summary>
        [Description("系统心跳，每周期加1")]
		public ulong heart_tick;

        /// <summary>
        /// 启动时的心跳tick
        /// </summary>
        [Description("启动时的心跳tick")]
		public ulong start_tick;

        /// <summary>
        /// 轴运动状态 0=未运动  非0:运动中
        /// </summary>
        [Description("轴运动状态 0=未运动  非0:运动中")]
		public UInt32 Active;

        /// <summary>
        /// 指令完成状态  0：未完成  非0：已完成
        /// </summary>
        [Description("指令完成状态  0：未完成  非0：已完成")]
		public UInt32 Done;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 单轴基本运动参数配置
	/// </summary>
	public struct YKM_AxisProfile
	{
        /// <summary>
        /// 加速曲线选择
        /// </summary>
        [Description("加速曲线选择")]
		public YKM_MotionCurveType curve_type;

        /// <summary>
        /// 匀速段最小时间(us单位)，未实现
        /// </summary>
        [Description("匀速段最小时间(us单位)，未实现")]
		public UInt32 constant_velocity_tim;

        /// <summary>
        /// 匀加/减速段最小时间(us单位)，未实现
        /// </summary>
        [Description("匀加/减速段最小时间(us单位)，未实现")]
		public UInt32 constant_acceleration_tim;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 最低速度unit/s
        /// </summary>
        [Description("最低速度unit/s")]
		public double start_velocity;

        /// <summary>
        /// 停止速度unit/s
        /// </summary>
        [Description("停止速度unit/s")]
		public double stop_velocity;

        /// <summary>
        /// 最高速度unit/s
        /// </summary>
        [Description("最高速度unit/s")]
		public double max_velocity;

        /// <summary>
        /// 最大加速度 unit/s^2
        /// </summary>
        [Description("最大加速度 unit/s^2")]
		public double max_acceleration;

        /// <summary>
        /// 最大变加速度 unit/s^3
        /// </summary>
        [Description("最大变加速度 unit/s^3")]
		public double max_jerk;

        /// <summary>
        /// 急停时的减速度unit/s^2，如碰硬限位,急停stop指令
        /// </summary>
        [Description("急停时的减速度unit/s^2，如碰硬限位,急停stop指令")]
		public double stop_dec_emg;

        /// <summary>
        /// 缓停时的减速度unit/s^2，如缓停stop指令
        /// </summary>
        [Description("缓停时的减速度unit/s^2，如缓停stop指令")]
		public double stop_dec_smooth;

        /// <summary>
        /// 软限位有效的减速度
        /// </summary>
        [Description("软限位有效的减速度")]
		public double stop_dec_limitsoft;

        /// <summary>
        /// 停止信号有效的减速度 YKM_StopConfig
        /// </summary>
        [Description("停止信号有效的减速度 YKM_StopConfig")]
		public double stop_dec_dinput;

        /// <summary>
        /// 停止时的变加速度unit/s^3
        /// </summary>
        [Description("停止时的变加速度unit/s^3")]
		public double stop_dec_jerk;

        /// <summary>
        /// 位置到位范围, 单位unit, 0=不启用
        /// </summary>
        [Description("位置到位范围, 单位unit, 0=不启用")]
		public double inp;

        /// <summary>
        /// 到位稳定时间 单位微秒
        /// </summary>
        [Description("到位稳定时间 单位微秒")]
		public UInt32 inp_tim;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res1;

        /// <summary>
        /// 最大跟随误差, 单位unit， 0=不启用
        /// </summary>
        [Description("最大跟随误差, 单位unit， 0=不启用")]
		public double follow;

        /// <summary>
        /// 反馈位置到位范围1, 单位unit
        /// </summary>
        [Description("反馈位置到位范围1, 单位unit")]
		public double inp1_fb;

        /// <summary>
        /// 反馈位置到位范围2, 单位unit
        /// </summary>
        [Description("反馈位置到位范围2, 单位unit")]
		public double inp2_fb;

        /// <summary>
        /// 反馈位置到位范围3, 单位unit
        /// </summary>
        [Description("反馈位置到位范围3, 单位unit")]
		public double inp3_fb;

        /// <summary>
        /// 反馈位置到位范围4, 单位unit
        /// </summary>
        [Description("反馈位置到位范围4, 单位unit")]
		public double inp4_fb;

        /// <summary>
        /// 反馈位置到位范围5, 单位unit
        /// </summary>
        [Description("反馈位置到位范围5, 单位unit")]
		public double inp5_fb;

        /// <summary>
        /// 反馈位置到位范围6, 单位unit
        /// </summary>
        [Description("反馈位置到位范围6, 单位unit")]
		public double inp6_fb;

        /// <summary>
        /// 转矩到位范围 单位0.1%
        /// </summary>
        [Description("转矩到位范围 单位0.1%")]
		public double tq_inp;

        /// <summary>
        /// 转矩到位稳定时间 毫秒单位
        /// </summary>
        [Description("转矩到位稳定时间 毫秒单位")]
		public UInt32 tq_tim;

        /// <summary>
        /// 模轴模式 0=禁用 1=启用, 未实现
        /// </summary>
        [Description("模轴模式 0=禁用 1=启用, 未实现")]
		public UInt32 mod_mode;

        /// <summary>
        /// 模轴开始位置
        /// </summary>
        [Description("模轴开始位置")]
		public double mod_low;

        /// <summary>
        /// 模轴结束位置
        /// </summary>
        [Description("模轴结束位置")]
		public double mod_high;

        /// <summary>
        /// 和主轴的最大跟随偏差
        /// </summary>
        [Description("和主轴的最大跟随偏差")]
		public double gantry_error;

        /// <summary>
        /// 到位超时时间(微秒单位) 最大3秒
        /// </summary>
        [Description("到位超时时间(微秒单位) 最大3秒")]
		public UInt32 inp_timout;

        /// <summary>
        /// 对齐
        /// </summary>
        [Description("对齐")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res61, res62, res63, res634, res65, res66;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res71, res72, res73, res74, res75, res76;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res81, res82, res83, res84, res85, res86;
	} 

	/// <summary>
	/// 单轴基本运动参数,到位相关
	/// </summary>
	public struct YKM_AxisProfileInp
	{
        /// <summary>
        /// 位置到位范围, 单位unit, 0=不启用
        /// </summary>
        [Description("位置到位范围, 单位unit, 0=不启用")]
		public double inp;

        /// <summary>
        /// 到位稳定时间 单位微秒
        /// </summary>
        [Description("到位稳定时间 单位微秒")]
		public UInt32 inp_tim;

        /// <summary>
        /// 到位超时时间 单位微秒
        /// </summary>
        [Description("到位超时时间 单位微秒")]
		public UInt32 inp_timout;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 轴状态
	/// </summary>
	public struct YKM_AxisStatus
	{
        /// <summary>
        /// 原点信号状态  0：信号无效  非0：信号有效
        /// </summary>
        [Description("原点信号状态  0：信号无效  非0：信号有效")]
		public UInt32 HomeSwitch;

        /// <summary>
        /// 硬件正限位状态 0：信号无效  非0：信号有效
        /// </summary>
        [Description("硬件正限位状态 0：信号无效  非0：信号有效")]
		public UInt32 LimitSwitchPos;

        /// <summary>
        /// 硬件负限位状态 0：信号无效  非0：信号有效
        /// </summary>
        [Description("硬件负限位状态 0：信号无效  非0：信号有效")]
		public UInt32 LimitSwitchNeg;

        /// <summary>
        /// 正软限位到位状态 0：信号无效  非0：信号有效
        /// </summary>
        [Description("正软限位到位状态 0：信号无效  非0：信号有效")]
		public UInt32 LimitSoftPos;

        /// <summary>
        /// 负软限位到位状态 0：信号无效  非0：信号有效
        /// </summary>
        [Description("负软限位到位状态 0：信号无效  非0：信号有效")]
		public UInt32 LimitSoftNeg;

        /// <summary>
        /// 驱动器状态 0：未使能  非0：已使能
        /// </summary>
        [Description("驱动器状态 0：未使能  非0：已使能")]
		public UInt32 PowerOn;

        /// <summary>
        /// 回原状态  0：未完成  非0：已完成
        /// </summary>
        [Description("回原状态  0：未完成  非0：已完成")]
		public UInt32 IsHomed;

        /// <summary>
        /// 速度模式,到达设定速度(未实现)
        /// </summary>
        [Description("速度模式,到达设定速度(未实现)")]
		public UInt32 InVelocity;

        /// <summary>
        /// 弃用
        /// </summary>
        [Description("弃用")]
		public UInt32 IsGroup;

        /// <summary>
        /// 轴运动状态 0=未运动  非0:运动中
        /// </summary>
        [Description("轴运动状态 0=未运动  非0:运动中")]
		public UInt32 Active;

        /// <summary>
        /// 指令完成状态  0：未完成  非0：已完成
        /// </summary>
        [Description("指令完成状态  0：未完成  非0：已完成")]
		public UInt32 Done;

        /// <summary>
        /// 轴报警状态 0：无报警  非0：有报警
        /// </summary>
        [Description("轴报警状态 0：无报警  非0：有报警")]
		public UInt32 Warnning;

        /// <summary>
        /// 运动轴错误代码
        /// </summary>
        [Description("运动轴错误代码")]
		public YKM_MC_ERROR AxisWarnID;

        /// <summary>
        /// 规划器错误代码
        /// </summary>
        [Description("规划器错误代码")]
		public UInt32 PlannerErrorID;

        /// <summary>
        /// 驱动器报警代码， 等于603F寄存器内容
        /// </summary>
        [Description("驱动器报警代码， 等于603F寄存器内容")]
		public UInt32 ServoErrorID;

        /// <summary>
        /// 旧功能
        /// </summary>
        [Description("旧功能")]
		public UInt32 Advance;

        /// <summary>
        /// 当前机械补偿量 螺距补偿/二维补偿给定
        /// </summary>
        [Description("当前机械补偿量 螺距补偿/二维补偿给定")]
		public double pitchValue;

        /// <summary>
        /// 总线节点
        /// </summary>
        [Description("总线节点")]
		public YKM_NODE masterNode;

        /// <summary>
        /// 跟随模式的主轴  0：否 非0：是
        /// </summary>
        [Description("跟随模式的主轴  0：否 非0：是")]
		public UInt32 followMaster;

        /// <summary>
        /// 反馈位置1比较到位 0：未到位 非0：已到位
        /// </summary>
        [Description("反馈位置1比较到位 0：未到位 非0：已到位")]
		public UInt32 fbInp1;

        /// <summary>
        /// 反馈位置2比较到位 0：未到位 非0：已到位
        /// </summary>
        [Description("反馈位置2比较到位 0：未到位 非0：已到位")]
		public UInt32 fbInp2;

        /// <summary>
        /// 反馈位置3比较到位 0：未到位 非0：已到位
        /// </summary>
        [Description("反馈位置3比较到位 0：未到位 非0：已到位")]
		public UInt32 fbInp3;

        /// <summary>
        /// 反馈位置4比较到位 0：未到位 非0：已到位
        /// </summary>
        [Description("反馈位置4比较到位 0：未到位 非0：已到位")]
		public UInt32 fbInp4;

        /// <summary>
        /// 反馈位置5比较到位 0：未到位 非0：已到位
        /// </summary>
        [Description("反馈位置5比较到位 0：未到位 非0：已到位")]
		public UInt32 fbInp5;

        /// <summary>
        /// 反馈位置6比较到位 0：未到位 非0：已到位
        /// </summary>
        [Description("反馈位置6比较到位 0：未到位 非0：已到位")]
		public UInt32 fbInp6;

        /// <summary>
        /// 规划周期数量
        /// </summary>
        [Description("规划周期数量")]
		public UInt32 cmdLoop;

        /// <summary>
        /// 运行周期数量
        /// </summary>
        [Description("运行周期数量")]
		public UInt32 actLoop;

        /// <summary>
        /// 剩余规划周期数量 -1:无效
        /// </summary>
        [Description("剩余规划周期数量 -1:无效")]
		public Int32 remainLoop;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 changeLoop;

        /// <summary>
        /// 算法耗时(us)
        /// </summary>
        [Description("算法耗时(us)")]
		public double payload;

        /// <summary>
        /// 锁存的Busy值
        /// </summary>
        [Description("锁存的Busy值")]
		public UInt32 lockBusy;

        /// <summary>
        /// 连续运动缓冲区空闲数量
        /// </summary>
        [Description("连续运动缓冲区空闲数量")]
		public UInt32 contiIdel;

        /// <summary>
        /// 连续运动当前行号
        /// </summary>
        [Description("连续运动当前行号")]
		public UInt32 contiCurrent;

        /// <summary>
        /// 轴类型
        /// </summary>
        [Description("轴类型")]
		public YKM_AxisPhy phyType;

        /// <summary>
        /// 轴主编号
        /// </summary>
        [Description("轴主编号")]
		public UInt32 phyMain;

        /// <summary>
        /// 轴子编号
        /// </summary>
        [Description("轴子编号")]
		public UInt32 phySub;

        /// <summary>
        /// 位置跟随误差
        /// </summary>
        [Description("位置跟随误差")]
		public double position_lag;

        /// <summary>
        /// 位置偏差(上位机位置减去驱动器位置) 脉冲单位
        /// </summary>
        [Description("位置偏差(上位机位置减去驱动器位置) 脉冲单位")]
		public long position_offset;

        /// <summary>
        /// 运动方向 1:正向 -1:负向 0:未运动
        /// </summary>
        [Description("运动方向 1:正向 -1:负向 0:未运动")]
		public Int32 direction;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 回原点参数
	/// </summary>
	public struct YKM_HomeConfig
	{
        /// <summary>
        /// 回原点模式，参考CIA402规范
        /// </summary>
        [Description("回原点模式，参考CIA402规范")]
		public YKM_HOME_MODE mode;

        /// <summary>
        /// 移动指定距离后将当前位置设为0;
        /// 等于MAGIC_FLAG时有效
        /// </summary>
        [Description("移动指定距离后将当前位置设为0;")]
		public UInt32 clearPosition;

        /// <summary>
        /// 搜索速度
        /// </summary>
        [Description("搜索速度")]
		public double velHigh;

        /// <summary>
        /// 爬行速度
        /// </summary>
        [Description("爬行速度")]
		public double velLow;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 找限位/原点开关的最大移动量
        /// </summary>
        [Description("找限位/原点开关的最大移动量")]
		public double switchMove;

        /// <summary>
        /// 找探针的最大移动量
        /// </summary>
        [Description("找探针的最大移动量")]
		public double probelMove;

        /// <summary>
        /// 回原完成后的移动距离
        /// </summary>
        [Description("回原完成后的移动距离")]
		public double offset;

        /// <summary>
        /// 转矩限制 未实现
        /// </summary>
        [Description("转矩限制 未实现")]
		public double torque_limit;

        /// <summary>
        /// 找到探针并减速停止后回原流程结束
        /// 等于MAGIC_FLAG时有效
        /// </summary>
        [Description("找到探针并减速停止后回原流程结束")]
		public UInt32 outOfProbe;

        /// <summary>
        /// 回原完成后当前位置不清零
        /// 等于MAGIC_FLAG时有效
        /// </summary>
        [Description("回原完成后当前位置不清零")]
		public UInt32 keepPosition;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 绝对运动配置
	/// </summary>
	public struct YKM_MoveAbsoluteConfig
	{
        /// <summary>
        /// 目标位置
        /// </summary>
        [Description("目标位置")]
		public double position;

        /// <summary>
        /// 速度 unit/s
        /// </summary>
        [Description("速度 unit/s")]
		public double velocity;

        /// <summary>
        /// 加速度  unit/s^2
        /// </summary>
        [Description("加速度  unit/s^2")]
		public double acceleration;

        /// <summary>
        /// 减速度  unit/s^2
        /// </summary>
        [Description("减速度  unit/s^2")]
		public double deceleration;

        /// <summary>
        /// 变加速度 unit / s^3
        /// </summary>
        [Description("变加速度 unit / s^3")]
		public double jerk; 

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 相对运动配置
	/// </summary>
	public struct YKM_MoveRelativeConfig
	{
        /// <summary>
        /// 相对位移量
        /// </summary>
        [Description("相对位移量")]
		public double distance;

        /// <summary>
        /// 速度 unit/s
        /// </summary>
        [Description("速度 unit/s")]
		public double velocity;

        /// <summary>
        /// 加速度  unit/s^2
        /// </summary>
        [Description("加速度  unit/s^2")]
		public double acceleration;

        /// <summary>
        /// 减速度  unit/s^2
        /// </summary>
        [Description("减速度  unit/s^2")]
		public double deceleration;

        /// <summary>
        /// 变加速度 unit / s^3
        /// </summary>
        [Description("变加速度 unit / s^3")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 速度运动配置
	/// </summary>
	public struct YKM_MoveVelocityConfig
	{
        /// <summary>
        /// 运动方向
        /// </summary>
        [Description("运动方向")]
		public YKM_DIRECTION direction;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 速度 unit/s
        /// </summary>
        [Description("速度 unit/s")]
		public double velocity;

        /// <summary>
        /// 加速度  unit/s^2
        /// </summary>
        [Description("加速度  unit/s^2")]
		public double acceleration;

        /// <summary>
        /// 减速度  unit/s^2
        /// </summary>
        [Description("减速度  unit/s^2")]
		public double deceleration;

        /// <summary>
        /// 变加速度 unit / s^3
        /// </summary>
        [Description("变加速度 unit / s^3")]
		public double jerk;	

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 转矩运动配置
	/// </summary>
	public struct YKM_MoveTorqueConfig
	{
        /// <summary>
        /// 速度限制 单位：r/min
        /// </summary>
        [Description("速度限制 单位：r/min")]
		public double velocity;

        /// <summary>
        /// 转矩值  单位：0.1%
        /// </summary>
        [Description("转矩值  单位：0.1%")]
		public double torque;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 位置-转矩配置
	/// </summary>
	public struct YKM_PositionTorqueConfig
	{
        /// <summary>
        /// 补偿原点
        /// </summary>
        [Description("补偿原点")]
		public UInt32 originIndex;

        /// <summary>
        /// 补偿行数量
        /// </summary>
        [Description("补偿行数量")]
		public UInt32 count;

        /// <summary>
        /// 原始点的坐标位置
        /// </summary>
        [Description("原始点的坐标位置")]
		public double originPosition;

        /// <summary>
        /// 补偿间隔
        /// </summary>
        [Description("补偿间隔")]
		public double posInterval;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 反向间隙补偿配置
	/// </summary>
	public struct YKM_BacklashConfig
	{
        /// <summary>
        /// 0:应用正向的反向间隙补偿; 1:应用负向的反向间隙补偿
        /// </summary>
        [Description("0:应用正向的反向间隙补偿; 1:应用负向的反向间隙补偿")]
		public Int32 offsetDirection;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 最大可以设置的反向间隙补偿量
        /// </summary>
        [Description("最大可以设置的反向间隙补偿量")]
		public double backlashHigh;

        /// <summary>
        /// 最小可以设置的反向间隙补偿量
        /// </summary>
        [Description("最小可以设置的反向间隙补偿量")]
		public double backlashLow;

        /// <summary>
        /// 反向时应用反向间隙最大补偿量时的距离
        /// </summary>
        [Description("反向时应用反向间隙最大补偿量时的距离")]
		public double distanceHigh;

        /// <summary>
        /// 反向时应用反向间隙最小补偿量时的距离
        /// </summary>
        [Description("反向时应用反向间隙最小补偿量时的距离")]
		public double distanceLow;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 一维螺距补偿配置
	/// </summary>
	public struct YKM_PitchError1DConfig
	{
        /// <summary>
        /// 补偿原点
        /// </summary>
        [Description("补偿原点")]
		public UInt32 originIndex;

        /// <summary>
        /// 补偿数量
        /// </summary>
        [Description("补偿数量")]
		public UInt32 count;	

        /// <summary>
        /// 原始点的坐标位置
        /// </summary>
        [Description("原始点的坐标位置")]
		public double originPosition;

        /// <summary>
        /// 节点间隔
        /// </summary>
        [Description("节点间隔")]
		public double pitchInterval;

        /// <summary>
        /// 调整速度
        /// </summary>
        [Description("调整速度")]
		public double catchUpVel;

        /// <summary>
        /// 调整加速度
        /// </summary>
        [Description("调整加速度")]
		public double catchUpAcc;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 二维螺距补偿配置
	/// </summary>
	public struct YKM_PitchError2DConfig
	{
        /// <summary>
        /// 生成补偿数据轴序号X
        /// </summary>
        [Description("生成补偿数据轴序号X")]
		public UInt32 axisIndex0;

        /// <summary>
        /// 生成补偿数据轴序号Y
        /// </summary>
        [Description("生成补偿数据轴序号Y")]
		public UInt32 axisIndex1;

        /// <summary>
        /// X补偿原点
        /// </summary>
        [Description("X补偿原点")]
		public UInt32 originIndex0;

        /// <summary>
        /// Y补偿原点
        /// </summary>
        [Description("Y补偿原点")]
		public UInt32 originIndex1;

        /// <summary>
        /// X补偿数量
        /// </summary>
        [Description("X补偿数量")]
		public UInt32 count0;

        /// <summary>
        /// Y补偿数量
        /// </summary>
        [Description("Y补偿数量")]
		public UInt32 count1;

        /// <summary>
        /// 原始点的坐标位置X
        /// </summary>
        [Description("原始点的坐标位置X")]
		public double originPosition0;

        /// <summary>
        /// 原始点的坐标位置Y
        /// </summary>
        [Description("原始点的坐标位置Y")]
		public double originPosition1;

        /// <summary>
        /// X方向节点间隔
        /// </summary>
        [Description("X方向节点间隔")]
		public double pitchInterval0;

        /// <summary>
        /// Y方向节点间隔
        /// </summary>
        [Description("Y方向节点间隔")]
		public double pitchInterval1;

        /// <summary>
        /// 调整速度
        /// </summary>
        [Description("调整速度")]
		public double catchUpVel;

        /// <summary>
        /// 调整加速度
        /// </summary>
        [Description("调整加速度")]
		public double catchUpAcc;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 单轴跟随配置
	/// </summary>
	public struct YKM_FollowAxis1Config
	{
        /// <summary>
        /// 跟随方式
        /// </summary>
        [Description("跟随方式")]
		public YKM_FollowMode mode;

        /// <summary>
        /// 主轴信息选择
        /// </summary>
        [Description("主轴信息选择")]
		public YKM_AxisFollowType source;

        /// <summary>
        /// 主轴序号
        /// </summary>
        [Description("主轴序号")]
		public UInt32 axisMaster;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res;

        /// <summary>
        /// 分子
        /// </summary>
        [Description("分子")]
		public double numerator;

        /// <summary>
        /// 分母
        /// </summary>
        [Description("分母")]
		public double denominator;

        /// <summary>
        /// 加减速跟随:加速度
        /// </summary>
        [Description("加减速跟随:加速度")]
		public double Acceleration;

        /// <summary>
        /// 加减速跟随:减速度 未实现
        /// </summary>
        [Description("加减速跟随:减速度 未实现")]
		public double Deceleration;

        /// <summary>
        /// 加减速跟随:变加速度
        /// </summary>
        [Description("加减速跟随:变加速度")]
		public double Jerk;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 双轴跟随配置
	/// </summary>
	public struct YKM_FollowAxis2Config
	{
        /// <summary>
        /// 轴合成类型
        /// </summary>
        [Description("轴合成类型")]
		public YKM_CombineMode combineMode;

        /// <summary>
        /// 跟随方式
        /// </summary>
        [Description("跟随方式")]
		public YKM_FollowMode followMode;

        /// <summary>
        /// 主轴1信息选择
        /// </summary>
        [Description("主轴1信息选择")]
		public YKM_AxisFollowType source1;

        /// <summary>
        /// 主轴2信息选择
        /// </summary>
        [Description("主轴2信息选择")]
		public YKM_AxisFollowType source2;

        /// <summary>
        /// 主轴1序号
        /// </summary>
        [Description("主轴1序号")]
		public UInt32 axisMaster1;

        /// <summary>
        /// 主轴2序号
        /// </summary>
        [Description("主轴2序号")]
		public UInt32 axisMaster2;

        /// <summary>
        /// 分量分子1  合成圆模式时固定为1
        /// </summary>
        [Description("分量分子1  合成圆模式时固定为1")]
		public double numerator1;

        /// <summary>
        /// 分量分子2  合成圆模式时固定为1
        /// </summary>
        [Description("分量分子2  合成圆模式时固定为1")]
		public double numerator2;

        /// <summary>
        /// 合成分子
        /// </summary>
        [Description("合成分子")]
		public double numerator3;

        /// <summary>
        /// 分量分母1 合成圆模式时固定为1
        /// </summary>
        [Description("分量分母1 合成圆模式时固定为1")]
		public double denominator1;

        /// <summary>
        /// 分量分母2 合成圆模式时固定为1
        /// </summary>
        [Description("分量分母2 合成圆模式时固定为1")]
		public double denominator2;

        /// <summary>
        /// 合成分母
        /// </summary>
        [Description("合成分母")]
		public double denominator3;

        /// <summary>
        /// 圆心X;合成圆时使用
        /// </summary>
        [Description("圆心X;合成圆时使用")]
		public double center1;

        /// <summary>
        /// 圆心Y;合成圆时使用
        /// </summary>
        [Description("圆心Y;合成圆时使用")]
		public double center2;

        /// <summary>
        /// 加减速跟随:加速度
        /// </summary>
        [Description("加减速跟随:加速度")]
		public double Acceleration;

        /// <summary>
        /// 加减速跟随:减速度
        /// </summary>
        [Description("加减速跟随:减速度")]
		public double Deceleration;

        /// <summary>
        /// 加减速跟随:变加速度
        /// </summary>
        [Description("加减速跟随:变加速度")]
		public double Jerk;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// UG跟随配置
	/// </summary>
	public struct YKM_FollowUgConfig
	{
        /// <summary>
        /// 跟随曲线类型
        /// </summary>
        [Description("跟随曲线类型")]
		public YKM_FollowMode mode;

        /// <summary>
        /// 主站选择
        /// </summary>
        [Description("主站选择")]
		public YKM_NODE master;

        /// <summary>
        /// U编号
        /// </summary>
        [Description("U编号")]
		public UInt32 uIndex;

        /// <summary>
        /// G编号
        /// </summary>
        [Description("G编号")]
		public UInt32 gIndex;

        /// <summary>
        /// 0=16模式 1=32模式
        /// </summary>
        [Description("0=16模式 1=32模式")]
		public UInt32 bit32;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 分子
        /// </summary>
        [Description("分子")]
		public double numerator;

        /// <summary>
        /// 分母
        /// </summary>
        [Description("分母")]
		public double denominator;

        /// <summary>
        /// 加减速跟随:加速度
        /// </summary>
        [Description("加减速跟随:加速度")]
		public double Acceleration;

        /// <summary>
        /// 加减速跟随:减速度
        /// </summary>
        [Description("加减速跟随:减速度")]
		public double Deceleration;

        /// <summary>
        /// 加减速跟随:变加速度
        /// </summary>
        [Description("加减速跟随:变加速度")]
		public double Jerk;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系跟随配置
	/// </summary>
	public struct YKM_FollowGroupConfig
	{
        /// <summary>
        /// 坐标系编号
        /// </summary>
        [Description("坐标系编号")]
		public UInt32 groupIndex;

        /// <summary>
        /// 跟随模式
        /// </summary>
        [Description("跟随模式")]
		public YKM_FollowMode mode;

        /// <summary>
        /// 源数据
        /// </summary>
        [Description("源数据")]
		public YKM_AxisGroupType source;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 分子
        /// </summary>
        [Description("分子")]
		public double numerator;

        /// <summary>
        /// 分母
        /// </summary>
        [Description("分母")]
		public double denominator;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地编码器跟随配置
	/// </summary>
	public struct YKM_FollowEncoderConfig
	{
        /// <summary>
        /// 跟随曲线类型
        /// </summary>
        [Description("跟随曲线类型")]
		public YKM_FollowMode mode;

        /// <summary>
        /// 卡编号，默认为0
        /// </summary>
        [Description("卡编号，默认为0")]
		public UInt32 cardIndex;

        /// <summary>
        /// 编码器通道
        /// </summary>
        [Description("编码器通道")]
		public UInt32 encoderIndex;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 分子
        /// </summary>
        [Description("分子")]
		public double numerator;

        /// <summary>
        /// 分母
        /// </summary>
        [Description("分母")]
		public double denominator;

        /// <summary>
        /// 加减速跟随:加速度
        /// </summary>
        [Description("加减速跟随:加速度")]
		public double Acceleration;

        /// <summary>
        /// 加减速跟随:减速度
        /// </summary>
        [Description("加减速跟随:减速度")]
		public double Deceleration;

        /// <summary>
        /// 加减速跟随:变加速度
        /// </summary>
        [Description("加减速跟随:变加速度")]
		public double Jerk;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 凸轮配置
	/// </summary>
	public struct YKM_CamInConfig
	{
        /// <summary>
        /// 曲线类型
        /// </summary>
        [Description("曲线类型")]
		public YKM_CamCurve curve;

        /// <summary>
        /// 主轴序号
        /// </summary>
        [Description("主轴序号")]
		public UInt32 axisMaster;

        /// <summary>
        /// 0=单次运行 1=周期运行
        /// </summary>
        [Description("0=单次运行 1=周期运行")]
		public UInt32 periodic;

        /// <summary>
        /// 保留，固定写0=相对模式
        /// </summary>
        [Description("保留，固定写0=相对模式")]
		public UInt32 masterAbsolute;

        /// <summary>
        /// 保留，固定写0=相对模式
        /// </summary>
        [Description("保留，固定写0=相对模式")]
		public UInt32 slaveAbsolute;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 主轴缩放系数
        /// </summary>
        [Description("主轴缩放系数")]
		public double masterScaling;

        /// <summary>
        /// 从轴缩放系数
        /// </summary>
        [Description("从轴缩放系数")]
		public double slaveScaling;	

        /// <summary>
        /// 保留，默认写0
        /// </summary>
        [Description("保留，默认写0")]
		public double masterOffset;

        /// <summary>
        /// 保留，默认写0
        /// </summary>
        [Description("保留，默认写0")]
		public double slaveOffset;

        /// <summary>
        /// 启动距离
        /// </summary>
        [Description("启动距离")]
		public double startDistance;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 凸轮数据
	/// </summary>
	public struct YKM_CamTable
	{
        /// <summary>
        /// 主轴位置
        /// </summary>
        [Description("主轴位置")]
		public double masterPosition;

        /// <summary>
        /// 从轴位置
        /// </summary>
        [Description("从轴位置")]
		public double slavePosition;

        /// <summary>
        /// 速度比例：多项式模式用
        /// </summary>
        [Description("速度比例：多项式模式用")]
		public double velRate;

        /// <summary>
        /// 加速度比例：多项式模式用
        /// </summary>
        [Description("加速度比例：多项式模式用")]
		public double accRate;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系设置,最大三轴
	/// </summary>
	public struct YKM_GroupConfig
	{
        /// <summary>
        /// 旧功能
        /// </summary>
        [Description("旧功能")]
		public YKM_GroupSystem System;

        /// <summary>
        /// 轴数量 2或者3
        /// </summary>
        [Description("轴数量 2或者3")]
		public UInt32 axisNum;

        /// <summary>
        /// 轴0序号
        /// </summary>
        [Description("轴0序号")]
		public UInt32 axisIndex0;

        /// <summary>
        /// 轴1序号
        /// </summary>
        [Description("轴1序号")]
		public UInt32 axisIndex1;

        /// <summary>
        /// 轴2序号
        /// </summary>
        [Description("轴2序号")]
		public UInt32 axisIndex2;	

        /// <summary>
        /// 缓冲区深度 最小256，最大4096
        /// </summary>
        [Description("缓冲区深度 最小256，最大4096")]
		public UInt32 bufferDepth;

        /// <summary>
        /// 已弃用
        /// </summary>
        [Description("已弃用")]
		public YKM_NODE node;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res1, res2, res3;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 坐标系设置，最大32轴
	/// </summary>
	public struct YKM_GroupConfigEx
	{
        /// <summary>
        /// 旧功能
        /// </summary>
        [Description("旧功能")]
		public YKM_GroupSystem System;

        /// <summary>
        /// 轴数量 2~32轴
        /// </summary>
        [Description("轴数量 2~32轴")]
		public UInt32 axisNum;

        /// <summary>
        /// 轴序号列表,全局轴序号
        /// </summary>
        [Description("轴序号列表,全局轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axisList;

        /// <summary>
        /// 缓冲区深度 最小256，最大4096
        /// </summary>
        [Description("缓冲区深度 最小256，最大4096")]
		public UInt32 bufferDepth;

        /// <summary>
        /// 已弃用
        /// </summary>
        [Description("已弃用")]
		public YKM_NODE node;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 坐标系配置
	/// </summary>
	public struct YKM_GroupProfile
	{
        /// <summary>
        /// 启动速度unit/s
        /// </summary>
        [Description("启动速度unit/s")]
		public double start_velocity;

        /// <summary>
        /// 停止速度unit/s
        /// </summary>
        [Description("停止速度unit/s")]
		public double stop_velocity;

        /// <summary>
        /// 最高速度unit/s
        /// </summary>
        [Description("最高速度unit/s")]
		public double max_velocity;

        /// <summary>
        /// 急停时的减速度unit/s^2，如碰限位,下使能等
        /// </summary>
        [Description("急停时的减速度unit/s^2，如碰限位,下使能等")]
		public double stop_dec_emg;

        /// <summary>
        /// 缓停时的减速度unit/s^2，如stop指令
        /// </summary>
        [Description("缓停时的减速度unit/s^2，如stop指令")]
		public double stop_dec_smooth;

        /// <summary>
        /// 停止时的变加速度unit/s^3
        /// </summary>
        [Description("停止时的变加速度unit/s^3")]
		public double stop_dec_jerk;

        /// <summary>
        /// 过载比例，保留
        /// </summary>
        [Description("过载比例，保留")]
		public double overVel;

        /// <summary>
        /// 过载比例，保留
        /// </summary>
        [Description("过载比例，保留")]
		public double overAcc;

        /// <summary>
        /// 过载比例，保留
        /// </summary>
        [Description("过载比例，保留")]
		public double overJerk;

        /// <summary>
        /// 各轴的最大速度分量unit/s
        /// </summary>
        [Description("各轴的最大速度分量unit/s")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public double[] max_axis_velocity;

        /// <summary>
        /// 各轴的最大加速度分量unit/s^2
        /// </summary>
        [Description("各轴的最大加速度分量unit/s^2")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public double[] max_axis_acceleration;

        /// <summary>
        /// 各轴的最大变加速度分量unit/s^3
        /// </summary>
        [Description("各轴的最大变加速度分量unit/s^3")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public double[] max_axis_jerk;

        /// <summary>
        /// 发生报警时，输出端口的行为 未实现
        /// </summary>
        [Description("发生报警时，输出端口的行为 未实现")]
		public OutputState output_in_warm;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 坐标系内CNC配置
	/// </summary>
	public struct YKM_CncProfile
	{
        /// <summary>
        /// 启用CNC通道
        /// </summary>
        [Description("启用CNC通道")]
		public UInt32 enable;

        /// <summary>
        /// 插补速度中不包含Z，已弃用
        /// </summary>
        [Description("插补速度中不包含Z，已弃用")]
		public UInt32 excludeZ;

        /// <summary>
        /// 开启闭环控制
        /// </summary>
        [Description("开启闭环控制")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] close_loop;

        /// <summary>
        /// fixstop转矩限制寄存器  0=0x6072 1=0x6073
        /// </summary>
        [Description("fixstop转矩限制寄存器  0=0x6072 1=0x6073")]
		public UInt32 torque_reg;

        /// <summary>
        /// 速度曲线类型
        /// </summary>
        [Description("速度曲线类型")]
		public YKM_CNC_SlopeType slope_type;

        /// <summary>
        /// 启用传送带跟踪
        /// </summary>
        [Description("启用传送带跟踪")]
		public UInt32 throughfeed_enable;

        /// <summary>
        /// 传送带轴号
        /// </summary>
        [Description("传送带轴号")]
		public UInt32 throughfeed_axis_index;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res1, res2, res3, res4, res5, res6, res7, res8;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系状态
	/// </summary>
	public struct YKM_GroupStatus
	{
        /// <summary>
        /// 初始化状态  0：未初始化 非0：已初始化
        /// </summary>
        [Description("初始化状态  0：未初始化 非0：已初始化")]
		public UInt32 Inited;

        /// <summary>
        /// 运动状态   0：未运动 非0：运动中
        /// </summary>
        [Description("运动状态   0：未运动 非0：运动中")]
		public UInt32 Active;

        /// <summary>
        /// 指令完成状态  0：未完成 非0：已完成
        /// </summary>
        [Description("指令完成状态  0：未完成 非0：已完成")]
		public UInt32 Done;

        /// <summary>
        /// 报警标记 0：无报警 非0：有报警
        /// </summary>
        [Description("报警标记 0：无报警 非0：有报警")]
		public UInt32 Warnning;

        /// <summary>
        /// 报警代码
        /// </summary>
        [Description("报警代码")]
		public YKM_MC_ERROR WarnID;

        /// <summary>
        /// 轨迹报警代码
        /// </summary>
        [Description("轨迹报警代码")]
		public UInt32 WarnM;

        /// <summary>
        /// 运动缓冲区空闲数量
        /// </summary>
        [Description("运动缓冲区空闲数量")]
		public UInt32 BufferIdel;

        /// <summary>
        /// IO缓冲区空闲数据,旧功能
        /// </summary>
        [Description("IO缓冲区空闲数据,旧功能")]
		public UInt32 ioIdel;

        /// <summary>
        /// XY已经移动的距离,unit
        /// </summary>
        [Description("XY已经移动的距离,unit")]
		public double Distance2D;

        /// <summary>
        /// XYZ已经移动的距离,unit
        /// </summary>
        [Description("XYZ已经移动的距离,unit")]
		public double Distance3D;

        /// <summary>
        /// XY当前合成速度,unit/s
        /// </summary>
        [Description("XY当前合成速度,unit/s")]
		public double Velocity2D;

        /// <summary>
        /// XYZ当前合成速度,unit/s
        /// </summary>
        [Description("XYZ当前合成速度,unit/s")]
		public double Velocity3D;

        /// <summary>
        /// 规划速度,unit/s
        /// </summary>
        [Description("规划速度,unit/s")]
		public double VelocityFeed;

        /// <summary>
        /// 规划加速度,unit/s^2
        /// </summary>
        [Description("规划加速度,unit/s^2")]
		public double AccFeed;

        /// <summary>
        /// 工件坐标系下的X方向位置, 须开启CNC选项
        /// </summary>
        [Description("工件坐标系下的X方向位置, 须开启CNC选项")]
		public double WorkpiecePosX;

        /// <summary>
        /// 工件坐标系下的Y方向位置, 须开启CNC选项
        /// </summary>
        [Description("工件坐标系下的Y方向位置, 须开启CNC选项")]
		public double WorkpiecePosY;

        /// <summary>
        /// 工件坐标系下的Z方向位置, 须开启CNC选项
        /// </summary>
        [Description("工件坐标系下的Z方向位置, 须开启CNC选项")]
		public double WorkpiecePosZ;

        /// <summary>
        /// 所属节点编号
        /// </summary>
        [Description("所属节点编号")]
		public YKM_NODE nodeIndex;

        /// <summary>
        /// 当前运动行,从1开始
        /// </summary>
        [Description("当前运动行,从1开始")]
		public UInt32 movLine;

        /// <summary>
        /// 当前输出行,从1开始
        /// </summary>
        [Description("当前输出行,从1开始")]
		public UInt32 outputLine;

        /// <summary>
        /// 运动任务当前mark
        /// </summary>
        [Description("运动任务当前mark")]
		public UInt32 movMark;

        /// <summary>
        /// 输出任务当前mark
        /// </summary>
        [Description("输出任务当前mark")]
		public UInt32 outputMark;

        /// <summary>
        /// 规划周期数量
        /// </summary>
        [Description("规划周期数量")]
		public UInt32 cmdLoop;

        /// <summary>
        /// 运行周期数量
        /// </summary>
        [Description("运行周期数量")]
		public UInt32 actLoop;

        /// <summary>
        /// 调试用
        /// </summary>
        [Description("调试用")]
		public UInt32 plannType;

        /// <summary>
        /// 当前在暂停状态 0:不是 1:是
        /// </summary>
        [Description("当前在暂停状态 0:不是 1:是")]
		public UInt32 pause;

        /// <summary>
        /// 调试用
        /// </summary>
        [Description("调试用")]
		public UInt32 debug_phase;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 坐标系采样数据类型
	/// </summary>
    public enum YKM_CrdItemType
    {
        /// <summary>
        /// XY合成速度
        /// </summary>
        [Description("XY合成速度")]
        YKM_CRD_VEL_2D = 0, 
        
        /// <summary>
        /// XYZ合成速度
        /// </summary>
        [Description("XYZ合成速度")]
        YKM_CRD_VEL_3D = 1, 
        
        /// <summary>
        /// XY已移动距离
        /// </summary>
        [Description("XY已移动距离")]
        YKM_CRD_Distance2D = 2, 
        
        /// <summary>
        /// XYZ已移动距离
        /// </summary>
        [Description("XYZ已移动距离")]
        YKM_CRD_Distance3D = 3, 
        
        /// <summary>
        /// 当前运动行 从1开始
        /// </summary>
        [Description("当前运动行 从1开始")]
        YKM_CRD_CURLINE = 4, 
        
        /// <summary>
        /// 进给速度
        /// </summary>
        [Description("进给速度")]
        YKM_CRD_FEED = 5, 
        
        /// <summary>
        /// 忙信号
        /// </summary>
        [Description("忙信号")]
        YKM_CRD_ACTIVE = 6, 
        
        /// <summary>
        /// 完成信号
        /// </summary>
        [Description("完成信号")]
        YKM_CRD_DONE = 7, 
        
        /// <summary>
        /// 工件X位置
        /// </summary>
        [Description("工件X位置")]
        YKM_CRD_WorkpiecePosX = 8, 
        
        /// <summary>
        /// 工件Y位置
        /// </summary>
        [Description("工件Y位置")]
        YKM_CRD_WorkpiecePosY = 9, 
        
        /// <summary>
        /// 工件Z位置
        /// </summary>
        [Description("工件Z位置")]
        YKM_CRD_WorkpiecePosZ = 10, 
        
        /// <summary>
        /// 当前行MARK
        /// </summary>
        [Description("当前行MARK")]
        YKM_CRD_CURMARK = 11, 
        
        /// <summary>
        /// 当前速度
        /// </summary>
        [Description("当前速度")]
        YKM_CRD_VELOCITY = 12, 
        
        /// <summary>
        /// 当前加速度
        /// </summary>
        [Description("当前加速度")]
        YKM_CRD_ACC = 13, 
        
        /// <summary>
        /// 当前JERK,未实现
        /// </summary>
        [Description("当前JERK,未实现")]
        YKM_CRD_JERK = 14
    };

	/// <summary>
	/// 坐标系中位置比较模式
	/// </summary>
    public enum YKM_CrdCmpareMode
    {
        /// <summary>
        /// 到达后立即输出
        /// </summary>
        [Description("到达后立即输出")]
        YKM_CRD_START_IMMEDIATELY = 0, 
        
        /// <summary>
        /// 到达下一段终点后立即输出
        /// </summary>
        [Description("到达下一段终点后立即输出")]
        YKM_CRD_END_IMMEDIATELY = 1, 
        
        /// <summary>
        /// 以下一段起点为参考延时指定时间输出(毫秒单位)
        /// </summary>
        [Description("以下一段起点为参考延时指定时间输出(毫秒单位)")]
        YKM_CRD_COMPLETED_TIME = 2, 
        
        /// <summary>
        /// 以下一段起点为参考移动指定距离输出(用户单位)
        /// </summary>
        [Description("以下一段起点为参考移动指定距离输出(用户单位)")]
        YKM_CRD_COMPLETED_DIST = 3, 
        
        /// <summary>
        /// 以下一段终点为参考提前指定时间输出(毫秒单位)
        /// </summary>
        [Description("以下一段终点为参考提前指定时间输出(毫秒单位)")]
        YKM_CRD_REMAINING_TIME = 4, 
        
        /// <summary>
        /// 以下一段终点为参考提前指定距离输出(用户单位)
        /// </summary>
        [Description("以下一段终点为参考提前指定距离输出(用户单位)")]
        YKM_CRD_REMAINING_DIST = 5, 
        
        /// <summary>
        /// 下一段已运行距离超过指定比率(0~1)后输出
        /// </summary>
        [Description("下一段已运行距离超过指定比率(0~1)后输出")]
        YKM_CRD_COMPLETED_RATE = 6
    };

	/// <summary>
	/// 坐标系中数字输出模式
	/// </summary>
    public enum YKM_CrdDoMode
    {
        /// <summary>
        /// 单次输出
        /// </summary>
        [Description("单次输出")]
        YKM_CRD_DO_SINGLE = 0, 
        
        /// <summary>
        /// 多脉冲模式，开关交替输出
        /// </summary>
        [Description("多脉冲模式，开关交替输出")]
        YKM_CRD_DO_ALTERNATE = 1, 
        
        /// <summary>
        /// 单脉冲模式
        /// </summary>
        [Description("单脉冲模式")]
        YKM_CRD_DO_PULSE = 2
    };

	/// <summary>
	/// 坐标系中PWM跟随模式
	/// </summary>
    public enum YKM_CrdPwmMode
    {
        /// <summary>
        /// 固定参数输出
        /// </summary>
        [Description("固定参数输出")]
        YKM_CRD_PWM_FIX = 0, 
        
        /// <summary>
        /// 占空比自动调整
        /// </summary>
        [Description("占空比自动调整")]
        YKM_CRD_PWM_DUTY = 1, 
        
        /// <summary>
        /// 频率自动调整
        /// </summary>
        [Description("频率自动调整")]
        YKM_CRD_PWM_FREQ = 2
    };

	/// <summary>
	/// 直线插补，绝对模式
	/// 使用坐标系内轴0/1/2
	/// </summary>
	public struct YKM_MoveLinearAbsoluteConfig
	{
        /// <summary>
        /// 位置
        /// </summary>
        [Description("位置")]
		public YKM_POINT3 position;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度  unit/s^2
        /// </summary>
        [Description("减速度  unit/s^2")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 直线插补扩展，绝对模式
	/// </summary>
	public struct YKM_MoveLinearAbsoluteConfigEx
	{
        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 resa;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 位置
        /// </summary>
        [Description("位置")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public double[] position;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 直线插补，相对模式
	/// 使用坐标系内轴0/1/2
	/// </summary>
	public struct YKM_MoveLinearRelativeConfig
	{
        /// <summary>
        /// 位置
        /// </summary>
        [Description("位置")]
		public YKM_POINT3 distance;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 直线插补扩展，相对模式
	/// </summary>
	public struct YKM_MoveLinearRelativeConfigEx
	{
        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 位置
        /// </summary>
        [Description("位置")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public double[] distance;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res1;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 螺旋插补，相对模式
	/// 当轴数为2时，为平面螺旋插补
	/// 当轴数为3时，运动轨迹为螺旋插补时，轴列表前两轴平面为基面，进行平面螺旋插补
	/// 同时，轴列表第三轴运动指定高度，该轴终点位置与该轴起点位置的差值为螺旋线段相对于基面的高度
	/// 轴列表前两轴组成的基面上，当起始点到圆心的距离小于终点到圆心的距离，为绽放螺旋线
	/// 轴列表前两轴组成的基面上，当起始点到圆心的距离大于终点到圆心的距离，为收敛螺旋线
	/// 轴列表前两轴组成的基面上，当起始点到圆心的距离等于终点到圆心的距离，为圆弧插补(插补轴数为3时则为圆柱螺旋线)
	/// </summary>
	public struct YKM_MoveHelixRelativeConfig
	{
        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 辅助点模式，仅圆心模式支持绽放/收敛螺旋线
        /// </summary>
        [Description("辅助点模式，仅圆心模式支持绽放/收敛螺旋线")]
		public YKM_CircularAuxMode auxMode;

        /// <summary>
        /// 相对距离
        /// </summary>
        [Description("相对距离")]
		public YKM_POINT3 distance;

        /// <summary>
        /// 辅助点
        /// </summary>
        [Description("辅助点")]
		public YKM_POINT3 auxPoint;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 圈数
        /// </summary>
        [Description("圈数")]
		public UInt32 circle;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 螺旋插补，绝对模式
	/// 当轴数为2时，为平面螺旋插补
	/// 当轴数为3时，运动轨迹为螺旋插补时，轴列表前两轴平面为基面，进行平面螺旋插补
	/// 同时，轴列表第三轴运动指定高度，该轴终点位置与该轴起点位置的差值为螺旋线段相对于基面的高度
	/// 轴列表前两轴组成的基面上，当起始点到圆心的距离小于终点到圆心的距离，为绽放螺旋线
	/// 轴列表前两轴组成的基面上，当起始点到圆心的距离大于终点到圆心的距离，为收敛螺旋线
	/// 轴列表前两轴组成的基面上，当起始点到圆心的距离等于终点到圆心的距离，为圆弧插补(插补轴数为3时则为圆柱螺旋线)
	/// </summary>
	public struct YKM_MoveHelixAbsoluteConfig
	{
        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 辅助点模式，仅支持圆心模式，支持绽放/收敛螺旋线
        /// </summary>
        [Description("辅助点模式，仅支持圆心模式，支持绽放/收敛螺旋线")]
		public YKM_CircularAuxMode auxMode;	

        /// <summary>
        /// 终点
        /// </summary>
        [Description("终点")]
		public YKM_POINT3 endPoint;

        /// <summary>
        /// 辅助点
        /// </summary>
        [Description("辅助点")]
		public YKM_POINT3 auxPoint;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 圈数
        /// </summary>
        [Description("圈数")]
		public UInt32 circle;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 椭圆插补，相对模式
	/// </summary>
	public struct YKM_MoveEllipseRelativeConfig
	{
        /// <summary>
        /// 轴数量，固定为2
        /// </summary>
        [Description("轴数量，固定为2")]
		public UInt32 axis_num;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 相对距离
        /// </summary>
        [Description("相对距离")]
		public YKM_POINT3 distance;

        /// <summary>
        /// 相对圆心位置
        /// </summary>
        [Description("相对圆心位置")]
		public YKM_POINT3 centerPoint;

        /// <summary>
        /// 长半轴长度
        /// </summary>
        [Description("长半轴长度")]
		public double lengthA;

        /// <summary>
        /// 短半轴长度
        /// </summary>
        [Description("短半轴长度")]
		public double lengthB;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res10;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 椭圆插补，绝对模式
	/// </summary>
	public struct YKM_MoveEllipseAbsoluteConfig
	{
        /// <summary>
        /// 轴数量，固定为2
        /// </summary>
        [Description("轴数量，固定为2")]
		public UInt32 axis_num;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 终点
        /// </summary>
        [Description("终点")]
		public YKM_POINT3 endPoint;

        /// <summary>
        /// 圆心位置
        /// </summary>
        [Description("圆心位置")]
		public YKM_POINT3 centerPoint;

        /// <summary>
        /// 长半轴长度
        /// </summary>
        [Description("长半轴长度")]
		public double lengthA;

        /// <summary>
        /// 短半轴长度
        /// </summary>
        [Description("短半轴长度")]
		public double lengthB;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res10;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 矩形插补，相对模式
	/// </summary>
	public struct YKM_MoveRectangleRelativeConfig
	{
        /// <summary>
        /// 轴数量，固定为2
        /// </summary>
        [Description("轴数量，固定为2")]
		public UInt32 axis_num;

        /// <summary>
        /// 0:逐行 1:渐开线
        /// </summary>
        [Description("0:逐行 1:渐开线")]
		public UInt32 rect_mode;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 相对距离
        /// </summary>
        [Description("相对距离")]
		public YKM_POINT3 distance;

        /// <summary>
        /// 方向控制点，相对位置
        /// </summary>
        [Description("方向控制点，相对位置")]
		public YKM_POINT3 dirMark;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 圈数/行数
        /// </summary>
        [Description("圈数/行数")]
		public UInt32 count;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 矩形插补，绝对模式
	/// </summary>
	public struct YKM_MoveRectangleAbsoluteConfig
	{
        /// <summary>
        /// 轴数量，固定为2
        /// </summary>
        [Description("轴数量，固定为2")]
		public UInt32 axis_num;

        /// <summary>
        /// 0:逐行 1:渐开线
        /// </summary>
        [Description("0:逐行 1:渐开线")]
		public UInt32 rect_mode;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 目标位置
        /// </summary>
        [Description("目标位置")]
		public YKM_POINT3 endPoint;

        /// <summary>
        /// 方向控制点
        /// </summary>
        [Description("方向控制点")]
		public YKM_POINT3 dirMark;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 圈数/行数
        /// </summary>
        [Description("圈数/行数")]
		public UInt32 count;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	///圆弧插补，绝对模式
	///使用坐标系内轴0/1/2
	/// </summary>
	public struct YKM_MoveCircularAbsoluteConfig
	{
        /// <summary>
        /// 终点
        /// </summary>
        [Description("终点")]
		public YKM_POINT3 endPoint;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 辅助点模式
        /// </summary>
        [Description("辅助点模式")]
		public YKM_CircularAuxMode auxMode;

        /// <summary>
        /// 辅助点
        /// </summary>
        [Description("辅助点")]
		public YKM_POINT3 auxPoint;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	///圆弧插补扩展，绝对模式
	/// </summary>
	public struct YKM_MoveCircularAbsoluteConfigEx
	{
        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 轴列表,坐标系内轴序号0
        /// </summary>
        [Description("轴列表,坐标系内轴序号0")]
		public UInt32 axisIndex0;

        /// <summary>
        /// 轴列表,坐标系内轴序号1
        /// </summary>
        [Description("轴列表,坐标系内轴序号1")]
		public UInt32 axisIndex1;

        /// <summary>
        /// 轴列表,坐标系内轴序号2
        /// </summary>
        [Description("轴列表,坐标系内轴序号2")]
		public UInt32 axisIndex2;	

        /// <summary>
        /// 轴列表,坐标系内轴序号3
        /// </summary>
        [Description("轴列表,坐标系内轴序号3")]
		public UInt32 axisIndex3;

        /// <summary>
        /// 轴列表,坐标系内轴序号4
        /// </summary>
        [Description("轴列表,坐标系内轴序号4")]
		public UInt32 axisIndex4;

        /// <summary>
        /// 轴列表,坐标系内轴序号5
        /// </summary>
        [Description("轴列表,坐标系内轴序号5")]
		public UInt32 axisIndex5;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 axisres;

        /// <summary>
        /// 终点
        /// </summary>
        [Description("终点")]
		public YKM_POINT3 endPoint;

        /// <summary>
        /// 终点(大于3轴时使用)
        /// </summary>
        [Description("终点(大于3轴时使用)")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.I1)]
		public double[] endPointEx;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 辅助点模式
        /// </summary>
        [Description("辅助点模式")]
		public YKM_CircularAuxMode auxMode;

        /// <summary>
        /// 辅助点
        /// </summary>
        [Description("辅助点")]
		public YKM_POINT3 auxPoint;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	///圆弧插补，相对模式
	///使用坐标系内轴0/1/2
	/// </summary>
	public struct YKM_MoveCircularRelativeConfig
	{
        /// <summary>
        /// 相对距离
        /// </summary>
        [Description("相对距离")]
		public YKM_POINT3 distance;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 辅助点模式
        /// </summary>
        [Description("辅助点模式")]
		public YKM_CircularAuxMode auxMode;

        /// <summary>
        /// 辅助点
        /// </summary>
        [Description("辅助点")]
		public YKM_POINT3 auxPoint;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	///圆弧插补扩展，相对模式
	/// </summary>
	public struct YKM_MoveCircularRelativeConfigEx
	{
        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 轴0序号
        /// </summary>
        [Description("轴0序号")]
		public UInt32 axisIndex0;

        /// <summary>
        /// 轴1序号
        /// </summary>
        [Description("轴1序号")]
		public UInt32 axisIndex1;

        /// <summary>
        /// 轴2序号
        /// </summary>
        [Description("轴2序号")]
		public UInt32 axisIndex2;

        /// <summary>
        /// 相对距离
        /// </summary>
        [Description("相对距离")]
		public YKM_POINT3 distance;

        /// <summary>
        /// 相对距离，大于3轴使用
        /// </summary>
        [Description("相对距离，大于3轴使用")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.I1)]
		public double[] distanceEx;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 辅助点模式
        /// </summary>
        [Description("辅助点模式")]
		public YKM_CircularAuxMode auxMode;

        /// <summary>
        /// 辅助点
        /// </summary>
        [Description("辅助点")]
		public YKM_POINT3 auxPoint;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 缓冲模式
        /// </summary>
        [Description("缓冲模式")]
		public YKM_BufferMode bufferMode;

        /// <summary>
        /// 过渡模式
        /// </summary>
        [Description("过渡模式")]
		public YKM_TransitionMode transMode;

        /// <summary>
        /// 过度参数
        /// </summary>
        [Description("过度参数")]
		public YKM_POINT3 transPara;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地PCI卡配置信息
	/// </summary>
	public struct YKM_CardConfigPCI
	{
        /// <summary>
        /// 0:T serial
        /// </summary>
        [Description("0:T serial")]
		public UInt32 type;

        /// <summary>
        /// 硬件版本
        /// </summary>
        [Description("硬件版本")]
		public UInt32 hardware_ver;

        /// <summary>
        /// 固件版本
        /// </summary>
        [Description("固件版本")]
		public UInt32 firmware_ver;

        /// <summary>
        /// 数字输入数量,bit单位
        /// </summary>
        [Description("数字输入数量,bit单位")]
		public UInt32 dinput_num;

        /// <summary>
        /// 数字输出数量,bit单位
        /// </summary>
        [Description("数字输出数量,bit单位")]
		public UInt32 doutput_num;		 

        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 编码器数量
        /// </summary>
        [Description("编码器数量")]
		public UInt32 encode_num;

        /// <summary>
        /// 位置比较器数量
        /// </summary>
        [Description("位置比较器数量")]
		public UInt32 compare_num;

        /// <summary>
        /// 位置锁存器数量
        /// </summary>
        [Description("位置锁存器数量")]
		public UInt32 capture_num;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地PCI卡脉冲轴IO信息
	/// </summary>
	public struct YKM_AxisStausPCI
	{
        /// <summary>
        /// 脉冲口序号
        /// </summary>
        [Description("脉冲口序号")]
		public UInt32 pls_pin;

        /// <summary>
        /// 方向口序号
        /// </summary>
        [Description("方向口序号")]
		public UInt32 dir_pin;

        /// <summary>
        /// 脉冲模式  0=脉冲+方向  1=正反脉冲
        /// </summary>
        [Description("脉冲模式  0=脉冲+方向  1=正反脉冲")]
		public UInt32 mode;

        /// <summary>
        /// 占空比 1~100
        /// </summary>
        [Description("占空比 1~100")]
		public UInt32 duty;

        /// <summary>
        /// 负限位状态  0：无效 非0：有效
        /// </summary>
        [Description("负限位状态  0：无效 非0：有效")]
		public UInt32 switchLimitN;

        /// <summary>
        /// 正限位状态  0：无效 非0：有效
        /// </summary>
        [Description("正限位状态  0：无效 非0：有效")]
		public UInt32 switchLimitP;

        /// <summary>
        /// 原点状态  0：无效 非0：有效
        /// </summary>
        [Description("原点状态  0：无效 非0：有效")]
		public UInt32 switchHome;

        /// <summary>
        /// 驱动状态  0：未准备好 非0：已准备好
        /// </summary>
        [Description("驱动状态  0：未准备好 非0：已准备好")]
		public UInt32 servoReady;

        /// <summary>
        /// 驱动报警 0：无报警 非0：有报警
        /// </summary>
        [Description("驱动报警 0：无报警 非0：有报警")]
		public UInt32 servoWarn;

        /// <summary>
        /// 驱动到位状态  0：未到位 非0：已到位
        /// </summary>
        [Description("驱动到位状态  0：未到位 非0：已到位")]
		public UInt32 servoInp;

        /// <summary>
        /// 驱动使能状态  0：未使能 非0：已使能
        /// </summary>
        [Description("驱动使能状态  0：未使能 非0：已使能")]
		public UInt32 servoEnable;

        /// <summary>
        /// 驱动报警清除信号状态 0：无效 非0：有效
        /// </summary>
        [Description("驱动报警清除信号状态 0：无效 非0：有效")]
		public UInt32 servoReset;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地PCI控制卡编码器配置
	/// </summary>
	public struct YKM_EncoderConfig
	{
        /// <summary>
        /// 模式
        /// </summary>
        [Description("模式")]
		public YKM_ENCODER_MODE mode;

        /// <summary>
        /// A输入极性  0=正极性 1=负极性
        /// </summary>
        [Description("A输入极性  0=正极性 1=负极性")]
		public UInt32 polarityA;

        /// <summary>
        /// B输入极性  0=正极性 1=负极性
        /// </summary>
        [Description("B输入极性  0=正极性 1=负极性")]
		public UInt32 polarityB;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地PCI控制卡位置比较器配置
	/// </summary>
	public struct YKM_CompareConfig
	{
        /// <summary>
        /// 比较模式
        /// </summary>
        [Description("比较模式")]
		public YKM_COMPARE_MODE mode;

        /// <summary>
        /// 启用二维模式，模块0/2支持;  xmen不支持2D
        /// </summary>
        [Description("启用二维模式，模块0/2支持;  xmen不支持2D")]
		public UInt32 enable_2d;

        /// <summary>
        /// 输出持续时间 10us单位; 最大1023*10us
        /// </summary>
        [Description("输出持续时间 10us单位; 最大1023*10us")]
		public UInt32 keep_time;

        /// <summary>
        /// 比较数量，线性模式用  0=无限多 
        /// </summary>
        [Description("比较数量，线性模式用  0=无限多")]
		public UInt32 number;

        /// <summary>
        /// X方向间距，线性模式用
        /// </summary>
        [Description("X方向间距，线性模式用")]
		public Int32 spacing1;

        /// <summary>
        /// Y方向间距，线性模式用
        /// </summary>
        [Description("Y方向间距，线性模式用")]
		public Int32 spacing2;

        /// <summary>
        /// 输出0控制 0=禁止输出 1=允许输出
        /// </summary>
        [Description("输出0控制 0=禁止输出 1=允许输出")]
		public UInt32 ena_bit0;

        /// <summary>
        /// 输出1控制 0=禁止输出 1=允许输出
        /// </summary>
        [Description("输出1控制 0=禁止输出 1=允许输出")]
		public UInt32 ena_bit1;

        /// <summary>
        /// 输出2控制 0=禁止输出 1=允许输出
        /// </summary>
        [Description("输出2控制 0=禁止输出 1=允许输出")]
		public UInt32 ena_bit2;

        /// <summary>
        /// 输出3控制 0=禁止输出 1=允许输出
        /// </summary>
        [Description("输出3控制 0=禁止输出 1=允许输出")]
		public UInt32 ena_bit3;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 监控对象配置
	/// </summary>
	public struct YKM_OscItem
	{
        /// <summary>
        /// 0:未启用 1:启用
        /// </summary>
        [Description("0:未启用 1:启用")]
		public UInt32 enable;

        /// <summary>
        /// 监控对象类型
        /// </summary>
        [Description("监控对象类型")]
		public YKM_OscItemType type;

        /// <summary>
        /// 轴数据选择 YKM_OSCTIEM_AXIS模式使用
        /// </summary>
        [Description("轴数据选择 YKM_OSCTIEM_AXIS模式使用")]
		public YKM_AxisItemType axis_info;

        /// <summary>
        /// 轴序号 YKM_OSCTIEM_AXIS模式使用
        /// </summary>
        [Description("轴序号 YKM_OSCTIEM_AXIS模式使用")]
		public UInt32 axis_index;

        /// <summary>
        /// 坐标系数据选择 YKM_OSCITEM_CRD模式使用
        /// </summary>
        [Description("坐标系数据选择 YKM_OSCITEM_CRD模式使用")]
		public YKM_CrdItemType crd_info;

        /// <summary>
        /// 坐标系编号 YKM_OSCITEM_CRD模式使用
        /// </summary>
        [Description("坐标系编号 YKM_OSCITEM_CRD模式使用")]
		public UInt32 crd_index;

        /// <summary>
        /// COE对象字典，站号 YKM_OSCITEM_OD模式使用
        /// </summary>
        [Description("COE对象字典，站号 YKM_OSCITEM_OD模式使用")]
		public UInt32 slave_index;

        /// <summary>
        /// COE对象字典，主索引 YKM_OSCITEM_OD模式使用
        /// </summary>
        [Description("COE对象字典，主索引 YKM_OSCITEM_OD模式使用")]
		public UInt32 main_index;

        /// <summary>
        /// COE对象字典，子索引 YKM_OSCITEM_OD模式使用
        /// </summary>
        [Description("COE对象字典，子索引 YKM_OSCITEM_OD模式使用")]
		public UInt32 sub_index;

        /// <summary>
        /// UG寄存器，U编号 YKM_OSCITEM_UG模式使用
        /// </summary>
        [Description("UG寄存器，U编号 YKM_OSCITEM_UG模式使用")]
		public UInt32 u_index;

        /// <summary>
        /// UG寄存器，G编号 YKM_OSCITEM_UG模式使用
        /// </summary>
        [Description("UG寄存器，G编号 YKM_OSCITEM_UG模式使用")]
		public UInt32 g_index;

        /// <summary>
        /// UG寄存器，双字模式 YKM_OSCITEM_UG模式使用
        /// </summary>
        [Description("UG寄存器，双字模式 YKM_OSCITEM_UG模式使用")]
		public UInt32 g_dword;

        /// <summary>
        /// 元件类型 YKM_OSCITEM_ELEM模式使用
        /// </summary>
        [Description("元件类型 YKM_OSCITEM_ELEM模式使用")]
		public UInt32 elem_type;

        /// <summary>
        /// 元件编号 YKM_OSCITEM_ELEM模式使用
        /// </summary>
        [Description("元件编号 YKM_OSCITEM_ELEM模式使用")]
		public UInt32 elem_index;

        /// <summary>
        /// DI字节编号/位偏移 YKM_OSCITEM_DI模式使用
        /// </summary>
        [Description("DI字节编号/位偏移 YKM_OSCITEM_DI模式使用")]
		public UInt32 di_index_byte, di_index_bit;

        /// <summary>
        /// DO字节编号/位偏移 YKM_OSCITEM_DO模式使用
        /// </summary>
        [Description("DO字节编号/位偏移 YKM_OSCITEM_DO模式使用")]
		public UInt32 do_index_byte, do_index_bit;

        /// <summary>
        /// 系统信息 YKM_OSCITEM_SYS模式使用
        /// </summary>
        [Description("系统信息 YKM_OSCITEM_SYS模式使用")]
		public YKM_SysItemType sys_info;

        /// <summary>
        /// 节点选择 YKM_OSCITEM_SYS模式使用
        /// </summary>
        [Description("节点选择 YKM_OSCITEM_SYS模式使用")]
		public UInt32 nIndex;

        /// <summary>
        /// 轴2数据选择 YKM_OSCTIEM_AXIS2模式使用
        /// </summary>
        [Description("轴2数据选择 YKM_OSCTIEM_AXIS2模式使用")]
		public YKM_AxisItemType axis2_info;

        /// <summary>
        /// 轴2序号 YKM_OSCTIEM_AXIS2模式使用
        /// </summary>
        [Description("轴2序号 YKM_OSCTIEM_AXIS2模式使用")]
		public UInt32 axis2_index;

        /// <summary>
        /// 两轴组合方式(仅加减方式有效) YKM_OSCTIEM_AXIS2模式使用
        /// </summary>
        [Description("两轴组合方式(仅加减方式有效) YKM_OSCTIEM_AXIS2模式使用")]
		public YKM_CombineMode combine_mode;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 软模式位置比较器配置
	/// </summary>
	public struct YKM_CompareConfigSoft
	{
        /// <summary>
        /// 比较模式
        /// </summary>
        [Description("比较模式")]
		public YKM_COMPARE_MODE mode;

        /// <summary>
        /// 启用二维模式, 未实现
        /// </summary>
        [Description("启用二维模式, 未实现")]
		public UInt32 enable_2d;

        /// <summary>
        /// 比较源
        /// </summary>
        [Description("比较源")]
		public YKM_OscItem source;

        /// <summary>
        /// 比较数量:线性模式用 0=无限多 
        /// </summary>
        [Description("比较数量:线性模式用 0=无限多")]
		public UInt32 number;

        /// <summary>
        /// 未使用
        /// </summary>
        [Description("未使用")]
		public UInt32 unused;

        /// <summary>
        /// 输出0控制 0=禁止输出 1=允许输出
        /// </summary>
        [Description("输出0控制 0=禁止输出 1=允许输出")]
		public UInt32 out0_ena;

        /// <summary>
        /// 输出0的字节编号
        /// </summary>
        [Description("输出0的字节编号")]
		public UInt32 out0_byte;

        /// <summary>
        /// 输出0的位偏移
        /// </summary>
        [Description("输出0的位偏移")]
		public UInt32 out0_offset;

        /// <summary>
        /// 输出1控制 0=禁止输出 1=允许输出
        /// </summary>
        [Description("输出1控制 0=禁止输出 1=允许输出")]
		public UInt32 out1_ena;

        /// <summary>
        /// 输出1的字节编号
        /// </summary>
        [Description("输出1的字节编号")]
		public UInt32 out1_byte;

        /// <summary>
        /// 输出1的位偏移
        /// </summary>
        [Description("输出1的位偏移")]
		public UInt32 out1_offset;

        /// <summary>
        /// 输出2控制 0=禁止输出 1=允许输出
        /// </summary>
        [Description("输出2控制 0=禁止输出 1=允许输出")]
		public UInt32 out2_ena;

        /// <summary>
        /// 输出2的字节编号
        /// </summary>
        [Description("输出2的字节编号")]
		public UInt32 out2_byte;

        /// <summary>
        /// 输出2的位偏移
        /// </summary>
        [Description("输出2的位偏移")]
		public UInt32 out2_offset;

        /// <summary>
        /// 输出3控制 0=禁止输出 1=允许输出
        /// </summary>
        [Description("输出3控制 0=禁止输出 1=允许输出")]
		public UInt32 out3_ena;

        /// <summary>
        /// 输出3的字节编号
        /// </summary>
        [Description("输出3的字节编号")]
		public UInt32 out3_byte;

        /// <summary>
        /// 输出3的位偏移
        /// </summary>
        [Description("输出3的位偏移")]
		public UInt32 out3_offset;

        /// <summary>
        /// X方向间距，线性模式用
        /// </summary>
        [Description("X方向间距，线性模式用")]
		public double spacing1;

        /// <summary>
        /// Y方向间距，线性模式用 二维模式有效
        /// </summary>
        [Description("Y方向间距，线性模式用 二维模式有效")]
		public double spacing2;

        /// <summary>
        /// 比较值门限, 二维模式有效
        /// </summary>
        [Description("比较值门限, 二维模式有效")]
		public double threshold;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res51, res52, res53, res54, res55, res56;
	} 

	/// <summary>
	/// 本地PCI控制卡位置比较器比较数据
	/// </summary>
	public struct YKM_CompareItemData
	{
        /// <summary>
        /// 比较值1
        /// </summary>
        [Description("比较值1")]
		public Int32 value1;

        /// <summary>
        /// 比较值2， 二维模式有效
        /// </summary>
        [Description("比较值2， 二维模式有效")]
		public Int32 value2;

        /// <summary>
        /// 比较值门限(脉冲距离), 二维模式有效
        /// </summary>
        [Description("比较值门限(脉冲距离), 二维模式有效")]
		public UInt32 threshold;

        /// <summary>
        /// 对齐用
        /// </summary>
        [Description("对齐用")]
		public UInt32 res;

        /// <summary>
        /// 输出值0, Xmen无效 Tseries有效
        /// </summary>
        [Description("输出值0, Xmen无效 Tseries有效")]
		public UInt32 out_bit0;

        /// <summary>
        /// 输出值1, Xmen无效 Tseries有效
        /// </summary>
        [Description("输出值1, Xmen无效 Tseries有效")]
		public UInt32 out_bit1;

        /// <summary>
        /// 输出值2, Xmen无效 Tseries有效
        /// </summary>
        [Description("输出值2, Xmen无效 Tseries有效")]
		public UInt32 out_bit2;

        /// <summary>
        /// 输出值3, Xmen无效 Tseries有效
        /// </summary>
        [Description("输出值3, Xmen无效 Tseries有效")]
		public UInt32 out_bit3;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 软件模式位置比较器比较数据
	/// </summary>
	public struct YKM_CompareItemDataSoft
	{
        /// <summary>
        /// 比较值1
        /// </summary>
        [Description("比较值1")]
		public double cmp_value1;

        /// <summary>
        /// 比较值2， 二维模式有效
        /// </summary>
        [Description("比较值2， 二维模式有效")]
		public double cmp_value2;

        /// <summary>
        /// 输出值0
        /// </summary>
        [Description("输出值0")]
		public UInt32 out0_value;

        /// <summary>
        ///out0保持时间(0.1ms单位)  0:一直保持
        /// </summary>
        [Description("out0保持时间(0.1ms单位)  0:一直保持")]
		public UInt32 out0_time;

        /// <summary>
        /// 输出值1
        /// </summary>
        [Description("输出值1")]
		public UInt32 out1_value;

        /// <summary>
        ///out1保持时间(0.1ms单位)  0:一直保持
        /// </summary>
        [Description("out1保持时间(0.1ms单位)  0:一直保持")]
		public UInt32 out1_time;

        /// <summary>
        /// 输出值2
        /// </summary>
        [Description("输出值2")]
		public UInt32 out2_value;

        /// <summary>
        ///out2保持时间(0.1ms单位)  0:一直保持
        /// </summary>
        [Description("out2保持时间(0.1ms单位)  0:一直保持")]
		public UInt32 out2_time;

        /// <summary>
        /// 输出值3
        /// </summary>
        [Description("输出值3")]
		public UInt32 out3_value;

        /// <summary>
        ///out3保持时间(0.1ms单位)  0:一直保持
        /// </summary>
        [Description("out3保持时间(0.1ms单位)  0:一直保持")]
		public UInt32 out3_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地PCI控制卡位置比较器状态
	/// </summary>
	public struct YKM_CompareStatus
	{
        /// <summary>
        /// 数据队列头位置
        /// </summary>
        [Description("数据队列头位置")]
		public UInt32 que_head;

        /// <summary>
        /// 数据队列尾位置
        /// </summary>
        [Description("数据队列尾位置")]
		public UInt32 que_tail;

        /// <summary>
        /// 硬件缓冲区空闲数量
        /// </summary>
        [Description("硬件缓冲区空闲数量")]
		public UInt32 hd_idel;

        /// <summary>
        /// 硬件缓冲区待比较数量
        /// </summary>
        [Description("硬件缓冲区待比较数量")]
		public UInt32 hd_active;

        /// <summary>
        /// 已经完成的比较数量
        /// </summary>
        [Description("已经完成的比较数量")]
		public UInt32 hd_finish;

        /// <summary>
        /// 软件缓冲区空闲数量 线性模式无效
        /// </summary>
        [Description("软件缓冲区空闲数量 线性模式无效")]
		public UInt32 soft_idel;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地PCI控制卡位置比较器状态
	/// </summary>
	public struct YKM_CompareStatusSoft
	{
        /// <summary>
        /// 数据队列头位置
        /// </summary>
        [Description("数据队列头位置")]
		public UInt32 que_head;

        /// <summary>
        /// 数据队列尾位置
        /// </summary>
        [Description("数据队列尾位置")]
		public UInt32 que_tail;

        /// <summary>
        ///        全部比较完成
        /// </summary>
        [Description("全部比较完成")]
		public UInt32 finish;

        /// <summary>
        /// 比较成功的次数
        /// </summary>
        [Description("比较成功的次数")]
		public UInt32 success;

        /// <summary>
        /// 错误次数
        /// </summary>
        [Description("错误次数")]
		public UInt32 error;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地PCI控制卡位置锁存配置
	/// </summary>
	public struct YKM_CaptureConfig
	{
        /// <summary>
        /// 锁存源选择 0=编码器，1=脉冲发生器
        /// </summary>
        [Description("锁存源选择 0=编码器，1=脉冲发生器")]
		public UInt32 source_type;

        /// <summary>
        /// 沿选择 0上升沿 1：下降沿
        /// </summary>
        [Description("沿选择 0上升沿 1：下降沿")]
		public UInt32 edge;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 本地PCI控制卡PWM输出配置
	/// </summary>
	public struct YKM_PwmConfig
	{
        /// <summary>
        /// 脉冲频率, 单位Hz
        /// </summary>
        [Description("脉冲频率, 单位Hz")]
		public double freq;

        /// <summary>
        /// 占空比, 0~1
        /// </summary>
        [Description("占空比, 0~1")]
		public double duty;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内数字输出配置
	/// </summary>
	public struct YKM_CrdDoConfig
	{
        /// <summary>
        /// 位置比较模式
        /// </summary>
        [Description("位置比较模式")]
		public YKM_CrdCmpareMode cmp_mode;

        /// <summary>
        /// 输出模式
        /// </summary>
        [Description("输出模式")]
		public YKM_CrdDoMode out_mode;

        /// <summary>
        /// 数字输出字节编号
        /// </summary>
        [Description("数字输出字节编号")]
		public UInt32 byte_index;

        /// <summary>
        /// 数字输出位偏移
        /// </summary>
        [Description("数字输出位偏移")]
		public UInt32 bit_offset;

        /// <summary>
        /// 输出值 0=关 1=开
        /// </summary>
        [Description("输出值 0=关 1=开")]
		public UInt32 value;

        /// <summary>
        /// 参考线段数量
        /// </summary>
        [Description("参考线段数量")]
		public UInt32 span;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 规划位置或实际位置选择
        /// </summary>
        [Description("规划位置或实际位置选择")]
		public YKM_AxisCmpType cmp_src;

        /// <summary>
        /// 时间(毫秒)或者距离(用户单位)或者比率 与输出模式相关
        /// </summary>
        [Description("时间(毫秒)或者距离(用户单位)或者比率 与输出模式相关")]
		public double time_dist_rate;

        /// <summary>
        /// 启用第二点输出
        /// </summary>
        [Description("启用第二点输出")]
		public UInt32 ena_out2;

        /// <summary>
        /// 第二点输出字节编号
        /// </summary>
        [Description("第二点输出字节编号")]
		public UInt32 byte_index2;

        /// <summary>
        /// 第二点输出输出位偏移
        /// </summary>
        [Description("第二点输出输出位偏移")]
		public UInt32 bit_offset2;

        /// <summary>
        /// 交替输出模式下的打开次数 0=无限次数
        /// </summary>
        [Description("交替输出模式下的打开次数 0=无限次数")]
		public UInt32 number;

        /// <summary>
        /// 交替输出模式下输出为ON状态的距离或时间
        /// </summary>
        [Description("交替输出模式下输出为ON状态的距离或时间")]
		public double time_dist_on;

        /// <summary>
        /// 交替输出模式下输出为OFF的距离或时间
        /// 单脉冲模式下开状态时间(毫秒)
        /// </summary>
        [Description("交替输出模式下输出为OFF的距离或时间")]
		public double time_dist_off;

        /// <summary>
        /// 交替输出的单位 0=距离(用户单位) 1=时间(毫秒单位)
        /// </summary>
        [Description("交替输出的单位 0=距离(用户单位) 1=时间(毫秒单位)")]
		public UInt32 alter_unit;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内PWM输出配置
	/// </summary>
	public struct YKM_CrdPwmConfig
	{
        /// <summary>
        /// 位置比较模式
        /// </summary>
        [Description("位置比较模式")]
		public YKM_CrdCmpareMode cmp_mode;

        /// <summary>
        /// 跟随模式
        /// </summary>
        [Description("跟随模式")]
		public YKM_CrdPwmMode pwm_mode;

        /// <summary>
        /// 卡编号，固定位0
        /// </summary>
        [Description("卡编号，固定位0")]
		public UInt32 cardIndex;

        /// <summary>
        /// 脉冲通道
        /// </summary>
        [Description("脉冲通道")]
		public UInt32 channel;

        /// <summary>
        /// 速度滤波时间(ms)
        /// </summary>
        [Description("速度滤波时间(ms)")]
		public UInt32 filter_tim;

        /// <summary>
        /// 输出值 0=关 1=开
        /// </summary>
        [Description("输出值 0=关 1=开")]
		public UInt32 value;

        /// <summary>
        /// 时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关
        /// </summary>
        [Description("时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关")]
		public double time_dist_rate;

        /// <summary>
        /// 频率
        /// </summary>
        [Description("频率")]
		public double freq_value;

        /// <summary>
        /// 占空比
        /// </summary>
        [Description("占空比")]
		public double duty_value;

        /// <summary>
        /// 跟随模式下频率和速度的比例
        /// </summary>
        [Description("跟随模式下频率和速度的比例")]
		public double freq_scale;

        /// <summary>
        /// 跟随模式下占空比和速度的比例
        /// </summary>
        [Description("跟随模式下占空比和速度的比例")]
		public double duty_scale;

        /// <summary>
        /// 参考线段数量
        /// </summary>
        [Description("参考线段数量")]
		public UInt32 span;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 规划位置或实际位置选择
        /// </summary>
        [Description("规划位置或实际位置选择")]
		public YKM_AxisCmpType cmp_src;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系外轴绝对运动配置
	/// </summary>
	public struct YKM_CrdMoveAbsoluteConfig
	{
        /// <summary>
        /// 位置比较模式
        /// </summary>
        [Description("位置比较模式")]
		public YKM_CrdCmpareMode cmp_mode;

        /// <summary>
        /// 轴序号
        /// </summary>
        [Description("轴序号")]
		public UInt32 axis_index;

        /// <summary>
        /// 时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关
        /// </summary>
        [Description("时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关")]
		public double time_dist_rate;

        /// <summary>
        /// 参考线段数量
        /// </summary>
        [Description("参考线段数量")]
		public UInt32 span;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 规划位置或实际位置选择
        /// </summary>
        [Description("规划位置或实际位置选择")]
		public YKM_AxisCmpType cmp_src;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 运动配置
        /// </summary>
        [Description("运动配置")]
		public YKM_MoveAbsoluteConfig movabs;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系外轴相对运动配置
	/// </summary>
	public struct YKM_CrdMoveRelativeConfig
	{
        /// <summary>
        /// 位置比较模式
        /// </summary>
        [Description("位置比较模式")]
		public YKM_CrdCmpareMode cmp_mode;

        /// <summary>
        /// 轴序号
        /// </summary>
        [Description("轴序号")]
		public UInt32 axis_index;

        /// <summary>
        /// 时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关
        /// </summary>
        [Description("时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关")]
		public double time_dist_rate;

        /// <summary>
        /// 参考线段数量
        /// </summary>
        [Description("参考线段数量")]
		public UInt32 span;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 规划位置或实际位置选择
        /// </summary>
        [Description("规划位置或实际位置选择")]
		public YKM_AxisCmpType cmp_src;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 运动配置
        /// </summary>
        [Description("运动配置")]
		public YKM_MoveRelativeConfig movinc;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内PDO写入配置
	/// </summary>
	public struct YKM_CrdWritePdoConfig
	{
        /// <summary>
        /// 比较模式
        /// </summary>
        [Description("比较模式")]
		public YKM_CrdCmpareMode cmp_mode;

        /// <summary>
        /// 从站编号
        /// </summary>
        [Description("从站编号")]
		public UInt32 slave_index;

        /// <summary>
        /// 时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关
        /// </summary>
        [Description("时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关")]
		public double time_dist_rate;

        /// <summary>
        /// g编号
        /// </summary>
        [Description("g编号")]
		public UInt32 g_index;

        /// <summary>
        /// 数据类型
        /// </summary>
        [Description("数据类型")]
		public YKM_DATA_TYPE data_type;

        /// <summary>
        /// 写入值
        /// </summary>
        [Description("写入值")]
		public UInt32 value;

        /// <summary>
        /// 参考线段数量
        /// </summary>
        [Description("参考线段数量")]
		public UInt32 span;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 规划位置或实际位置选择
        /// </summary>
        [Description("规划位置或实际位置选择")]
		public YKM_AxisCmpType cmp_src;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内VD变量写入配置
	/// </summary>
	public struct YKM_CrdWriteVDConfig
	{
        /// <summary>
        /// 比较模式
        /// </summary>
        [Description("比较模式")]
		public YKM_CrdCmpareMode cmp_mode;

        /// <summary>
        /// VD变量编号
        /// </summary>
        [Description("VD变量编号")]
		public UInt32 vd_index;

        /// <summary>
        /// 时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关
        /// </summary>
        [Description("时间(毫秒单位)或者距离(用户单位)或者比率 与输出模式相关")]
		public double time_dist_rate;

        /// <summary>
        /// 数据类型
        /// </summary>
        [Description("数据类型")]
		public YKM_DATA_TYPE data_type;

        /// <summary>
        /// 写入值
        /// </summary>
        [Description("写入值")]
		public UInt32 value;

        /// <summary>
        /// 参考线段数量
        /// </summary>
        [Description("参考线段数量")]
		public UInt32 span;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 规划位置或实际位置选择
        /// </summary>
        [Description("规划位置或实际位置选择")]
		public YKM_AxisCmpType cmp_src;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内延时配置
	/// </summary>
	public struct YKM_CrdDelayConfig
	{
        /// <summary>
        /// 延时时间 us单位
        /// </summary>
        [Description("延时时间 us单位")]
		public UInt32 delay_us;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内等待数字输入配置
	/// </summary>
	public struct YKM_CrdDigitalInputConfig
	{
        /// <summary>
        /// 数字输入字节编号
        /// </summary>
        [Description("数字输入字节编号")]
		public UInt32 byte_index;

        /// <summary>
        /// 数字输入位偏移
        /// </summary>
        [Description("数字输入位偏移")]
		public UInt32 bit_offset;

        /// <summary>
        /// 触发模式
        /// </summary>
        [Description("触发模式")]
		public YKM_TrigMode trig_mode;

        /// <summary>
        /// 标记
        /// </summary>
        [Description("标记")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内等待外轴运动完成
	/// </summary>
	public struct YKM_CrdWaitAxisConfig
	{
        /// <summary>
        /// 轴序号
        /// </summary>
        [Description("轴序号")]
		public UInt32 axis_index;

        /// <summary>
        /// 等待信号
        /// </summary>
        [Description("等待信号")]
		public YKM_AxisItemType item_type;

        /// <summary>
        /// 触发模式
        /// </summary>
        [Description("触发模式")]
		public YKM_TrigMode trig_mode;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 触发值
        /// </summary>
        [Description("触发值")]
		public double trig_value;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内等待PDO值
	/// </summary>
	public struct YKM_CrdWaitPdoConfig
	{
        /// <summary>
        /// 从站编号
        /// </summary>
        [Description("从站编号")]
		public UInt32 uIndex;

        /// <summary>
        /// G编号
        /// </summary>
        [Description("G编号")]
		public UInt32 gIndex;

        /// <summary>
        /// 触发模式
        /// </summary>
        [Description("触发模式")]
		public YKM_TrigMode trig_mode;

        /// <summary>
        /// 数据类型
        /// </summary>
        [Description("数据类型")]
		public YKM_DATA_TYPE data_type;

        /// <summary>
        /// 等待值
        /// </summary>
        [Description("等待值")]
		public UInt32 value;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res2;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 坐标系内等待VD值
	/// </summary>
	public struct YKM_CrdWaitVDConfig
	{
        /// <summary>
        /// VD变量编号
        /// </summary>
        [Description("VD变量编号")]
		public UInt32 vdIndex;

        /// <summary>
        /// 触发模式
        /// </summary>
        [Description("触发模式")]
		public YKM_TrigMode trig_mode;

        /// <summary>
        /// 数据类型
        /// </summary>
        [Description("数据类型")]
		public YKM_DATA_TYPE data_type;

        /// <summary>
        /// 等待值
        /// </summary>
        [Description("等待值")]
		public UInt32 value;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 门型运动配置
	/// </summary>
	public struct YKM_SyncGateConfig
	{
        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res1;

        /// <summary>
        /// 轴序号列表
        /// </summary>
        [Description("轴序号列表")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;	

        /// <summary>
        /// 运动距离
        /// </summary>
        [Description("运动距离")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public double[] distance;

        /// <summary>
        /// 启动距离
        /// </summary>
        [Description("启动距离")]
		public double start_distance;

        /// <summary>
        /// 停止距离
        /// </summary>
        [Description("停止距离")]
		public double stop_distance;

        /// <summary>
        /// 启动速度
        /// </summary>
        [Description("启动速度")]
		public double start_velocity;

        /// <summary>
        /// 停止速度
        /// </summary>
        [Description("停止速度")]
		public double stop_velocity;

        /// <summary>
        /// 速度 unit/s
        /// </summary>
        [Description("速度 unit/s")]
		public double velocity;

        /// <summary>
        /// 加速度  unit/s^2
        /// </summary>
        [Description("加速度  unit/s^2")]
		public double acceleration;

        /// <summary>
        /// 减速度  unit/s^2
        /// </summary>
        [Description("减速度  unit/s^2")]
		public double deceleration;

        /// <summary>
        /// 变加速度 unit / s^3
        /// </summary>
        [Description("变加速度 unit / s^3")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res2;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res31, res32, res33, res34, res35, res36;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res41, res42, res43, res44, res45, res46;
	} 

	/// <summary>
	/// 坐标系内多项式运动配置
	/// </summary>
	public struct YKM_CrdPolyConfig
	{
        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res1;

        /// <summary>
        /// 轴列表,坐标系内轴序号
        /// </summary>
        [Description("轴列表,坐标系内轴序号")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 目标位置
        /// </summary>
        [Description("目标位置")]
		public double position;

        /// <summary>
        /// 速度 unit/s
        /// </summary>
        [Description("速度 unit/s")]
		public double velocity;

        /// <summary>
        /// 加速度  unit/s^2
        /// </summary>
        [Description("加速度  unit/s^2")]
		public double acceleration;

        /// <summary>
        /// 减速度  unit/s^2
        /// </summary>
        [Description("减速度  unit/s^2")]
		public double deceleration;

        /// <summary>
        /// 变加速度 unit / s^3
        /// </summary>
        [Description("变加速度 unit / s^3")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 识别码
        /// </summary>
        [Description("识别码")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res2;
	} 

	/// <summary>
	/// 视觉坐标系转换
	/// </summary>
	public struct YKM_CrdTransMarkConfig
	{
        /// <summary>
        /// 旋转中心x(以图纸坐标为参考)
        /// </summary>
        [Description("旋转中心x(以图纸坐标为参考)")]
		public double rotate_x;

        /// <summary>
        /// 旋转中心y(以图纸坐标为参考)
        /// </summary>
        [Description("旋转中心y(以图纸坐标为参考)")]
		public double rotate_y;

        /// <summary>
        /// 原点偏移x(以图纸坐标为参考)
        /// </summary>
        [Description("原点偏移x(以图纸坐标为参考)")]
		public double offset_x;

        /// <summary>
        /// 原点偏移y(以图纸坐标为参考)
        /// </summary>
        [Description("原点偏移y(以图纸坐标为参考)")]
		public double offset_y;

        /// <summary>
        /// X方向涨缩比例(以图纸坐标为参考)
        /// </summary>
        [Description("X方向涨缩比例(以图纸坐标为参考)")]
		public double scale_x;

        /// <summary>
        /// Y方向涨缩比例(以图纸坐标为参考)
        /// </summary>
        [Description("Y方向涨缩比例(以图纸坐标为参考)")]
		public double scale_y;

        /// <summary>
        /// 旋转弧度(-PI~PI)
        /// </summary>
        [Description("旋转弧度(-PI~PI)")]
		public double angle;
	} 

	/// <summary>
	/// XYR跟随配置
	/// </summary>
	public struct YKM_CrdTransXYRConfig
	{
        /// <summary>
        /// 旋转中心x
        /// </summary>
        [Description("旋转中心x")]
		public double rotate_x;

        /// <summary>
        /// 旋转中心y
        /// </summary>
        [Description("旋转中心y")]
		public double rotate_y;

        /// <summary>
        /// 进给点x
        /// </summary>
        [Description("进给点x")]
		public double feed_x;

        /// <summary>
        /// 进给点y
        /// </summary>
        [Description("进给点y")]
		public double feed_y;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

	/// <summary>
	/// 坐标系附加的XY输出
	/// </summary>
	public struct YKM_GroupAddiXYConfig
	{
        /// <summary>
        /// X轴序号
        /// </summary>
        [Description("X轴序号")]
		public UInt32 axis_x;

        /// <summary>
        /// Y轴序号
        /// </summary>
        [Description("Y轴序号")]
		public UInt32 axis_y;

        /// <summary>
        /// 坐标转换
        /// </summary>
        [Description("坐标转换")]
		public YKM_CrdTransMarkConfig trans_config;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

		#region CNC相关
	/// <summary>
	/// 坐标系内软着陆启用配置
	/// </summary>
	public struct YKM_CrdFixStopOnConfig
	{
        /// <summary>
        /// 坐标系内轴编号
        /// </summary>
        [Description("坐标系内轴编号")]
		public UInt32 nAxisNo;

        /// <summary>
        /// 位置滞后周期数
        /// </summary>
        [Description("位置滞后周期数")]
		public UInt32 cycles;

        /// <summary>
        /// 力控保压时间控制模式
        /// </summary>
        [Description("力控保压时间控制模式")]
		public YKM_FixStopKeepMode fixStopKeepT;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res1;

        /// <summary>
        /// 转矩限制0.1%
        /// </summary>
        [Description("转矩限制0.1%")]
		public double torque_limit;

        /// <summary>
        /// 转矩保持0.1%
        /// </summary>
        [Description("转矩保持0.1%")]
		public double torque_keep;

        /// <summary>
        /// 位置滞后限制
        /// </summary>
        [Description("位置滞后限制")]
		public double pos_lag_limit;

        /// <summary>
        /// 停止公差
        /// </summary>
        [Description("停止公差")]
		public double monitor_window;

        /// <summary>
        /// 监控启动时间N%(0%-100%)参考路径时间
        /// </summary>
        [Description("监控启动时间N%(0%-100%)参考路径时间")]
		public double start_time;

        /// <summary>
        /// 监控停止时间N%(0%-100%)参考路径时间
        /// </summary>
        [Description("监控停止时间N%(0%-100%)参考路径时间")]
		public double end_time;

        /// <summary>
        /// 力保持时间(s)
        /// </summary>
        [Description("力保持时间(s)")]
		public double keep_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13;
	} 

	/// <summary>
	/// 坐标系内软着陆关闭配置
	/// </summary>
	public struct YKM_CrdFixStopOffConfig
	{
        /// <summary>
        /// 轴号
        /// </summary>
        [Description("轴号")]
		public UInt32 nAxisNo;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

	/// <summary>
	/// 坐标系内软着陆当前状态
	/// </summary>
	public struct YKM_CrdFixStopStatus
	{
        /// <summary>
        /// 状态
        /// </summary>
        [Description("状态")]
		public YKM_FixStopStatus status;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;
	} 

	/// <summary>
	/// 坐标系内软着陆API力保持停止配置
	/// </summary>
	public struct YKM_CrdFixStopCommand
	{
        /// <summary>
        /// 坐标系内轴编号
        /// </summary>
        [Description("坐标系内轴编号")]
		public UInt32 nAxisNo;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;
	} 

	/// <summary>
	/// 坐标系Z轴抬升配置
	/// </summary>
	public struct YKM_CrdLiftConfig
	{
        /// <summary>
        /// 坐标系内轴编号
        /// </summary>
        [Description("坐标系内轴编号")]
		public UInt32 nAxisNo;

        /// <summary>
        /// 门型方向
        /// </summary>
        [Description("门型方向")]
		public YKM_LiftingDirType lift_dir;

        /// <summary>
        /// 门型位置模式(抬升轴)
        /// </summary>
        [Description("门型位置模式(抬升轴)")]
		public YKM_LiftingIncType lift_Inc;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 目标位置
        /// </summary>
        [Description("目标位置")]
		public double position;

        /// <summary>
        /// 最大抬升距离
        /// </summary>
        [Description("最大抬升距离")]
		public double pos_limit;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23;
	} 

	/// <summary>
	/// 前馈参数
	/// </summary>
	public struct YKM_CrdFeedForwardConfig
	{
        /// <summary>
        /// 前馈开启模式
        /// </summary>
        [Description("前馈开启模式")]
		public YKM_FeedForwardType feedForward_Type;

        /// <summary>
        /// 开启前馈轴数量(YKM_FeedForwardType = YKM_FFORWARD_AXIS 有效)
        /// </summary>
        [Description("开启前馈轴数量(YKM_FeedForwardType = YKM_FFORWARD_AXIS 有效)")]
		public UInt32 nAxisCnt;

        /// <summary>
        /// 激活前馈轴编号(YKM_FeedForwardType = YKM_FFORWARD_AXIS 有效)
        /// </summary>
        [Description("激活前馈轴编号(YKM_FeedForwardType = YKM_FFORWARD_AXIS 有效)")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 6, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 轴前馈权重(0-100)(YKM_FeedForwardType = YKM_FFORWARD_AXIS 有效)
        /// </summary>
        [Description("轴前馈权重(0-100)(YKM_FeedForwardType = YKM_FFORWARD_AXIS 有效)")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 6, ArraySubType = UnmanagedType.I1)]
		public double[] axis_weight;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12;
	} 

	/// <summary>
	/// 基于控制点的AKIMA样条配置
	/// </summary>
	public struct YKM_CrdASplineConfig
	{
        /// <summary>
        /// 起始过渡切向
        /// Default(算法自动计算)
        /// </summary>
        [Description("起始过渡切向")]
		public YKM_CNC_ASplineTransTYPE start_trans_type;

        /// <summary>
        /// 终止过渡切向
        /// Default(算法自动计算)
        /// </summary>
        [Description("终止过渡切向")]
		public YKM_CNC_ASplineTransTYPE end_trans_type;

        /// <summary>
        /// 用户指定起始切向
        /// </summary>
        [Description("用户指定起始切向")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.I1)]
		public double[] start_Vector;

        /// <summary>
        /// 用户指定终止切向
        /// </summary>
        [Description("用户指定终止切向")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.I1)]
		public double[] end_Vector;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;
	} 

	/// <summary>
	/// CNC轮廓角偏差平滑配置
	/// </summary>
	public struct YKM_CrdContourDEVConfig
	{
        /// <summary>
        /// 辅助功能(M/H)执行位置
        /// Default(平滑轮廓中)
        /// </summary>
        [Description("辅助功能(M/H)执行位置")]
		public YKM_CNC_ActionType action_time;

        /// <summary>
        /// 变加速监控
        /// Default(不监控)
        /// </summary>
        [Description("变加速监控")]
		public YKM_CNC_CheckJerkType check_jerk;

        /// <summary>
        /// 轮廓过渡路径速度是否恒定
        /// Default(否)
        /// </summary>
        [Description("轮廓过渡路径速度是否恒定")]
		public YKM_CNC_BOOLType vel_const;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 最大轮廓偏差
        /// </summary>
        [Description("最大轮廓偏差")]
		public double path_dev_max;

        /// <summary>
        /// 最大角度偏差
        /// </summary>
        [Description("最大角度偏差")]
		public double track_dev_max;

        /// <summary>
        /// 后续相关路径的最小长度
        /// </summary>
        [Description("后续相关路径的最小长度")]
		public double relevant_path_min;

        /// <summary>
        /// 后续相关路径的最小角度
        /// </summary>
        [Description("后续相关路径的最小角度")]
		public double relevant_track_min;

        /// <summary>
        /// 优化后路径长度相对原路径长度比例
        /// </summary>
        [Description("优化后路径长度相对原路径长度比例")]
		public double remain_part;

        /// <summary>
        /// 轮廓过渡生效最大夹角
        /// </summary>
        [Description("轮廓过渡生效最大夹角")]
		public double angle_max;
	} 

	/// <summary>
	/// CNC轮廓角距离平滑配置
	/// </summary>
	public struct YKM_CrdContourDISTConfig
	{
        /// <summary>
        /// 辅助功能(M/H)执行位置
        /// Default(平滑轮廓中)
        /// </summary>
        [Description("辅助功能(M/H)执行位置")]
		public YKM_CNC_ActionType action_time;

        /// <summary>
        /// 变加速监控
        /// Default(不监控)
        /// </summary>
        [Description("变加速监控")]
		public YKM_CNC_CheckJerkType check_jerk;

        /// <summary>
        /// 轮廓过渡路径速度是否恒定
        /// Default(否)
        /// </summary>
        [Description("轮廓过渡路径速度是否恒定")]
		public YKM_CNC_BOOLType vel_const;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 最大角度偏差
        /// </summary>
        [Description("最大角度偏差")]
		public double track_dev_max;

        /// <summary>
        /// 过渡前段段拐角距离
        /// </summary>
        [Description("过渡前段段拐角距离")]
		public double pre_dist;

        /// <summary>
        /// 过渡后段拐角距离
        /// </summary>
        [Description("过渡后段拐角距离")]
		public double post_dist;

        /// <summary>
        /// 后续相关路径的最小长度
        /// </summary>
        [Description("后续相关路径的最小长度")]
		public double relevant_path_min;

        /// <summary>
        /// 后续相关路径的最小角度
        /// </summary>
        [Description("后续相关路径的最小角度")]
		public double relevant_track_min;

        /// <summary>
        /// 优化后路径长度相对原路径长度比例
        /// </summary>
        [Description("优化后路径长度相对原路径长度比例")]
		public double remain_part;

        /// <summary>
        /// 轮廓过渡生效最大夹角
        /// </summary>
        [Description("轮廓过渡生效最大夹角")]
		public double angle_max;
	} 

	/// <summary>
	/// CNC动态轮廓优化平滑配置
	/// </summary>
	public struct YKM_CrdContourDISTSOFTConfig
	{
        /// <summary>
        /// 最大允许路径偏移角距离(对称)
        /// </summary>
        [Description("最大允许路径偏移角距离(对称)")]
		public double path_dist;

        /// <summary>
        /// 路径偏离最大角度
        /// </summary>
        [Description("路径偏离最大角度")]
		public double track_dist;

        /// <summary>
        /// 最大加速度
        /// 轴最大加速度百分比[0%-100%]
        /// </summary>
        [Description("最大加速度")]
		public double acc_max;

        /// <summary>
        /// 最小加速度
        /// 轴最大加速度百分比[0%-100%]
        /// </summary>
        [Description("最小加速度")]
		public double acc_min;

        /// <summary>
        /// 变加速斜坡时间[0%-10000%]
        /// </summary>
        [Description("变加速斜坡时间[0%-10000%]")]
		public double ramp_time;

        /// <summary>
        /// 线性块分割百分比[0%-100%]
        /// </summary>
        [Description("线性块分割百分比[0%-100%]")]
		public double dist_weight;
	} 

	/// <summary>
	/// CNC进给主轴动态轮廓优化平滑配置
	/// </summary>
	public struct YKM_CrdContourDISTMASTERConfig
	{
        /// <summary>
        /// 最大允许路径偏移角距离(对称)
        /// </summary>
        [Description("最大允许路径偏移角距离(对称)")]
		public double path_dist;

        /// <summary>
        /// 最大加速度
        /// 轴最大加速度百分比[0%-100%]
        /// </summary>
        [Description("最大加速度")]
		public double acc_max;

        /// <summary>
        /// 最小加速度
        /// 轴最大加速度百分比[0%-100%]
        /// </summary>
        [Description("最小加速度")]
		public double acc_min;

        /// <summary>
        /// 变加速斜坡时间[0%-10000%]
        /// </summary>
        [Description("变加速斜坡时间[0%-10000%]")]
		public double ramp_time;

        /// <summary>
        /// 线性块分割百分比[0%-100%]
        /// </summary>
        [Description("线性块分割百分比[0%-100%]")]
		public double dist_weight;
	} 

	/// <summary>
	/// CNC插入点平滑配置
	/// </summary>
	public struct YKM_CrdContourPOSConfig
	{
        /// <summary>
        /// 辅助功能(M/H)执行位置
        /// Default(平滑轮廓中)
        /// </summary>
        [Description("辅助功能(M/H)执行位置")]
		public YKM_CNC_ActionType action_time;

        /// <summary>
        /// 变加速监控
        /// Default(不监控)
        /// </summary>
        [Description("变加速监控")]
		public YKM_CNC_CheckJerkType check_jerk;

        /// <summary>
        /// 轮廓过渡路径速度是否恒定
        /// Default(否)
        /// </summary>
        [Description("轮廓过渡路径速度是否恒定")]
		public YKM_CNC_BOOLType vel_const;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 过渡前段段拐角距离
        /// </summary>
        [Description("过渡前段段拐角距离")]
		public double pre_dist;

        /// <summary>
        /// 过渡后段拐角距离
        /// </summary>
        [Description("过渡后段拐角距离")]
		public double post_dist;

        /// <summary>
        /// POS模式插入点坐标,三维[posX,posY,posZ]
        /// </summary>
        [Description("POS模式插入点坐标,三维[posX,posY,posZ]")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.I1)]
		public double[] pos_position;
	} 

	/// <summary>
	/// CNC完整轮廓动态优化平滑配置
	/// </summary>
	public struct YKM_CrdContourPTPConfig
	{
        /// <summary>
        /// 是否合并块
        /// Default(否)
        /// </summary>
        [Description("是否合并块")]
		public YKM_CNC_BOOLType merge;

        /// <summary>
        /// 辅助功能(M/H)执行位置
        /// Default(平滑轮廓中)
        /// </summary>
        [Description("辅助功能(M/H)执行位置")]
		public YKM_CNC_ActionType action_time;

        /// <summary>
        /// 最大轮廓偏差
        /// </summary>
        [Description("最大轮廓偏差")]
		public double path_dev_max;

        /// <summary>
        /// 最大允许路径偏移角距离(对称)
        /// </summary>
        [Description("最大允许路径偏移角距离(对称)")]
		public double path_dist;
	} 

	/// <summary>
	/// 运动学变换配置
	/// </summary>
	public struct YKM_CrdKinematicConfig
	{
        /// <summary>
        /// 模型编码
        /// </summary>
        [Description("模型编码")]
		public UInt32 id;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res2;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

	/// <summary>
	/// HSC_B样条平滑配置
	/// </summary>
	public struct YKM_CrdBHscConfig
	{
        /// <summary>
        /// 是否合并块
        /// Default(否)
        /// </summary>
        [Description("是否合并块")]
		public YKM_CNC_BOOLType merge;

        /// <summary>
        /// 路径偏差超过path_dev_max,是否自动取消B样条平滑
        /// Default(否)
        /// </summary>
        [Description("路径偏差超过path_dev_max,是否自动取消B样条平滑")]
		public YKM_CNC_BOOLType auto_off_path;

        /// <summary>
        /// 角度偏差超过track_dev_max,是否自动取消B样条平滑
        /// Default(否)
        /// </summary>
        [Description("角度偏差超过track_dev_max,是否自动取消B样条平滑")]
		public YKM_CNC_BOOLType auto_off_track;

        /// <summary>
        /// 遇到快速移动(G00)指令,是否自动取消B样条平滑
        /// Default(否)
        /// </summary>
        [Description("遇到快速移动(G00)指令,是否自动取消B样条平滑")]
		public YKM_CNC_BOOLType auto_off_rapid;

        /// <summary>
        /// 遇到精确停止(G60/G360)指令，是否自动取消B样条平滑
        /// Default(否)
        /// </summary>
        [Description("遇到精确停止(G60/G360)指令，是否自动取消B样条平滑")]
		public YKM_CNC_BOOLType auto_off_exactStop;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res1;

        /// <summary>
        /// 最大路径误差
        /// </summary>
        [Description("最大路径误差")]
		public double path_dev_max;

        /// <summary>
        /// 最大角度误差
        /// </summary>
        [Description("最大角度误差")]
		public double track_dev_max;

        /// <summary>
        /// B样条平滑生效的最大路径长度，大于指定值，则自动取消B样条平滑
        /// 0-不取消
        /// </summary>
        [Description("B样条平滑生效的最大路径长度，大于指定值，则自动取消B样条平滑")]
		public double path_len_max;

        /// <summary>
        /// B样条平滑生效的最大夹角。大于指定值，则自动取消B样条平滑
        /// 0-160°
        /// </summary>
        [Description("B样条平滑生效的最大夹角。大于指定值，则自动取消B样条平滑")]
		public double angle_max;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;
	} 

	/// <summary>
	/// HSC_Surface平滑配置
	/// </summary>
	public struct YKM_CrdSHscConfig
	{
        /// <summary>
        /// 圆周运动轮廓
        /// Default(圆弧轮廓平滑)
        /// </summary>
        [Description("圆周运动轮廓")]
		public YKM_HSC_CirMode cir_mode;

        /// <summary>
        /// 变加速监控
        /// Default(不监控)
        /// </summary>
        [Description("变加速监控")]
		public YKM_CNC_CheckJerkType check_jerk;

        /// <summary>
        /// 快速移动(G00)指令,是否自动取消平滑
        /// Default(否)
        /// </summary>
        [Description("快速移动(G00)指令,是否自动取消平滑")]
		public YKM_CNC_BOOLType auto_off_rapid;

        /// <summary>
        /// 是否合并块
        /// Default(否)
        /// </summary>
        [Description("是否合并块")]
		public YKM_CNC_BOOLType merge;

        /// <summary>
        /// 最小圆角，小于指定角度，则使用样条曲线近似处理。
        /// </summary>
        [Description("最小圆角，小于指定角度，则使用样条曲线近似处理。")]
		public double cir_min_angle;

        /// <summary>
        /// 快速移动最大角度误差
        /// </summary>
        [Description("快速移动最大角度误差")]
		public double track_dev_rapid;

        /// <summary>
        /// 最大路径误差
        /// </summary>
        [Description("最大路径误差")]
		public double path_dev_max;

        /// <summary>
        /// 快速移动过渡最大误差，默认path_dev_max
        /// </summary>
        [Description("快速移动过渡最大误差，默认path_dev_max")]
		public double path_dev_rapid;

        /// <summary>
        /// 平滑生效的最大夹角，大于指定值，则自动取消B样条平滑
        /// 0-160°
        /// </summary>
        [Description("平滑生效的最大夹角，大于指定值，则自动取消B样条平滑")]
		public double angle_max;

        /// <summary>
        /// 最小半径，小于指定半径或小于path_dev，则使用样条曲线近似处理。
        /// </summary>
        [Description("最小半径，小于指定半径或小于path_dev，则使用样条曲线近似处理。")]
		public double cir_min_radius;

        /// <summary>
        /// cir_mode=2时，长圆的最小长度。
        /// </summary>
        [Description("cir_mode=2时，长圆的最小长度。")]
		public double cir_long_length;

        /// <summary>
        /// 最大角度误差
        /// </summary>
        [Description("最大角度误差")]
		public double track_dev_max;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12;
	} 

	/// <summary>
	/// HSC_PCS1平滑参数
	/// </summary>
	public struct YKM_CrdPCS1HscConfig
	{
        /// <summary>
        /// 最大轮廓误差
        /// </summary>
        [Description("最大轮廓误差")]
		public double contour_error_Max;
	} 

	/// <summary>
	/// HSC_PCS2平滑参数
	/// </summary>
	public struct YKM_CrdPCS2HscConfig
	{
        /// <summary>
        /// 最大轮廓误差
        /// </summary>
        [Description("最大轮廓误差")]
		public double contour_error_Max;
	} 

	/// <summary>
	/// 坐标系变换开启配置
	/// </summary>
	public struct YKM_CrdSysTransOnConfig
	{
        /// <summary>
        /// 坐标系类型
        /// </summary>
        [Description("坐标系类型")]
		public YKM_CrdSys_Type crdSys_Type;

        /// <summary>
        /// 坐标系编号[1,5]
        /// </summary>
        [Description("坐标系编号[1,5]")]
		public UInt32 crdSys_CS_ID;

        /// <summary>
        /// MCS模式关闭工具偏移
        /// </summary>
        [Description("MCS模式关闭工具偏移")]
		public YKM_CNC_BOOLType crdSys_MCS_EX_TOOL;

        /// <summary>
        /// 定义偏移旋转量
        /// </summary>
        [Description("定义偏移旋转量")]
		public YKM_CNC_BOOLType crdSys_Def;

        /// <summary>
        /// X方向偏移量
        /// </summary>
        [Description("X方向偏移量")]
		public double crdSys_OffsetX;

        /// <summary>
        /// Y方向偏移量
        /// </summary>
        [Description("Y方向偏移量")]
		public double crdSys_OffsetY;

        /// <summary>
        /// Z方向偏移量
        /// </summary>
        [Description("Z方向偏移量")]
		public double crdSys_OffsetZ;

        /// <summary>
        /// X轴旋转量
        /// </summary>
        [Description("X轴旋转量")]
		public double crdSys_RotationX;

        /// <summary>
        /// Y轴旋转量
        /// </summary>
        [Description("Y轴旋转量")]
		public double crdSys_RotationY;

        /// <summary>
        /// Z轴旋转量
        /// </summary>
        [Description("Z轴旋转量")]
		public double crdSys_RotationZ;

        /// <summary>
/// 保留
/// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14;
	} 

	/// <summary>
	/// 坐标系变换关闭配置
	/// </summary>
	public struct YKM_CrdSysTransOffConfig
	{
        /// <summary>
        /// 坐标系类型
        /// </summary>
        [Description("坐标系类型")]
		public YKM_CrdSys_Type crdSys_Type;

        /// <summary>
        /// 坐标系编号[1,5]
        /// </summary>
        [Description("坐标系编号[1,5]")]
		public UInt32 crdSys_CS_ID;

        /// <summary>
/// 保留
/// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

	/// <summary>
	/// 坐标系偏移开启配置
	/// </summary>
	public struct YKM_CrdOffsetOnConfig
	{
        /// <summary>
        /// 偏移量类型
        /// </summary>
        [Description("偏移量类型")]
		public YKM_CrdOffset_Type crd_offset_Type;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 位置
        /// CRD_OFFSET_ZEROS模式value[0]对应配置原点集序号
        /// </summary>
        [Description("位置")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.I1)]
		public double[] value;

        /// <summary>
/// 保留
/// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22;
	} 

	/// <summary>
	/// 坐标系偏移关闭配置
	/// </summary>
	public struct YKM_CrdOffsetOffConfig
	{
        /// <summary>
        /// 偏移量类型
        /// </summary>
        [Description("偏移量类型")]
		public YKM_CrdOffset_Type crd_offset_Type;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
/// 保留
/// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

	/// <summary>
	/// 动态坐标系主坐标系配置
	/// </summary>
	public struct YKM_CrdDynamicMasterConfig
	{
        /// <summary>
        /// 主坐标系输出类型
        /// </summary>
        [Description("主坐标系输出类型")]
		public YKM_CrdDynamicMasterType master_Type;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
/// 保留
/// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

	/// <summary>
	/// 动态坐标系从坐标系开启配置
	/// </summary>
	public struct YKM_CrdDynamicSlaveOnConfig
	{
        /// <summary>
        /// 0-PLC,1-12通道
        /// </summary>
        [Description("0-PLC,1-12通道")]
		public UInt32 nID;

        /// <summary>
        /// 通道号 1-12
        /// </summary>
        [Description("通道号 1-12")]
		public UInt32 nCHNo;

        /// <summary>
        /// 是否设置零点
        /// </summary>
        [Description("是否设置零点")]
		public YKM_CNC_BOOLType is_set_zero;

        /// <summary>
        /// 是否只跟随偏移量
        /// </summary>
        [Description("是否只跟随偏移量")]
		public YKM_CNC_BOOLType is_only_translation;

        /// <summary>
        /// 是否基于运动学变换
        /// </summary>
        [Description("是否基于运动学变换")]
		public YKM_CNC_BOOLType is_kin_base;

        /// <summary>
        /// 滤波耦合周期
        /// </summary>
        [Description("滤波耦合周期")]
		public UInt32 filter_cycles;

        /// <summary>
        /// 是否等待滤波耦合
        /// </summary>
        [Description("是否等待滤波耦合")]
		public YKM_CNC_BOOLType is_wait;

        /// <summary>
        /// 是否跟随偏移旋转误差
        /// </summary>
        [Description("是否跟随偏移旋转误差")]
		public YKM_CNC_BOOLType is_rot_trans;

        /// <summary>
        /// 相对
        /// </summary>
        [Description("相对")]
		public YKM_CNC_BOOLType is_relative;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 偏移旋转值X|Y|Z|A|B|C
        /// </summary>
        [Description("偏移旋转值X|Y|Z|A|B|C")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 6, ArraySubType = UnmanagedType.I1)]
		public double[] offset_rotation;
	} 

	/// <summary>
	/// 动态坐标系从坐标系配置
	/// </summary>
	public struct YKM_CrdDynamicSlaveOffConfig
	{
        /// <summary>
        /// 0-PLC,1-12通道
        /// </summary>
        [Description("0-PLC,1-12通道")]
		public UInt32 nID;

        /// <summary>
        /// 通道号 1-12
        /// </summary>
        [Description("通道号 1-12")]
		public UInt32 nCHNo;

        /// <summary>
        /// 滤波耦合周期
        /// </summary>
        [Description("滤波耦合周期")]
		public UInt32 filter_cycles;

        /// <summary>
        /// 是否等待滤波耦合
        /// </summary>
        [Description("是否等待滤波耦合")]
		public YKM_CNC_BOOLType is_wait;

        /// <summary>
/// 保留
/// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

	/// <summary>
	/// 工作空间监控配置
	/// </summary>
	public struct YKM_CrdAreaConfig
	{
        /// <summary>
        /// 区域ID号[1-20]
        /// </summary>
        [Description("区域ID号[1-20]")]
		public UInt32 nID;

        /// <summary>
        /// 定义工作空间/保护空间
        /// </summary>
        [Description("定义工作空间/保护空间")]
		public YKM_CNC_BOOLType is_work_space;

        /// <summary>
        /// 多项式轮廓/圆弧轮廓
        /// </summary>
        [Description("多项式轮廓/圆弧轮廓")]
		public YKM_CNC_BOOLType is_poly;

        /// <summary>
        /// 第三维轴号
        /// </summary>
        [Description("第三维轴号")]
		public UInt32 excur_axisNo;

        /// <summary>
        /// 第三维最小值
        /// </summary>
        [Description("第三维最小值")]
		public double excur_min;

        /// <summary>
        /// 第三维最大值
        /// </summary>
        [Description("第三维最大值")]
		public double excur_max;

        /// <summary>
/// 保留
/// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23;
	} 

	/// <summary>
	/// 启用/停用/清除监控区域配置
	/// </summary>
	public struct YKM_CrdAreaEnConfig
	{
        /// <summary>
        /// 是否全部启用/停用/清除
        /// </summary>
        [Description("是否全部启用/停用/清除")]
		public YKM_CNC_BOOLType is_all;

        /// <summary>
        /// 启用/停用/清除区域ID号
        /// </summary>
        [Description("启用/停用/清除区域ID号")]
		public UInt32 nID;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25;
	} 

	/// <summary>
	/// 振动保护配置
	/// </summary>
	public struct YKM_VIBGuardConfig
	{
        /// <summary>
        /// 模式
        /// </summary>
        [Description("模式")]
		public YKM_VibrationGuardMode vib_guard_mode;

        /// <summary>
        /// 机器固有频率
        /// </summary>
        [Description("机器固有频率")]
		public UInt32 frequency;

        /// <summary>
        /// 机器固有频率阻尼系数[0-1.0]
        /// </summary>
        [Description("机器固有频率阻尼系数[0-1.0]")]
		public double damping;

        /// <summary>
        /// 公差监控
        /// </summary>
        [Description("公差监控")]
		public double axis_dev;

        /// <summary>
        /// 过渡快加速度加权因子[1-10.0]
        /// </summary>
        [Description("过渡快加速度加权因子[1-10.0]")]
		public double acc_factor;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23;
	} 

	/// <summary>
	/// FIR滤波器配置
	/// </summary>
	public struct YKM_FIRFilterConfig
	{
        /// <summary>
        /// 滤波器阶数
        /// </summary>
        [Description("滤波器阶数")]
		public UInt32 filter_order;

        /// <summary>
        /// 滤波器时间阶数(未设置fliter_order时使用)
        /// </summary>
        [Description("滤波器时间阶数(未设置fliter_order时使用)")]
		public UInt32 filter_order_time;

        /// <summary>
        /// 截止频率
        /// </summary>
        [Description("截止频率")]
		public UInt32 frequency_cut;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 滤波器有效比例(0-100]
        /// </summary>
        [Description("滤波器有效比例(0-100]")]
		public double filter_share;

        /// <summary>
        /// 公差监控
        /// </summary>
        [Description("公差监控")]
		public double axis_dev;

        /// <summary>
        /// 过渡快加速度加权因子[1-10.0]
        /// </summary>
        [Description("过渡快加速度加权因子[1-10.0]")]
		public double acc_factor;

        /// <summary>
        /// 过滤质量(0-1.0]
        /// </summary>
        [Description("过滤质量(0-1.0]")]
		public double quality;

        /// <summary>
/// 保留
/// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21;
	} 

	/// <summary>
	/// 轴补偿配置
	/// </summary>
	public struct YKM_AxisCompConfig
	{
        /// <summary>
        /// 轴号
        /// </summary>
        [Description("轴号")]
		public UInt32 axisNo;

        /// <summary>
        /// 全部
        /// </summary>
        [Description("全部")]
		public YKM_CNC_BOOLType comp_all;

        /// <summary>
        /// 交叉补偿
        /// </summary>
        [Description("交叉补偿")]
		public YKM_CNC_BOOLType comp_cross;

        /// <summary>
        /// 平面补偿
        /// </summary>
        [Description("平面补偿")]
		public YKM_CNC_BOOLType comp_plane;

        /// <summary>
        /// 丝杠误差补偿
        /// </summary>
        [Description("丝杠误差补偿")]
		public YKM_CNC_BOOLType comp_lead;

        /// <summary>
        /// 温度补偿
        /// </summary>
        [Description("温度补偿")]
		public YKM_CNC_BOOLType comp_temp;

        /// <summary>
        /// 摩擦补偿
        /// </summary>
        [Description("摩擦补偿")]
		public YKM_CNC_BOOLType comp_frict;

        /// <summary>
        /// 串扰补偿
        /// </summary>
        [Description("串扰补偿")]
		public YKM_CNC_BOOLType comp_crosstalk;

        /// <summary>
        /// 补偿切换是否移动
        /// </summary>
        [Description("补偿切换是否移动")]
		public YKM_CNC_BOOLType comp_switched_no_move;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22;
	} 

	/// <summary>
	/// CNC回原配置
	/// </summary>
	public struct YKM_CNCAxisHomeConfig
	{
        /// <summary>
        /// 轴号
        /// </summary>
        [Description("轴号")]
		public UInt32 axisNo;

        /// <summary>
        /// 回原模式
        /// </summary>
        [Description("回原模式")]
		public YKM_HOME_MODE homeMode;

        /// <summary>
        /// 回原顺序
        /// </summary>
        [Description("回原顺序")]
		public UInt32 homeIndex;

        /// <summary>
        /// 龙门从轴是否回原
        /// </summary>
        [Description("龙门从轴是否回原")]
		public YKM_CNC_BOOLType gantrySalveHome;

        /// <summary>
        /// 搜索速度
        /// </summary>
        [Description("搜索速度")]
		public double velHigh;

        /// <summary>
        /// 爬行速度
        /// </summary>
        [Description("爬行速度")]
		public double velLow;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;
	} 

	/// <summary>
	/// 距离控制开启配置
	/// </summary>
	public struct YKM_DisControlConfig
	{
        /// <summary>
        /// 轴号
        /// </summary>
        [Description("轴号")]
		public UInt32 nAxisNo;

        /// <summary>
        /// 距离控制开启模式
        /// </summary>
        [Description("距离控制开启模式")]
		public YKM_DistControlOnMode dist_control_on_type;

        /// <summary>
        /// 检查位置是否在停止窗口
        /// </summary>
        [Description("检查位置是否在停止窗口")]
		public YKM_CNC_BOOLType check_pos;

        /// <summary>
        /// 位置冻结
        /// </summary>
        [Description("位置冻结")]
		public YKM_CNC_BOOLType freeze;

        /// <summary>
        /// 参考测量位置
        /// </summary>
        [Description("参考测量位置")]
		public YKM_CNC_BOOLType reference;

        /// <summary>
        /// 传感器数据滤波类型
        /// </summary>
        [Description("传感器数据滤波类型")]
		public YKM_FilterType filterType;

        /// <summary>
        /// 滤波周期
        /// </summary>
        [Description("滤波周期")]
		public UInt32 distc_n_cycles;

        /// <summary>
        /// 滤波截止频率
        /// </summary>
        [Description("滤波截止频率")]
		public UInt32 distc_fg_f0;

        /// <summary>
        /// 滤波阶数
        /// </summary>
        [Description("滤波阶数")]
		public UInt32 distc_order;

        /// <summary>
        /// 工件表面绝对位置
        /// </summary>
        [Description("工件表面绝对位置")]
		public double set_pos;

        /// <summary>
        /// 工件表面控制距离
        /// </summary>
        [Description("工件表面控制距离")]
		public double set_dist;

        /// <summary>
        /// PID比例常数
        /// </summary>
        [Description("PID比例常数")]
		public double kp;

        /// <summary>
        /// PID积分时间[0,50]
        /// </summary>
        [Description("PID积分时间[0,50]")]
		public double i_tn;

        /// <summary>
        /// PID导数时间[0,2]
        /// </summary>
        [Description("PID导数时间[0,2]")]
		public double d_tv;

        /// <summary>
        /// 均值滤波平滑权重
        /// </summary>
        [Description("均值滤波平滑权重")]
		public double smooth_fact;

        /// <summary>
        /// KALMAN滤波sigma
        /// </summary>
        [Description("KALMAN滤波sigma")]
		public double kalman_sigma;

        /// <summary>
        /// 距离控制关闭不移动轴
        /// </summary>
        [Description("距离控制关闭不移动轴")]
		public double no_move;

        /// <summary>
        /// 用户数据
        /// </summary>
        [Description("用户数据")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 5, ArraySubType = UnmanagedType.I1)]
		public double[] val;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;
	} 

	/// <summary>
	/// 传送带跟随开启配置
	/// </summary>
	public struct YKM_ThroughfeedOnConfig
	{
        /// <summary>
        /// 用户标记
        /// </summary>
        [Description("用户标记")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 传送带设定速度(mm/s)
        /// </summary>
        [Description("传送带设定速度(mm/s)")]
		public double conv_vel;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23;
	} 

	/// <summary>
	/// 传送带跟随关闭配置
	/// </summary>
	public struct YKM_ThroughfeedOffConfig
	{
        /// <summary>
        /// 关闭时等待类型
        /// </summary>
        [Description("关闭时等待类型")]
		public YKM_CNCWaitType throughfeed_end_wait_type;

        /// <summary>
        /// 用户标记
        /// </summary>
        [Description("用户标记")]
		public UInt32 mark;

        /// <summary>
        /// 关闭等待时间(s,分辨率1ms),throughfeed_end_wait_type=CNC_WAIT_CNC时有效
        /// </summary>
        [Description("关闭等待时间(s,分辨率1ms),throughfeed_end_wait_type=CNC_WAIT_CNC时有效")]
		public double throughfeed_end_wait_time;

        /// <summary>
        /// 跟随关闭时停止位置
        /// </summary>
        [Description("跟随关闭时停止位置")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 6, ArraySubType = UnmanagedType.I1)]
		public double[] throughfeed_off_pos;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13;
	} 

	/// <summary>
	/// 传送带跟随状态
	/// </summary>
	public struct YKM_ThroughfeedStatus
	{
        /// <summary>
        /// 传送带跟随状态
        /// </summary>
        [Description("传送带跟随状态")]
		public YKM_ThroughfeedStatusType throughfeed_status;

        /// <summary>
        /// 等待状态
        /// </summary>
        [Description("等待状态")]
		public YKM_CNCWaitStatusType wait_status;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23;
	} 

	/// <summary>
	/// 坐标系传送带跟随触发配置
	/// </summary>
	public struct YKM_CrdThroughfeedTrigConfig
	{
        /// <summary>
        /// 锁存位置
        /// </summary>
        [Description("锁存位置")]
		public double throughfeed_latch_pos;

        /// <summary>
        /// 跟随启动偏移量
        /// </summary>
        [Description("跟随启动偏移量")]
		public double throughfeed_offset;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// CNC等待参数
	/// </summary>
	public struct YKM_CNCWait
	{
        /// <summary>
        /// 等待类型
        /// </summary>
        [Description("等待类型")]
		public YKM_CNCWaitType wait_type;

        /// <summary>
        /// 用户标记
        /// </summary>
        [Description("用户标记")]
		public UInt32 mark;

        /// <summary>
        /// 等待时间(s,分辨率1ms),wait_type=CNC_WAIT_CNC时有效
        /// </summary>
        [Description("等待时间(s,分辨率1ms),wait_type=CNC_WAIT_CNC时有效")]
		public double wait_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23;
	} 

	/// <summary>
	/// CNC等待状态
	/// </summary>
	public struct YKM_CNCWaitStatus
	{
        /// <summary>
        /// 等待状态
        /// </summary>
        [Description("等待状态")]
		public YKM_CNCWaitStatusType wait_status;

        /// <summary>
        /// 用户标记
        /// </summary>
        [Description("用户标记")]
		public UInt32 mark;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res11, res12, res13, res14, res15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23;
	} 

		#endregion

	/// <summary>
	/// 示波器监控数据配置
	/// </summary>
	public struct YKM_OscConfig
	{
        /// <summary>
        /// 采集点数，最大10000点
        /// </summary>
        [Description("采集点数，最大10000点")]
		public UInt32 depth;

        /// <summary>
        /// 采样周期间隔，以采样单位为基准
        /// </summary>
        [Description("采样周期间隔，以采样单位为基准")]
		public UInt32 interval;

        /// <summary>
        /// 采样单位 0=运动周期 1=PLC周期
        /// </summary>
        [Description("采样单位 0=运动周期 1=PLC周期")]
		public UInt32 unit;

        /// <summary>
        /// 触发通道 0~7
        /// </summary>
        [Description("触发通道 0~7")]
		public UInt32 trig_ch;

        /// <summary>
        /// 触发阀值
        /// </summary>
        [Description("触发阀值")]
		public double trig_val;

        /// <summary>
        /// 触发模式
        /// </summary>
        [Description("触发模式")]
		public YKM_TrigOSCType trig_mode;

        /// <summary>
        /// 触发位置 0~100%
        /// </summary>
        [Description("触发位置 0~100%")]
		public UInt32 trig_pos;

        /// <summary>
        /// 触发次数 0=单次触发 1=重复触发
        /// </summary>
        [Description("触发次数 0=单次触发 1=重复触发")]
		public UInt32 trig_once;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 监控对象0
        /// </summary>
        [Description("监控对象0")]
		public YKM_OscItem item0;

        /// <summary>
        /// 监控对象1
        /// </summary>
        [Description("监控对象1")]
		public YKM_OscItem item1;

        /// <summary>
        /// 监控对象2
        /// </summary>
        [Description("监控对象2")]
		public YKM_OscItem item2;

        /// <summary>
        /// 监控对象3
        /// </summary>
        [Description("监控对象3")]
		public YKM_OscItem item3;

        /// <summary>
        /// 监控对象4
        /// </summary>
        [Description("监控对象4")]
		public YKM_OscItem item4;

        /// <summary>
        /// 监控对象5
        /// </summary>
        [Description("监控对象5")]
		public YKM_OscItem item5;

        /// <summary>
        /// 监控对象6
        /// </summary>
        [Description("监控对象6")]
		public YKM_OscItem item6;

        /// <summary>
        /// 监控对象7
        /// </summary>
        [Description("监控对象7")]
		public YKM_OscItem item7;

        /// <summary>
        /// 监控对象8        
        /// </summary>
        [Description("监控对象8")]
		public YKM_OscItem item8;

        /// <summary>
        /// 监控对象9
        /// </summary>
        [Description("监控对象9")]
		public YKM_OscItem item9;

        /// <summary>
        /// 监控对象10
        /// </summary>
        [Description("监控对象10")]
		public YKM_OscItem item10;

        /// <summary>
        /// 监控对象11
        /// </summary>
        [Description("监控对象11")]
		public YKM_OscItem item11;

        /// <summary>
        /// 监控对象12
        /// </summary>
        [Description("监控对象12")]
		public YKM_OscItem item12;

        /// <summary>
        /// 监控对象13
        /// </summary>
        [Description("监控对象13")]
		public YKM_OscItem item13;

        /// <summary>
        /// 监控对象14
        /// </summary>
        [Description("监控对象14")]
		public YKM_OscItem item14;

        /// <summary>
        /// 监控对象15
        /// </summary>
        [Description("监控对象15")]
		public YKM_OscItem item15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 示波器采集状态
	/// </summary>
	public struct YKM_OscStatus
	{
        /// <summary>
        /// 触发状态 0：未触发 非0：已经触发
        /// </summary>
        [Description("触发状态 0：未触发 非0：已经触发")]
		public UInt32 trig_flag;

        /// <summary>
        /// 触发位置
        /// </summary>
        [Description("触发位置")]
		public UInt32 trig_index;

        /// <summary>
        /// 触发后的剩余采集次数
        /// </summary>
        [Description("触发后的剩余采集次数")]
		public UInt32 remain;

        /// <summary>
        /// 触发后数据采集状态 0：未完成  非0：已完成
        /// </summary>
        [Description("触发后数据采集状态 0：未完成  非0：已完成")]
		public UInt32 finish;

        /// <summary>
        /// 采集环形缓冲区大小，double单位
        /// </summary>
        [Description("采集环形缓冲区大小，double单位")]
		public UInt32 buff_size;

        /// <summary>
        /// 缓冲区有效数据数量
        /// </summary>
        [Description("缓冲区有效数据数量")]
		public UInt32 buff_valid;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 轨迹采样配置
	/// </summary>
	public struct YKM_TrackConfig
	{
        /// <summary>
        /// 采集点数，最大10000点
        /// </summary>
        [Description("采集点数，最大10000点")]
		public UInt32 depth;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 监控对象0
        /// </summary>
        [Description("监控对象0")]
		public YKM_OscItem item0;

        /// <summary>
        /// 监控对象1
        /// </summary>
        [Description("监控对象1")]
		public YKM_OscItem item1;

        /// <summary>
        /// 监控对象2
        /// </summary>
        [Description("监控对象2")]
		public YKM_OscItem item2;

        /// <summary>
        /// 监控对象3
        /// </summary>
        [Description("监控对象3")]
		public YKM_OscItem item3;

        /// <summary>
        /// 监控对象4
        /// </summary>
        [Description("监控对象4")]
		public YKM_OscItem item4;

        /// <summary>
        /// 监控对象5
        /// </summary>
        [Description("监控对象5")]
		public YKM_OscItem item5;

        /// <summary>
        /// 监控对象6
        /// </summary>
        [Description("监控对象6")]
		public YKM_OscItem item6;

        /// <summary>
        /// 监控对象7
        /// </summary>
        [Description("监控对象7")]
		public YKM_OscItem item7;

        /// <summary>
        /// 监控对象8        
        /// </summary>
        [Description("监控对象8")]
		public YKM_OscItem item8;

        /// <summary>
        /// 监控对象9
        /// </summary>
        [Description("监控对象9")]
		public YKM_OscItem item9;

        /// <summary>
        /// 监控对象10
        /// </summary>
        [Description("监控对象10")]
		public YKM_OscItem item10;

        /// <summary>
        /// 监控对象11
        /// </summary>
        [Description("监控对象11")]
		public YKM_OscItem item11;

        /// <summary>
        /// 监控对象12
        /// </summary>
        [Description("监控对象12")]
		public YKM_OscItem item12;

        /// <summary>
        /// 监控对象13
        /// </summary>
        [Description("监控对象13")]
		public YKM_OscItem item13;

        /// <summary>
        /// 监控对象14
        /// </summary>
        [Description("监控对象14")]
		public YKM_OscItem item14;

        /// <summary>
        /// 监控对象15
        /// </summary>
        [Description("监控对象15")]
		public YKM_OscItem item15;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 数字IO的物理位置
	/// </summary>
	public struct YKM_DIOPhy
	{
        /// <summary>
        /// 1:有效序号 0:不存在的序号
        /// </summary>
        [Description("1:有效序号 0:不存在的序号")]
		public UInt32 valid;

        /// <summary>
        /// 节点
        /// </summary>
        [Description("节点")]
		public UInt32 node;

        /// <summary>
        /// 0=本地卡 1=总线IO 2=网关IO 
        /// </summary>
        [Description("0=本地卡 1=总线IO 2=网关IO")]
		public UInt32 type;

        /// <summary>
        /// 总线站号
        /// </summary>
        [Description("总线站号")]
		public UInt32 index1;

        /// <summary>
        /// 网关内序号
        /// </summary>
        [Description("网关内序号")]
		public UInt32 index2;

        /// <summary>
        /// 对齐
        /// </summary>
        [Description("对齐")]
		public UInt32 res1;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 软限位设置
	/// </summary>
	public struct YKM_SoftLimitConfig
	{
        /// <summary>
        /// 正限位位置
        /// </summary>
        [Description("正限位位置")]
		public double positive;

        /// <summary>
        /// 负限位位置
        /// </summary>
        [Description("负限位位置")]
		public double negative;

        /// <summary>
        /// 0=禁用 1=启用
        /// </summary>
        [Description("0=禁用 1=启用")]
		public UInt32 enable;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 前馈配置
	/// </summary>
	public struct YKM_FeedForwardConfig
	{
        /// <summary>
        /// 速度前馈        0=禁用 1=启用
        /// </summary>
        [Description("速度前馈	0=禁用 1=启用")]
		public UInt32 enable_velocity;

        /// <summary>
        ///        加速度前馈        0=禁用 1=启用
        /// </summary>
        [Description("加速度前馈	0=禁用 1=启用")]
		public UInt32 enable_acceleration;

        /// <summary>
        ///        变加速度前馈        0=禁用 1=启用
        /// </summary>
        [Description("变加速度前馈	0=禁用 1=启用")]
		public UInt32 enable_jerk;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 速度前馈权重
        /// </summary>
        [Description("速度前馈权重")]
		public double weighting_velocity;

        /// <summary>
        /// 加速度前馈权重
        /// </summary>
        [Description("加速度前馈权重")]
		public double weighting_acceleration;

        /// <summary>
        /// 变加速度前馈权重
        /// </summary>
        [Description("变加速度前馈权重")]
		public double weighting_jerk;

        /// <summary>
        /// 全局权重
        /// </summary>
        [Description("全局权重")]
		public double weighting_global;	

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 单轴缓冲区状态
	/// </summary>
	public struct YKM_AxisBufferStatus
	{
        /// <summary>
        /// 0=禁用 1=启用
        /// </summary>
        [Description("0=禁用 1=启用")]
		public UInt32 enable;

        /// <summary>
        /// 缓冲区深度
        /// </summary>
        [Description("缓冲区深度")]
		public UInt32 depth;

        /// <summary>
        /// 缓冲区头指针
        /// </summary>
        [Description("缓冲区头指针")]
		public UInt32 head;

        /// <summary>
        /// 缓冲区尾指针
        /// </summary>
        [Description("缓冲区尾指针")]
		public UInt32 tail;

        /// <summary>
        /// 缓冲区空闲数量
        /// </summary>
        [Description("缓冲区空闲数量")]
		public UInt32 idel;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 系统心跳，每周期加1
        /// </summary>
        [Description("系统心跳，每周期加1")]
		public ulong heart_tick;

        /// <summary>
        /// 启动时的心跳tick
        /// </summary>
        [Description("启动时的心跳tick")]
		public ulong start_tick;

        /// <summary>
        /// 轴运动状态 0=未运动  非0:运动中
        /// </summary>
        [Description("轴运动状态 0=未运动  非0:运动中")]
		public UInt32 Active;

        /// <summary>
        /// 指令完成状态  0：未完成  非0：已完成
        /// </summary>
        [Description("指令完成状态  0：未完成  非0：已完成")]
		public UInt32 Done;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 多轴直线运动，相对模式
	/// </summary>
	public struct YKM_SyncLinearRelativeConfig
	{
        /// <summary>
        /// 速度曲线
        /// </summary>
        [Description("速度曲线")]
		public YKM_MotionCurveType curve_type;

        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 轴序号列表
        /// </summary>
        [Description("轴序号列表")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 插补模式指定
        /// </summary>
        [Description("插补模式指定")]
		public YKM_INTERPOLATION_MODE interpolation_mode;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 匀速段最小时间(us单位)
        /// </summary>
        [Description("匀速段最小时间(us单位)")]
		public UInt32 constant_velocity_tim;

        /// <summary>
        /// 匀加/减速段最小时间(us单位)
        /// </summary>
        [Description("匀加/减速段最小时间(us单位)")]
		public UInt32 constant_acceleration_tim;

        /// <summary>
        /// 位置
        /// </summary>
        [Description("位置")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public double[] distance;

        /// <summary>
        /// 启动速度
        /// </summary>
        [Description("启动速度")]
		public double start_velocity;

        /// <summary>
        /// 停止速度
        /// </summary>
        [Description("停止速度")]
		public double stop_velocity;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 多轴直线运动，绝对模式
	/// </summary>
	public struct YKM_SyncLinearAbsoluteConfig
	{
        /// <summary>
        /// 速度曲线
        /// </summary>
        [Description("速度曲线")]
		public YKM_MotionCurveType curve_type;

        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>
        /// 轴序号列表
        /// </summary>
        [Description("轴序号列表")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 插补模式指定
        /// </summary>
        [Description("插补模式指定")]
		public YKM_INTERPOLATION_MODE interpolation_mode;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res;

        /// <summary>
        /// 匀速段最小时间(us单位)
        /// </summary>
        [Description("匀速段最小时间(us单位)")]
		public UInt32 constant_velocity_tim;

        /// <summary>
        /// 匀加/减速段最小时间(us单位)
        /// </summary>
        [Description("匀加/减速段最小时间(us单位)")]
		public UInt32 constant_acceleration_tim;

        /// <summary>
        /// 位置
        /// </summary>
        [Description("位置")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public double[] position;

        /// <summary>
        /// 启动速度
        /// </summary>
        [Description("启动速度")]
		public double start_velocity;

        /// <summary>
        /// 停止速度
        /// </summary>
        [Description("停止速度")]
		public double stop_velocity;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	///圆弧插补，相对模式
	/// </summary>
	public struct YKM_SyncCircularRelativeConfig
	{
        /// <summary>
        /// 速度曲线
        /// </summary>
        [Description("速度曲线")]
		public YKM_MotionCurveType curve_type;

        /// <summary>
        /// 轴数量 2或者3
        /// </summary>
        [Description("轴数量 2或者3")]
		public UInt32 axis_num;

        /// <summary>                
        /// 轴序号列表                
        /// </summary>
        [Description("轴序号列表")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 终点
        /// </summary>
        [Description("终点")]
		public YKM_POINT3 endPoint;

        /// <summary>
        /// 辅助点
        /// </summary>
        [Description("辅助点")]
		public YKM_POINT3 auxPoint;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 辅助点模式
        /// </summary>
        [Description("辅助点模式")]
		public YKM_CircularAuxMode auxMode;

        /// <summary>
        /// 启动速度
        /// </summary>
        [Description("启动速度")]
		public double start_velocity;

        /// <summary>
        /// 停止速度
        /// </summary>
        [Description("停止速度")]
		public double stop_velocity;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	///圆弧插补，绝对模式
	/// </summary>
	public struct YKM_SyncCircularAbsoluteConfig
	{
        /// <summary>
        /// 速度曲线
        /// </summary>
        [Description("速度曲线")]
		public YKM_MotionCurveType curve_type;

        /// <summary>
        /// 轴数量
        /// </summary>
        [Description("轴数量")]
		public UInt32 axis_num;

        /// <summary>                
        /// 轴序号列表                
        /// </summary>
        [Description("轴序号列表")]
		[MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.I1)]
		public UInt32[] axis_list;

        /// <summary>
        /// 终点
        /// </summary>
        [Description("终点")]
		public YKM_POINT3 endPoint;

        /// <summary>
        /// 辅助点
        /// </summary>
        [Description("辅助点")]
		public YKM_POINT3 auxPoint;

        /// <summary>
        /// 方向选择
        /// </summary>
        [Description("方向选择")]
		public YKM_CircularPathChoice pathChoice;

        /// <summary>
        /// 辅助点模式
        /// </summary>
        [Description("辅助点模式")]
		public YKM_CircularAuxMode auxMode;

        /// <summary>
        /// 启动速度
        /// </summary>
        [Description("启动速度")]
		public double start_velocity;

        /// <summary>
        /// 停止速度
        /// </summary>
        [Description("停止速度")]
		public double stop_velocity;

        /// <summary>
        /// 速度
        /// </summary>
        [Description("速度")]
		public double velocity;

        /// <summary>
        /// 加速度
        /// </summary>
        [Description("加速度")]
		public double acceleration;

        /// <summary>
        /// 减速度
        /// </summary>
        [Description("减速度")]
		public double deceleration;

        /// <summary>
        /// 变加速度
        /// </summary>
        [Description("变加速度")]
		public double jerk;

        /// <summary>
        /// 变加速度时间 us单位 未启用
        /// </summary>
        [Description("变加速度时间 us单位 未启用")]
		public double jerk_time;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

	/// <summary>
	/// 探针配置
	/// </summary>
	public struct YKM_ProbeConfigSoft
	{
        /// <summary>
        /// 数字输入字节编号
        /// </summary>
        [Description("数字输入字节编号")]
		public UInt32 byte_offset;

        /// <summary>
        /// 数字输入位偏移
        /// </summary>
        [Description("数字输入位偏移")]
		public UInt32 bit_offset;

        /// <summary>
        /// 触发模式
        /// </summary>
        [Description("触发模式")]
		public YKM_TrigMode trig_mode;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res0;

        /// <summary>
        /// 捕获对象
        /// </summary>
        [Description("捕获对象")]
		public YKM_OscItem item;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public UInt32 res11, res12, res13, res14, res15, res16;

        /// <summary>
        /// 保留
        /// </summary>
        [Description("保留")]
		public double res21, res22, res23, res24, res25, res26;
	} 

		#endregion

	public class ProCon
    {
		#region 系统
		/// <summary>
		/// 获取当前库版本
		/// </summary>
		/// <param name="version">当前版本号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetVersion(out Int32 version);

		/// <summary>
		/// 内部调试用
		/// </summary>
		/// <param name="magic">调试标记</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetMagic(UInt32 magic);

		/// <summary>
		/// 打开和实时服务(ProR)之间的通讯通道
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_LoadLib();

		/// <summary>
		/// 释放系统资源，程序退出时调用
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_UnloadLib();

		/// <summary>
		/// 设置应用程序心跳超时时间
		/// 可用于上位机异常关闭时自动停止轴运动及输出
		/// </summary>
		/// <param name="tim">毫秒单位</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetAppTimeout(UInt32 tim);

		/// <summary>
		/// 操作日志设置
		/// </summary>
		/// <param name="level">0=不记录 1=记录写操作(不包括数字输出) 2=记录写操作(包括数字输出) 3=记录错误操作</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetLogLevel(UInt32 level);

		/// <summary>
		/// 获取操作日志等级
		/// </summary>
		/// <param name="level">0=不记录 1=记录写操作(不包括数字输出) 2=记录写操作(包括数字输出) 3=记录错误操作</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetLogLevel(out UInt32 level);

		/// <summary>
		/// 设置日志文件名称，包括路径
		/// Windows下有效
		/// notime下的日志存放在应用程序当前目录，文件名称ykcat2_notime.txt
		/// </summary>
		/// <param name="filename">文件路径及名称</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetLogFile(Byte[] filename);

		/// <summary>
		/// 获取系统配置信息
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSysConfig(out YKM_SysConfig config);

		/// <summary>
		/// 获取当前报警信息
		/// </summary>
		/// <param name="buff">缓冲区，不小于2048字节</param>
		/// <param name="buffSize">缓冲区尺寸</param>
		/// <param name="num">报警数量</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSysWarn(Byte[] buff, UInt32 buffSize, out UInt32 num);

		/// <summary>
		/// 获取系统日志
		/// </summary>
		/// <param name="buff">缓冲区，不小于2048字节</param>
		/// <param name="buffSize">缓冲区尺寸</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSysLog(Byte[] buff, UInt32 buffSize);

		/// <summary>
		/// 清除缓存中的日志
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearSysLog();

		/// <summary>
		/// 设置配置文件加载标记
		/// 启用后，在热复位之前先从本地配置文件加载数据，加载完成后清除本标记
		/// </summary>
		/// <param name="enable">0=禁用 1=启用</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetLoadFlag(UInt32 enable);

		/// <summary>
		/// 设置配置文件加载标记
		/// 启用后，在热复位之前先从本地配置文件加载数据，加载完成后清除本标记
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="enable">0=禁用 1=启用</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetLoadFlagEx(YKM_NODE master, UInt32 enable);

		/// <summary>
		/// 读取配置文件加载标记
		/// </summary>
		/// <param name="enable">返回值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetLoadFlag(out UInt32 enable);

		/// <summary>
		/// 读取配置文件加载标记
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="enable">返回值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetLoadFlagEx(YKM_NODE master, out UInt32 enable);

		/// <summary>
		/// 设置runtime运行状态
		/// </summary>
		/// <param name="run_stop">0=停止(轴会停止，输出会关闭) 1=运行</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetRuntimeStatus(UInt32 run_stop);

		/// <summary>
		/// 设置runtime运行状态
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="run_stop">0=停止(轴会停止，输出会关闭) 1=运行</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetRuntimeStatusEx(YKM_NODE master, UInt32 run_stop);

		/// <summary>
		/// 获取runtime运行状态
		/// </summary>
		/// <param name="status">0=停止 1=运行 2=过渡状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetRuntimeStatus(out UInt32 status);

		/// <summary>
		/// 获取runtime运行状态
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="status">0=停止 1=运行 2=过渡状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetRuntimeStatusEx(YKM_NODE master, out UInt32 status);

		/// <summary>
		/// 冷复位，此动作会重启实时系统和Runtime
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ColdReset();

		/// <summary>
		/// 热复位节点A。复位runtime，轴运动停止，关输出。
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WarmReset();

		/// <summary>
		/// 热复位。复位runtime，轴运动停止，关输出。复位A节点时,默认复位其他节点
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WarmResetEx(YKM_NODE master);

		/// <summary>
		/// 设置全局配置，未实现
		/// </summary>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSysProfile(YKM_GlobalProfile config);

		/// <summary>
		/// 获取全局配置，未实现
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSysProfile(out YKM_GlobalProfile config);

		/// <summary>
		/// 设置软急停信号有效
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetEmgStopSoft();

		/// <summary>
		/// 清除软急停信号有效
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearEmgStopSoft();

		/// <summary>
		/// 获取全局信号状态
		/// </summary>
		/// <param name="status"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetGlobalStatus(out YKM_GlobalStatus status);

		#endregion

		#region 总线
		/// <summary>
		/// 热复位,复位所有节点。旧功能，用YKM_WarmReset替代
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ResetBus();

		/// <summary>
		/// 热复位;复位A节点时,默认复位其他节点。旧功能，用YKM_WarmResetEx替代
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ResetBusEx(YKM_NODE master);

		/// <summary>
		/// 断开总线连接，断开后再次调用复位命令可恢复总线运行
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_DisconnectBus(YKM_NODE master);

		/// <summary>
		/// 获得A节点总线信息
		/// </summary>
		/// <param name="info"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetBusInfo(out YKM_BusInfo info);

		/// <summary>
		/// 获得总线信息
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="info"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetBusInfoEx(YKM_NODE master, out YKM_BusInfo info);

		/// <summary>
		/// 清除总线信息，如负载率，同步偏移
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearBusInfo();

		/// <summary>
		/// 清除总线信息，如负载率，同步偏移
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearBusInfoEx(YKM_NODE master);

		/// <summary>
		/// 清除总线报警
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearBusWarn();

		/// <summary>
		/// 清除总线报警
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearBusWarnEx(YKM_NODE master);

		/// <summary>
		/// 配置总线节点信息
		/// </summary>
		/// <param name="slaveIndex">站点序号，从0开始</param>
		/// <param name="item">配置内容，热复位后生效</param>
		/// <param name="value">配置值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetBusConfig(UInt32 slaveIndex, YKM_EBUS_ITEM item, Int32 value);

		/// <summary>
		/// 配置总线节点信息
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">站点序号，从0开始</param>
		/// <param name="item">配置内容，热复位后生效</param>
		/// <param name="value">配置值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetBusConfigEx(YKM_NODE master, UInt32 slaveIndex, YKM_EBUS_ITEM item, Int32 value);

		/// <summary>
		/// 获取总线节点信息
		/// </summary>
		/// <param name="slaveIndex">站点序号，从0开始</param>
		/// <param name="item">配置内容</param>
		/// <param name="value">返回的配置值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetBusConfig(UInt32 slaveIndex, YKM_EBUS_ITEM item, out Int32 value);

		/// <summary>
		/// 获取总线节点信息
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">站点序号，从0开始</param>
		/// <param name="item">配置内容</param>
		/// <param name="value">返回的配置值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetBusConfigEx(YKM_NODE master, UInt32 slaveIndex, YKM_EBUS_ITEM item, out Int32 value);

		/// <summary>
		/// 获得总线名称，名称在ProEn中设置
		/// </summary>
		/// <param name="slaveIndex">站点序号，从0开始</param>
		/// <param name="name">返回名称，至少分配64字节</param>
		/// <param name="buffSize">name缓冲区尺寸</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetBusAlias(UInt32 slaveIndex, Byte[] name, UInt32 buffSize = 64);

		/// <summary>
		/// 获得总线名称，名称在ProEn中设置
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">站点序号，从0开始</param>
		/// <param name="name">返回名称，至少分配64字节</param>
		/// <param name="buffSize">name缓冲区尺寸</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetBusAliasEx(YKM_NODE master, UInt32 slaveIndex, Byte[] name, UInt32 buffSize = 64);

		/// <summary>
		/// 获得总线各站点状态
		/// </summary>
		/// <param name="slaveIndex">站点序号，从0开始</param>
		/// <param name="status">状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSlaveStatus(UInt32 slaveIndex, out YKM_SlaveStatus status);

		/// <summary>
		/// 获得总线各站点状态
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">站点序号，从0开始</param>
		/// <param name="status">状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSlaveStatusEx(YKM_NODE master, UInt32 slaveIndex, out YKM_SlaveStatus status);

		#endregion

		#region PDO
		/// <summary>
		/// 写PDO数据
		/// </summary>
		/// <param name="uIndex">站点编号</param>
		/// <param name="gIndex">索引号，在从站配置的过程数据页面查看</param>
		/// <param name="ptr">写入数据</param>
		/// <param name="len">数据长度，16bit单位，取值范围：1，2</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WritePDO(UInt32 uIndex, UInt32 gIndex, UInt16[] ptr, UInt32 len);

		/// <summary>
		/// 写PDO数据
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="uIndex">站点编号</param>
		/// <param name="gIndex">索引号，在从站配置的过程数据页面查看</param>
		/// <param name="ptr">写入数据</param>
		/// <param name="len">数据长度，16bit单位，取值范围：1，2</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WritePDOEx(YKM_NODE master, UInt32 uIndex, UInt32 gIndex, UInt16[] ptr, UInt32 len);

		/// <summary>
		/// 读PDO数据
		/// </summary>
		/// <param name="uIndex">站点编号</param>
		/// <param name="gIndex">索引号，在从站配置的过程数据页面查看</param>
		/// <param name="ptr">返回数据</param>
		/// <param name="len">数据长度，16bit单位，取值范围：1，2</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadPDO(UInt32 uIndex, UInt32 gIndex, UInt16[] ptr, UInt32 len);

		/// <summary>
		/// 读PDO数据
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="uIndex">站点编号</param>
		/// <param name="gIndex">索引号，在从站配置的过程数据页面查看</param>
		/// <param name="ptr">返回数据</param>
		/// <param name="len">数据长度，16bit单位，取值范围：1，2</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadPDOEx(YKM_NODE master, UInt32 uIndex, UInt32 gIndex, UInt16[] ptr, UInt32 len);

		#endregion

		#region SDO
		/// <summary>
		/// 启动SDO写命令
		/// </summary>
		/// <param name="uIndex">站点编号</param>
		/// <param name="mainIndex">对象主索引</param>
		/// <param name="subIndex">对象子索引</param>
		/// <param name="byteNum">字节数量</param>
		/// <param name="val">写入值</param>
		/// <param name="sdoIndex">返回的sdo队列索引</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteSDOCmd(UInt32 uIndex, UInt32 mainIndex, UInt32 subIndex, UInt32 byteNum, UInt32 val, out UInt32 sdoIndex);

		/// <summary>
		/// 启动SDO写命令
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="uIndex">站点编号</param>
		/// <param name="mainIndex">对象主索引</param>
		/// <param name="subIndex">对象子索引</param>
		/// <param name="byteNum">字节数量</param>
		/// <param name="val">写入值</param>
		/// <param name="sdoIndex">返回的sdo队列索引</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteSDOCmdEx(YKM_NODE master, UInt32 uIndex, UInt32 mainIndex, UInt32 subIndex, UInt32 byteNum, UInt32 val, out UInt32 sdoIndex);

		/// <summary>
		/// 启动SDO读命令
		/// </summary>
		/// <param name="uIndex">站点编号</param>
		/// <param name="mainIndex">对象主索引</param>
		/// <param name="subIndex">对象子索引</param>
		/// <param name="byteNum">字节数量</param>
		/// <param name="sdoIndex">返回的sdo队列索引</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadSDOCmd(UInt32 uIndex, UInt32 mainIndex, UInt32 subIndex, UInt32 byteNum, out UInt32 sdoIndex);

		/// <summary>
		/// 启动SDO读命令
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="uIndex">站点编号</param>
		/// <param name="mainIndex">对象主索引</param>
		/// <param name="subIndex">对象子索引</param>
		/// <param name="byteNum">字节数量</param>
		/// <param name="sdoIndex">返回的sdo队列索引</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadSDOCmdEx(YKM_NODE master, UInt32 uIndex, UInt32 mainIndex, UInt32 subIndex, UInt32 byteNum, out UInt32 sdoIndex);

		/// <summary>
		/// 读SDO队列状态
		/// </summary>
		/// <param name="sdoIndex">sdo队列索引</param>
		/// <param name="valid">返回状态 1=有效 0=无效</param>
		/// <param name="val">返回</param>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadSDOStatus(UInt32 sdoIndex, out UInt32 valid, out UInt32 val);

		/// <summary>
		/// 读SDO队列状态
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="sdoIndex">sdo队列索引</param>
		/// <param name="valid">返回状态 1=有效 0=无效</param>
		/// <param name="val">返回</param>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadSDOStatusEx(YKM_NODE master, UInt32 sdoIndex, out UInt32 valid, out UInt32 val);

		/// <summary>
		/// 获得SDO队列空闲数量
		/// </summary>
		/// <param name="num">返回的空闲数量</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSDOIdel(out UInt32 num);

		/// <summary>
		/// 获得SDO队列空闲数量
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="num">返回的空闲数量</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSDOIdelEx(YKM_NODE master, out UInt32 num);

		#endregion

		#region 数字IO
		/// <summary>
		/// 按位读数字输出
		/// </summary>
		/// <param name="byteIndex">字节编号</param>
		/// <param name="bitOffset">位偏移 0~7</param>
		/// <param name="value">返回值： 0=OFF  非0:ON</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadDigitalOutputBit(UInt32 byteIndex, UInt32 bitOffset, out UInt32 value);

		/// <summary>
		/// 按位写数字输出
		/// </summary>
		/// <param name="byteIndex">字节编号</param>
		/// <param name="bitOffset">位偏移 0~7</param>
		/// <param name="value">写入值： 0=关  1：开</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteDigitalOutputBit(UInt32 byteIndex, UInt32 bitOffset, UInt32 value);

		/// <summary>
		/// 按字节读数字输出
		/// </summary>
		/// <param name="byteIndex">字节序号，每组8位</param>
		/// <param name="value">输出值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadDigitalOutputByte(UInt32 byteIndex, out Byte value);

		/// <summary>
		/// 按字节写数字输出
		/// </summary>
		/// <param name="byteIndex">字节序号，每组8位</param>
		/// <param name="value">输出值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteDigitalOutputByte(UInt32 byteIndex, Byte value);

		/// <summary>
		/// 按字节写数字输出(带掩码)
		/// </summary>
		/// <param name="byteIndex">字节序号</param>
		/// <param name="mask">按位定义，对应位为0时无效，为1时输出按value值输出</param>
		/// <param name="value">按位定义，输出值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteDigitalOutputMask(UInt32 byteIndex, Byte mask, Byte value);

		/// <summary>
		/// 按字节写数字输入滤波时间，单位：ms
		/// </summary>
		/// <param name="byteIndex">字节序号</param>
		/// <param name="filter">滤波时间 0~1000ms</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteDigitalInputFilter(UInt32 byteIndex, UInt32 filter);

		/// <summary>
		/// 按字节读数字输入滤波时间，单位：ms
		/// </summary>
		/// <param name="byteIndex">字节序号</param>
		/// <param name="filter">滤波时间 0~1000ms</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadDigitalInputFilter(UInt32 byteIndex, out UInt32 filter);

		/// <summary>
		/// 按位读数字输入
		/// </summary>
		/// <param name="byteIndex">字节编号</param>
		/// <param name="bitOffset">位偏移 0~7</param>
		/// <param name="value">返回值： 0=OFF  非0:ON</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadDigitalInputBit(UInt32 byteIndex, UInt32 bitOffset, out UInt32 value);

		/// <summary>
		/// 按位写数字输入
		/// </summary>
		/// <param name="byteIndex">字节编号</param>
		/// <param name="bitOffset">位偏移 0~7</param>
		/// <param name="value">0=OFF  非0:ON</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteDigitalInputBit(UInt32 byteIndex, UInt32 bitOffset, UInt32 value);

		/// <summary>
		/// 按字节读数字输入
		/// </summary>
		/// <param name="byteIndex">组编号，每组8位</param>
		/// <param name="value">输入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadDigitalInputByte(UInt32 byteIndex, out Byte value);

		/// <summary>
		/// 按字节写数字输入
		/// </summary>
		/// <param name="byteIndex">组编号，每组8位</param>
		/// <param name="value">输入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteDigitalInputByte(UInt32 byteIndex, Byte value);

		/// <summary>
		/// 读数字输入(软件滤波前)的上升沿计数
		/// </summary>
		/// <param name="byteIndex">字节编号</param>
		/// <param name="bitOffset">位偏移 0~7</param>
		/// <param name="value">返回值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadInputEdgeCount1(UInt32 byteIndex, UInt32 bitOffset, out UInt32 value);

		/// <summary>
		/// 写数字输入(软件滤波前)的上升沿计数
		/// </summary>
		/// <param name="byteIndex">字节编号</param>
		/// <param name="bitOffset">位偏移 0~7</param>
		/// <param name="value">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteInputEdgeCount1(UInt32 byteIndex, UInt32 bitOffset, UInt32 value);

		/// <summary>
		/// 读数字输入(软件滤波后)的上升沿计数
		/// </summary>
		/// <param name="byteIndex">字节编号</param>
		/// <param name="bitOffset">位偏移 0~7</param>
		/// <param name="value">返回值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadInputEdgeCount2(UInt32 byteIndex, UInt32 bitOffset, out UInt32 value);

		/// <summary>
		/// 写数字输入(软件滤波后)的上升沿计数
		/// </summary>
		/// <param name="byteIndex">字节编号</param>
		/// <param name="bitOffset">位偏移 0~7</param>
		/// <param name="value">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteInputEdgeCount2(UInt32 byteIndex, UInt32 bitOffset, UInt32 value);

		/// <summary>
		/// 读数字输入的物理位置
		/// </summary>
		/// <param name="byteIndex">字节序号</param>
		/// <param name="phy">物理位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadInputLocation(UInt32 byteIndex, out YKM_DIOPhy phy);

		/// <summary>
		/// 读数字输出的物理位置
		/// </summary>
		/// <param name="byteIndex">字节序号</param>
		/// <param name="phy">物理位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadOutputLocation(UInt32 byteIndex, out YKM_DIOPhy phy);

		#region 位置比较(软件模式)
		/// <summary>
		/// 比较器参数配置
		/// </summary>
		/// <param name="channel">比较器序号(0~7)</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCompareConfigSoft(UInt32 channel, YKM_CompareConfigSoft config);

		/// <summary>
		/// 获取比较器参数配置
		/// </summary>
		/// <param name="channel">比较器序号(0~7)</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCompareConfigSoft(UInt32 channel, out YKM_CompareConfigSoft config);

		/// <summary>
		/// 设置比较值
		/// </summary>
		/// <param name="channel">比较器序号(0~7)</param>
		/// <param name="itemdata">比较配置，内部含有512个缓冲区</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCompareValueSoft(UInt32 channel, YKM_CompareItemDataSoft itemdata);

		/// <summary>
		/// 获取比较器状态
		/// </summary>
		/// <param name="channel">比较器序号(0~7)</param>
		/// <param name="status">返回值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCompareStatusSoft(UInt32 channel, out YKM_CompareStatusSoft status);

		/// <summary>
		/// 比较器开始
		/// </summary>
		/// <param name="channel">比较器序号(0~7)</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartCompareSoft(UInt32 channel);

		/// <summary>
		/// 停止比较器
		/// </summary>
		/// <param name="channel">比较器序号(0~7)</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopCompareSoft(UInt32 channel);

		#endregion

		#region 探针(软件模式)
		/// <summary>
		/// 写入软件探针配置
		/// </summary>
		/// <param name="channel">通道编号 0~7</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetProbeConfigSoft(UInt32 channel, YKM_ProbeConfigSoft config);

		/// <summary>
		/// 读取软件探针配置
		/// </summary>
		/// <param name="channel">通道编号 0~7</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetProbeConfigSoft(UInt32 channel, out YKM_ProbeConfigSoft config);

		/// <summary>
		/// 启动软件探针(未实现)
		/// </summary>
		/// <param name="channel">通道编号 0~7</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartProbeSoft(UInt32 channel);

		/// <summary>
		/// 停止软件探针(未实现)
		/// </summary>
		/// <param name="channel">通道编号 0~7</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopProbeSoft(UInt32 channel);

		/// <summary>
		/// 获取探针状态(未实现)
		/// </summary>
		/// <param name="channel">通道编号 0~7</param>
		/// <param name="status">返回状态 0= 未完成 1=完成</param>
		/// <param name="position">返回位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetProbeStatusSoft(UInt32 channel, out UInt32 status, out double position);

		#endregion

		#endregion

		#region 总线驱动器配置
		/// <summary>
		/// 设置总线驱动器的正限位
		/// </summary>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchPositiveBus(UInt32 slaveIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取总线驱动器的正限位
		/// </summary>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchPositiveBus(UInt32 slaveIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置总线驱动器的正限位
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchPositiveBusEx(YKM_NODE master, UInt32 slaveIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取总线驱动器的正限位
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchPositiveBusEx(YKM_NODE master, UInt32 slaveIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置总线驱动器的负限位
		/// </summary>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchNegativeBus(UInt32 slaveIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取总线驱动器的负限位
		/// </summary>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchNegativeBus(UInt32 slaveIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置总线驱动器的负限位
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchNegativeBusEx(YKM_NODE master, UInt32 slaveIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取总线驱动器的负限位
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchNegativeBusEx(YKM_NODE master, UInt32 slaveIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置总线驱动器的原点
		/// </summary>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchHomeBus(UInt32 slaveIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取总线驱动器的原点
		/// </summary>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchHomeBus(UInt32 slaveIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置总线驱动器的原点
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchHomeBusEx(YKM_NODE master, UInt32 slaveIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取总线驱动器的原点
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchHomeBusEx(YKM_NODE master, UInt32 slaveIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置总线驱动器的探针1
		/// </summary>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetTouchProbeBus(UInt32 slaveIndex, UInt32 channel, YKM_ProbeConfig config);

		/// <summary>
		/// 获取总线驱动器的探针1
		/// </summary>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetTouchProbeBus(UInt32 slaveIndex, UInt32 channel, out YKM_ProbeConfig config);

		/// <summary>
		/// 设置总线驱动器的探针1
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetTouchProbeBusEx(YKM_NODE master, UInt32 slaveIndex, UInt32 channel, YKM_ProbeConfig config);

		/// <summary>
		/// 获取总线驱动器的探针1
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="slaveIndex">驱动器的站点编号</param>
		/// <param name="channel">通道号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetTouchProbeBusEx(YKM_NODE master, UInt32 slaveIndex, UInt32 channel, out YKM_ProbeConfig config);

		#endregion

		#region 轴设置/信息
		/// <summary>
		/// 设置规划方向的当量，初始化完成后先设置当量，再使用和当量有关的函数
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="dist">位移当量，整数格式</param>
		/// <param name="pulse">脉冲当量，整数格式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCommandEquiv(UInt32 axisIndex, UInt32 dist, UInt32 pulse);

		/// <summary>
		/// 获取规划方向的当量，初始化完成后先设置当量，再使用和当量有关的函数
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="dist">位移当量，整数格式</param>
		/// <param name="pulse">脉冲当量，整数格式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCommandEquiv(UInt32 axisIndex, out UInt32 dist, out UInt32 pulse);

		/// <summary>
		/// 设置规划方向的当量，初始化完成后先设置当量，再使用和当量有关的函数
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="dist">位移当量，浮点格式</param>
		/// <param name="pulse">脉冲当量，浮点格式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCommandEquivEx(UInt32 axisIndex, double dist, double pulse);

		/// <summary>
		/// 获取规划方向的当量，初始化完成后先设置当量，再使用和当量有关的函数
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="dist">位移当量，浮点格式</param>
		/// <param name="pulse">脉冲当量，浮点格式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCommandEquivEx(UInt32 axisIndex, out double dist, out double pulse);

		/// <summary>
		/// 设置反馈方向的当量，初始化完成后先设置当量，再使用和当量有关的函数
		/// 对于半闭环系统，设为和YKM_SetCommandEquiv一样
		/// 对于全闭环系统，根据光栅尺换算
		/// 已弃用
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="dist">位移当量，整数格式</param>
		/// <param name="pulse">脉冲当量，整数格式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetFeedbackEquiv(UInt32 axisIndex, UInt32 dist, UInt32 pulse);

		/// <summary>
		/// 获取反馈方向的当量，初始化完成后先设置当量，再使用和当量有关的函数
		/// 对于半闭环系统，设为和YKM_SetCommandEquiv一样
		/// 对于全闭环系统，根据光栅尺换算
		/// 已弃用
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="dist">位移当量，整数格式</param>
		/// <param name="pulse">脉冲当量，整数格式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetFeedbackEquiv(UInt32 axisIndex, out UInt32 dist, out UInt32 pulse);

		/// <summary>
		/// 设置反馈方向的当量，初始化完成后先设置当量，再使用和当量有关的函数
		/// 对于半闭环系统，设为和YKM_SetCommandEquivEx一样
		/// 对于全闭环系统，根据光栅尺换算
		/// 已弃用
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="dist">位移当量,浮点格式</param>
		/// <param name="pulse">脉冲当量,浮点格式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetFeedbackEquivEx(UInt32 axisIndex, double dist, double pulse);

		/// <summary>
		/// 获取反馈方向的当量，初始化完成后先设置当量，再使用和当量有关的函数
		/// 对于半闭环系统，设为和YKM_SetCommandEquivEx一样
		/// 对于全闭环系统，根据光栅尺换算
		/// 已弃用
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="dist">位移当量,浮点格式</param>
		/// <param name="pulse">脉冲当量,浮点格式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetFeedbackEquivEx(UInt32 axisIndex, out double dist, out double pulse);

		/// <summary>
		/// 设置软限位,自动启用
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="limit_p">正方向最大值</param>
		/// <param name="limit_n">负方向最大值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSoftLimit(UInt32 axisIndex, double limit_p, double limit_n);

		/// <summary>
		/// 设置软限位
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">限位配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSoftLimitEx(UInt32 axisIndex, YKM_SoftLimitConfig config);

		/// <summary>
		/// 获取软限位
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="limit_p">正方向最大值</param>
		/// <param name="limit_n">负方向最大值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSoftLimit(UInt32 axisIndex, out double limit_p, out double limit_n);

		/// <summary>
		/// 获取软限位配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSoftLimitEx(UInt32 axisIndex, out YKM_SoftLimitConfig config);

		/// <summary>
		/// 设置停止信号配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">DI选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetStopConfig(UInt32 axisIndex, YKM_StopConfig config);

		/// <summary>
		/// 获取停止信号配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">DI选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetStopConfig(UInt32 axisIndex, out YKM_StopConfig config);

		/// <summary>
		/// 获得规划位置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="position">位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadCommandPosition(UInt32 axisIndex, out double position);

		/// <summary>
		/// 获得实际位置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="position">位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadActualPosition(UInt32 axisIndex, out double position);

		/// <summary>
		/// 获取轴的原始位置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="position">位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadRawPosition(UInt32 axisIndex, out Int32 position);

		/// <summary>
		/// 获得规划速度
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="velocity">速度</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadCommandVelocity(UInt32 axisIndex, out double velocity);

		/// <summary>
		/// 获得实际速度
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="velocity">速度</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadActualVelocity(UInt32 axisIndex, out double velocity);

		/// <summary>
		/// 获得给定转矩，需要在PDO中配置转矩对象字典
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="torque">转矩值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadCommandTorque(UInt32 axisIndex, out double torque);

		/// <summary>
		/// 获得实际转矩，需要在PDO中配置转矩对象字典
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="torque">转矩值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadActualTorque(UInt32 axisIndex, out double torque);

		/// <summary>
		/// 读轴状态
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="info">状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadAxisInfo(UInt32 axisIndex, out YKM_AxisStatus info);

		/// <summary>
		/// 读轴状态,同YKM_ReadAxisInfo
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="info">状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadAxisStatus(UInt32 axisIndex, out YKM_AxisStatus info);

		/// <summary>
		/// 轴公共参数设置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">轴配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetAxisProfile(UInt32 axisIndex, YKM_AxisProfile config);

		/// <summary>
		/// 获得轴公共参数
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">轴配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetAxisProfile(UInt32 axisIndex, out YKM_AxisProfile config);

		/// <summary>
		/// 设置轴到位配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">到位配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetAxisProfileInp(UInt32 axisIndex, YKM_AxisProfileInp config);

		/// <summary>
		/// 获得轴使用列表
		/// </summary>
		/// <param name="axisNum">返回值，轴数量</param>
		/// <param name="axisList">轴序号列表</param>
		/// <param name="buffSize">axisList缓冲区大小</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetAxisList(out UInt32 axisNum, UInt32[] axisList, UInt32 buffSize = 1024);

		/// <summary>
		/// 设置轴的运动模式，总线轴专用
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="mode">模式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetAxisMode(UInt32 axisIndex, YKM_CIA402Mode mode);

		/// <summary>
		/// 获取轴的运动模式，总线轴专用
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="mode">模式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetAxisMode(UInt32 axisIndex, out YKM_CIA402Mode mode);

		/// <summary>
		/// 设置轴报警屏蔽配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="mask">屏蔽配置，按位定义 BIT0=硬限位 BIT1=DI有效停止 BIT2=软限位</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetWarnMask(UInt32 axisIndex, UInt32 mask);

		/// <summary>
		/// 获取轴报警屏蔽配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="mask">屏蔽配置，按位定义 BIT0=硬限位  BIT1=DI有效停止 BIT2=软限位</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetWarnMask(UInt32 axisIndex, out UInt32 mask);

		/// <summary>
		/// 获取轴名称，名称在ProEn中设置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="name">返回名称，至少分配64字节</param>
		/// <param name="buffSize">name缓冲区尺寸</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetAxisAlias(UInt32 axisIndex, Byte[] name, UInt32 buffSize = 64);

		/// <summary>
		/// 清除轴的回原点状态(YKM_AxisStatus.IsHomed)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearAxisHome(UInt32 axisIndex);

		/// <summary>
		/// 设置轴的回原点状态(YKM_AxisStatus.IsHomed)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetAxisHome(UInt32 axisIndex);

		#endregion

		#region 单轴运动
		/// <summary>
		/// 设置当前位置，将当前位置设置为指定值
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="position">指定位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetPosition(UInt32 axisIndex, double position);

		/// <summary>
		/// 清除驱动器报警
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearDrvWarn(UInt32 axisIndex);

		/// <summary>
		/// 轴使能
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_PowerOn(UInt32 axisIndex);

		/// <summary>
		/// 轴去使能
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_PowerOff(UInt32 axisIndex);

		/// <summary>
		/// 复位轴状态，清除报警
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearAxisWarn(UInt32 axisIndex);

		/// <summary>
		/// 轴停止
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="emg">0=缓停 1=急停</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopAxis(UInt32 axisIndex, UInt32 emg);

		/// <summary>
		/// 启动回原点
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartHome(UInt32 axisIndex, YKM_HomeConfig config);

		/// <summary>
		/// 绝对运动
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveAbsolute(UInt32 axisIndex, YKM_MoveAbsoluteConfig config);

		/// <summary>
		/// 相对运动
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveRelative(UInt32 axisIndex, YKM_MoveRelativeConfig config);

		/// <summary>
		/// 速度运动
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveVelocity(UInt32 axisIndex, YKM_MoveVelocityConfig config);

		/// <summary>
		/// 转矩
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveTorque(UInt32 axisIndex, YKM_MoveTorqueConfig config);

		/// <summary>
		/// 写入位置-转矩表配置(未实现)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetPositionTorqueConfig(UInt32 axisIndex, YKM_PositionTorqueConfig config);

		/// <summary>
		/// 获取位置-转矩表配置(未实现)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetPositionTorqueConfig(UInt32 axisIndex, out YKM_PositionTorqueConfig config);

		/// <summary>
		/// 写入位置-转矩表数据(未实现)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="data">每行数据按位置-转矩(0.1%)-最大速度(r/min)排列;行数由YKM_PositionTorqueConfig.count确定</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetPositionTorqueData(UInt32 axisIndex, double[] data);

		/// <summary>
		/// 读取位置-转矩表数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="data">每行数据按位置-转矩(0.1%)-最大速度(r/min)排列;行数由YKM_PositionTorqueConfig.count确定</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetPositionTorqueData(UInt32 axisIndex, double[] data);

		/// <summary>
		/// 启用位置-转矩表(未实现)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_EnablePositionTorque(UInt32 axisIndex);

		/// <summary>
		/// 禁用位置-转矩表(未实现)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_DisablePositionTorque(UInt32 axisIndex);

		/// <summary>
		/// 连续运动:绝对位置模式
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">位置配置</param>
		/// <param name="buffMode">缓冲模式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveContinuesAbsolute(UInt32 axisIndex, YKM_MoveAbsoluteConfig config, YKM_BufferMode buffMode);

		/// <summary>
		/// 连续运动:相对位置模式
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">位置配置</param>
		/// <param name="buffMode">缓冲模式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveContinuesRelative(UInt32 axisIndex, YKM_MoveRelativeConfig config, YKM_BufferMode buffMode);

		/// <summary>
		/// 连续运动:转矩模式
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">转矩配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveContinuesTorque(UInt32 axisIndex, YKM_MoveTorqueConfig config);

		/// <summary>
		/// 连续运动：速度模式
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">位置配置</param>
		/// <param name="buffMode">缓冲模式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveContinuesVelocity(UInt32 axisIndex, YKM_MoveVelocityConfig config, YKM_BufferMode buffMode);

		/// <summary>
		/// 连续运动:数字输出
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="position">输出参考位置，绝对模式</param>
		/// <param name="byteIndex">输出字节编号</param>
		/// <param name="bitOffset">输出位偏移</param>
		/// <param name="onOff">开/关选择</param>
		/// <param name="cmp_type">位置比较源选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveContinuesOutput(UInt32 axisIndex, double position, UInt32 byteIndex, UInt32 bitOffset, UInt32 onOff, YKM_AxisCmpType cmp_type);

		/// <summary>
		/// 连续运动:数字输入
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="byteIndex">输入字节编号</param>
		/// <param name="bitOffset">输入位偏移</param>
		/// <param name="trigMode">输入触发模式</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveContinuesInput(UInt32 axisIndex, UInt32 byteIndex, UInt32 bitOffset, YKM_TrigMode trigMode);

		/// <summary>
		/// 连续运动:延时(us)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="tim_us">延时时间，微妙单位</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveContinuesDelay(UInt32 axisIndex, UInt32 tim_us);

		/// <summary>
		/// 启动连续运动
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveContinuesStart(UInt32 axisIndex);

		#endregion

		#region 单轴缓冲区模式，自定义运动算法
		/// <summary>
		/// 启用运动缓冲区模式
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="depth">缓冲区深度, 范围3~128</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_EnableAxisBuffer(UInt32 axisIndex, UInt32 depth);

		/// <summary>
		/// 停用运动缓冲区模式
		/// </summary>
		/// <param name="axisIndex"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_DisableAxisBuffer(UInt32 axisIndex);

		/// <summary>
		/// 启动运动缓冲区
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartAxisBuffer(UInt32 axisIndex);

		/// <summary>
		/// 同时启动多轴的运动缓冲区
		/// </summary>
		/// <param name="axisNum">轴数量, 最大32轴</param>
		/// <param name="axisList">轴序号列表</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartMultiAxisBuffer(UInt32 axisNum, UInt32[] axisList);

		/// <summary>
		/// 向运动缓冲区写入位置数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="position">位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteAxisBufferData(UInt32 axisIndex, double position);

		/// <summary>
		/// 获取运动缓冲区状态
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="status">返回状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetAxisBufferStatus(UInt32 axisIndex, out YKM_AxisBufferStatus status);

		#endregion

		#region 多轴联动
		/// <summary>
		/// 轴跟随其他单轴
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_FollowAxis1(UInt32 axisIndex, YKM_FollowAxis1Config config);

		/// <summary>
		/// 轴跟随其他多轴
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_FollowAxis2(UInt32 axisIndex, YKM_FollowAxis2Config config);

		/// <summary>
		/// 轴跟随UG数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_FollowUG(UInt32 axisIndex, YKM_FollowUgConfig config);

		/// <summary>
		/// 轴跟随本地编码器
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_FollowEncoderPCI(UInt32 axisIndex, YKM_FollowEncoderConfig config);

		/// <summary>
		/// 轴跟随坐标系
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_FollowGroup(UInt32 axisIndex, YKM_FollowGroupConfig config);

		/// <summary>
		/// 凸轮配置
		/// </summary>
		/// <param name="axisIndex"></param>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCamInConfig(UInt32 axisIndex, YKM_CamInConfig config);

		/// <summary>
		/// 设置凸轮表数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="rowSize">表行数</param>
		/// <param name="data">数据</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteCamTable(UInt32 axisIndex, UInt32 rowSize, YKM_CamTable[] data);

		/// <summary>
		/// 获取凸轮表的一行数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="rowIndex">表行号，从0开始</param>
		/// <param name="data">行数据</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ReadCamTable(UInt32 axisIndex, UInt32 rowIndex, out YKM_CamTable data);

		/// <summary>
		/// 启动凸轮
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartCamIn(UInt32 axisIndex);

		/// <summary>
		/// 凸轮表求解，厂家使用
		/// </summary>
		/// <param name="table"></param>
		/// <param name="num"></param>
		/// <param name="result"></param>
		/// <param name="type"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_CalcCam(YKM_CamTable[] table, UInt32 num, double[] result, YKM_CamCurve type);

		/// <summary>
		/// 获取凸轮表插值，厂家使用
		/// </summary>
		/// <param name="result"></param>
		/// <param name="num"></param>
		/// <param name="key"></param>
		/// <param name="value"></param>
		/// <param name="type"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCam(double[] result, UInt32 num, double key, out double value, YKM_CamCurve type);

		#endregion

		#region 多轴同步运动
		/// <summary>
		/// 直线运动，相对模式
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SyncLinearRelative(YKM_SyncLinearRelativeConfig config);

		/// <summary>
		/// 直线运动，绝对模式
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SyncLinearAbsolute(YKM_SyncLinearAbsoluteConfig config);

		/// <summary>
		/// 圆弧运动，相对模式
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SyncCircularRelativeSync(YKM_SyncCircularRelativeConfig config);

		/// <summary>
		/// 圆弧运动，绝对模式
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SyncCircularAbsoluteSync(YKM_SyncCircularAbsoluteConfig config);

		/// <summary>
		/// 门型运动,
		/// </summary>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SyncGate(YKM_SyncGateConfig config);

		#endregion

		#region 坐标系运动
		/// <summary>
		/// 设置坐标系参数
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetGroupProfile(UInt32 groupIndex, YKM_GroupProfile config);

		/// <summary>
		/// 获取坐标系参数
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetGroupProfile(UInt32 groupIndex, out YKM_GroupProfile config);

		/// <summary>
		/// 坐标系轴绑定，仅支持2或者3轴
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_InitGroup(UInt32 groupIndex, YKM_GroupConfig config);

		/// <summary>
		/// 坐标系轴绑定，2到32轴
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_InitGroupEx(UInt32 groupIndex, YKM_GroupConfigEx config);

		/// <summary>
		/// 获取坐标系绑定配置
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetGroupConfig(UInt32 groupIndex, out YKM_GroupConfigEx config);

		/// <summary>
		/// 将轴从坐标系移出
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_DeInitGroup(UInt32 groupIndex);

		/// <summary>
		/// 写CNC通道配置，在坐标系初始化前调用生效
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC通道配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCncProfile(UInt32 groupIndex, YKM_CncProfile config);

		/// <summary>
		/// 读CNC通道配置
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC通道配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCncProfile(UInt32 groupIndex, out YKM_CncProfile config);

		/// <summary>
		/// 获取坐标系状态
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="status">状态值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetGroupStatus(UInt32 groupIndex, out YKM_GroupStatus status);

		/// <summary>
		/// 清除坐标系报警
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ClearGroupWarn(UInt32 groupIndex);

		/// <summary>
		/// 停止坐标系运动
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopGroup(UInt32 groupIndex);

		/// <summary>
		/// 启动坐标系运动
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartGroup(UInt32 groupIndex);

		/// <summary>
		/// 启动坐标系运动
		/// 已废弃
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="subIndex">同一个产品加工过程中的启动顺序号，从1开始; 为0时序号由系统管理</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartGroupEx(UInt32 groupIndex, UInt32 subIndex);

		/// <summary>
		/// 启动坐标系运动
		/// CNC模式下的文件启动用
		/// 使用坐标系内前4轴
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="fileName">文件名，不含路径</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupStartFile(UInt32 groupIndex, Byte[] fileName);

		/// <summary>
		/// 暂停坐标系运行
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_PauseGroup(UInt32 groupIndex);

		/// <summary>
		/// 坐标系内直线插补，绝对模式
		/// 仅用于坐标系轴数量为2或者3的配置
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveLinearAbsolute(UInt32 groupIndex, YKM_MoveLinearAbsoluteConfig config);

		/// <summary>
		/// 坐标系内直线插补，相对模式
		/// 仅用于坐标系轴数量为2或者3的配置
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveLinearRelative(UInt32 groupIndex, YKM_MoveLinearRelativeConfig config);

		/// <summary>
		/// 坐标系内直线插补，绝对模式
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveLinearAbsoluteEx(UInt32 groupIndex, YKM_MoveLinearAbsoluteConfigEx config);

		/// <summary>
		/// 坐标系内直线插补扩展，相对模式
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveLinearRelativeEx(UInt32 groupIndex, YKM_MoveLinearRelativeConfigEx config);

		/// <summary>
		/// 坐标系内螺旋插补，绝对模式
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveHelixAbsolute(UInt32 groupIndex, YKM_MoveHelixAbsoluteConfig config);

		/// <summary>
		/// 坐标系内螺旋插补，相对模式
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveHelixRelative(UInt32 groupIndex, YKM_MoveHelixRelativeConfig config);

		/// <summary>
		/// 坐标系内圆弧插补，绝对模式
		/// 仅用于坐标系轴数量为2或者3的配置
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveCircularAbsolute(UInt32 groupIndex, YKM_MoveCircularAbsoluteConfig config);

		/// <summary>
		/// 坐标系内圆弧插补扩展，绝对模式
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveCircularAbsoluteEx(UInt32 groupIndex, YKM_MoveCircularAbsoluteConfigEx config);

		/// <summary>
		/// 坐标系内圆弧插补，相对模式
		/// 仅用于坐标系轴数量为2或者3的配置
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveCircularRelative(UInt32 groupIndex, YKM_MoveCircularRelativeConfig config);

		/// <summary>
		/// 坐标系内圆弧插补扩展，相对模式
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveCircularRelativeEx(UInt32 groupIndex, YKM_MoveCircularRelativeConfigEx config);

		/// <summary>
		/// 坐标系内椭圆插补，绝对模式
		/// 未实现
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveEllipseAbsolute(UInt32 groupIndex, YKM_MoveEllipseAbsoluteConfig config);

		/// <summary>
		/// 坐标系内椭圆插补，相对模式
		/// 未实现
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveEllipseRelative(UInt32 groupIndex, YKM_MoveEllipseRelativeConfig config);

		/// <summary>
		/// 坐标系内矩形插补，相对模式
		/// 未实现
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveRectangleAbsolute(UInt32 groupIndex, YKM_MoveRectangleAbsoluteConfig config);

		/// <summary>
		/// 坐标系内矩形插补，相对模式
		/// 未实现
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_MoveRectangleRelative(UInt32 groupIndex, YKM_MoveRectangleRelativeConfig config);

		/// <summary>
		/// 坐标系内数字输出，参考下一段运动行
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">输出配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupDigitalOutput(UInt32 groupIndex, YKM_CrdDoConfig config);

		/// <summary>
		/// 坐标系内PWM输出，参考下一段运动行
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">PWM输出配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupPwmOutput(UInt32 groupIndex, YKM_CrdPwmConfig config);

		/// <summary>
		/// 坐标系内外轴绝对运动，参考下一段运动行
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">运动配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupMoveAbsolute(UInt32 groupIndex, YKM_CrdMoveAbsoluteConfig config);

		/// <summary>
		/// 坐标系内外轴相对运动，参考下一段运动行
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">运动配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupMoveRelative(UInt32 groupIndex, YKM_CrdMoveRelativeConfig config);

		/// <summary>
		/// 坐标系内写入PDO，参考下一段运动行
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">PDO配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupWritePDO(UInt32 groupIndex, YKM_CrdWritePdoConfig config);

		/// <summary>
		/// 坐标系内写入VD变量，参考下一段运动行
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">VD配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupWriteVD(UInt32 groupIndex, YKM_CrdWriteVDConfig config);

		/// <summary>
		/// 坐标系内延时
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">延时配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupDelay(UInt32 groupIndex, YKM_CrdDelayConfig config);

		/// <summary>
		/// 坐标系内等待数字输入
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">数字输入配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupWaitDigitalInput(UInt32 groupIndex, YKM_CrdDigitalInputConfig config);

		/// <summary>
		/// 坐标系内等待外轴完成
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">外轴配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupWaitAxis(UInt32 groupIndex, YKM_CrdWaitAxisConfig config);

		/// <summary>
		/// 坐标系内等待PDO数据
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">PDO配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupWaitPdo(UInt32 groupIndex, YKM_CrdWaitPdoConfig config);

		/// <summary>
		/// 坐标系内等待VD数据
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">VD配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupWaitVD(UInt32 groupIndex, YKM_CrdWaitVDConfig config);

		#endregion

		#region 曲线转换
		/// <summary>
		/// 开启附加XY轴输出
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupAddiXYOn(UInt32 groupIndex, YKM_GroupAddiXYConfig config);

		/// <summary>
		/// 关闭附加XY轴输出
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupAddiXYOff(UInt32 groupIndex);

		/// <summary>
		/// 开启视觉Mark坐标转换
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">转换配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupTransMarkOn(UInt32 groupIndex, YKM_CrdTransMarkConfig config);

		/// <summary>
		/// 关闭视觉坐标转换
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupTransMarkOff(UInt32 groupIndex);

		/// <summary>
		/// 开启XYR固定跟随
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">跟随配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupTransXYROn(UInt32 groupIndex, YKM_CrdTransXYRConfig config);

		/// <summary>
		/// 关闭XYR固定跟随
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupTransXYROff(UInt32 groupIndex);

		#endregion

		#region 曲线控制
		/// <summary>
		/// 开启HSC_B样条平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupBHscOn(UInt32 groupIndex, YKM_CrdBHscConfig config);

		/// <summary>
		/// 关闭HSC_B样条平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupBHscOff(UInt32 groupIndex);

		/// <summary>
		/// 开启HSC_Surface平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupSHscOn(UInt32 groupIndex, YKM_CrdSHscConfig config);

		/// <summary>
		/// 关闭HSC_Surface平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupSHscOff(UInt32 groupIndex);

		/// <summary>
		/// 开启HSC_PCS1平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupPcs1HscOn(UInt32 groupIndex, YKM_CrdPCS1HscConfig config);

		/// <summary>
		/// 关闭HSC_PCS1平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupPcs1HscOff(UInt32 groupIndex);

		/// <summary>
		/// 开启HSC_PCS2平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupPcs2HscOn(UInt32 groupIndex, YKM_CrdPCS2HscConfig config);

		/// <summary>
		/// 关闭HSC_PCS2平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupPcs2HscOff(UInt32 groupIndex);

		/// <summary>
		/// 开启CNC轮廓角偏差平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC轮廓角偏差平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourDevOn(UInt32 groupIndex, YKM_CrdContourDEVConfig config);

		/// <summary>
		/// 关闭CNC轮廓角偏差平滑平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourDevOff(UInt32 groupIndex);

		/// <summary>
		/// 开启CNC轮廓角距离平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC轮廓角距离平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourDistOn(UInt32 groupIndex, YKM_CrdContourDISTConfig config);

		/// <summary>
		/// 关闭CNC轮廓角距离平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourDistOff(UInt32 groupIndex);

		/// <summary>
		/// 开启CNC动态轮廓优化平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC动态轮廓优化平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourDistSoftOn(UInt32 groupIndex, YKM_CrdContourDISTSOFTConfig config);

		/// <summary>
		/// 关闭CNC动态轮廓优化平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourDistSoftOff(UInt32 groupIndex);

		/// <summary>
		/// 开启CNC进给主轴动态轮廓优化平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC进给主轴动态轮廓优化平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourDistMasterOn(UInt32 groupIndex, YKM_CrdContourDISTMASTERConfig config);

		/// <summary>
		/// 关闭CNC进给主轴动态轮廓优化平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourDistMasterOff(UInt32 groupIndex);

		/// <summary>
		/// 开启CNC插入点轮廓线平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC插入点轮廓线平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourPosOn(UInt32 groupIndex, YKM_CrdContourPOSConfig config);

		/// <summary>
		/// 关闭CNC插入点轮廓线平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourPosOff(UInt32 groupIndex);

		/// <summary>
		/// 开启CNC完整轮廓动态优化平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC完整轮廓动态优化平滑配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourPtpOn(UInt32 groupIndex, YKM_CrdContourPTPConfig config);

		/// <summary>
		/// 关闭CNC完整轮廓动态优化平滑
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupContourPtpOff(UInt32 groupIndex);

		/// <summary>
		/// 开启基于控制点的A样条轨迹拟合
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupASplineOn(UInt32 groupIndex, YKM_CrdASplineConfig config);

		/// <summary>
		/// 关闭基于控制点的A样条轨迹拟合
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupASplineOff(UInt32 groupIndex);

		/// <summary>
		/// 开启基于控制点的B样条轨迹拟合
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupBSplineOn(UInt32 groupIndex);

		/// <summary>
		/// 关闭基于控制点的B样条轨迹拟合
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupBSplineOff(UInt32 groupIndex);

		/// <summary>
		/// 开启运动学转换
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">转换配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupKinematicOn(UInt32 groupIndex, YKM_CrdKinematicConfig config);

		/// <summary>
		/// 关闭运动学转换
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupKinematicOff(UInt32 groupIndex);

		/// <summary>
		/// 开启软着陆
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupFixStopOn(UInt32 groupIndex, YKM_CrdFixStopOnConfig config);

		/// <summary>
		/// 关闭软着陆
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupFixStopOff(UInt32 groupIndex, YKM_CrdFixStopOffConfig config);

		/// <summary>
		/// 软着陆交互控制命令
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="command"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupFixStopCommand(UInt32 groupIndex, YKM_CrdFixStopCommand command);

		/// <summary>
		/// 获取软着陆状态
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="status"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupFixStopStatus(UInt32 groupIndex, out YKM_CrdFixStopStatus status);

		/// <summary>
		/// Z抬升开始
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupLiftStart(UInt32 groupIndex, YKM_CrdLiftConfig config);

		/// <summary>
		/// Z抬升结束
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupLiftEnd(UInt32 groupIndex);

		/// <summary>
		/// 设置CNC速度曲线
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="type">速度曲线选择</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupSlopeType(UInt32 groupIndex, YKM_CNC_SlopeType type);

		/// <summary>
		/// 开启前馈
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">前馈参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupFeedForwardOn(UInt32 groupIndex, YKM_CrdFeedForwardConfig config);

		/// <summary>
		/// 关闭软前馈
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupFeedForwardOff(UInt32 groupIndex);

		/// <summary>
		/// 坐标系变换开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">坐标系变换开启参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupSysTransOn(UInt32 groupIndex, YKM_CrdSysTransOnConfig config);

		/// <summary>
		/// 坐标系变换关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">坐标系变换关闭参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupSysTransOff(UInt32 groupIndex, YKM_CrdSysTransOffConfig config);

		/// <summary>
		/// 坐标系偏移开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex"></param>
		/// <param name="config">坐标系偏移开启参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupSysOffsetOn(UInt32 groupIndex, YKM_CrdOffsetOnConfig config);

		/// <summary>
		/// 坐标系偏移关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">坐标系偏移关闭参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupSysOffsetOff(UInt32 groupIndex, YKM_CrdOffsetOffConfig config);

		/// <summary>
		/// 动态坐标系主坐标系开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">主坐标系配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupDynamicMasterOn(UInt32 groupIndex, YKM_CrdDynamicMasterConfig config);

		/// <summary>
		/// 动态坐标系主坐标系关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">主坐标系配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupDynamicMasterOff(UInt32 groupIndex, YKM_CrdDynamicMasterConfig config);

		/// <summary>
		/// 动态坐标系从坐标系开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">从坐标系开启配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupDynamicSlaveOn(UInt32 groupIndex, YKM_CrdDynamicSlaveOnConfig config);

		/// <summary>
		/// 动态坐标系从坐标系关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex"></param>
		/// <param name="config">从坐标系关闭配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupDynamicSlaveOff(UInt32 groupIndex, YKM_CrdDynamicSlaveOffConfig config);

		/// <summary>
		/// 工作空间区域定义开始
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">工作空间定义配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupAreaBegin(UInt32 groupIndex, YKM_CrdAreaConfig config);

		/// <summary>
		/// 工作空间区域定义结束
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupAreaEnd(UInt32 groupIndex);

		/// <summary>
		/// 区域监控开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">监控参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupAreaEnable(UInt32 groupIndex, YKM_CrdAreaEnConfig config);

		/// <summary>
		/// 区域监控关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">监控参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupAreaDisable(UInt32 groupIndex, YKM_CrdAreaEnConfig config);

		/// <summary>
		/// 监控区域清除
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">监控参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupAreaClear(UInt32 groupIndex, YKM_CrdAreaEnConfig config);

		/// <summary>
		/// 振动保护开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">振动保护配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupVibrationGuardOn(UInt32 groupIndex, YKM_VIBGuardConfig config);

		/// <summary>
		/// 振动保护关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupVibrationGuardOff(UInt32 groupIndex);

		/// <summary>
		/// FIR滤波开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">FIR滤波参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupFIRFilterOn(UInt32 groupIndex, YKM_FIRFilterConfig config);

		/// <summary>
		/// FIR滤波关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupFIRFilterOff(UInt32 groupIndex);

		/// <summary>
		/// 速度平滑开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">原时间/平滑后时间(0,100]</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupVelSmoothingOn(UInt32 groupIndex, double config);

		/// <summary>
		/// 速度平滑关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupVelSmoothingOff(UInt32 groupIndex);

		/// <summary>
		/// CNC轴补偿开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC轴补偿开启配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupCompensationOn(UInt32 groupIndex, YKM_AxisCompConfig config);

		/// <summary>
		/// CNC轴补偿关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">CNC轴补偿关闭配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupCompensationOff(UInt32 groupIndex, YKM_AxisCompConfig config);

		/// <summary>
		/// 距离控制开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">距离控制开启配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupDistanceControlOn(UInt32 groupIndex, YKM_DisControlConfig config);

		/// <summary>
		/// 距离控制关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupDistanceControlOff(UInt32 groupIndex);

		/// <summary>
		/// 传送带跟随开启
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">传送带跟随开启配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupThroughfeedOn(UInt32 groupIndex, YKM_ThroughfeedOnConfig config);

		/// <summary>
		/// 传送带跟随关闭
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">传送带跟随关闭配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupThroughfeedOff(UInt32 groupIndex, YKM_ThroughfeedOffConfig config);

		/// <summary>
		/// 获取传送带跟随状态
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="status">传送带跟随状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupThroughfeedStatus(UInt32 groupIndex, out YKM_ThroughfeedStatus status);

		/// <summary>
		/// 停止传送带跟随关闭时的等待
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupStopThroughfeedWait(UInt32 groupIndex);

		/// <summary>
		/// 坐标系传送带跟随启动触发
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">触发参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupThroughfeedTrig(UInt32 groupIndex, YKM_CrdThroughfeedTrigConfig config);

		/// <summary>
		/// CNC等待
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="config">等待配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupCNCWait(UInt32 groupIndex, YKM_CNCWait config);

		/// <summary>
		/// 获取CNC等待状态
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <param name="status">等待状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupCNCWaitStatus(UInt32 groupIndex, out YKM_CNCWaitStatus status);

		/// <summary>
		/// 停止当前CNC等待
		/// 需要CNC授权
		/// </summary>
		/// <param name="groupIndex">坐标系编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GroupStopCNCWait(UInt32 groupIndex);

		#endregion

		#region 探针
		/// <summary>
		/// 启动探针
		/// 总线轴探针参数在总线节点中设置
		/// 脉冲轴探针参数在脉冲节点中设置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartProbe(UInt32 axisIndex);

		/// <summary>
		/// 停止探针
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopProbe(UInt32 axisIndex);

		/// <summary>
		/// 获取探针状态及值
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="status">返回状态 0= 未完成 1=完成</param>
		/// <param name="position">返回的探针位置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetProbeStatus(UInt32 axisIndex, out UInt32 status, out double position);

		#endregion

		#region 本地PCI硬件卡
		/// <summary>
		/// 获取PCI控制数量
		/// </summary>
		/// <param name="num">返回数量</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCardNumPCI(out UInt32 num);

		/// <summary>
		/// 获取PCI控制卡信息
		/// </summary>
		/// <param name="cardIndex">卡编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCardConfigPCI(UInt32 cardIndex, out YKM_CardConfigPCI config);

		/// <summary>
		/// 获取数字输入的沿次数
		/// </summary>
		/// <param name="cardIndex">卡编号</param>
		/// <param name="channel">DI编号，本地序号0~63</param>
		/// <param name="value">计数值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetUpEdgeNumPCI(UInt32 cardIndex, UInt32 channel, out UInt32 value);

		/// <summary>
		/// 设置数字输入的沿次数
		/// </summary>
		/// <param name="cardIndex">卡编号</param>
		/// <param name="channel">DI编号，本地序号0~63</param>
		/// <param name="value">计数值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetUpEdgeNumPCI(UInt32 cardIndex, UInt32 channel, UInt32 value);

		#region 脉冲轴信号配置
		/// <summary>
		/// 获取脉冲轴的IO状态
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="status">IO状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetAxisStatusPCI(UInt32 cardIndex, UInt32 channel, out YKM_AxisStausPCI status);

		/// <summary>
		/// 设置脉冲轴的正限位
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchPositivePCI(UInt32 cardIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取脉冲轴的正限位
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchPositivePCI(UInt32 cardIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置脉冲轴的负限位
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchNegativePCI(UInt32 cardIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取脉冲轴的负限位
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchNegativePCI(UInt32 cardIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置脉冲轴的原点
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchHomePCI(UInt32 cardIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取脉冲轴的原点
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchHomePCI(UInt32 cardIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置脉冲轴的驱动Ready信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchDrvReadyPCI(UInt32 cardIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取脉冲轴的驱动Ready信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchDrvReadyPCI(UInt32 cardIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置脉冲轴的驱动报警信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchDrvWarnPCI(UInt32 cardIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取脉冲轴的驱动报警信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchDrvWarnPCI(UInt32 cardIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置脉冲轴的驱动到位信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchDrvInpPCI(UInt32 cardIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取脉冲轴的驱动到位信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchDrvInpPCI(UInt32 cardIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置脉冲轴的探针
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchProbePCI(UInt32 cardIndex, UInt32 channel, YKM_ProbeConfig config);

		/// <summary>
		/// 获取脉冲轴的探针
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchProbePCI(UInt32 cardIndex, UInt32 channel, out YKM_ProbeConfig config);

		/// <summary>
		/// 设置脉冲轴的驱动使能信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchDrvEnablePCI(UInt32 cardIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取脉冲轴的驱动使能信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchDrvEnablePCI(UInt32 cardIndex, UInt32 channel, out YKM_SwitchConfig config);

		/// <summary>
		/// 设置脉冲轴的驱动复位信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchDrvResetPCI(UInt32 cardIndex, UInt32 channel, YKM_SwitchConfig config);

		/// <summary>
		/// 获取脉冲轴的驱动复位信号
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetSwitchDrvResetPCI(UInt32 cardIndex, UInt32 channel, out YKM_SwitchConfig config);

		#endregion

		#region 编码器配置
		/// <summary>
		/// 参数配置
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">编码器序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetEncoderConfigPCI(UInt32 cardIndex, UInt32 channel, YKM_EncoderConfig config);

		/// <summary>
		/// 获取配置
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">编码器序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetEncoderConfigPCI(UInt32 cardIndex, UInt32 channel, out YKM_EncoderConfig config);

		/// <summary>
		/// 设置编码器的当前值
		/// Xmen:只能设0
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">编码器序号</param>
		/// <param name="value">当前值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetEncoderValuePCI(UInt32 cardIndex, UInt32 channel, Int32 value);

		/// <summary>
		/// 获取编码器的当前值
		/// Xmen:只能设0
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">编码器序号</param>
		/// <param name="value">当前值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetEncoderValuePCI(UInt32 cardIndex, UInt32 channel, out Int32 value);

		/// <summary>
		/// 编码器开始计数
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">编码器序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartEncoderPCI(UInt32 cardIndex, UInt32 channel);

		/// <summary>
		/// 编码器停止计数
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">编码器序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopEncoderPCI(UInt32 cardIndex, UInt32 channel);

		#endregion

		#region 位置比较输出
		/// <summary>
		/// 比较器参数配置
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">比较器序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCompareConfigPCI(UInt32 cardIndex, UInt32 channel, YKM_CompareConfig config);

		/// <summary>
		/// 获取比较器参数配置
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">比较器序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCompareConfigPCI(UInt32 cardIndex, UInt32 channel, out YKM_CompareConfig config);

		/// <summary>
		/// 设置比较值
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">比较器序号</param>
		/// <param name="itemdata">比较配置，内部含有512个缓冲区</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCompareValuePCI(UInt32 cardIndex, UInt32 channel, YKM_CompareItemData itemdata);

		/// <summary>
		/// 获取比较器状态
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">比较器序号</param>
		/// <param name="status">返回值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCompareStatusPCI(UInt32 cardIndex, UInt32 channel, out YKM_CompareStatus status);

		/// <summary>
		/// 比较器开始
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">比较器序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartComparePCI(UInt32 cardIndex, UInt32 channel);

		/// <summary>
		/// 停止比较器
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">比较器序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopComparePCI(UInt32 cardIndex, UInt32 channel);

		#endregion

		#region 位置捕获
		/// <summary>
		/// 锁存器参数配置
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">锁存器序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetCaptureConfigPCI(UInt32 cardIndex, UInt32 channel, YKM_CaptureConfig config);

		/// <summary>
		/// 获取锁存器参数配置
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">锁存器序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCaptureConfigPCI(UInt32 cardIndex, UInt32 channel, out YKM_CaptureConfig config);

		/// <summary>
		/// 获取锁存器的状态
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">锁存器序号</param>
		/// <param name="status">0：无数据 1：有数据</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCaptureStatusPCI(UInt32 cardIndex, UInt32 channel, out UInt32 status);

		/// <summary>
		/// 获取锁存器的当前值
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">锁存器序号</param>
		/// <param name="value">锁存值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetCaptureValuePCI(UInt32 cardIndex, UInt32 channel, out Int32 value);

		/// <summary>
		/// 锁存器开始
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">锁存器序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartCapturePCI(UInt32 cardIndex, UInt32 channel);

		/// <summary>
		/// 停止锁存器
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">锁存器序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopCapturePCI(UInt32 cardIndex, UInt32 channel);

		#endregion

		#region PWM控制
		/// <summary>
		/// 启动PWM输出
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">通道编号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartPwmPCI(UInt32 cardIndex, UInt32 channel, YKM_PwmConfig config);

		/// <summary>
		/// 停止PWM输出
		/// </summary>
		/// <param name="cardIndex">卡序号</param>
		/// <param name="channel">通道编号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopPwmPCI(UInt32 cardIndex, UInt32 channel);

		#endregion

		#endregion

		#region 机械补偿
		/// <summary>
		/// 设置间隙补偿配置(未实现)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetBacklashConfig(UInt32 axisIndex, YKM_BacklashConfig config);

		/// <summary>
		/// 获取间隙补偿配置(未实现)
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetBacklashConfig(UInt32 axisIndex, out YKM_BacklashConfig config);

		/// <summary>
		/// 启用间隙补偿(未实现)
		/// </summary>
		/// <param name="axisIndex"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_EnableBacklash(UInt32 axisIndex);

		/// <summary>
		/// 禁用间隙补偿(未实现)
		/// </summary>
		/// <param name="axisIndex"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_DisableBacklash(UInt32 axisIndex);

		/// <summary>
		/// 设置螺距补偿配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetPitchError1DConfig(UInt32 axisIndex, YKM_PitchError1DConfig config);

		/// <summary>
		/// 获取螺距补偿配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetPitchError1DConfig(UInt32 axisIndex, out YKM_PitchError1DConfig config);

		/// <summary>
		/// 设置螺距补偿数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="num">数据数量</param>
		/// <param name="data">补偿数据</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetPitchError1DData(UInt32 axisIndex, UInt32 num, double[] data);

		/// <summary>
		/// 获取螺距补偿数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="buffSize">缓冲区大小</param>
		/// <param name="data">补偿数据</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetPitchError1DData(UInt32 axisIndex, UInt32 buffSize, double[] data);

		/// <summary>
		/// 启用螺距补偿
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_EnablePitchError1D(UInt32 axisIndex);

		/// <summary>
		/// 禁用螺距补偿
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_DisablePitchError1D(UInt32 axisIndex);

		/// <summary>
		/// 设置二维补偿配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetPitchError2DConfig(UInt32 axisIndex, YKM_PitchError2DConfig config);

		/// <summary>
		/// 获取二维补偿配置
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="config">配置</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetPitchError2DConfig(UInt32 axisIndex, out YKM_PitchError2DConfig config);

		/// <summary>
		/// 设置二维补偿数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="buffSize">缓冲区大小</param>
		/// <param name="data">数据</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetPitchError2DData(UInt32 axisIndex, UInt32 buffSize, double[] data);

		/// <summary>
		/// 获取二维补偿数据
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="buffSize">缓冲区大小</param>
		/// <param name="data">数据</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetPitchError2DData(UInt32 axisIndex, UInt32 buffSize, double[] data);

		/// <summary>
		/// 启用二维补偿
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_EnablePitchError2D(UInt32 axisIndex);

		/// <summary>
		/// 禁用二维补偿
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_DisablePitchError2D(UInt32 axisIndex);

		/// <summary>
		/// 启用卷积运算
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="pCnv">卷积核 脉冲:时间序列</param>
		/// <param name="length">脉冲:时间组数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_EnableInShape(UInt32 axisIndex, double[] pCnv, UInt32 length);

		/// <summary>
		/// 关闭卷积运算
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_DisableInShape(UInt32 axisIndex);

		#endregion

		#region 元件读写
		/// <summary>
		/// 读元件X
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadX(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件X
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteX(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件Y
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadY(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件Y
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteY(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件M
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadM(UInt32 index, UInt32 num, out UInt16 data);

		/// <summary>
		/// 写元件M
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteM(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件SM
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadSM(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件SM
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteSM(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件S
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadS(UInt32 index, UInt32 num, out UInt16 data);

		/// <summary>
		/// 写元件S
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteS(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件B
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadB(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件B
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteB(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件L
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadL(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件L
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteL(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件F
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadF(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件F
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteF(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件D
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件D
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件SD
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadSD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件SD
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteSD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件R
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadR_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件R
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteR_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件VD,
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadVD_CHAR(UInt32 index, UInt32 num, Byte[] data);

		/// <summary>
		/// 写元件VD,
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteVD_CHAR(UInt32 index, UInt32 num, Byte[] data);

		/// <summary>
		/// 读元件VD,
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadVD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件VD,
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteVD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件VD，double类型
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadVD_DOUBLE(UInt32 index, out double data);

		/// <summary>
		/// 写元件VD，double类型
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteVD_DOUBLE(UInt32 index, double data);

		/// <summary>
		/// 读元件RD
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadRD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件RD
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteRD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件MD
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">读入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadMD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 写元件MD
		/// </summary>
		/// <param name="index">元件编号</param>
		/// <param name="num">数量</param>
		/// <param name="data">写入值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteMD_UINT16(UInt32 index, UInt32 num, UInt16[] data);

		/// <summary>
		/// 读元件UG
		/// </summary>
		/// <param name="uIndex">编号</param>
		/// <param name="gIndex">G编号</param>
		/// <param name="data">读入值</param>
		/// <param name="len">数量</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemReadUG(UInt32 uIndex, UInt32 gIndex, UInt16[] data, UInt32 len);

		/// <summary>
		/// 写元件UG
		/// </summary>
		/// <param name="uIndex">U编号</param>
		/// <param name="gIndex">G编号</param>
		/// <param name="data">写入值</param>
		/// <param name="len">数量</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_ElemWriteUG(UInt32 uIndex, UInt32 gIndex, UInt16[] data, UInt32 len);

		#endregion

		#region 数据转换
		/// <summary>
		/// 浮点转16位整数
		/// </summary>
		/// <param name="fv">浮点数</param>
		/// <param name="word">16位整数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_FloatToWord(float fv, UInt16[] word);

		/// <summary>
		/// 16位整数转浮点
		/// </summary>
		/// <param name="word">16位整数</param>
		/// <param name="fv">浮点数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WordToFloat(UInt16[] word, out float fv);

		/// <summary>
		/// 16位整数32位整数
		/// </summary>
		/// <param name="word">浮点数</param>
		/// <param name="iv">32位整数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WordToInt(UInt16[] word, out Int32 iv);

		/// <summary>
		/// 32位整数转16位整数
		/// </summary>
		/// <param name="iv">32位整数</param>
		/// <param name="word">浮点数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_IntToWord(Int32 iv, UInt16[] word);

		/// <summary>
		/// Mark标定
		/// </summary>
		/// <param name="ptRef">图纸坐标 x1,y1 x2,y2</param>
		/// <param name="ptReal">机械坐标 x1,y1 x2,y2</param>
		/// <param name="config">标定结果</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_CaliMark(double[] ptRef, double[] ptReal, out YKM_CrdTransMarkConfig config);

		/// <summary>
		/// 图纸坐标向机械坐标转换
		/// </summary>
		/// <param name="config">转换配置</param>
		/// <param name="point">图纸坐标 x=point[0] y=point[1]</param>
		/// <param name="result">机械坐标 x=result[0] y=result[1]</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_TransMarkA(YKM_CrdTransMarkConfig config, double[] point, double[] result);

		/// <summary>
		/// 机械坐标向图纸坐标转换
		/// </summary>
		/// <param name="config">转换配置</param>
		/// <param name="point">机械坐标 x=point[0] y=point[1]</param>
		/// <param name="result">图纸坐标 x=result[0] y=result[1]</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_TransMarkB(YKM_CrdTransMarkConfig config, double[] point, double[] result);

		#endregion

		#region 调试用
		/// <summary>
		/// 设置虚拟轴限位和原点信号值
		/// </summary>
		/// <param name="axisIndex">轴序号</param>
		/// <param name="type">0：负硬限 1：正硬限  2：原点</param>
		/// <param name="val">0：off 1：on</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetSwitchValue(UInt32 axisIndex, UInt32 type, UInt32 val);

		/// <summary>
		/// 设置示波器配置
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetOscConfig(YKM_OscConfig config);

		/// <summary>
		/// 获取示波器配置
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetOscConfig(out YKM_OscConfig config);

		/// <summary>
		/// 读示波器状态
		/// </summary>
		/// <param name="status">返回的状态</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetOscStatus(out YKM_OscStatus status);

		/// <summary>
		/// 读示波器采集数据
		/// </summary>
		/// <param name="buffer">缓冲区地址</param>
		/// <param name="buff_size">缓冲区尺寸</param>
		/// <param name="ret_size">返回的数据个数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetOscData(double[] buffer, UInt32 buff_size, out UInt32 ret_size);

		/// <summary>
		/// 启动示波器采集
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartOsc();

		/// <summary>
		/// 停止示波器采集
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopOsc();

		/// <summary>
		/// 示波器手动触发
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_TrigOsc();

		/// <summary>
		/// 配置轨迹跟踪参数
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_SetTrackConfig(YKM_TrackConfig config);

		/// <summary>
		/// 获取轨迹跟踪参数
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetTrackConfig(out YKM_TrackConfig config);

		/// <summary>
		/// 启动轨迹跟踪
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StartTrack();

		/// <summary>
		/// 停止轨迹跟踪
		/// </summary>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_StopTrack();

		/// <summary>
		/// 读轨迹跟踪数据
		/// </summary>
		/// <param name="buffer">缓冲区地址</param>
		/// <param name="buff_size">缓冲区尺寸</param>
		/// <param name="ret_size">返回的数据组数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetTrackData(double[] buffer, UInt32 buff_size, out UInt32 ret_size);

		/// <summary>
		/// 读调试数据，厂家使用
		/// </summary>
		/// <param name="buffer"></param>
		/// <param name="buff_size"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_GetTickData(Int32[] buffer, UInt32 buff_size);

		/// <summary>
		/// 写轴规划位置，厂家调试用
		/// </summary>
		/// <param name="magic"></param>
		/// <param name="axisIndex"></param>
		/// <param name="position"></param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteCommandPosition(UInt32 magic, UInt32 axisIndex, double position);

		/// <summary>
		/// 写测试值
		/// </summary>
		/// <param name="axisIndex">轴编号</param>
		/// <param name="value">测试值</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_WriteUserValue(UInt32 axisIndex, double value);

		#endregion

		#region Notime
		/// <summary>
		/// 加载控制台类型的.net应用程序到实时系统中运行
		/// </summary>
		/// <param name="exe_name">文件名及路径</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_LoadNotimeApp(Byte[] exe_name);

		/// <summary>
		/// 加载控制台类型的.net应用程序到实时系统中运行
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="exe_name">文件名及路径</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_LoadNotimeAppEx(YKM_NODE master, Byte[] exe_name);

		/// <summary>
		/// 检查Notime程序状态
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="exe_name">文件名，不包含路径</param>
		/// <param name="status">返回状态 0=已启动 1=未启动</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_CheckNotimeApp(YKM_NODE master, Byte[] exe_name, out UInt32 status);

		/// <summary>
		/// 加载控制台类型的.rta应用程序到实时系统中运行
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="rta_name">文件名及路径</param>
		/// <param name="rta_para">程序参数</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_LoadRtaApp(YKM_NODE master, Byte[] rta_name, Byte[] rta_para);

		/// <summary>
		/// 检查RTA程序状态
		/// </summary>
		/// <param name="master">主站选择</param>
		/// <param name="rta_name">文件名，不包含路径</param>
		/// <param name="status">返回状态 0=已启动 1=未启动</param>
		/// <returns></returns>
		[DllImport("YKCat2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern RetCode YKM_CheckRtaApp(YKM_NODE master, Byte[] rta_name, out UInt32 status);

		#endregion


        /// <summary>
        /// 当前报警数据转换
        /// </summary>
        /// <param name="num"></param>
        /// <param name="buff"></param>
        /// <returns></returns>
        public static List<String> TransWarns(UInt32 num, Byte[] buff)
        {
            List<String> result = new List<String>();
            UInt32 count = 0;
            UInt32 offset = 0;

            try
            {
                List<Byte> t = new List<Byte>();
                while ((count < num) && (offset < buff.Length))
                {                    
                    if (0 == buff[offset])
                    {
                        String str = System.Text.Encoding.UTF8.GetString(t.ToArray());
                        result.Add(str.Trim());
                        t.Clear();
                        count++;
                    }
                    else
                    {
                        t.Add(buff[offset]);
                    }

                    offset++;
                }
            }
            catch (Exception)
            {

            }


            return result;
        }

        /// <summary>
        ///系统日志转换
        /// </summary>
        /// <param name="buff"></param>
        /// <returns></returns>
        public static String TransLog(Byte[] buff)
        {
            String str;
            try
            {
                if (0 == buff[0])
                    return "";

                List<Byte> t = new List<Byte>();
                for (int idx = 0; idx < buff.Length; idx++)
                {
                    if (0 == buff[idx])
                        break;
                    t.Add(buff[idx]);                    
                }

                str = System.Text.Encoding.UTF8.GetString(t.ToArray());
                str = str.Trim();
            }
            catch (System.Exception)
            {
                str = "";
            }

            return str;
        }
    }
}
