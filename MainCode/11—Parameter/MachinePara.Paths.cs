using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
namespace AttachMachine
{
    public static partial class Machine
    {
        // 该类为机器固定参数类：路径声明
        // 注意后续凡是不绑定产品参数的参数文件都可以存储到该文件夹上

        // 目录结构(举例)：
        // ApplicationData/                   // 根目录
        // └── MachineParaFolder/          // 二级目录
        //     ├── system.config           // 二级目录中的直接文件
        //     ├── user.prefs              // 二级目录中的直接文件
        //     ├── CalibrateParaFileFolder // 二级目录中的子文件夹（三级）
        //     │   └── system.log          // 三级目录中的文件
        //     └── Templates/               // 二级目录中的子文件夹（三级）
        //         └── report_template.xlsx // 三级目录中的文件

        // 0、根目录
        public static readonly string RootDirectory;
        // 1、二级目录(路径)
        public static readonly string MachineParaFolder;                // 机器参数文件夹路径
        // 2.1、二级目录下的文件夹
        public static readonly string CalibrateParaFileFolder;          // 标定参数文件夹路径
        // 2.2 二级目录下的文件
        public static readonly string InputParaFilePath;                // 输入信号参数文件路径
        public static readonly string LastProductFilePath;              // 上次加载产品文件路径
        public static readonly string AxisSpeedScalePath;               // 轴速度比例系数文件路径
        public static readonly string PixScalePath;                     // 相机像素比例文件路径
        public static readonly string MeasureHighParaPath;              // 测高传感器通讯参数（IP/端口/传感器ID）文件路径
        //===== 2026-12-27 新增：转盘测高数据（8 穴位 × 6 位置高度表）文件路径；测高通讯参数已占用 MeasureHigh.ini，不能混用 =====
        public static readonly string MeasureHighDataPath;              // 转盘测高数据（8 穴位 × 6 位置）文件路径
        public static readonly string NeedleParaPath;                   // 针头清洗 / 针头对针 工艺参数文件路径
        public static readonly string DispenseParaPath;                  // 点胶 工艺参数文件路径
        // 静态构造函数：第一次访问类的时候调用(生成各个文件的路径)
        static Machine()
        {
            // 根目录
            RootDirectory = Application.StartupPath;
            // 二级目录
            MachineParaFolder = Path.Combine(RootDirectory, "MachineParameter");
            // 二级目录下的【文件夹】
            CalibrateParaFileFolder = Path.Combine(MachineParaFolder, "CalibratePara");
            // 二级目录下的【文件】
            InputParaFilePath = Path.Combine(MachineParaFolder, "InputPara.ini");
            LastProductFilePath = Path.Combine(MachineParaFolder, "LastProduct.ini");
            AxisSpeedScalePath = Path.Combine(MachineParaFolder, "MachiePara.ini");
            PixScalePath = Path.Combine(MachineParaFolder, "PixScale.ini");
            //通讯参数属于"机器固定参数"（换产品不该变），所以不放在产品参数目录
            MeasureHighParaPath = Path.Combine(MachineParaFolder, "MeasureHigh.ini");
            //===== 2026-12-27 新增：转盘测高测试数据单独存一个文件，不跟测高通讯参数混在一起 =====
            MeasureHighDataPath = Path.Combine(MachineParaFolder, "MeasureHighData.ini");
            //针头清洗/对针的工艺参数（往复次数、等待时间、扫描步距…）也是机器固定参数
            NeedleParaPath = Path.Combine(MachineParaFolder, "NeedlePara.ini");
            //点胶的工艺参数（默认速度、默认点胶Z、到位偏差、超时…）同样是机器固定参数
            DispenseParaPath = Path.Combine(MachineParaFolder, "DispensePara.ini");
        }


    }
}
