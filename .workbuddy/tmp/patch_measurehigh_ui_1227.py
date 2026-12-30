# -*- coding: utf-8 -*-
"""2026-12-27 转盘测高：
1) MachineHighMeasPara.cs 支持左/右转盘分节存盘（节名前缀 Left/Right）；
2) 文件保持 UTF-8 带 BOM + CRLF。
"""
import io, os, sys

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227"
DIR = os.path.join(ROOT, "MainCode", "05—FormCalibration", "MeasureHighTest")
PARA = os.path.join(DIR, "MachineHighMeasPara.cs")

def read_text(path):
    with io.open(path, "rb") as f:
        b = f.read()
    if b.startswith(b"\xef\xbb\xbf"):
        b = b[3:]
    return b.decode("utf-8").replace("\r\n", "\n")

def write_text(path, text):
    text = text.replace("\r\n", "\n").replace("\n", "\r\n")
    with io.open(path, "wb") as f:
        f.write(b"\xef\xbb\xbf" + text.encode("utf-8"))

src = read_text(PARA)
# 保留旧版数据结构注释尾巴（从 2026-12-27 旧版数据结构 注释开始到文件末尾）
marker = "    //===== 2026-12-27 修改：旧版数据结构（每穴位只有 1 个高度）已整体替换为上面的 HighTable[8,6]，"
idx = src.find(marker)
if idx < 0:
    raise SystemExit("marker not found")
tail = src[idx:]

new_head = u'''using System;
using System.IO;
using Tool;

namespace AttachMachine
{
    /// <summary>
    /// 转盘测高数据：一个转盘 8 个穴位，每个穴位预留 6 个位置的高度。
    ///
    /// 数据结构就是一张固定 8 行 × 6 列的表格，和界面表格一一对应：
    ///              位置1     位置2   ...   位置6
    ///   穴位1   HighTable[0,0] ...      HighTable[0,5]
    ///   穴位2   HighTable[1,0] ...
    ///   ...
    ///   穴位8   HighTable[7,0] ...      HighTable[7,5]
    ///
    /// 存盘（ini，一个穴位一节；某键读不到就是 0，老文件自动补齐）：
    ///   ===== 2026-12-27 修改：左右两个转盘共用一个 MeasureHighData.ini，用节名前缀区分，互不覆盖 =====
    ///   左转盘（M_Name="左转盘"）→ [Left_Base]  + [Left_Hole1]..[Left_Hole8]
    ///   右转盘（M_Name="右转盘"）→ [Right_Base] + [Right_Hole1]..[Right_Hole8]
    ///   M_Name 为空 / 其它名字     → [Base]      + [Hole1]..[Hole8]（旧单转盘格式，保持兼容）
    ///   节名用 ASCII（Left/Right），因为 IniOperate 走的是 Windows ANSI 读写接口，不用中文节名。
    ///   [Left_Base]
    ///   MeasureBaseX=0.0000
    ///   MeasureBaseY=0.0000
    ///   MeasureBaseZ=0.0000
    ///   [Left_Hole1]
    ///   Pos1=0.0000
    ///   Pos2=0.0000
    ///   ...
    ///   Pos6=0.0000
    ///   ...
    ///   [Left_Hole8]
    ///
    /// 用法：
    ///   MachineHighMeasPara para = new MachineHighMeasPara(MachineHighMeasPara.LeftTableName);
    ///   para.ReadFromFile(Machine.MeasureHighDataPath);
    ///   para.SetHigh(穴位号1~8, 位置号1~6, 高度);
    ///   double h = para.GetHigh(穴位号1~8, 位置号1~6);
    ///   para.WriteToFile(Machine.MeasureHighDataPath);
    /// </summary>
    public class MachineHighMeasPara
    {
        //===== 2026-12-27 修改：改为「穴位 × 位置」二维表（原 MeasureList 每穴位只有 1 个高度，6 个位置存不下；旧代码保留在本文件末尾注释里）=====
        /// <summary>每个穴位预留的位置个数（位置1~位置6）</summary>
        public const int PosCount = 6;
        /// <summary>转盘穴位个数（穴位1~穴位8）</summary>
        public const int HoleCount = 8;
        /// <summary>基准位置节名（无转盘前缀时用）</summary>
        public const string BaseSection = "Base";
        //===== 2026-12-27 新增：左/右转盘名（= 界面「转盘选择」下拉项；存盘时映射成 ASCII 节名前缀 Left / Right）=====
        public const string LeftTableName = "左转盘";
        public const string RightTableName = "右转盘";

        public string M_Name { get; set; } = "";
        // 测高基准初始位置（保存）
        public double MeasureBaseX { get; set; } = 0;
        public double MeasureBaseY { get; set; } = 0;
        public double MeasureBaseZ { get; set; } = 0;

        /// <summary>测高表：HighTable[穴位号-1, 位置号-1] = 高度；固定 8 行 × 6 列，构造时自动全 0</summary>
        public double[,] HighTable = new double[HoleCount, PosCount];

        public MachineHighMeasPara(string Name)
        {
            M_Name = Name;
        }

        public MachineHighMeasPara()
        {
        }

        //===== 2026-12-27 新增：按转盘名生成存盘节名前缀 / 节名（左转盘→Left，右转盘→Right，其它名原样；空→无前缀沿用旧格式）=====
        /// <summary>存盘节名前缀：Left（左转盘）/ Right（右转盘）/ 其它名原样 / 空串（旧格式）</summary>
        public string SectionPrefix
        {
            get
            {
                string name = (M_Name ?? "").Trim();
                if (name == LeftTableName) return "Left";
                if (name == RightTableName) return "Right";
                return name;
            }
        }

        /// <summary>基准位置节名：有前缀时 前缀_Base（如 Left_Base），否则 Base</summary>
        public string BaseSectionName
        {
            get { return string.IsNullOrEmpty(SectionPrefix) ? BaseSection : SectionPrefix + "_" + BaseSection; }
        }

        /// <summary>穴位节名：有前缀时 前缀_HoleN（如 Left_Hole1），否则 HoleN</summary>
        public string GetHoleSection(int holeNo)
        {
            return (string.IsNullOrEmpty(SectionPrefix) ? "" : SectionPrefix + "_") + "Hole" + holeNo;
        }

        /// <summary>按 1 基穴位号(1~8)、位置号(1~6)取高度；越界返回 0</summary>
        public double GetHigh(int holeNo, int posNo)
        {
            if (holeNo < 1 || holeNo > HoleCount || posNo < 1 || posNo > PosCount) return 0;
            return HighTable[holeNo - 1, posNo - 1];
        }

        /// <summary>按 1 基穴位号(1~8)、位置号(1~6)写高度；越界返回 false</summary>
        public bool SetHigh(int holeNo, int posNo, double value)
        {
            if (holeNo < 1 || holeNo > HoleCount || posNo < 1 || posNo > PosCount) return false;
            HighTable[holeNo - 1, posNo - 1] = value;
            return true;
        }

        /// <summary>穴位小节名，如 Hole1（旧静态方法，不带转盘前缀；保留以免外部引用报错）</summary>
        public static string HoleSection(int holeNo)
        {
            return "Hole" + holeNo;
        }

        /// <summary>位置键名，如 Pos1</summary>
        public static string PosKey(int posNo)
        {
            return "Pos" + posNo;
        }

        /// <summary>
        /// 读测高数据：基准位置 + 8 个穴位 × 6 个位置（节名带本转盘前缀，两个转盘共用同一个 ini）。
        /// 文件不存在直接返回 false（内存里的数据保持原样）；文件存在时缺的键读成 0。
        /// </summary>
        public bool ReadFromFile(string strPath)
        {
            if (string.IsNullOrWhiteSpace(strPath)) return false;

            try
            {
                if (!File.Exists(strPath)) return false;

                //===== 2026-12-27 修改：基准节名按转盘区分，左右转盘不会互相覆盖（旧：固定 BaseSection；旧行保留在下面注释里）=====
                //MeasureBaseX = IniOperate.Read_double(BaseSection, "MeasureBaseX", strPath);
                //MeasureBaseY = IniOperate.Read_double(BaseSection, "MeasureBaseY", strPath);
                //MeasureBaseZ = IniOperate.Read_double(BaseSection, "MeasureBaseZ", strPath);
                string baseSec = BaseSectionName;
                MeasureBaseX = IniOperate.Read_double(baseSec, "MeasureBaseX", strPath);
                MeasureBaseY = IniOperate.Read_double(baseSec, "MeasureBaseY", strPath);
                MeasureBaseZ = IniOperate.Read_double(baseSec, "MeasureBaseZ", strPath);

                for (int h = 1; h <= HoleCount; h++)
                {
                    //===== 2026-12-27 修改：穴位节名带转盘前缀（旧：HoleSection(h)；旧行保留在下面注释里）=====
                    //string holeSec = HoleSection(h);
                    string holeSec = GetHoleSection(h);
                    for (int p = 1; p <= PosCount; p++)
                    {
                        HighTable[h - 1, p - 1] = IniOperate.Read_double(holeSec, PosKey(p), strPath);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 写测高数据：基准位置 + 8 个穴位 × 6 个位置（节名带本转盘前缀，只写本转盘的节，不动另一个转盘的数据）。
        /// 用 WriteEx（Write 恒返回空串，保存失败了界面也不知道）；目录不存在先建。
        /// </summary>
        public bool WriteToFile(string strPath)
        {
            if (string.IsNullOrWhiteSpace(strPath)) return false;

            try
            {
                string strFolder = Path.GetDirectoryName(strPath);
                if (!string.IsNullOrWhiteSpace(strFolder) && !Directory.Exists(strFolder))
                {
                    Directory.CreateDirectory(strFolder);
                }

                //===== 2026-12-27 修改：基准节名按转盘区分（旧：固定 BaseSection；旧行保留在下面注释里）=====
                //bool ok = IniOperate.WriteEx(BaseSection, "MeasureBaseX", MeasureBaseX.ToString("0.0000"), strPath);
                //ok &= IniOperate.WriteEx(BaseSection, "MeasureBaseY", MeasureBaseY.ToString("0.0000"), strPath);
                //ok &= IniOperate.WriteEx(BaseSection, "MeasureBaseZ", MeasureBaseZ.ToString("0.0000"), strPath);
                string baseSec = BaseSectionName;
                bool ok = IniOperate.WriteEx(baseSec, "MeasureBaseX", MeasureBaseX.ToString("0.0000"), strPath);
                ok &= IniOperate.WriteEx(baseSec, "MeasureBaseY", MeasureBaseY.ToString("0.0000"), strPath);
                ok &= IniOperate.WriteEx(baseSec, "MeasureBaseZ", MeasureBaseZ.ToString("0.0000"), strPath);

                for (int h = 1; h <= HoleCount; h++)
                {
                    //===== 2026-12-27 修改：穴位节名带转盘前缀（旧：HoleSection(h)；旧行保留在下面注释里）=====
                    //string holeSec = HoleSection(h);
                    string holeSec = GetHoleSection(h);
                    for (int p = 1; p <= PosCount; p++)
                    {
                        ok &= IniOperate.WriteEx(holeSec, PosKey(p), HighTable[h - 1, p - 1].ToString("0.0000"), strPath);
                    }
                }
                return ok;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>深拷贝一份（界面点"取消"时回滚用）</summary>
        public MachineHighMeasPara Clone()
        {
            MachineHighMeasPara c = new MachineHighMeasPara(M_Name);
            c.MeasureBaseX = MeasureBaseX;
            c.MeasureBaseY = MeasureBaseY;
            c.MeasureBaseZ = MeasureBaseZ;
            c.HighTable = (double[,])HighTable.Clone();
            return c;
        }
    }

'''

write_text(PARA, new_head + tail)
print("para patched, lines =", len((new_head + tail).split("\n")))
