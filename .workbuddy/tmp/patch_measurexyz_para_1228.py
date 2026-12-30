# -*- coding: utf-8 -*-
# 2026-12-28 给 MachineHighMeasPara 增加 6 个测量位置的 XYZ 参数（读写 ini / Clone）
import io, sys

path = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228/MainCode/05—FormCalibration/MeasureHighTest/MachineHighMeasPara.cs"
with io.open(path, "r", encoding="utf-8-sig", newline="") as f:
    s = f.read().replace("\r\n", "\n")

def rep(old, new, cnt=1):
    global s
    assert s.count(old) == cnt, ("not found or multiple: " + old[:80] + " count=" + str(s.count(old)))
    s = s.replace(old, new, cnt)

# 1) 字段
rep(
"""        /// <summary>测高表：HighTable[穴位号-1, 位置号-1] = 高度；固定 8 行 × 6 列，构造时自动全 0</summary>
        public double[,] HighTable = new double[HoleCount, PosCount];
""",
"""        /// <summary>测高表：HighTable[穴位号-1, 位置号-1] = 高度；固定 8 行 × 6 列，构造时自动全 0</summary>
        public double[,] HighTable = new double[HoleCount, PosCount];

        //===== 2026-12-28 新增：6 个测量位置（位置1~位置6）的 XYZ 坐标；X/Y/Z 全 0 = 未示教 =====
        /// <summary>测量位置 XYZ 表：PosXyz[位置号-1, 0=X / 1=Y / 2=Z]；固定 6 行 × 3 列，构造时自动全 0</summary>
        public double[,] PosXyz = new double[PosCount, 3];
""")

# 2) 读写方法（放在 SetHigh 之后）
rep(
"""        /// <summary>穴位小节名，如 Hole1（旧静态方法，不带转盘前缀；保留以免外部引用报错）</summary>
""",
"""        //===== 2026-12-28 新增：测量位置 XYZ 读写（1 基位置号 1~6，越界返回 0 / false）=====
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
""")

# 3) ReadFromFile：穴位循环之后读位置 XYZ
rep(
"""                        HighTable[h - 1, p - 1] = IniOperate.Read_double(holeSec, PosKey(p), strPath);
                    }
                }
                return true;
""",
"""                        HighTable[h - 1, p - 1] = IniOperate.Read_double(holeSec, PosKey(p), strPath);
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
""")

# 4) WriteToFile：穴位循环之后写位置 XYZ
rep(
"""                        ok &= IniOperate.WriteEx(holeSec, PosKey(p), HighTable[h - 1, p - 1].ToString("0.0000"), strPath);
                    }
                }
                return ok;
""",
"""                        ok &= IniOperate.WriteEx(holeSec, PosKey(p), HighTable[h - 1, p - 1].ToString("0.0000"), strPath);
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
""")

# 5) Clone
rep(
"""            c.HighTable = (double[,])HighTable.Clone();
            return c;
""",
"""            c.HighTable = (double[,])HighTable.Clone();
            //===== 2026-12-28 新增：位置 XYZ 也要深拷贝 =====
            c.PosXyz = (double[,])PosXyz.Clone();
            return c;
""")

out = s.replace("\n", "\r\n")
with io.open(path, "w", encoding="utf-8-sig", newline="") as f:
    f.write(out)
print("MachineHighMeasPara.cs patched, lines:", out.count("\n"))
