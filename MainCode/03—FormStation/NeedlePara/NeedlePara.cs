using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Tool;

namespace AttachMachine
{

    public static class NeedlePara
    {
        #region ================= 工位 → 步骤对象 / 参数对象 =================

        public static NeedleCleanStepObj CleanStep(NeedleCleanStation st)
        {
            switch (st)
            {
                case NeedleCleanStation.A3: return MainProcess.g_A3NeedleCleanStep;
                case NeedleCleanStation.A6: return MainProcess.g_A6NeedleCleanStep;
                case NeedleCleanStation.B6: return MainProcess.g_B6NeedleCleanStep;
            }
            return null;
        }

        public static NeedleCleanPara CleanPara(NeedleCleanStation st)
        {
            switch (st)
            {
                case NeedleCleanStation.A3: return MainProcess.A3NeedleCleanPara;
                case NeedleCleanStation.A6: return MainProcess.A6NeedleCleanPara;
                case NeedleCleanStation.B6: return MainProcess.B6NeedleCleanPara;
            }
            return null;
        }



        /// <summary>工位 → 对针运行状态（扫描缓存 / 本次结果 / 基准值）</summary>
        public static NeedleAlignState AlignState(NeedleAlignStation st)
        {
            switch (st)
            {
                case NeedleAlignStation.A3: return MainProcess.g_A3NeedleAlign;
                case NeedleAlignStation.A6: return MainProcess.g_A6NeedleAlign;
                case NeedleAlignStation.B6: return MainProcess.g_B6NeedleAlign;
            }
            return null;
        }

        /// <summary>工位 → 对针步骤变量（与自动流程的 g_AutoA3GlueStep 同一用法）</summary>
        public static NeedleAlignStep StepOf(NeedleAlignStation st)
        {
            switch (st)
            {
                case NeedleAlignStation.A3: return MainProcess.g_AutoA3NeedleAlignStep;
                case NeedleAlignStation.A6: return MainProcess.g_AutoA6NeedleAlignStep;
                case NeedleAlignStation.B6: return MainProcess.g_AutoB6NeedleAlignStep;
            }
            return NeedleAlignStep.StepWait;
        }

        /// <summary>设置某工位的对针步骤（启动 / 中止 / 复位都走这里，同时复位两个计时器）</summary>
        public static void SetStep(NeedleAlignStation st, NeedleAlignStep step)
        {
            NeedleAlignState s = AlignState(st);
            switch (st)
            {
                case NeedleAlignStation.A3: MainProcess.g_AutoA3NeedleAlignStep = step; break;
                case NeedleAlignStation.A6: MainProcess.g_AutoA6NeedleAlignStep = step; break;
                case NeedleAlignStation.B6: MainProcess.g_AutoB6NeedleAlignStep = step; break;
            }
            if (s != null)
            {
                s.StepTimer.ReSet();
                s.ActionTimer.ReSet();
            }
        }

        /// <summary>该工位是否正在对针（步骤变量不在 StepWait 就是忙）</summary>
        public static bool AlignBusy(NeedleAlignStation st)
        {
            return StepOf(st) != NeedleAlignStep.StepWait;
        }


        public static NeedleAlignPara AlignPara(NeedleAlignStation st)
        {
            switch (st)
            {
                case NeedleAlignStation.A3: return MainProcess.A3NeedleAlignPara;
                case NeedleAlignStation.A6: return MainProcess.A6NeedleAlignPara;
                case NeedleAlignStation.B6: return MainProcess.B6NeedleAlignPara;
            }
            return null;
        }

        /// <summary>工位显示名（用于界面标题 / 日志）</summary>
        public static string StationTitle(int st)
        {
            switch (st)
            {
                case 3: return "A3 左下层涂脂针";
                case 6: return "A6 左上层涂脂针";
                case 16: return "B6 右点胶针";
                default: return "未知工位 " + st;
            }
        }

        #endregion

        #region ================= 位置参数（StationPara.ini，按工位类分别读写） =================

        /// <summary>把某工位的针头位置参数写回 StationPara.ini（3 = A3，6 = A6，16 = B6）</summary>
        public static bool WriteStationPos(int station)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CPath.StationParaFilePath)) return false;

                switch (station)
                {
                    case 3: return AStaionPos.A3Glue.WritePara(CPath.StationParaFilePath);
                    case 6: return AStaionPos.A6Grease.WritePara(CPath.StationParaFilePath);
                    case 16: return BStaionPos.B6Grease.WritePara(CPath.StationParaFilePath);
                }
                return false;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"针头位置参数保存失败(工位{station})", ex);
                return false;
            }
        }

        /// <summary>从 StationPara.ini 重新读取某工位的针头位置参数</summary>
        public static bool ReadStationPos(int station)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CPath.StationParaFilePath)) return false;

                switch (station)
                {
                    case 3: return AStaionPos.A3Glue.ReadPara(CPath.StationParaFilePath);
                    case 6: return AStaionPos.A6Grease.ReadPara(CPath.StationParaFilePath);
                    case 16: return BStaionPos.B6Grease.ReadPara(CPath.StationParaFilePath);
                }
                return false;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"针头位置参数读取失败(工位{station})", ex);
                return false;
            }
        }

        #endregion

        #region ================= 工艺参数：加载 =================

        /// <summary>
        /// 打开项目时由 MotPara.ReadStationPara 统一调用一次：读三个工位的清洗 + 对针工艺参数（含基准值）。
        /// 必须在 AStaionPos / BStaionPos 读完位置参数之后调用（清洗参数对象创建时要取工位示教位置）。
        /// </summary>
        public static bool ReadPara()
        {
            try
            {
                LoadClean(NeedleCleanStation.A3);
                LoadClean(NeedleCleanStation.A6);
                LoadClean(NeedleCleanStation.B6);

                LoadAlign(NeedleAlignStation.A3);
                LoadAlign(NeedleAlignStation.A6);
                LoadAlign(NeedleAlignStation.B6);
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗/对针工艺参数读取异常", ex);
                return false;
            }
        }

        public static void LoadClean(NeedleCleanStation st)
        {
            NeedleCleanPara p = CleanPara(st);
            if (p == null) return;

            string sec = CleanSection(st);
            //===== 2026-11-26 修改：新增现场真实流程用的三个参数（清洗延时 / 信号次数 / 电机速度）
            //      与「气缸开合取反」；旧的 WipeSpanY / SwapAngleR / WipeTimes / DropWaitS 仍然读，
            //      这样旧 ini 不会丢值，将来恢复 Y 往复擦洗也不用重新示教。=====
            p.HoldDelayS = ReadDouble(sec, "HoldDelayS", p.HoldDelayS);
            p.WipeSignalCount = ReadInt(sec, "WipeSignalCount", p.WipeSignalCount);
            p.WipeMotorSpeed = ReadDouble(sec, "WipeMotorSpeed", p.WipeMotorSpeed);
            //===== 2026-11-27 新增：擦洗电机方向（勾选 = 反转）。现场电机接线反了布会越洗越脏，
            //      有这一项就不用改线、也不用把速度填负数。旧 ini 没有这个键 → 默认 false（正向），
            //      与加入这一项之前的行为完全一致。=====
            p.WipeMotorReverse = ReadBool(sec, "WipeMotorReverse", p.WipeMotorReverse);
            p.CylReverse = ReadBool(sec, "CylReverse", p.CylReverse);

            p.WipeSpanY = ReadDouble(sec, "WipeSpanY", p.WipeSpanY);
            p.SwapAngleR = ReadDouble(sec, "SwapAngleR", p.SwapAngleR);
            p.WipeTimes = ReadInt(sec, "WipeTimes", p.WipeTimes);
            p.CylWaitS = ReadDouble(sec, "CylWaitS", p.CylWaitS);
            p.InPosWaitS = ReadDouble(sec, "InPosWaitS", p.InPosWaitS);
            p.DropWaitS = ReadDouble(sec, "DropWaitS", p.DropWaitS);
            p.StepTimeoutS = ReadDouble(sec, "StepTimeoutS", p.StepTimeoutS);
            p.CleanEveryN = ReadInt(sec, "CleanEveryN", p.CleanEveryN);
            p.UseCylSensor = ReadBool(sec, "UseCylSensor", p.UseCylSensor);
            p.CheckPosTaught = ReadBool(sec, "CheckPosTaught", p.CheckPosTaught);

            //===== 2026-12-28 新增：清洗位置 X/Y/Z 改存本参数文件 [Clean_x]（工位类里 CleanNeedleX/Y/Z 已删除）；
            //      首次找不到新键时从旧 StationPara.ini 工位段迁一次值，避免现场升级后示教值丢失 =====
            string oldSec = StationSectionOf(st);
            p.CleanX = ReadPosDouble(sec, "CleanX", oldSec, "CleanNeedleX", p.CleanX);
            p.CleanY = ReadPosDouble(sec, "CleanY", oldSec, "CleanNeedleY", p.CleanY);
            p.CleanZ = ReadPosDouble(sec, "CleanZ", oldSec, "CleanNeedleZ", p.CleanZ);
        }

        public static void LoadAlign(NeedleAlignStation st)
        {
            NeedleAlignPara p = AlignPara(st);
            if (p == null) return;

            string sec = AlignSection(st);
            p.MaxProbeDistance = ReadDouble(sec, "MaxProbeDistance", p.MaxProbeDistance);
            p.ProbeStep = ReadDouble(sec, "ProbeStep", p.ProbeStep);
            p.XSearchRange = ReadDouble(sec, "XSearchRange", p.XSearchRange);
            p.YSearchRange = ReadDouble(sec, "YSearchRange", p.YSearchRange);
            p.CoarseStep = ReadDouble(sec, "CoarseStep", p.CoarseStep);
            p.FineStep = ReadDouble(sec, "FineStep", p.FineStep);
            p.RefineMaxIter = ReadInt(sec, "RefineMaxIter", p.RefineMaxIter);
            p.PosDeviation = ReadDouble(sec, "PosDeviation", p.PosDeviation);
            p.InPosWaitS = ReadDouble(sec, "InPosWaitS", p.InPosWaitS);
            p.StepTimeoutS = ReadDouble(sec, "StepTimeoutS", p.StepTimeoutS);
            p.SensorReverse = ReadBool(sec, "SensorReverse", p.SensorReverse);
            p.CheckPosTaught = ReadBool(sec, "CheckPosTaught", p.CheckPosTaught);

            //===== 2026-12-28 新增：对针位置/下降 Z 改存本参数文件 [Align_x]（工位类里 CalbNeedleX/Y/Z 已删除）；
            //      首次找不到新键时从旧 StationPara.ini 工位段迁一次值，避免现场升级后示教值丢失 =====
            string oldSec = StationSectionOf(st);
            p.CalbNeedleX = ReadPosDouble(sec, "CalbNeedleX", oldSec, "CalbNeedleX", p.CalbNeedleX);
            p.CalbNeedleY = ReadPosDouble(sec, "CalbNeedleY", oldSec, "CalbNeedleY", p.CalbNeedleY);
            p.CalbNeedleZ = ReadPosDouble(sec, "CalbNeedleZ", oldSec, "CalbNeedleZ", p.CalbNeedleZ);

            //===== 2026-12-28 修改：删除 ZDownSign（项目已固定 Z 向上增大、向下为负，不再从 ini 读方向符号）；旧代码保留在下面注释里 =====
            // Z 方向符号：只允许 ±1，脏值按 1 处理（1 = Z 值增大是下降，本机默认）
            //double zs = ReadDouble(sec, "ZDownSign", p.ZDownSign);
            //p.ZDownSign = zs < 0 ? -1.0 : 1.0;

            p.OffsetTolerance = ReadDouble(sec, "OffsetTolerance", p.OffsetTolerance);
            p.CheckOffsetTolerance = ReadBool(sec, "CheckOffsetTolerance", p.CheckOffsetTolerance);

            // 基准值挂在步骤对象上（对针结果的一部分），跟着一起读
            LoadBaseline(st);
        }

        #endregion

        #region ================= 工艺参数：保存 =================

        public static bool SaveClean(NeedleCleanStation st)
        {
            NeedleCleanPara p = CleanPara(st);
            if (p == null) return false;

            try
            {
                string sec = CleanSection(st);
                //===== 2026-11-26 修改：新参数一起写，旧的照旧写（兼容旧版本程序读同一份 ini）=====
                IniOperate.Write(sec, "HoldDelayS", N(p.HoldDelayS), Path);
                IniOperate.Write(sec, "WipeSignalCount", p.WipeSignalCount.ToString(), Path);
                IniOperate.Write(sec, "WipeMotorSpeed", N(p.WipeMotorSpeed), Path);
                IniOperate.Write(sec, "WipeMotorReverse", p.WipeMotorReverse ? "1" : "0", Path);
                IniOperate.Write(sec, "CylReverse", p.CylReverse ? "1" : "0", Path);

                IniOperate.Write(sec, "WipeSpanY", N(p.WipeSpanY), Path);
                IniOperate.Write(sec, "SwapAngleR", N(p.SwapAngleR), Path);
                IniOperate.Write(sec, "WipeTimes", p.WipeTimes.ToString(), Path);
                IniOperate.Write(sec, "CylWaitS", N(p.CylWaitS), Path);
                IniOperate.Write(sec, "InPosWaitS", N(p.InPosWaitS), Path);
                IniOperate.Write(sec, "DropWaitS", N(p.DropWaitS), Path);
                IniOperate.Write(sec, "StepTimeoutS", N(p.StepTimeoutS), Path);
                IniOperate.Write(sec, "CleanEveryN", p.CleanEveryN.ToString(), Path);
                IniOperate.Write(sec, "UseCylSensor", p.UseCylSensor ? "1" : "0", Path);
                IniOperate.Write(sec, "CheckPosTaught", p.CheckPosTaught ? "1" : "0", Path);
                //===== 2026-12-28 新增：清洗位置写本参数文件（工位类里不再有这些字段）=====
                IniOperate.Write(sec, "CleanX", N(p.CleanX), Path);
                IniOperate.Write(sec, "CleanY", N(p.CleanY), Path);
                IniOperate.Write(sec, "CleanZ", N(p.CleanZ), Path);
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"针头清洗工艺参数保存失败({p.Name})", ex);
                return false;
            }
        }

        public static bool SaveAlign(NeedleAlignStation st)
        {
            NeedleAlignPara p = AlignPara(st);
            if (p == null) return false;

            try
            {
                string sec = AlignSection(st);
                IniOperate.Write(sec, "MaxProbeDistance", N(p.MaxProbeDistance), Path);
                IniOperate.Write(sec, "ProbeStep", N(p.ProbeStep), Path);
                IniOperate.Write(sec, "XSearchRange", N(p.XSearchRange), Path);
                IniOperate.Write(sec, "YSearchRange", N(p.YSearchRange), Path);
                IniOperate.Write(sec, "CoarseStep", N(p.CoarseStep), Path);
                IniOperate.Write(sec, "FineStep", N(p.FineStep), Path);
                IniOperate.Write(sec, "RefineMaxIter", p.RefineMaxIter.ToString(), Path);
                IniOperate.Write(sec, "PosDeviation", N(p.PosDeviation), Path);
                IniOperate.Write(sec, "InPosWaitS", N(p.InPosWaitS), Path);
                IniOperate.Write(sec, "StepTimeoutS", N(p.StepTimeoutS), Path);
                IniOperate.Write(sec, "SensorReverse", p.SensorReverse ? "1" : "0", Path);
                IniOperate.Write(sec, "CheckPosTaught", p.CheckPosTaught ? "1" : "0", Path);
                //===== 2026-12-28 新增：对针位置/下降 Z 写本参数文件（工位类里不再有这些字段）=====
                IniOperate.Write(sec, "CalbNeedleX", N(p.CalbNeedleX), Path);
                IniOperate.Write(sec, "CalbNeedleY", N(p.CalbNeedleY), Path);
                IniOperate.Write(sec, "CalbNeedleZ", N(p.CalbNeedleZ), Path);
                //===== 2026-12-28 修改：删除 ZDownSign，不再把方向符号写回 ini；旧行保留在下面注释里 =====
                //IniOperate.Write(sec, "ZDownSign", p.ZDownSign < 0 ? "-1" : "1", Path);
                IniOperate.Write(sec, "OffsetTolerance", N(p.OffsetTolerance), Path);
                IniOperate.Write(sec, "CheckOffsetTolerance", p.CheckOffsetTolerance ? "1" : "0", Path);
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"针头对针工艺参数保存失败({p.Name})", ex);
                return false;
            }
        }

        #endregion

        #region ================= 基准值（第一次对针自动保存，之后只跟它做差） =================

        /// <summary>
        /// 把步骤对象里的基准值写进 [Align_x] 段。
        /// 第一次对针成功后由流程自己调用；换针/重置基准时由界面【保存为基准】调用。
        /// </summary>
        public static bool SaveBaseline(NeedleAlignStation st, NeedleAlignState s)
        {
            if (s == null) return false;
            try
            {
                string sec = AlignSection(st);
                IniOperate.Write(sec, "HasBaseline", s.HasBaseline ? "1" : "0", Path);
                IniOperate.Write(sec, "BaselineX", N(s.BaselineX), Path);
                IniOperate.Write(sec, "BaselineY", N(s.BaselineY), Path);
                IniOperate.Write(sec, "BaselineZ", N(s.BaselineZ), Path);

                Logger.GetInstance().Info(
                    $"{s.Name} 基准值已保存：X={s.BaselineX:F3} Y={s.BaselineY:F3} Z={s.BaselineZ:F3}（HasBaseline={s.HasBaseline}）");
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"针头对针基准值保存失败({s.Name})", ex);
                return false;
            }
        }

        /// <summary>从 [Align_x] 段读基准值到步骤对象（启动 / 重新加载参数时调用）</summary>
        public static void LoadBaseline(NeedleAlignStation st)
        {
            NeedleAlignState s = AlignState(st);
            if (s == null) return;

            string sec = AlignSection(st);
            s.BaselineX = ReadDouble(sec, "BaselineX", s.BaselineX);
            s.BaselineY = ReadDouble(sec, "BaselineY", s.BaselineY);
            s.BaselineZ = ReadDouble(sec, "BaselineZ", s.BaselineZ);
            s.HasBaseline = ReadBool(sec, "HasBaseline", s.HasBaseline);
        }

        /// <summary>清除基准（换针/标定重做时用）：界面上确认后调用，下一次对针会重新保存基准</summary>
        public static bool ClearBaseline(NeedleAlignStation st)
        {
            NeedleAlignState s = AlignState(st);
            if (s == null) return false;

            s.HasBaseline = false;
            s.BaselineX = 0;
            s.BaselineY = 0;
            s.BaselineZ = 0;
            s.OffsetX = 0;
            s.OffsetY = 0;
            s.OffsetZ = 0;
            return SaveBaseline(st, s);
        }

        #endregion

        #region ================= 内部工具 =================

        private static string Path
        {
            get { return Machine.NeedleParaPath; }
        }

        private static string CleanSection(NeedleCleanStation st)
        {
            return "Clean_" + st;
        }

        private static string AlignSection(NeedleAlignStation st)
        {
            return "Align_" + st;
        }

        private static string N(double v)
        {
            return v.ToString("0.0000", CultureInfo.InvariantCulture);
        }

        //===== 2026-12-28 新增：工位 → 旧 StationPara.ini 段名（首次升级迁移清洗/对针位置用）=====
        private static string StationSectionOf(NeedleCleanStation st)
        {
            switch (st)
            {
                case NeedleCleanStation.A3: return "A3GluePos";
                case NeedleCleanStation.A6: return "A6GreasePos";
                case NeedleCleanStation.B6: return "B6GreasePos";
            }
            return "";
        }

        private static string StationSectionOf(NeedleAlignStation st)
        {
            switch (st)
            {
                case NeedleAlignStation.A3: return "A3GluePos";
                case NeedleAlignStation.A6: return "A6GreasePos";
                case NeedleAlignStation.B6: return "B6GreasePos";
            }
            return "";
        }

        /// <summary>读位置参数：先读 NeedlePara.ini 新键；没有则从旧 StationPara.ini 工位段迁一次（2026-12-28 新增）</summary>
        private static double ReadPosDouble(string section, string key, string oldSection, string oldKey, double def)
        {
            double v;
            if (TryReadDouble(section, key, Path, out v)) return v;
            try
            {
                if (!string.IsNullOrWhiteSpace(CPath.StationParaFilePath)
                    && TryReadDouble(oldSection, oldKey, CPath.StationParaFilePath, out v))
                {
                    return v;
                }
            }
            catch
            {
            }
            return def;
        }

        private static bool TryReadDouble(string section, string key, string filePath, out double v)
        {
            v = 0;
            try
            {
                string s = IniOperate.Read_string(section, key, filePath);
                return !string.IsNullOrWhiteSpace(s)
                    && double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>读 double：空值/脏值返回默认（不用 IniOperate.Read_double，它在空值时会返回 0、脏值会抛异常）</summary>
        private static double ReadDouble(string section, string key, double def)
        {
            try
            {
                string s = IniOperate.Read_string(section, key, Path);
                double v;
                if (!string.IsNullOrWhiteSpace(s)
                    && double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                {
                    return v;
                }
            }
            catch
            {
            }
            return def;
        }

        /// <summary>读 int：不用 IniOperate.Read_int（内部是 Convert.ToInt16，大数会溢出）</summary>
        private static int ReadInt(string section, string key, int def)
        {
            try
            {
                string s = IniOperate.Read_string(section, key, Path);
                int v;
                if (!string.IsNullOrWhiteSpace(s) && int.TryParse(s.Trim(), out v)) return v;
            }
            catch
            {
            }
            return def;
        }

        private static bool ReadBool(string section, string key, bool def)
        {
            try
            {
                string s = IniOperate.Read_string(section, key, Path);
                if (string.IsNullOrWhiteSpace(s)) return def;
                s = s.Trim();
                if (s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
                if (s == "0" || s.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
            }
            catch
            {
            }
            return def;
        }

        #endregion
    }
}
