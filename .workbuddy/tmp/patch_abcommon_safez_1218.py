# -*- coding: utf-8 -*-
"""
2026-12-18 补丁：
1) ABStationPara.cs        : AStaionPos / BStaionPos 各加 3 个"吸头 Z 安全高度"参数（WritePara/ReadPara/WriteCommonPara）
2) Form_ABCommonPara.Designer.cs : 设计器里加一张「Z 安全高度」表（6 列：左3 + 右3）
3) Form_ABCommonPara.cs    : 把 6 列绑到参数 + 对应的 Z 轴
4) MainProcess.cs          : 加 CanLeftCarryAutoRun / CanRightCarryAutoRun 两个函数
5) Form_Main.Designer.cs / Form_Main.cs : 状态条加「左搬运可移动」「右搬运可移动」两个标签
保持 UTF-8(BOM) + CRLF。
"""
import pathlib

ROOT = pathlib.Path(r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1218/MainCode")


def patch(rel, changes):
    p = ROOT / rel
    raw = p.read_bytes()
    assert raw[:3] == b"\xef\xbb\xbf", f"{rel} 不是 BOM 文件"
    text = raw.decode("utf-8-sig")
    text = text.replace("\r\n", "\n")
    for old, new in changes:
        n = text.count(old)
        assert n == 1, f"{rel}: 锚点出现 {n} 次: {old[:60]!r}"
        text = text.replace(old, new)
    out = b"\xef\xbb\xbf" + text.replace("\n", "\r\n").encode("utf-8")
    p.write_bytes(out)
    print("patched", rel, len(changes))


# =====================================================================================
# 1) ABStationPara.cs
# =====================================================================================
patch("03—FormStation/MovePara/FormABStationPara/ABStationPara.cs", [
    # ---- AStaionPos 属性 ----
    (
        "        public static double LensTipPutTempZ { get; set; } = 0;\n"
        "        public static bool WritePara(string strPath)\n",
        "        public static double LensTipPutTempZ { get; set; } = 0;\n"
        "\n"
        "        //===== 2026-12-18 新增：左搬运三个吸头 Z 轴的「安全高度」 =====\n"
        "        //  MainProcess.CanLeftCarryAutoRun 用它判断左搬运机构能不能自动运行：\n"
        "        //  三个吸头 Z 都要高于各自的安全高度才放行。现场在「A/B 转盘公共参数」页示教/修改，存 AStaionPos 小节。\n"
        "        public static double GripLeftSafeZ { get; set; } = 0;          //左外壳夹爪(LeftCarryZ2)安全高度Z\n"
        "        public static double G2TipSafeZ { get; set; } = 0;             //左G2吸头(LeftCarryZ3)安全高度Z\n"
        "        public static double LensTipSafeZ { get; set; } = 0;           //左镜片吸头(LeftCarryZ4)安全高度Z\n"
        "\n"
        "        public static bool WritePara(string strPath)\n",
    ),
    # ---- AStaionPos.WritePara ----
    (
        "                IniOperate.Write(strSection, \"LensTipPutTempZ\", LensTipPutTempZ.ToString(), strPath);\n"
        "\n"
        "                A1Feed.WritePara(strPath);\n",
        "                IniOperate.Write(strSection, \"LensTipPutTempZ\", LensTipPutTempZ.ToString(), strPath);\n"
        "                //===== 2026-12-18 新增：左搬运三个吸头的 Z 安全高度 =====\n"
        "                IniOperate.Write(strSection, \"GripLeftSafeZ\", GripLeftSafeZ.ToString(), strPath);\n"
        "                IniOperate.Write(strSection, \"G2TipSafeZ\", G2TipSafeZ.ToString(), strPath);\n"
        "                IniOperate.Write(strSection, \"LensTipSafeZ\", LensTipSafeZ.ToString(), strPath);\n"
        "\n"
        "                A1Feed.WritePara(strPath);\n",
    ),
    # ---- AStaionPos.ReadPara ----
    (
        "                LensTipPutTempZ = IniOperate.Read_double(strSection, \"LensTipPutTempZ\", strPath);\n"
        "\n"
        "                A1Feed.ReadPara(strPath);\n",
        "                LensTipPutTempZ = IniOperate.Read_double(strSection, \"LensTipPutTempZ\", strPath);\n"
        "                //===== 2026-12-18 新增：左搬运三个吸头的 Z 安全高度（旧 ini 没有这三个键，读不到返回 0）=====\n"
        "                GripLeftSafeZ = IniOperate.Read_double(strSection, \"GripLeftSafeZ\", strPath);\n"
        "                G2TipSafeZ = IniOperate.Read_double(strSection, \"G2TipSafeZ\", strPath);\n"
        "                LensTipSafeZ = IniOperate.Read_double(strSection, \"LensTipSafeZ\", strPath);\n"
        "\n"
        "                A1Feed.ReadPara(strPath);\n",
    ),
    # ---- AStaionPos.WriteCommonPara ----
    (
        "                bOk &= IniOperate.WriteEx(strSection, \"LensTipPutTempZ\", LensTipPutTempZ.ToString(), strPath);\n"
        "                return bOk;\n",
        "                bOk &= IniOperate.WriteEx(strSection, \"LensTipPutTempZ\", LensTipPutTempZ.ToString(), strPath);\n"
        "                //===== 2026-12-18 新增：左搬运三个吸头的 Z 安全高度（公共参数页保存时一起落盘）=====\n"
        "                bOk &= IniOperate.WriteEx(strSection, \"GripLeftSafeZ\", GripLeftSafeZ.ToString(), strPath);\n"
        "                bOk &= IniOperate.WriteEx(strSection, \"G2TipSafeZ\", G2TipSafeZ.ToString(), strPath);\n"
        "                bOk &= IniOperate.WriteEx(strSection, \"LensTipSafeZ\", LensTipSafeZ.ToString(), strPath);\n"
        "                return bOk;\n",
    ),
    # ---- BStaionPos 属性 ----
    (
        "        public static double CurTime { get; set; } = 10;               //固化工站-固化时间\n"
        "        public static bool WritePara(string strPath)\n",
        "        public static double CurTime { get; set; } = 10;               //固化工站-固化时间\n"
        "\n"
        "        //===== 2026-12-18 新增：右搬运三个吸头 Z 轴的「安全高度」 =====\n"
        "        //  MainProcess.CanRightCarryAutoRun 用它判断右搬运机构能不能自动运行：\n"
        "        //  三个吸头 Z 都要高于各自的安全高度才放行。现场在「A/B 转盘公共参数」页示教/修改，存 BStaionPos 小节。\n"
        "        public static double GripSafeZ { get; set; } = 0;              //右成品夹爪(RightCarryZ2)安全高度Z\n"
        "        public static double LensTipSafeZ { get; set; } = 0;           //右镜片吸头(RightCarryZ1)安全高度Z\n"
        "        public static double CapTipSafeZ { get; set; } = 0;            //右底盖吸头(RightCarryZ3)安全高度Z\n"
        "\n"
        "        public static bool WritePara(string strPath)\n",
    ),
    # ---- BStaionPos.WritePara ----
    (
        "                IniOperate.Write(strSection, \"CurTime\", CurTime.ToString(), strPath);\n"
        "\n"
        "                B1Feed.WritePara(strPath);\n",
        "                IniOperate.Write(strSection, \"CurTime\", CurTime.ToString(), strPath);\n"
        "                //===== 2026-12-18 新增：右搬运三个吸头的 Z 安全高度 =====\n"
        "                IniOperate.Write(strSection, \"GripSafeZ\", GripSafeZ.ToString(), strPath);\n"
        "                IniOperate.Write(strSection, \"LensTipSafeZ\", LensTipSafeZ.ToString(), strPath);\n"
        "                IniOperate.Write(strSection, \"CapTipSafeZ\", CapTipSafeZ.ToString(), strPath);\n"
        "\n"
        "                B1Feed.WritePara(strPath);\n",
    ),
    # ---- BStaionPos.ReadPara ----
    (
        "                CurTime = IniOperate.Read_double(strSection, \"CurTime\", strPath);\n"
        "\n"
        "                B1Feed.ReadPara(strPath);\n",
        "                CurTime = IniOperate.Read_double(strSection, \"CurTime\", strPath);\n"
        "                //===== 2026-12-18 新增：右搬运三个吸头的 Z 安全高度（旧 ini 没有这三个键，读不到返回 0）=====\n"
        "                GripSafeZ = IniOperate.Read_double(strSection, \"GripSafeZ\", strPath);\n"
        "                LensTipSafeZ = IniOperate.Read_double(strSection, \"LensTipSafeZ\", strPath);\n"
        "                CapTipSafeZ = IniOperate.Read_double(strSection, \"CapTipSafeZ\", strPath);\n"
        "\n"
        "                B1Feed.ReadPara(strPath);\n",
    ),
    # ---- BStaionPos.WriteCommonPara ----
    (
        "                bOk &= IniOperate.WriteEx(strSection, \"CurTime\", CurTime.ToString(), strPath);\n"
        "                return bOk;\n",
        "                bOk &= IniOperate.WriteEx(strSection, \"CurTime\", CurTime.ToString(), strPath);\n"
        "                //===== 2026-12-18 新增：右搬运三个吸头的 Z 安全高度（公共参数页保存时一起落盘）=====\n"
        "                bOk &= IniOperate.WriteEx(strSection, \"GripSafeZ\", GripSafeZ.ToString(), strPath);\n"
        "                bOk &= IniOperate.WriteEx(strSection, \"LensTipSafeZ\", LensTipSafeZ.ToString(), strPath);\n"
        "                bOk &= IniOperate.WriteEx(strSection, \"CapTipSafeZ\", CapTipSafeZ.ToString(), strPath);\n"
        "                return bOk;\n",
    ),
])

# =====================================================================================
# 2) Form_ABCommonPara.cs
# =====================================================================================
patch("03—FormStation/MovePara/FormABStationPara/Form_ABCommonPara.cs", [
    # 类注释补一段
    (
        "    ///   B：GripWaitZ（右搬运Z2 成品夹爪等待位Z）、LensTipWaitZ（右搬运Z1 镜片吸头等待位Z）、\n"
        "    ///      CapTipWaitZ（右搬运Z3 底盖吸头等待位Z）、LensTipPutTempZ（镜片吸头临时放料Z，无关联轴）、\n"
        "    ///      CurTime（B7 固化工位固化时间 s，无关联轴）\n",
        "    ///   B：GripWaitZ（右搬运Z2 成品夹爪等待位Z）、LensTipWaitZ（右搬运Z1 镜片吸头等待位Z）、\n"
        "    ///      CapTipWaitZ（右搬运Z3 底盖吸头等待位Z）、LensTipPutTempZ（镜片吸头临时放料Z，无关联轴）、\n"
        "    ///      CurTime（B7 固化工位固化时间 s，无关联轴）\n"
        "    ///   Z 安全高度（2026-12-18 新增，第三张表 tbl_SafeZ，左右搬运各 3 个吸头）：\n"
        "    ///      A：GripLeftSafeZ / G2TipSafeZ / LensTipSafeZ（左搬运 Z2 外壳夹爪 / Z3 G2吸头 / Z4 镜片吸头）\n"
        "    ///      B：GripSafeZ / LensTipSafeZ / CapTipSafeZ（右搬运 Z2 成品夹爪 / Z1 镜片吸头 / Z3 底盖吸头）\n"
        "    ///      供 MainProcess.CanLeftCarryAutoRun / CanRightCarryAutoRun 判断搬运机构能不能自动运行。\n",
    ),
    # BuildRows 追加 6 行
    (
        "            AddRow(lbl_B_5, din_B_5, bt_B_5, \"B公共参数—固化时间S\",\n"
        "                () => BStaionPos.CurTime, v => BStaionPos.CurTime = v,\n"
        "                null, \"\");\n"
        "\n"
        "            ShowParaToUI();\n",
        "            AddRow(lbl_B_5, din_B_5, bt_B_5, \"B公共参数—固化时间S\",\n"
        "                () => BStaionPos.CurTime, v => BStaionPos.CurTime = v,\n"
        "                null, \"\");\n"
        "\n"
        "            //---------------- Z 安全高度（2026-12-18 新增）：左右搬运各 3 个吸头 ----------------\n"
        "            //  搬运机构自动运行前要求：三个吸头的 Z 都必须高于各自的安全高度（见 MainProcess.CanLeftCarryAutoRun /\n"
        "            //  CanRightCarryAutoRun）。绑定的是各自吸头的 Z 轴：点表头让 Z 走到安全高度，「写入」取当前轴位置。\n"
        "            AddRow(lbl_S_1, din_S_1, bt_S_1, \"Z安全高度—左外壳爪(左搬运Z2)\",\n"
        "                () => AStaionPos.GripLeftSafeZ, v => AStaionPos.GripLeftSafeZ = v,\n"
        "                MainData.LeftCarryZ2, \"左搬运Z2\");\n"
        "\n"
        "            AddRow(lbl_S_2, din_S_2, bt_S_2, \"Z安全高度—左G2吸头(左搬运Z3)\",\n"
        "                () => AStaionPos.G2TipSafeZ, v => AStaionPos.G2TipSafeZ = v,\n"
        "                MainData.LeftCarryZ3, \"左搬运Z3\");\n"
        "\n"
        "            AddRow(lbl_S_3, din_S_3, bt_S_3, \"Z安全高度—左镜片吸头(左搬运Z4)\",\n"
        "                () => AStaionPos.LensTipSafeZ, v => AStaionPos.LensTipSafeZ = v,\n"
        "                MainData.LeftCarryZ4, \"左搬运Z4\");\n"
        "\n"
        "            AddRow(lbl_S_4, din_S_4, bt_S_4, \"Z安全高度—右成品爪(右搬运Z2)\",\n"
        "                () => BStaionPos.GripSafeZ, v => BStaionPos.GripSafeZ = v,\n"
        "                MainData.RightCarryZ2, \"右搬运Z2\");\n"
        "\n"
        "            AddRow(lbl_S_5, din_S_5, bt_S_5, \"Z安全高度—右镜片吸头(右搬运Z1)\",\n"
        "                () => BStaionPos.LensTipSafeZ, v => BStaionPos.LensTipSafeZ = v,\n"
        "                MainData.RightCarryZ1, \"右搬运Z1\");\n"
        "\n"
        "            AddRow(lbl_S_6, din_S_6, bt_S_6, \"Z安全高度—右底盖吸头(右搬运Z3)\",\n"
        "                () => BStaionPos.CapTipSafeZ, v => BStaionPos.CapTipSafeZ = v,\n"
        "                MainData.RightCarryZ3, \"右搬运Z3\");\n"
        "\n"
        "            ShowParaToUI();\n",
    ),
])

# =====================================================================================
# 3) Form_ABCommonPara.Designer.cs —— 生成第三张表 tbl_SafeZ（6 列）
# =====================================================================================
SAFE_HEADERS = [
    "左外壳爪Z安全高度",
    "左G2吸头Z安全高度",
    "左镜片Z安全高度",
    "右成品爪Z安全高度",
    "右镜片Z安全高度",
    "右底盖Z安全高度",
]
COL_X = [105, 256, 407, 558, 709, 860]
N = 6
TBL_W = 100 + 150 * N  # 1000
TBL_Y = 188            # tbl_A(8..90) tbl_B(98..180) 之后

lines = []
A = lines.append

# --- 控件属性块（插在 btn_SavePara 之前） ---
A("            // ")
A("            // tbl_SafeZ")
A("            // ")
A("            //===== 2026-12-18 新增：Z 安全高度表（左右搬运各 3 个吸头，供 MainProcess.CanLeftCarryAutoRun / CanRightCarryAutoRun 判断）=====")
A("            this.tbl_SafeZ.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));")
A("            this.tbl_SafeZ.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;")
A("            this.tbl_SafeZ.ColumnCount = 7;")
A("            this.tbl_SafeZ.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));")
for _ in range(N):
    A("            this.tbl_SafeZ.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));")
A("            this.tbl_SafeZ.Controls.Add(this.tbl_SafeZ_Title, 0, 0);")
for i in range(N):
    A(f"            this.tbl_SafeZ.Controls.Add(this.lbl_S_{i+1}, {i+1}, 0);")
A("            this.tbl_SafeZ.Controls.Add(this.tbl_SafeZ_Data, 0, 1);")
for i in range(N):
    A(f"            this.tbl_SafeZ.Controls.Add(this.din_S_{i+1}, {i+1}, 1);")
A("            this.tbl_SafeZ.Controls.Add(this.tbl_SafeZ_Update, 0, 2);")
for i in range(N):
    A(f"            this.tbl_SafeZ.Controls.Add(this.bt_S_{i+1}, {i+1}, 2);")
A("            this.tbl_SafeZ.ForeColor = System.Drawing.Color.Black;")
A(f"            this.tbl_SafeZ.Location = new System.Drawing.Point(6, {TBL_Y});")
A("            this.tbl_SafeZ.Name = \"tbl_SafeZ\";")
A("            this.tbl_SafeZ.RowCount = 3;")
A("            this.tbl_SafeZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));")
A("            this.tbl_SafeZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));")
A("            this.tbl_SafeZ.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));")
A(f"            this.tbl_SafeZ.Size = new System.Drawing.Size({TBL_W}, 82);")
A("            this.tbl_SafeZ.TabIndex = 93;")
A("            // ")
A("            // tbl_SafeZ_Title")
A("            // ")
A("            this.tbl_SafeZ_Title.Anchor = System.Windows.Forms.AnchorStyles.Left;")
A("            this.tbl_SafeZ_Title.BackColor = System.Drawing.Color.Transparent;")
A("            // ")
A("            // ")
A("            // ")
A("            this.tbl_SafeZ_Title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;")
A("            this.tbl_SafeZ_Title.Font = new System.Drawing.Font(\"宋体\", 9F);")
A("            this.tbl_SafeZ_Title.ForeColor = System.Drawing.Color.Black;")
A("            this.tbl_SafeZ_Title.Location = new System.Drawing.Point(4, 4);")
A("            this.tbl_SafeZ_Title.Name = \"tbl_SafeZ_Title\";")
A("            this.tbl_SafeZ_Title.Size = new System.Drawing.Size(92, 17);")
A("            this.tbl_SafeZ_Title.TabIndex = 3400;")
A("            this.tbl_SafeZ_Title.Text = \"Z安全高度\";")
A("            this.tbl_SafeZ_Title.TextAlignment = System.Drawing.StringAlignment.Far;")
for i in range(N):
    k = i + 1
    A("            // ")
    A(f"            // lbl_S_{k}")
    A("            // ")
    A(f"            this.lbl_S_{k}.Anchor = System.Windows.Forms.AnchorStyles.Left;")
    A(f"            this.lbl_S_{k}.BackColor = System.Drawing.Color.Transparent;")
    A("            // ")
    A("            // ")
    A("            // ")
    A(f"            this.lbl_S_{k}.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;")
    A(f"            this.lbl_S_{k}.Cursor = System.Windows.Forms.Cursors.Hand;")
    A(f"            this.lbl_S_{k}.Font = new System.Drawing.Font(\"宋体\", 9F);")
    A(f"            this.lbl_S_{k}.ForeColor = System.Drawing.Color.Black;")
    A(f"            this.lbl_S_{k}.Location = new System.Drawing.Point({COL_X[i]}, 4);")
    A(f"            this.lbl_S_{k}.Name = \"lbl_S_{k}\";")
    A(f"            this.lbl_S_{k}.Size = new System.Drawing.Size(140, 17);")
    A(f"            this.lbl_S_{k}.TabIndex = {3500 + i * 200};")
    A(f"            this.lbl_S_{k}.Text = \"{SAFE_HEADERS[i]}\";")
    A(f"            this.lbl_S_{k}.TextAlignment = System.Drawing.StringAlignment.Center;")
A("            // ")
A("            // tbl_SafeZ_Data")
A("            // ")
A("            this.tbl_SafeZ_Data.Anchor = System.Windows.Forms.AnchorStyles.Left;")
A("            this.tbl_SafeZ_Data.BackColor = System.Drawing.Color.Transparent;")
A("            // ")
A("            // ")
A("            // ")
A("            this.tbl_SafeZ_Data.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;")
A("            this.tbl_SafeZ_Data.Font = new System.Drawing.Font(\"宋体\", 9F);")
A("            this.tbl_SafeZ_Data.ForeColor = System.Drawing.Color.Black;")
A("            this.tbl_SafeZ_Data.Location = new System.Drawing.Point(4, 29);")
A("            this.tbl_SafeZ_Data.Name = \"tbl_SafeZ_Data\";")
A("            this.tbl_SafeZ_Data.Size = new System.Drawing.Size(92, 22);")
A("            this.tbl_SafeZ_Data.TabIndex = 3401;")
A("            this.tbl_SafeZ_Data.Text = \"数据：\";")
A("            this.tbl_SafeZ_Data.TextAlignment = System.Drawing.StringAlignment.Far;")
for i in range(N):
    k = i + 1
    A("            // ")
    A(f"            // din_S_{k}")
    A("            // ")
    A(f"            this.din_S_{k}.Anchor = System.Windows.Forms.AnchorStyles.Left;")
    A(f"            this.din_S_{k}.BackColor = System.Drawing.Color.White;")
    A("            // ")
    A("            // ")
    A("            // ")
    A(f"            this.din_S_{k}.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;")
    A(f"            this.din_S_{k}.BackgroundStyle.Class = \"DateTimeInputBackground\";")
    A(f"            this.din_S_{k}.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;")
    A(f"            this.din_S_{k}.ButtonFreeText.Checked = true;")
    A(f"            this.din_S_{k}.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;")
    A(f"            this.din_S_{k}.DisplayFormat = \"0.000\";")
    A(f"            this.din_S_{k}.ForeColor = System.Drawing.Color.Black;")
    A(f"            this.din_S_{k}.FreeTextEntryMode = true;")
    A(f"            this.din_S_{k}.Increment = 1D;")
    A(f"            this.din_S_{k}.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;")
    A(f"            this.din_S_{k}.Location = new System.Drawing.Point({COL_X[i]}, 29);")
    A(f"            this.din_S_{k}.MaxValue = 999999D;")
    A(f"            this.din_S_{k}.Name = \"din_S_{k}\";")
    A(f"            this.din_S_{k}.Size = new System.Drawing.Size(140, 25);")
    A(f"            this.din_S_{k}.TabIndex = {3600 + i * 200};")
A("            // ")
A("            // tbl_SafeZ_Update")
A("            // ")
A("            this.tbl_SafeZ_Update.Anchor = System.Windows.Forms.AnchorStyles.Left;")
A("            this.tbl_SafeZ_Update.BackColor = System.Drawing.Color.Transparent;")
A("            // ")
A("            // ")
A("            // ")
A("            this.tbl_SafeZ_Update.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;")
A("            this.tbl_SafeZ_Update.Font = new System.Drawing.Font(\"宋体\", 8F);")
A("            this.tbl_SafeZ_Update.ForeColor = System.Drawing.Color.Black;")
A("            this.tbl_SafeZ_Update.Location = new System.Drawing.Point(4, 60);")
A("            this.tbl_SafeZ_Update.Name = \"tbl_SafeZ_Update\";")
A("            this.tbl_SafeZ_Update.Size = new System.Drawing.Size(92, 17);")
A("            this.tbl_SafeZ_Update.TabIndex = 3402;")
A("            this.tbl_SafeZ_Update.Text = \"获取当前位置\";")
A("            this.tbl_SafeZ_Update.TextAlignment = System.Drawing.StringAlignment.Far;")
for i in range(N):
    k = i + 1
    A("            // ")
    A(f"            // bt_S_{k}")
    A("            // ")
    A(f"            this.bt_S_{k}.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;")
    A(f"            this.bt_S_{k}.Anchor = System.Windows.Forms.AnchorStyles.Left;")
    A(f"            this.bt_S_{k}.Checked = true;")
    A(f"            this.bt_S_{k}.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;")
    A(f"            this.bt_S_{k}.Location = new System.Drawing.Point({COL_X[i]}, 59);")
    A(f"            this.bt_S_{k}.Name = \"bt_S_{k}\";")
    A(f"            this.bt_S_{k}.Size = new System.Drawing.Size(140, 20);")
    A(f"            this.bt_S_{k}.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;")
    A(f"            this.bt_S_{k}.TabIndex = {3650 + i * 200};")
    A(f"            this.bt_S_{k}.Text = \"写入\";")
designer_block = "\n".join(lines) + "\n"

# --- 字段实例化（插在 bt_B_5 实例化之后） ---
inst = ["            //===== 2026-12-18 新增：Z 安全高度表控件（6 列：左搬运 3 个吸头 + 右搬运 3 个吸头）=====",
        "            this.tbl_SafeZ = new System.Windows.Forms.TableLayoutPanel();",
        "            this.tbl_SafeZ_Title = new DevComponents.DotNetBar.LabelX();",
        "            this.tbl_SafeZ_Data = new DevComponents.DotNetBar.LabelX();",
        "            this.tbl_SafeZ_Update = new DevComponents.DotNetBar.LabelX();"]
for k in range(1, N + 1):
    inst.append(f"            this.lbl_S_{k} = new DevComponents.DotNetBar.LabelX();")
for k in range(1, N + 1):
    inst.append(f"            this.din_S_{k} = new DevComponents.Editors.DoubleInput();")
for k in range(1, N + 1):
    inst.append(f"            this.bt_S_{k} = new DevComponents.DotNetBar.ButtonX();")
inst_block = "\n".join(inst) + "\n"

# --- BeginInit ---
begin = ["            this.tbl_SafeZ.SuspendLayout();"]
for k in range(1, N + 1):
    begin.append(f"            ((System.ComponentModel.ISupportInitialize)(this.din_S_{k})).BeginInit();")
begin_block = "\n".join(begin) + "\n"

# --- EndInit ---
end = ["            this.tbl_SafeZ.ResumeLayout(false);"]
for k in range(1, N + 1):
    end.append(f"            ((System.ComponentModel.ISupportInitialize)(this.din_S_{k})).EndInit();")
end_block = "\n".join(end) + "\n"

# --- 字段声明 ---
decl = ["        //===== 2026-12-18 新增：Z 安全高度表（6 个吸头 Z 安全高度）=====",
        "        private System.Windows.Forms.TableLayoutPanel tbl_SafeZ;",
        "        private DevComponents.DotNetBar.LabelX tbl_SafeZ_Title;",
        "        private DevComponents.DotNetBar.LabelX tbl_SafeZ_Data;",
        "        private DevComponents.DotNetBar.LabelX tbl_SafeZ_Update;"]
for k in range(1, N + 1):
    decl.append(f"        private DevComponents.DotNetBar.LabelX lbl_S_{k};")
    decl.append(f"        private DevComponents.Editors.DoubleInput din_S_{k};")
    decl.append(f"        private DevComponents.DotNetBar.ButtonX bt_S_{k};")
decl_block = "\n".join(decl) + "\n"

patch("03—FormStation/MovePara/FormABStationPara/Form_ABCommonPara.Designer.cs", [
    # 实例化
    (
        "            this.bt_B_5 = new DevComponents.DotNetBar.ButtonX();\n",
        "            this.bt_B_5 = new DevComponents.DotNetBar.ButtonX();\n" + inst_block,
    ),
    # SuspendLayout / BeginInit
    (
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_5)).BeginInit();\n"
        "            this.SuspendLayout();\n",
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_5)).BeginInit();\n" + begin_block +
        "            this.SuspendLayout();\n",
    ),
    # 属性块：插在 btn_SavePara 之前
    (
        "            // \n"
        "            // btn_SavePara\n"
        "            // \n",
        designer_block +
        "            // \n"
        "            // btn_SavePara\n"
        "            // \n",
    ),
    # Controls.Add
    (
        "            this.Controls.Add(this.btn_SavePara);\n"
        "            this.Controls.Add(this.tbl_B);\n",
        "            this.Controls.Add(this.btn_SavePara);\n"
        "            //===== 2026-12-18 新增：Z 安全高度表（放在 B 转盘表下面）=====\n"
        "            this.Controls.Add(this.tbl_SafeZ);\n"
        "            this.Controls.Add(this.tbl_B);\n",
    ),
    # ResumeLayout / EndInit
    (
        "            this.tbl_B.ResumeLayout(false);\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_1)).EndInit();\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_2)).EndInit();\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_3)).EndInit();\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_4)).EndInit();\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_5)).EndInit();\n"
        "            this.ResumeLayout(false);\n",
        "            this.tbl_B.ResumeLayout(false);\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_1)).EndInit();\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_2)).EndInit();\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_3)).EndInit();\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_4)).EndInit();\n"
        "            ((System.ComponentModel.ISupportInitialize)(this.din_B_5)).EndInit();\n" +
        end_block +
        "            this.ResumeLayout(false);\n",
    ),
    # 字段声明
    (
        "        private DevComponents.DotNetBar.ButtonX bt_B_5;\n"
        "        private DevComponents.DotNetBar.ButtonX btn_SavePara;\n",
        "        private DevComponents.DotNetBar.ButtonX bt_B_5;\n" + decl_block +
        "        private DevComponents.DotNetBar.ButtonX btn_SavePara;\n",
    ),
])

# =====================================================================================
# 4) MainProcess.cs —— 两个判断函数
# =====================================================================================
main_block = """
        #region ================= 搬运机构自动运行前置条件（2026-12-18 新增） =================
        //  左搬运三个吸头 Z：外壳夹爪 LeftCarryZ2 / G2吸头 LeftCarryZ3 / 镜片吸头 LeftCarryZ4
        //  右搬运三个吸头 Z：成品夹爪 RightCarryZ2 / 镜片吸头 RightCarryZ1 / 底盖吸头 RightCarryZ3
        //  安全高度在「A/B 转盘公共参数」页示教，存 AStaionPos / BStaionPos 小节
        //  （GripLeftSafeZ / G2TipSafeZ / LensTipSafeZ、GripSafeZ / LensTipSafeZ / CapTipSafeZ）。
        //  判据：每个吸头 Z 的当前位置 >= 各自的安全高度。这台机 Z 轴往下走是负方向（示教等待位都在 0 附近），
        //        所以数值越大 = 抬得越高。
        //  只有返回 true（reason 为空）时，该搬运机构才允许自动运行。

        /// <summary>「Z 高于安全高度」判定容差(mm)：安全高度是示教值，轴停在上面有伺服抖动，留一点死区避免刚好停在安全高度被误判成不安全</summary>
        public static double CarrySafeZTol = 0.05;

        /// <summary>单支吸头 Z 是否高于（已达到）安全高度：高于返回 ""，否则返回原因（可直接写日志 / 弹窗）</summary>
        private static string CheckCarryZAboveSafe(YKAxis axis, double dSafeZ, string strShowName)
        {
            if (axis == null) return "";                                 //没配这支轴就不拦
            if (axis.m_NowPosMm >= dSafeZ - CarrySafeZTol) return "";
            return $"{strShowName}未高于安全高度（当前 {axis.m_NowPosMm:0.000}，安全高度 {dSafeZ:0.000}）";
        }

        /// <summary>
        /// 左搬运机构能否自动运行：外壳夹爪(LeftCarryZ2)、G2吸头(LeftCarryZ3)、镜片吸头(LeftCarryZ4)
        /// 三支 Z 轴都要高于各自的安全高度；任一支不够高就返回 false，reason 说明是哪一支。
        /// </summary>
        public static bool CanLeftCarryAutoRun(out string reason)
        {
            reason = CheckCarryZAboveSafe(MainData.LeftCarryZ2, AStaionPos.GripLeftSafeZ, "左搬运外壳夹爪Z(Z2)");
            if (reason == "") reason = CheckCarryZAboveSafe(MainData.LeftCarryZ3, AStaionPos.G2TipSafeZ, "左搬运G2吸头Z(Z3)");
            if (reason == "") reason = CheckCarryZAboveSafe(MainData.LeftCarryZ4, AStaionPos.LensTipSafeZ, "左搬运镜片吸头Z(Z4)");
            return reason == "";
        }

        /// <summary>左搬运机构能否自动运行（不需要原因时用这个重载）</summary>
        public static bool CanLeftCarryAutoRun()
        {
            string strReason;
            return CanLeftCarryAutoRun(out strReason);
        }

        /// <summary>
        /// 右搬运机构能否自动运行：成品夹爪(RightCarryZ2)、镜片吸头(RightCarryZ1)、底盖吸头(RightCarryZ3)
        /// 三支 Z 轴都要高于各自的安全高度；任一支不够高就返回 false，reason 说明是哪一支。
        /// </summary>
        public static bool CanRightCarryAutoRun(out string reason)
        {
            reason = CheckCarryZAboveSafe(MainData.RightCarryZ2, BStaionPos.GripSafeZ, "右搬运成品夹爪Z(Z2)");
            if (reason == "") reason = CheckCarryZAboveSafe(MainData.RightCarryZ1, BStaionPos.LensTipSafeZ, "右搬运镜片吸头Z(Z1)");
            if (reason == "") reason = CheckCarryZAboveSafe(MainData.RightCarryZ3, BStaionPos.CapTipSafeZ, "右搬运底盖吸头Z(Z3)");
            return reason == "";
        }

        /// <summary>右搬运机构能否自动运行（不需要原因时用这个重载）</summary>
        public static bool CanRightCarryAutoRun()
        {
            string strReason;
            return CanRightCarryAutoRun(out strReason);
        }

        #endregion
"""

p = ROOT / "08—MainLogicMotion/MainProcess.cs"
raw = p.read_bytes()
text = raw.decode("utf-8-sig").replace("\r\n", "\n")
anchor = "    }\n}"
assert text.count(anchor) == 1, "MainProcess.cs 结尾锚点不唯一"
text = text.replace(anchor, main_block + "\n" + anchor)
p.write_bytes(b"\xef\xbb\xbf" + text.replace("\n", "\r\n").encode("utf-8"))
print("patched MainProcess.cs")

# =====================================================================================
# 5) Form_Main.Designer.cs —— 状态条两个标签
# =====================================================================================
patch("02—FormMain/Form_Main.Designer.cs", [
    (
        "            this.labSafeAToB = new DevComponents.DotNetBar.LabelItem();\n",
        "            this.labSafeAToB = new DevComponents.DotNetBar.LabelItem();\n"
        "            //===== 2026-12-18 新增：左/右搬运可移动状态（三个吸头 Z 都高于安全高度才显示绿色）=====\n"
        "            this.labLeftCarryMove = new DevComponents.DotNetBar.LabelItem();\n"
        "            this.labRightCarryMove = new DevComponents.DotNetBar.LabelItem();\n",
    ),
    (
        "            this.labSafeB8,\n"
        "            this.labSafeAToB});\n",
        "            this.labSafeB8,\n"
        "            this.labSafeAToB,\n"
        "            this.labLeftCarryMove,\n"
        "            this.labRightCarryMove});\n",
    ),
    (
        "            this.labSafeAToB.Text = \"交接\";\n"
        "            this.labSafeAToB.Tooltip = \"A7→B3 交接机：夹爪/手臂是否已退回（红色时转盘禁止转动）\";\n",
        "            this.labSafeAToB.Text = \"交接\";\n"
        "            this.labSafeAToB.Tooltip = \"A7→B3 交接机：夹爪/手臂是否已退回（红色时转盘禁止转动）\";\n"
        "            // \n"
        "            // labLeftCarryMove\n"
        "            // \n"
        "            //===== 2026-12-18 新增：左搬运可移动（三个吸头 Z 都高于安全高度 -> 绿色；否则红底白字，此时左搬运不允许自动运行）=====\n"
        "            this.labLeftCarryMove.BeginGroup = true;\n"
        "            this.labLeftCarryMove.Name = \"labLeftCarryMove\";\n"
        "            this.labLeftCarryMove.Text = \"左搬运可移动\";\n"
        "            this.labLeftCarryMove.Tooltip = \"左搬运三个吸头Z（外壳夹爪Z2 / G2吸头Z3 / 镜片吸头Z4）都高于各自安全高度时为绿色；否则红底白字，此时左搬运不允许自动运行\";\n"
        "            // \n"
        "            // labRightCarryMove\n"
        "            // \n"
        "            this.labRightCarryMove.Name = \"labRightCarryMove\";\n"
        "            this.labRightCarryMove.Text = \"右搬运可移动\";\n"
        "            this.labRightCarryMove.Tooltip = \"右搬运三个吸头Z（成品夹爪Z2 / 镜片吸头Z1 / 底盖吸头Z3）都高于各自安全高度时为绿色；否则红底白字，此时右搬运不允许自动运行\";\n",
    ),
    (
        "        private DevComponents.DotNetBar.LabelItem labSafeAToB;\n",
        "        private DevComponents.DotNetBar.LabelItem labSafeAToB;\n"
        "        //===== 2026-12-18 新增：左/右搬运可移动指示 =====\n"
        "        private DevComponents.DotNetBar.LabelItem labLeftCarryMove;\n"
        "        private DevComponents.DotNetBar.LabelItem labRightCarryMove;\n",
    ),
])

# =====================================================================================
# 6) Form_Main.cs —— 刷新两个标签
# =====================================================================================
patch("02—FormMain/Form_Main.cs", [
    (
        "            UpdateScannerStatus();\n"
        "            UpdateHighMeasureStatus();\n"
        "            UpdateStationSafeStatus();\n",
        "            UpdateScannerStatus();\n"
        "            UpdateHighMeasureStatus();\n"
        "            UpdateStationSafeStatus();\n"
        "            //===== 2026-12-18 新增：刷新「左搬运可移动 / 右搬运可移动」两个状态灯 =====\n"
        "            UpdateCarryMoveStatus();\n",
    ),
    (
        "        /// <summary>处理报警与警告</summary>\n",
        "        //===== 2026-12-18 新增：状态条「左搬运可移动 / 右搬运可移动」两个指示 =====\n"
        "        //  判据直接取 MainProcess.CanLeftCarryAutoRun / CanRightCarryAutoRun（与逻辑层同一个函数）：\n"
        "        //  该搬运机构三个吸头 Z 都高于各自安全高度 -> 绿字（可移动 / 可自动运行）；\n"
        "        //  任一支不够高 -> 红底白字（不允许自动运行）。\n"
        "        private void UpdateCarryMoveStatus()\n"
        "        {\n"
        "            bool bLeftCan = MainProcess.CanLeftCarryAutoRun();\n"
        "            labLeftCarryMove.ForeColor = bLeftCan ? Color.Green : Color.White;\n"
        "            labLeftCarryMove.BackColor = bLeftCan ? Color.Empty : Color.Red;\n"
        "\n"
        "            bool bRightCan = MainProcess.CanRightCarryAutoRun();\n"
        "            labRightCarryMove.ForeColor = bRightCan ? Color.Green : Color.White;\n"
        "            labRightCarryMove.BackColor = bRightCan ? Color.Empty : Color.Red;\n"
        "        }\n"
        "\n"
        "        /// <summary>处理报警与警告</summary>\n",
    ),
])
print("ALL DONE")
