using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;
using System.IO;
using System.ComponentModel;
using MyControl;

namespace AttachMachine
{


    public class APickPutPara
    {

        /// <summary>吸头数量：上下料各三个吸头，拍照位置按吸头一对一示教</summary>
        public const int NozzleCount = 3;

        /// <summary>下料扫码只用两支吸头（G3吸头、夹爪），盖子吸嘴不扫码</summary>
        public const int UnFeedScanCount = 2;


        public static double PickShellZ { get; set; } = 0;    //外壳取料Z
        public static double PickG2Z { get; set; } = 0;       //G2取料
        public static double PickG3Z { get; set; } = 0;       //G3取料

        //===== 2026-12-18 修改：取料R 改成可示教的固定值（下标含义：取料时 R 走到这个角度），默认 0 与旧行为一致 =====
        public static double PickShellR { get; set; } = 0;    //外壳取料R（电爪旋转）
        public static double PickG2R { get; set; } = 0;       //G2取料R
        public static double PickG3R { get; set; } = 0;       //G3取料R

        //上料三个吸头的下相机拍照位置
        public static double []FeedDownPhotoZ { get; set; } = new double[NozzleCount];
        public static double []FeedDownPhotoR { get; set; } = new double[NozzleCount];


        //下料三个吸头的下相机拍照位置
        //下标 0~2 = 1号G3吸头 / 2号夹爪 / 3号盖子吸嘴
        //===== 2026-12-18 修改：下料侧参数整组挪到 BPickPutPara（[BPickPutPara] 段），A 侧不再保存 =====


        //上料扫码位置：三个吸头各一组
        //下标 0~2 = 1号夹爪 / 2号G2吸头 / 3号G3吸头
        public static double [] FeedScanX { get; set; } = new double[NozzleCount];
        public static double [] FeedScanY { get; set; } = new double[NozzleCount];
        public static double [] FeedScanZ { get; set; } = new double[NozzleCount];




        /// <summary>ini 分区名（与 BPickPutPara 分开，避免键名撞车）</summary>
        public const string SectionName = "APickPutPara";

        /// <summary>
        /// 数组参数被外部置空或长度不对时补齐，保证 UI / 流程按下标取值不越界。
        /// 读、写、恢复默认、界面显示前都先调一次。
        /// </summary>
        public static void EnsureArrays()
        {
            //      本类只管自己还在用的数组（旧行保留在下面注释里）=====
            if (FeedDownPhotoZ == null || FeedDownPhotoZ.Length != NozzleCount) FeedDownPhotoZ = new double[NozzleCount];
            if (FeedDownPhotoR == null || FeedDownPhotoR.Length != NozzleCount) FeedDownPhotoR = new double[NozzleCount];

            if (FeedScanX == null || FeedScanX.Length != NozzleCount) FeedScanX = new double[NozzleCount];
            if (FeedScanY == null || FeedScanY.Length != NozzleCount) FeedScanY = new double[NozzleCount];
            if (FeedScanZ == null || FeedScanZ.Length != NozzleCount) FeedScanZ = new double[NozzleCount];
        }

        /// <summary>
        /// 写一组拍照位置。键名形如 FeedDownPhotoX[1]，下标从 1 开始，
        /// 与现场"几号吸嘴"的叫法对号，也和项目里 Status设置盘[1] 的写法一致。
        /// </summary>
        private static void WritePhotoArray(string strKeyPrefix, double[] arValue, string strPath)
        {
            for (int i = 0; i < arValue.Length; i++)
            {
                string strKey = strKeyPrefix + "[" + (i + 1).ToString() + "]";
                IniOperate.Write(SectionName, strKey, arValue[i].ToString(), strPath);
            }
        }

        /// <summary>
        /// 读一组拍照位置。键不存在时保留原值（老参数文件没有这几组键时，
        /// 不能把已经示教的值冲成 0）。
        /// </summary>
        private static void ReadPhotoArray(string strKeyPrefix, double[] arValue, string strPath)
        {
            for (int i = 0; i < arValue.Length; i++)
            {
                string strKey = strKeyPrefix + "[" + (i + 1).ToString() + "]";
                string strVal = IniOperate.Read_string(SectionName, strKey, strPath);
                if (string.IsNullOrEmpty(strVal)) continue;

                double dVal;
                if (double.TryParse(strVal, out dVal)) arValue[i] = dVal;
            }
        }

        /// <summary>
        /// 写 ini。与 ReadPara 一一对应：以后加参数两边一起加，
        /// 避免"界面上改了、重启就丢"。
        /// </summary>
        public static bool WritePara(string strPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strPath)) return false;
                EnsureFile(strPath);
                EnsureArrays();

                IniOperate.Write(SectionName, "PickShellZ", PickShellZ.ToString(), strPath);
                IniOperate.Write(SectionName, "PickG2Z", PickG2Z.ToString(), strPath);
                IniOperate.Write(SectionName, "PickG3Z", PickG3Z.ToString(), strPath);

                //===== 2026-12-18 修改：补上取料R 三个固定值（旧代码没有这几行）=====
                IniOperate.Write(SectionName, "PickShellR", PickShellR.ToString(), strPath);
                IniOperate.Write(SectionName, "PickG2R", PickG2R.ToString(), strPath);
                IniOperate.Write(SectionName, "PickG3R", PickG3R.ToString(), strPath);

                // 上料 / 下料 三个吸嘴的下相机拍照位置（各 X/Y/Z 三组）
                //===== 2026-12-18 修改：X/Y 与下料 UnFeed* 不再写本段（旧行保留在下面注释里）=====
                WritePhotoArray("FeedDownPhotoZ", FeedDownPhotoZ, strPath);
                WritePhotoArray("FeedDownPhotoR", FeedDownPhotoR, strPath);


                // 上料 / 下料 扫码位置（上料三支吸头，下料两支）
                WritePhotoArray("FeedScanX", FeedScanX, strPath);
                WritePhotoArray("FeedScanY", FeedScanY, strPath);
                WritePhotoArray("FeedScanZ", FeedScanZ, strPath);

            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("A侧取放料Z参数保存失败", ex);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 读 ini。文件不存在属正常（首次运行），保持默认值并返回 true，不弹告警。
        /// </summary>
        public static bool ReadPara(string strPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strPath) || !File.Exists(strPath)) return true;
                EnsureArrays();

                PickShellZ = IniOperate.Read_double(SectionName, "PickShellZ", strPath);
                PickG2Z = IniOperate.Read_double(SectionName, "PickG2Z", strPath);
                PickG3Z = IniOperate.Read_double(SectionName, "PickG3Z", strPath);

                //===== 2026-12-18 修改：补上取料R 三个固定值的读取 =====
                PickShellR = IniOperate.Read_double(SectionName, "PickShellR", strPath);
                PickG2R = IniOperate.Read_double(SectionName, "PickG2R", strPath);
                PickG3R = IniOperate.Read_double(SectionName, "PickG3R", strPath);

                // 上料 / 下料 三个吸嘴的下相机拍照位置
                ReadPhotoArray("FeedDownPhotoZ", FeedDownPhotoZ, strPath);
                ReadPhotoArray("FeedDownPhotoR", FeedDownPhotoR, strPath);


                // 上料 / 下料 扫码位置
                ReadPhotoArray("FeedScanX", FeedScanX, strPath);
                ReadPhotoArray("FeedScanY", FeedScanY, strPath);
                ReadPhotoArray("FeedScanZ", FeedScanZ, strPath);

            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("A侧取放料Z参数读取失败", ex);
                return false;
            }
            return true;
        }

        /// <summary>恢复出厂默认值（只改内存，不落盘，需再点保存）</summary>
        public static void SetDefault()
        {
            PickShellZ = 0;
            PickG2Z = 0;
            PickG3Z = 0;

            //===== 2026-12-18 修改：取料R 一起恢复默认 0 =====
            PickShellR = 0;
            PickG2R = 0;
            PickG3R = 0;

            EnsureArrays();
            Array.Clear(FeedDownPhotoZ, 0, FeedDownPhotoZ.Length);
            Array.Clear(FeedDownPhotoR, 0, FeedDownPhotoR.Length);

            Array.Clear(FeedScanX, 0, FeedScanX.Length);
            Array.Clear(FeedScanY, 0, FeedScanY.Length);
            Array.Clear(FeedScanZ, 0, FeedScanZ.Length);
        }

        internal static void EnsureFile(string strPath)
        {
            if (File.Exists(strPath)) return;
            string dir = Path.GetDirectoryName(strPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            File.Create(strPath).Dispose();
        }
    }

    public class BPickPutPara
    {

        public static double G3PutZ { get; set; } = 0;        //G3放料Z
        public static double ProPutZ { get; set; } = 0;       //成品放料Z
        public static double PickCapZ { get; set; } = 0;      //盖子取料Z

        //===== 2026-12-18 修改：G3PutR / ProPutR 只保留字段（放料R 运行期直接用该吸头的下拍照R：
        //      UnFeedDownPhotoR[0]=G3吸头 / [1]=夹爪；保存时会把这两个字段同步成同一个值，方便 ini 对照）；
        //      PickCapR 是盖子取料的固定 R 值，运行期真正使用 =====
        public static double G3PutR { get; set; } = 0;        //G3放料R
        public static double ProPutR { get; set; } = 0;       //成品放料R
        public static double PickCapR { get; set; } = 0;      //盖子取料R

        /// <summary>吸头数量：上下料各三个吸头，拍照位置按吸头一对一示教</summary>
        public const int NozzleCount = 3;

        /// <summary>下料扫码只用两支吸头（G3吸头、夹爪），盖子吸嘴不扫码</summary>
        public const int UnFeedScanCount = 2;

        //下料三个吸头的下相机拍照位置
        //下标 0~2 = 1号G3吸头 / 2号夹爪 / 3号盖子吸嘴

        public static double[] UnFeedDownPhotoZ { get; set; } = new double[NozzleCount];
        public static double[] UnFeedDownPhotoR { get; set; } = new double[NozzleCount];

        //下料扫码位置（G3和夹爪）：只有两支吸头扫码，盖子吸嘴不扫
        //下标 0 = G3吸头，1 = 夹爪
        public static double[] UnFeedScanX { get; set; } = new double[UnFeedScanCount];
        public static double[] UnFeedScanY { get; set; } = new double[UnFeedScanCount];
        public static double[] UnFeedScanZ { get; set; } = new double[UnFeedScanCount];





        /// <summary>ini 分区名</summary>
        public const string SectionName = "BPickPutPara";

        //===== 2026-12-18 新增：B 侧数组补齐（原先没有这个方法，UnFeedDownPhotoZ/R、UnFeedScan* 从没被读写过）=====
        /// <summary>数组参数被外部置空或长度不对时补齐，读、写、恢复默认、界面显示前都先调一次</summary>
        public static void EnsureArrays()
        {
            if (UnFeedDownPhotoZ == null || UnFeedDownPhotoZ.Length != NozzleCount) UnFeedDownPhotoZ = new double[NozzleCount];
            if (UnFeedDownPhotoR == null || UnFeedDownPhotoR.Length != NozzleCount) UnFeedDownPhotoR = new double[NozzleCount];
            if (UnFeedScanX == null || UnFeedScanX.Length != UnFeedScanCount) UnFeedScanX = new double[UnFeedScanCount];
            if (UnFeedScanY == null || UnFeedScanY.Length != UnFeedScanCount) UnFeedScanY = new double[UnFeedScanCount];
            if (UnFeedScanZ == null || UnFeedScanZ.Length != UnFeedScanCount) UnFeedScanZ = new double[UnFeedScanCount];
        }

        //===== 2026-12-18 新增：A 侧那两个私有读写小工具是 A 类私有的，这里照抄一份写 [BPickPutPara] 段 =====
        /// <summary>写一组数组参数，键名形如 UnFeedDownPhotoZ[1]，下标从 1 开始</summary>
        private static void WritePhotoArray(string strKeyPrefix, double[] arValue, string strPath)
        {
            for (int i = 0; i < arValue.Length; i++)
            {
                string strKey = strKeyPrefix + "[" + (i + 1).ToString() + "]";
                IniOperate.Write(SectionName, strKey, arValue[i].ToString(), strPath);
            }
        }

        /// <summary>读一组数组参数，键不存在时保留原值</summary>
        private static void ReadPhotoArray(string strKeyPrefix, double[] arValue, string strPath)
        {
            for (int i = 0; i < arValue.Length; i++)
            {
                string strKey = strKeyPrefix + "[" + (i + 1).ToString() + "]";
                string strVal = IniOperate.Read_string(SectionName, strKey, strPath);
                if (string.IsNullOrEmpty(strVal)) continue;

                double dVal;
                if (double.TryParse(strVal, out dVal)) arValue[i] = dVal;
            }
        }

        /// <summary>写 ini（与 ReadPara 一一对应）</summary>
        public static bool WritePara(string strPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strPath)) return false;
                APickPutPara.EnsureFile(strPath);
                EnsureArrays();

                IniOperate.Write(SectionName, "G3PutZ", G3PutZ.ToString(), strPath);
                IniOperate.Write(SectionName, "ProPutZ", ProPutZ.ToString(), strPath);
                IniOperate.Write(SectionName, "PickCapZ", PickCapZ.ToString(), strPath);

                //===== 2026-12-18 修改：补上 R 与下料拍照位 / 下料扫码位（旧代码只写了三个 Z）=====
                IniOperate.Write(SectionName, "G3PutR", G3PutR.ToString(), strPath);
                IniOperate.Write(SectionName, "ProPutR", ProPutR.ToString(), strPath);
                IniOperate.Write(SectionName, "PickCapR", PickCapR.ToString(), strPath);

                WritePhotoArray("UnFeedDownPhotoZ", UnFeedDownPhotoZ, strPath);
                WritePhotoArray("UnFeedDownPhotoR", UnFeedDownPhotoR, strPath);

                WritePhotoArray("UnFeedScanX", UnFeedScanX, strPath);
                WritePhotoArray("UnFeedScanY", UnFeedScanY, strPath);
                WritePhotoArray("UnFeedScanZ", UnFeedScanZ, strPath);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("B侧取放料Z参数保存失败", ex);
                return false;
            }
            return true;
        }

        /// <summary>读 ini（文件不存在保持默认值）</summary>
        public static bool ReadPara(string strPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strPath) || !File.Exists(strPath)) return true;
                EnsureArrays();

                G3PutZ = IniOperate.Read_double(SectionName, "G3PutZ", strPath);
                ProPutZ = IniOperate.Read_double(SectionName, "ProPutZ", strPath);
                PickCapZ = IniOperate.Read_double(SectionName, "PickCapZ", strPath);

                //===== 2026-12-18 修改：补上 R 与下料拍照位 / 下料扫码位的读取 =====
                G3PutR = IniOperate.Read_double(SectionName, "G3PutR", strPath);
                ProPutR = IniOperate.Read_double(SectionName, "ProPutR", strPath);
                PickCapR = IniOperate.Read_double(SectionName, "PickCapR", strPath);

                ReadPhotoArray("UnFeedDownPhotoZ", UnFeedDownPhotoZ, strPath);
                ReadPhotoArray("UnFeedDownPhotoR", UnFeedDownPhotoR, strPath);

                ReadPhotoArray("UnFeedScanX", UnFeedScanX, strPath);
                ReadPhotoArray("UnFeedScanY", UnFeedScanY, strPath);
                ReadPhotoArray("UnFeedScanZ", UnFeedScanZ, strPath);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("B侧取放料Z参数读取失败", ex);
                return false;
            }
            return true;
        }

        /// <summary>恢复出厂默认值（只改内存，不落盘，需再点保存）</summary>
        public static void SetDefault()
        {
            G3PutZ = 0;
            ProPutZ = 0;
            PickCapZ = 0;

            //===== 2026-12-18 修改：R 与下料拍照 / 扫码数组一起恢复默认 =====
            G3PutR = 0;
            ProPutR = 0;
            PickCapR = 0;

            EnsureArrays();
            Array.Clear(UnFeedDownPhotoZ, 0, UnFeedDownPhotoZ.Length);
            Array.Clear(UnFeedDownPhotoR, 0, UnFeedDownPhotoR.Length);
            Array.Clear(UnFeedScanX, 0, UnFeedScanX.Length);
            Array.Clear(UnFeedScanY, 0, UnFeedScanY.Length);
            Array.Clear(UnFeedScanZ, 0, UnFeedScanZ.Length);
        }
    }

    /// <summary>
    /// 料盘取放料 Z 参数的落盘位置与整体读写。
    ///
    /// 这几个 Z 是"抓手对准料盘/中转盘的高度"，跟产品、料盘型号一起变，
    /// 所以和四个料仓的参数一样放在产品参数目录（CPath.TrayParaFolderPath）下：
    ///     ProjectPara\&lt;产品名&gt;\PickPutPara.ini
    /// 结构：
    ///   [APickPutPara]  PickShellZ / PickG2Z / PickG3Z / PickShellR / PickG2R / PickG3R
    ///                   FeedDownPhotoZ[1..3]  / FeedDownPhotoR[1..3]   上料下相机拍照位 Z/R（1夹爪 2G2吸头 3G3吸头）
    ///                   FeedScanX[1..3] / FeedScanY[1..3] / FeedScanZ[1..3]                      上料扫码位（1夹爪 2G2吸头 3G3吸头）
    ///   [BPickPutPara]  G3PutZ / ProPutZ / PickCapZ / G3PutR / ProPutR / PickCapR
    ///                   UnFeedDownPhotoZ[1..3] / UnFeedDownPhotoR[1..3]  下料下相机拍照位 Z/R（1G3吸头 2夹爪 3盖子吸嘴）
    ///                   UnFeedScanX[1..2] / UnFeedScanY[1..2] / UnFeedScanZ[1..2]                下料扫码位（1G3吸头 2夹爪）
    /// 说明（2026-12-18）：下相机拍照 X/Y 不在这里，统一取旋转中心页的 RPhototX/Y；
    ///                   旧版写在 [APickPutPara] 里的 UnFeed* 键，Read 时会自动迁到 [BPickPutPara]。
    /// </summary>
    public static class PickPutParaFile
    {
        public const string FileName = "PickPutPara.ini";

        /// <summary>参数文件全路径（目录为空时返回空串，调用方据此提示"产品为空"）</summary>
        public static string GetPath(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder)) return "";
            return Path.Combine(folder, FileName);
        }

        //===== 2026-12-18 新增：旧 ini 自动迁移 =====
        /// <summary>需要从 [APickPutPara] 迁到 [BPickPutPara] 的旧键（数组键带 [1..n]）</summary>
        private static readonly string[][] OldUnFeedKeys = new string[][]
        {
            new string[] { "UnFeedDownPhotoZ", "3" },
            new string[] { "UnFeedDownPhotoR", "3" },
            new string[] { "UnFeedScanX", "2" },
            new string[] { "UnFeedScanY", "2" },
            new string[] { "UnFeedScanZ", "2" },
        };

        /// <summary>
        /// 把旧版存在 [APickPutPara] 的下料 UnFeed* 键迁到 [BPickPutPara]：
        /// 只补 B 段缺失的键，不删 A 段旧键、不覆盖 B 段已有值（重复调用结果一致）。
        /// 旧 X/Y 键（UnFeedDownPhotoX/Y）不再迁移，下相机拍照 X/Y 已统一取旋转中心页。
        /// </summary>
        private static void MigrateOldSection(string strPath)
        {
            try
            {
                foreach (string[] item in OldUnFeedKeys)
                {
                    string strPrefix = item[0];
                    int nCount = int.Parse(item[1]);
                    for (int i = 1; i <= nCount; i++)
                    {
                        string strKey = strPrefix + "[" + i.ToString() + "]";

                        string strOldVal = IniOperate.Read_string(APickPutPara.SectionName, strKey, strPath);
                        if (string.IsNullOrEmpty(strOldVal)) continue;

                        string strNewVal = IniOperate.Read_string(BPickPutPara.SectionName, strKey, strPath);
                        if (!string.IsNullOrEmpty(strNewVal)) continue;

                        IniOperate.Write(BPickPutPara.SectionName, strKey, strOldVal, strPath);
                        Logger.GetInstance().Info($"PickPutPara.ini 迁移旧键：[{APickPutPara.SectionName}]{strKey}={strOldVal} → [{BPickPutPara.SectionName}]");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("PickPutPara.ini 旧下料键迁移失败（忽略，按现有值继续读）", ex);
            }
        }

        /// <summary>A/B 两侧一起读（目录为空视为无参数可读，返回 true）</summary>
        public static bool Read(string folder)
        {
            string strPath = GetPath(folder);
            if (string.IsNullOrEmpty(strPath)) return true;

            //===== 2026-12-18 修改：读之前先把旧版写在 [APickPutPara] 的下料键迁到 [BPickPutPara] =====
            if (File.Exists(strPath)) MigrateOldSection(strPath);

            bool okA = APickPutPara.ReadPara(strPath);
            bool okB = BPickPutPara.ReadPara(strPath);
            return okA && okB;
        }

        /// <summary>A/B 两侧一起写</summary>
        public static bool Write(string folder)
        {
            string strPath = GetPath(folder);
            if (string.IsNullOrEmpty(strPath)) return false;

            bool okA = APickPutPara.WritePara(strPath);
            bool okB = BPickPutPara.WritePara(strPath);
            return okA && okB;
        }
    }



}
