using AttachMachine.HardWare;
using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine.VisionTool
{
    public interface  INpointNeedConfig
    {
         YKAxis AxisX { get; }
         YKAxis AxisY { get; }
         YKAxis AxisZ { get; }
         CameraHK Camera { get; }
        C_NpointPara Npoint { get; }
    }
    public  class ANPointUpConfig : INpointNeedConfig
    {
        public  YKAxis AxisX => MainData.LeftCarryX;
        public  YKAxis AxisY => MainData.LeftCarryY;
        public  YKAxis AxisZ => MainData.LeftCarryZ1;
        public  CameraHK Camera => MainData.ATrayUpCam;
        public C_NpointPara Npoint => MainData.ATrayUpNpoint;
    }

    public sealed class ANPointDwonConfig : INpointNeedConfig
    {
        public  YKAxis AxisX => MainData.LeftCarryX;
        public  YKAxis AxisY => MainData.LeftCarryY;
        public  YKAxis AxisZ => MainData.LeftCarryZ3;
        public  CameraHK Camera => MainData.ATrayDonwnCam;
        public C_NpointPara Npoint => MainData.ATrayDownNpoint;
    }

    public sealed class BNPointUpConfig : INpointNeedConfig
    {
        public  YKAxis AxisX => MainData.RightCarryX;
        public  YKAxis AxisY => MainData.RightCarryY;
        public  YKAxis AxisZ => MainData.RightCarryZ4;
        public  CameraHK Camera => MainData.BTrayUpCam;
        public C_NpointPara Npoint => MainData.BTrayUpNpoint;
    }


    public sealed class BNPointDwonConfig : INpointNeedConfig
    {
        public  YKAxis AxisX => MainData.RightCarryX;
        public  YKAxis AxisY => MainData.RightCarryY;
        public  YKAxis AxisZ => MainData.RightCarryZ1;
        public  CameraHK Camera => MainData.BTrayDownCam;
        public C_NpointPara Npoint => MainData.BTrayDownNpoint;
    }
    // 2. 工位配置提供器接口（封装「索引→配置」的获取逻辑）
    public interface IWorkstationConfigProvider
    {
        INpointNeedConfig GetConfig(int workstationIndex);
    }

    public class NpointConfigProvider : IWorkstationConfigProvider
    {
        // 注册「工位索引→配置类型」的映射（核心：新增工位只需修改此处）
        private readonly Dictionary<int, Type> _configMap = new Dictionary<int, Type>
       {
        {0, typeof(ANPointUpConfig)},
        {1, typeof(ANPointDwonConfig) },
        {2, typeof(BNPointUpConfig)},
        {3, typeof(BNPointDwonConfig)},
       };
        // 根据索引获取配置实例
        public INpointNeedConfig GetConfig(int workstationIndex)
        {
            if (!_configMap.TryGetValue(workstationIndex, out Type configType))
            {
                // 容错：返回空或抛异常，根据业务需求调整
                return null;
            }
            // 创建配置实例（简单版：直接反射创建，进阶版可结合DI容器）
            return (INpointNeedConfig)Activator.CreateInstance(configType);
        }
    }



    public class C_NpointPara
    {
        /// <summary>
        /// N点标定相关参数
        /// </summary>
        public string StationMessage { get; set; } = "";
        public string ReamrkString { get; set; } = "";  //注释
        //机械参数
        public double NpointX { get; set; } = 0;
        public double NpointY { get; set; } = 0;
        public double NpointZ { get; set; } = 0;

        public double NpointDisX { get; set; } = 0;
        public double NpointDisY { get; set; } = 0;




        //相机参数
        public double ExpourseTime { get; set; } = 100;	     //曝光时间
        public double Gain { get; set; } = 0;              //增益
        //模板匹配
        public double m_dAngleStart { get; set; } = -15;  //起始角度为度(deg)
        public double m_dAngleExtent { get; set; } = 30;   //角度范围
        public int m_nContrast { get; set; } = 30;       //对比度
        public int m_nMinContrast { get; set; } = 20;    //最下对比度
        public int m_nMinSize { get; set; } = 50;        //最小长度
        public int m_nNumLevels { get; set; } = 4;       //金字塔层级

        public int m_nFindNum { get; set; } = 1;         //搜寻个数
        public double m_dMiniScore { get; set; } = 0.6;  //最下分数

        public double StandRow { get; set; } = 0;   //基准点X
        public double StandCol { get; set; } = 0;   //基准点Y

        public string m_Name { get; set; } = "";         //模板名字
        //卡尺测量                                                
        public bool m_IsUesMeas { get; set; } = false; //是否启用卡尺测量
        public double m_Height { get; set; } = 10;      //半高,垂直于边界的测量区域的一半长度
        public double m_Width { get; set; } = 5;        //半宽,相切于边界的测量区域的一半长度
        public double m_dThrdVal { get; set; } = 20;    //阈值
        public int m_MeasureNum { get; set; } = 10;     //测量数量
        public string m_MeasureSelect { get; set; } = "first";            //边缘端点的选择('last'、'first') 
        public string m_MeasureTransition { get; set; } = "negative";    //测量方式 negative ：由内到外  positive：由外到内
        public string m_MeasureInterpolation { get; set; } = "nearest_neighbor";       //测量插值类型 ：uniform， nearest_neighbor ，bilinear，bicubic
        public double m_MinScore { get; set; } = 0.7;    //测量分数（默认参数 0.7）
        public bool m_ShowMetrology { get; set; } = false;
        public CirClePara CirPara = new CirClePara();
        public RecPara Rec2Para = new RecPara();

        /// <summary>
        /// 工位信息
        /// </summary>
       
        //N点标定数据
        public List<C_NpointData> NpointData { get; set; } = new List<C_NpointData>();
        //标定结果仿射变换矩阵
        public List<double> ReusltData = new List<double>(6);
  
        public C_NpointPara(string _name,string _ReamrkString)
        {
            StationMessage = _name;
            ReamrkString = _ReamrkString;

            for (int i = 0; i < 9; i++)
            {
                C_NpointData Temp = new C_NpointData();
                NpointData.Add(Temp);
            }
            for (int i = 0; i < 6; i++)
            {
                ReusltData.Add(0);
            }

        }


        //如果类本身的无参构造函数， 就添加了一些元素，序列化，再反序列化，会导致元素增加,所以 又写了一个新的带参构造函数防止这种问题出现
        public C_NpointPara(int t)
        {
            for (int i = 0; i < 9; i++)
            {
                C_NpointData Temp = new C_NpointData();
                NpointData.Add(Temp);
            }
            for (int i = 0; i < 6; i++)
            {
                ReusltData.Add(0);
            }


        }
        public C_NpointPara()
        {

         

        }



    }
    public class CirClePara
    {
        public double m_imagx { get; set; } = 0;
        public double m_imagy { get; set; } = 0;
        public double m_imagR { get; set; } = 0;
    }
    public class RecPara
    {
        public double row { get; set; } = 0;
        public double col { get; set; } = 0;
        public double phi { get; set; } = 0;
        public double len1 { get; set; } = 0;
        public double len2 { get; set; } = 0;

    }
    public class C_NpointData
    {
        public C_NpointData()
            {
            }
        public C_NpointData(int PointNum, double Imagex, double Imagey, double WorldX, double WorldY)
        {
            m_pointNum = PointNum;
            m_imagx = Imagex;
            m_imagy = Imagey;
            m_WorldX = WorldX;
            m_WorldY = WorldY;
        }
        public int m_pointNum { get; set; } = 0;

        public double m_WorldX { get; set; } = 0;
        public double m_WorldY { get; set; } = 0;
        public double m_imagx { get; set; } = 0;
        public double m_imagy { get; set; } = 0;
        public double m_FindWX { get; set; } = 0;
        public double m_FindWY { get; set; } = 0;
        public double m_dx { get; set; } = 0;
        public double m_dy { get; set; } = 0;



    }



}
