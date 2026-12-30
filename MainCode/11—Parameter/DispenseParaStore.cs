//===== 2026-12-19 修改：工位点胶线数据 / 通用点胶状态机已整套注释停用，点胶工艺参数存取一并停用，本文件不再参与编译（旧代码保留在下面注释里）=====
//using System;
//using System.Globalization;
//using Tool;

//namespace AttachMachine
//{
//    /// <summary>
//    /// 点胶 工艺参数 的持久化 + "工位 → 对象"查表。
//    ///
//    /// 只存工艺参数（默认速度、到位偏差、等待、超时、未示教保护），这类是机器固定参数，不随产品变，
//    /// 所以单独放 ApplicationData/MachineParameter/DispensePara.ini，与 NeedlePara.ini 同一目录。
//    ///
//    /// 位置参数（每条线的起终点、点胶 Z、速度、开关胶位置…）不在这里，
//    /// 仍由 AStaionPos.A3Glue / AStaionPos.A6Grease / BStaionPos.B6Grease 写进 StationPara.ini，
//    /// 这样"线表"只有一份数据源，不会出现改一处忘另一处。
//    ///
//    /// ini 结构：
//    ///   [Dispense_3]   DefaultSpeed / PosDeviation / InPosWaitS / StepTimeoutS / CheckPosTaught
//    ///   [Dispense_6]   同上
//    ///   [Dispense_16]  同上
//    /// </summary>
//    public static class DispenseParaStore
//    {
//        #region ================= 工位 → 步骤对象 / 参数对象 =================

//        public static DispenseStepObj Step(DispenseStation st)
//        {
//            switch (st)
//            {
//                case DispenseStation.A3: return MainProcess.g_A3DispenseStep;
//                case DispenseStation.A6: return MainProcess.g_A6DispenseStep;
//                case DispenseStation.B6: return MainProcess.g_B6DispenseStep;
//            }
//            return null;
//        }

//        public static DispensePara Para(DispenseStation st)
//        {
//            switch (st)
//            {
//                case DispenseStation.A3: return MainProcess.A3DispensePara;
//                case DispenseStation.A6: return MainProcess.A6DispensePara;
//                case DispenseStation.B6: return MainProcess.B6DispensePara;
//            }
//            return null;
//        }

//        /// <summary>工位显示名（界面标题 / 日志）</summary>
//        public static string StationTitle(int st)
//        {
//            switch (st)
//            {
//                case 3: return "A3 左下层涂脂";
//                case 6: return "A6 左上层涂脂";
//                case 16: return "B6 右点胶";
//                default: return "未知工位 " + st;
//            }
//        }

//        #endregion

//        #region ================= 加载 / 保存 =================

//        private static bool _loaded = false;

//        /// <summary>启动或第一次打开点胶页时调用一次（重复调用无副作用）</summary>
//        public static void EnsureLoaded()
//        {
//            if (_loaded) return;
//            _loaded = true;
//            try
//            {
//                Load(DispenseStation.A3);
//                Load(DispenseStation.A6);
//                Load(DispenseStation.B6);
//            }
//            catch (Exception ex)
//            {
//                Logger.GetInstance().Error("点胶工艺参数读取异常", ex);
//            }
//        }

//        public static void Load(DispenseStation st)
//        {
//            DispensePara p = Para(st);
//            if (p == null) return;

//            string sec = Section(st);
//            p.DefaultSpeed = ReadDouble(sec, "DefaultSpeed", p.DefaultSpeed);
//            p.PosDeviation = ReadDouble(sec, "PosDeviation", p.PosDeviation);
//            p.InPosWaitS = ReadDouble(sec, "InPosWaitS", p.InPosWaitS);
//            p.StepTimeoutS = ReadDouble(sec, "StepTimeoutS", p.StepTimeoutS);
//            p.CheckPosTaught = ReadBool(sec, "CheckPosTaught", p.CheckPosTaught);
//        }

//        public static bool Save(DispenseStation st)
//        {
//            DispensePara p = Para(st);
//            if (p == null) return false;

//            try
//            {
//                string sec = Section(st);
//                IniOperate.Write(sec, "DefaultSpeed", N(p.DefaultSpeed), Path);
//                IniOperate.Write(sec, "PosDeviation", N(p.PosDeviation), Path);
//                IniOperate.Write(sec, "InPosWaitS", N(p.InPosWaitS), Path);
//                IniOperate.Write(sec, "StepTimeoutS", N(p.StepTimeoutS), Path);
//                IniOperate.Write(sec, "CheckPosTaught", p.CheckPosTaught ? "1" : "0", Path);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                Logger.GetInstance().Error($"点胶工艺参数保存失败({p.Name})", ex);
//                return false;
//            }
//        }

//        #endregion

//        #region ================= 内部工具 =================

//        private static string Path
//        {
//            get { return Machine.DispenseParaPath; }
//        }

//        private static string Section(DispenseStation st)
//        {
//            return "Dispense_" + (int)st;
//        }

//        private static string N(double v)
//        {
//            return v.ToString("0.0000", CultureInfo.InvariantCulture);
//        }

//        private static double ReadDouble(string section, string key, double def)
//        {
//            try
//            {
//                string s = IniOperate.Read_string(section, key, Path);
//                double v;
//                if (!string.IsNullOrWhiteSpace(s)
//                    && double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
//                {
//                    return v;
//                }
//            }
//            catch
//            {
//            }
//            return def;
//        }

//        private static bool ReadBool(string section, string key, bool def)
//        {
//            try
//            {
//                string s = IniOperate.Read_string(section, key, Path);
//                if (string.IsNullOrWhiteSpace(s)) return def;
//                s = s.Trim();
//                if (s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
//                if (s == "0" || s.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
//            }
//            catch
//            {
//            }
//            return def;
//        }

//        #endregion
//    }
//}