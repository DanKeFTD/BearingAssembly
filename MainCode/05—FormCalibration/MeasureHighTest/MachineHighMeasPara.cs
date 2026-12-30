using System;
using System.IO;
using Tool;

namespace AttachMachine
{
   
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

        //===== 2026-12-28 新增：6 个测量位置（位置1~位置6）的 XYZ 坐标；X/Y/Z 全 0 = 未示教 =====
        /// <summary>测量位置 XYZ 表：PosXyz[位置号-1, 0=X / 1=Y / 2=Z]；固定 6 行 × 3 列，构造时自动全 0</summary>
        public double[,] PosXyz = new double[PosCount, 3];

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

        //===== 2026-12-28 新增：测量位置 XYZ 读写（1 基位置号 1~6，越界返回 0 / false）=====
        /// <summary>按 1 基位置号(1~6)取 X 坐标；越界返回 0</summary>
        public double GetPosX(int posNo) { return GetPosXyz(posNo, 0); }
        /// <summary>按 1 基位置号(1~6)取 Y 坐标；越界返回 0</summary>
        public double GetPosY(int posNo) { return GetPosXyz(posNo, 1); }
        /// <summary>按 1 基位置号(1~6)取 Z 坐标；越界返回 0</summary>
        public double GetPosZ(int posNo) { return GetPosXyz(posNo, 2); }

        private double GetPosXyz(int posNo, int axis)
        {
            if (posNo < 1 || posNo > PosCount) return 0;
            return PosXyz[posNo - 1, axis];
        }

        /// <summary>按 1 基位置号(1~6)写 X/Y/Z 坐标；越界返回 false</summary>
        public bool SetPosXyz(int posNo, double x, double y, double z)
        {
            if (posNo < 1 || posNo > PosCount) return false;
            PosXyz[posNo - 1, 0] = x;
            PosXyz[posNo - 1, 1] = y;
            PosXyz[posNo - 1, 2] = z;
            return true;
        }

        /// <summary>该位置是否已示教（X/Y/Z 全 0 视为未示教）</summary>
        public bool IsPosXyzSet(int posNo)
        {
            if (posNo < 1 || posNo > PosCount) return false;
            return PosXyz[posNo - 1, 0] != 0 || PosXyz[posNo - 1, 1] != 0 || PosXyz[posNo - 1, 2] != 0;
        }

        /// <summary>位置 XYZ 节名：有前缀时 前缀_PosN（如 Left_Pos1），否则 PosN</summary>
        public string GetPosSection(int posNo)
        {
            return (string.IsNullOrEmpty(SectionPrefix) ? "" : SectionPrefix + "_") + "Pos" + posNo;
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

                //===== 2026-12-28 新增：读 6 个测量位置的 XYZ 坐标（节名 Left_Pos1..Left_Pos6，键 X/Y/Z；缺的键读成 0）=====
                for (int p = 1; p <= PosCount; p++)
                {
                    string posSec = GetPosSection(p);
                    PosXyz[p - 1, 0] = IniOperate.Read_double(posSec, "X", strPath);
                    PosXyz[p - 1, 1] = IniOperate.Read_double(posSec, "Y", strPath);
                    PosXyz[p - 1, 2] = IniOperate.Read_double(posSec, "Z", strPath);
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

                //===== 2026-12-28 新增：写 6 个测量位置的 XYZ 坐标（节名 Left_Pos1..Left_Pos6，键 X/Y/Z）=====
                for (int p = 1; p <= PosCount; p++)
                {
                    string posSec = GetPosSection(p);
                    ok &= IniOperate.WriteEx(posSec, "X", PosXyz[p - 1, 0].ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(posSec, "Y", PosXyz[p - 1, 1].ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(posSec, "Z", PosXyz[p - 1, 2].ToString("0.0000"), strPath);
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
            //===== 2026-12-28 新增：位置 XYZ 也要深拷贝 =====
            c.PosXyz = (double[,])PosXyz.Clone();
            return c;
        }
    }

    //===== 2026-12-27 修改：旧版数据结构（每穴位只有 1 个高度）已整体替换为上面的 HighTable[8,6]，
    //                       旧代码保留在下面注释里，完整原文件另存于 .workbuddy/tmp/bak_measurehigh_1227/MachineHighMeasPara.cs =====
    ///// <summary>
    ///// 该类是为了测量机台左右工位 8个穴位的同一个位置的8个测高数据
    ///// </summary>
    //public class MachineHighMeasPara
    //{
    //    //===== 2026-12-25 补全：加常量（位置个数 / 每位置穴位个数），保存读写要用 =====
    //    /// <summary>测量位置个数（对应界面 位置1~位置6）</summary>
    //    public const int PosCount = 6;
    //    /// <summary>每个位置测量的穴位个数（穴位号 1~8）</summary>
    //    public const int HoleCount = 8;
    //
    //    public string M_Name { get; set; } = "";
    //    //测高基准初始位置(保存)
    //    public double MeasureBaseX { get; set; } = 0;
    //    public double MeasureBaseY { get; set; } = 0;
    //    public double MeasureBaseZ { get; set; } = 0;
    //
    //    //按照位置拍照：  位置1-----位置6，每个位置的数据：穴位号+ 测量数据 （8个穴位8个数据）
    //    public List<MeasureData> MeasureList = new List<MeasureData>();
    //    public MachineHighMeasPara(string Name)
    //    {
    //        M_Name = Name;
    //        MeasureList.Clear();
    //        //===== 2026-12-25 修改：注释写的是"8个穴位8个数据"、界面初始穴位也是1~8，原来写 6 少了两个穴位，
    //        //                       改成 HoleCount（旧代码保留在下面注释里）=====
    //        //for (int i = 0; i < 6; i++)
    //        for (int i = 0; i < HoleCount; i++)
    //        {
    //            MeasureData TemMeasreData = new MeasureData();
    //            TemMeasreData.HoleIndex = i+1;
    //            TemMeasreData.MeasureHigh = 0;
    //            MeasureList.Add(TemMeasreData);
    //        }
    //
    //    }
    //
    //    //保存  读写
    //    //===== 2026-12-25 新增：ini 保存/读写（照 DisPenseTeachPara / DispenseCalb 的写法，用 IniOperate）=====
    //    //  strPath = ini 文件全路径；节名用 M_Name（为空用 MeasureHigh）
    //    //  [位置1]           MeasureBaseX / MeasureBaseY / MeasureBaseZ / HoleCount
    //    //  [位置1_Hole1]     HoleIndex / MeasureHigh
    //    //  ...
    //    //  [位置1_Hole8]     HoleIndex / MeasureHigh
    //
    //    /// <summary>节名：M_Name 为空时用默认节名，避免写出空节 []</summary>
    //    public string SectionName
    //    {
    //        get { return string.IsNullOrWhiteSpace(M_Name) ? "MeasureHigh" : M_Name.Trim(); }
    //    }
    //
    //    /// <summary>单个穴位数据的节名，如 位置1_Hole1</summary>
    //    public static string HoleSection(string sec, int holeIndex)
    //    {
    //        return sec + "_Hole" + holeIndex;
    //    }
    //
    //    /// <summary>按穴位号取数据，找不到返回 null</summary>
    //    public MeasureData GetHoleData(int holeIndex)
    //    {
    //        for (int i = 0; i < MeasureList.Count; i++)
    //        {
    //            if (MeasureList[i] != null && MeasureList[i].HoleIndex == holeIndex) return MeasureList[i];
    //        }
    //        return null;
    //    }
    //
    //    /// <summary>按穴位号写测量值，穴位不存在返回 false</summary>
    //    public bool SetMeasureHigh(int holeIndex, double value)
    //    {
    //        MeasureData md = GetHoleData(holeIndex);
    //        if (md == null) return false;
    //        md.MeasureHigh = value;
    //        return true;
    //    }
    //
    //    /// <summary>
    //    /// 读测高数据。文件不存在直接返回 false（内存里的数据保持原样）。
    //    /// 按 HoleCount 重建 MeasureList：老文件缺某个穴位时该穴位测量值读成 0，保证 8 个穴位始终齐全。
    //    /// </summary>
    //    public bool ReadFromFile(string strPath)
    //    {
    //        if (string.IsNullOrWhiteSpace(strPath)) return false;
    //
    //        try
    //        {
    //            if (!File.Exists(strPath)) return false;
    //
    //            string sec = SectionName;
    //            MeasureBaseX = IniOperate.Read_double(sec, "MeasureBaseX", strPath);
    //            MeasureBaseY = IniOperate.Read_double(sec, "MeasureBaseY", strPath);
    //            MeasureBaseZ = IniOperate.Read_double(sec, "MeasureBaseZ", strPath);
    //
    //            MeasureList.Clear();
    //            for (int i = 1; i <= HoleCount; i++)
    //            {
    //                MeasureData md = new MeasureData();
    //                string holeSec = HoleSection(sec, i);
    //                //HoleIndex 读不到（老文件没写）时用循环号兜底，不能直接用 Read_int 返回的 0
    //                int nIndex = IniOperate.Read_int(holeSec, "HoleIndex", strPath);
    //                md.HoleIndex = nIndex > 0 ? nIndex : i;
    //                md.MeasureHigh = IniOperate.Read_double(holeSec, "MeasureHigh", strPath);
    //                MeasureList.Add(md);
    //            }
    //            return true;
    //        }
    //        catch
    //        {
    //            return false;
    //        }
    //    }
    //
    //    /// <summary>
    //    /// 写测高数据。用 WriteEx（Write 恒返回空串，保存失败了界面也不知道）；目录不存在先建。
    //    /// </summary>
    //    public bool WriteToFile(string strPath)
    //    {
    //        if (string.IsNullOrWhiteSpace(strPath)) return false;
    //
    //        try
    //        {
    //            string strFolder = Path.GetDirectoryName(strPath);
    //            if (!string.IsNullOrWhiteSpace(strFolder) && !Directory.Exists(strFolder))
    //            {
    //                Directory.CreateDirectory(strFolder);
    //            }
    //
    //            string sec = SectionName;
    //            bool ok = IniOperate.WriteEx(sec, "MeasureBaseX", MeasureBaseX.ToString("0.0000"), strPath);
    //            ok &= IniOperate.WriteEx(sec, "MeasureBaseY", MeasureBaseY.ToString("0.0000"), strPath);
    //            ok &= IniOperate.WriteEx(sec, "MeasureBaseZ", MeasureBaseZ.ToString("0.0000"), strPath);
    //            ok &= IniOperate.WriteEx(sec, "HoleCount", MeasureList.Count.ToString(), strPath);
    //
    //            for (int i = 0; i < MeasureList.Count; i++)
    //            {
    //                MeasureData md = MeasureList[i];
    //                if (md == null) continue;
    //
    //                //节名按穴位号，不按 List 下标，读的时候不依赖顺序
    //                string holeSec = HoleSection(sec, md.HoleIndex);
    //                ok &= IniOperate.WriteEx(holeSec, "HoleIndex", md.HoleIndex.ToString(), strPath);
    //                ok &= IniOperate.WriteEx(holeSec, "MeasureHigh", md.MeasureHigh.ToString("0.0000"), strPath);
    //            }
    //            return ok;
    //        }
    //        catch
    //        {
    //            return false;
    //        }
    //    }
    //
    //    /// <summary>深拷贝一份（界面点"取消"时回滚用，照 DispenseCalb.Clone 的套路）</summary>
    //    public MachineHighMeasPara Clone()
    //    {
    //        MachineHighMeasPara c = new MachineHighMeasPara(M_Name);
    //        c.MeasureBaseX = MeasureBaseX;
    //        c.MeasureBaseY = MeasureBaseY;
    //        c.MeasureBaseZ = MeasureBaseZ;
    //        c.MeasureList.Clear();
    //        for (int i = 0; i < MeasureList.Count; i++)
    //        {
    //            MeasureData md = MeasureList[i];
    //            if (md == null) continue;
    //            MeasureData nd = new MeasureData();
    //            nd.HoleIndex = md.HoleIndex;
    //            nd.MeasureHigh = md.MeasureHigh;
    //            c.MeasureList.Add(nd);
    //        }
    //        return c;
    //    }
    //
    //}
    //
    //public class MeasureData
    //{
    //    public int HoleIndex = 0;
    //    public double MeasureHigh = 0;
    //}
}
