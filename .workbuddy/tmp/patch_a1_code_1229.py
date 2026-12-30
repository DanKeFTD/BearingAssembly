# -*- coding: utf-8 -*-
import io

P = r"MainCode/03—FormStation/MovePara/FormABStationPara/Form_A1FeedPos.cs"
t = io.open(P, encoding="utf-8-sig").read()
nl = "\r\n" if "\r\n" in t else "\n"
t = t.replace("\r\n", "\n")

def rep(old, new, cnt=1):
    global t
    assert t.count(old) == cnt, "anchor count=%d for: %r" % (t.count(old), old[:80])
    t = t.replace(old, new)

# 1) using
rep("using MotionCardDll.YK;\nusing System;\nusing System.Drawing;",
    "using MotionCardDll.YK;\nusing System;\nusing System.Collections.Generic;\nusing System.Drawing;")

# 2) 两个构造函数里调用 InitAxisBinding
rep("            InitializeComponent();\n            _mainForm = mainForm;\n",
    "            InitializeComponent();\n            _mainForm = mainForm;\n            InitAxisBinding();   //===== 2026-12-29 新增：取放料 A 侧参数表绑定 =====\n")
rep("            InitializeComponent();\n\n            form_A1OpenCylinder",
    "            InitializeComponent();\n            InitAxisBinding();   //===== 2026-12-29 新增：取放料 A 侧参数表绑定 =====\n\n            form_A1OpenCylinder")

# 3) ShowParaToUI 追加
rep("                din_G2PutR.Value = _para.G2PutR;\n",
'''                din_G2PutR.Value = _para.G2PutR;

                //===== 2026-12-29 新增：取放料 A 侧参数（PickPutPara.ini [APickPutPara]，原 Form_PickPutPara 页 A 侧三张表）=====
                APickPutPara.EnsureArrays();
                dinA_外壳取料Z.Value = APickPutPara.PickShellZ;
                dinA_G2取料Z.Value = APickPutPara.PickG2Z;
                dinA_G3取料Z.Value = APickPutPara.PickG3Z;
                dinA_外壳取料R.Value = APickPutPara.PickShellR;
                dinA_G2取料R.Value = APickPutPara.PickG2R;
                dinA_G3取料R.Value = APickPutPara.PickG3R;
                //上料三吸头的下相机拍照位（下标 0~2 = 夹爪 / G2吸头 / G3吸头），X/Y 取自旋转中心页，这里只设 Z/R
                dinFeed1Z.Value = APickPutPara.FeedDownPhotoZ[0];
                dinFeed1R.Value = APickPutPara.FeedDownPhotoR[0];
                dinFeed2Z.Value = APickPutPara.FeedDownPhotoZ[1];
                dinFeed2R.Value = APickPutPara.FeedDownPhotoR[1];
                dinFeed3Z.Value = APickPutPara.FeedDownPhotoZ[2];
                dinFeed3R.Value = APickPutPara.FeedDownPhotoR[2];
                //上料扫码位（下标 0~2 = 夹爪 / G2吸头 / G3吸头）
                dinFeedScan1X.Value = APickPutPara.FeedScanX[0];
                dinFeedScan1Y.Value = APickPutPara.FeedScanY[0];
                dinFeedScan1Z.Value = APickPutPara.FeedScanZ[0];
                dinFeedScan2X.Value = APickPutPara.FeedScanX[1];
                dinFeedScan2Y.Value = APickPutPara.FeedScanY[1];
                dinFeedScan2Z.Value = APickPutPara.FeedScanZ[1];
                dinFeedScan3X.Value = APickPutPara.FeedScanX[2];
                dinFeedScan3Y.Value = APickPutPara.FeedScanY[2];
                dinFeedScan3Z.Value = APickPutPara.FeedScanZ[2];
''')

# 4) GetParaFromUI 追加
rep('''            RecordParamChange("A1上料工位—G2上料R", _para.G2PutR, (double)din_G2PutR.Value,
                val => _para.G2PutR = val);
        }
''',
'''            RecordParamChange("A1上料工位—G2上料R", _para.G2PutR, (double)din_G2PutR.Value,
                val => _para.G2PutR = val);

            //===== 2026-12-29 新增：取放料 A 侧参数（PickPutPara.ini [APickPutPara]）写回静态参数（有变化才记修改记录）=====
            APickPutPara.EnsureArrays();
            RecordParamChange("取放料—外壳取料Z", APickPutPara.PickShellZ, (double)dinA_外壳取料Z.Value,
                val => APickPutPara.PickShellZ = val);
            RecordParamChange("取放料—G2取料Z", APickPutPara.PickG2Z, (double)dinA_G2取料Z.Value,
                val => APickPutPara.PickG2Z = val);
            RecordParamChange("取放料—G3取料Z", APickPutPara.PickG3Z, (double)dinA_G3取料Z.Value,
                val => APickPutPara.PickG3Z = val);
            RecordParamChange("取放料—外壳取料R", APickPutPara.PickShellR, (double)dinA_外壳取料R.Value,
                val => APickPutPara.PickShellR = val);
            RecordParamChange("取放料—G2取料R", APickPutPara.PickG2R, (double)dinA_G2取料R.Value,
                val => APickPutPara.PickG2R = val);
            RecordParamChange("取放料—G3取料R", APickPutPara.PickG3R, (double)dinA_G3取料R.Value,
                val => APickPutPara.PickG3R = val);

            //上料三吸头下相机拍照位（拍照Z / 拍照R）
            RecordArrayChange("取放料—上料夹爪拍照Z", APickPutPara.FeedDownPhotoZ, 0, (double)dinFeed1Z.Value);
            RecordArrayChange("取放料—上料夹爪拍照R", APickPutPara.FeedDownPhotoR, 0, (double)dinFeed1R.Value);
            RecordArrayChange("取放料—上料G2吸头拍照Z", APickPutPara.FeedDownPhotoZ, 1, (double)dinFeed2Z.Value);
            RecordArrayChange("取放料—上料G2吸头拍照R", APickPutPara.FeedDownPhotoR, 1, (double)dinFeed2R.Value);
            RecordArrayChange("取放料—上料G3吸头拍照Z", APickPutPara.FeedDownPhotoZ, 2, (double)dinFeed3Z.Value);
            RecordArrayChange("取放料—上料G3吸头拍照R", APickPutPara.FeedDownPhotoR, 2, (double)dinFeed3R.Value);

            //上料扫码位（X / Y / Z）
            RecordArrayChange("取放料—上料夹爪扫码X", APickPutPara.FeedScanX, 0, (double)dinFeedScan1X.Value);
            RecordArrayChange("取放料—上料夹爪扫码Y", APickPutPara.FeedScanY, 0, (double)dinFeedScan1Y.Value);
            RecordArrayChange("取放料—上料夹爪扫码Z", APickPutPara.FeedScanZ, 0, (double)dinFeedScan1Z.Value);
            RecordArrayChange("取放料—上料G2吸头扫码X", APickPutPara.FeedScanX, 1, (double)dinFeedScan2X.Value);
            RecordArrayChange("取放料—上料G2吸头扫码Y", APickPutPara.FeedScanY, 1, (double)dinFeedScan2Y.Value);
            RecordArrayChange("取放料—上料G2吸头扫码Z", APickPutPara.FeedScanZ, 1, (double)dinFeedScan2Z.Value);
            RecordArrayChange("取放料—上料G3吸头扫码X", APickPutPara.FeedScanX, 2, (double)dinFeedScan3X.Value);
            RecordArrayChange("取放料—上料G3吸头扫码Y", APickPutPara.FeedScanY, 2, (double)dinFeedScan3Y.Value);
            RecordArrayChange("取放料—上料G3吸头扫码Z", APickPutPara.FeedScanZ, 2, (double)dinFeedScan3Z.Value);
        }
''')

# 5) timer1 追加到位高亮
rep("                lbl_Header_G2PutR.BackColor = IsPositionMatched(MainData.LeftCarryR3, (double)din_G2PutR.Value) ? Color.LightGreen : Color.Transparent;\n",
    "                lbl_Header_G2PutR.BackColor = IsPositionMatched(MainData.LeftCarryR3, (double)din_G2PutR.Value) ? Color.LightGreen : Color.Transparent;\n\n                //===== 2026-12-29 新增：取放料 A 侧参数表头到位高亮 =====\n                ShowInPosState();\n")

# 6) 保存时一并写 PickPutPara.ini
rep("                GetParaFromUI();\n                _para.WritePara(CPath.StationParaFilePath);\n                C_MessageBoxTimeOut.Show(\"参数保存成功\", \"提示\", 700);\n",
'''                GetParaFromUI();
                _para.WritePara(CPath.StationParaFilePath);

                //===== 2026-12-29 新增：取放料 A 侧参数（PickPutPara.ini）随本页「保存」一起写盘 =====
                if (!string.IsNullOrEmpty(CPath.TrayParaFolderPath))
                {
                    if (!PickPutParaFile.Write(CPath.TrayParaFolderPath))
                    {
                        _mainForm?.ShowMessage("取放料参数保存失败，详见日志！", 0);
                        return;
                    }
                }
                ShowParaToUI();   //===== 2026-12-29 新增：保存后回显一次（与原取放料页一致）=====
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
''')

# 7) 类末尾追加大块
BIG = r'''
        #region 取放料参数（A 侧，PickPutPara.ini）——2026-12-29 从 Form_PickPutPara 迁移到 A1 页

        //===== 2026-12-29 新增：本 region 由 Form_PickPutPara.cs 搬来（只留 A 侧），
        //      取放料参数页签已删除，A 侧 3 张表（左侧取放料Z/R、左侧下相机拍照位、左侧上料扫码位）
        //      放到 A1 参数页，调试时 A1 参数与取放料参数一屏可见；
        //      参数对象仍是 APickPutPara（PickPutPara.ini [APickPutPara] 段），经本页「保存」写盘 =====

        /// <summary>轴对象没给容差时的默认到位容差（mm）</summary>
        private const double DefaultPosToleranceMm = 0.05;
        /// <summary>R 轴/电爪旋转没给容差时的默认到位容差（°）</summary>
        private const double DefaultPosToleranceDeg = 1.0;

        /// <summary>一个参数框的绑定：执行器（轴 YKAxis / 电爪旋转 YKGripperRot）+ 名称 + 表头 + 是否角度</summary>
        private sealed class AxisBind
        {
            public YKAxis Axis;
            public YKGripperRot Grip;
            public string Desc;
            public DevComponents.DotNetBar.LabelX Header;
            public bool IsRotate;

            public bool Valid { get { return Axis != null || Grip != null; } }

            public double NowPos
            {
                get { return Axis != null ? Axis.m_NowPosMm : (Grip != null ? Grip.m_NowPosMm : 0); }
            }

            public double AllowDeviation
            {
                get
                {
                    double d = Axis != null ? Axis.m_AllowDeviation : (Grip != null ? Grip.m_AllowDeviation : 0);
                    if (d > 0) return d;
                    return IsRotate ? DefaultPosToleranceDeg : DefaultPosToleranceMm;
                }
            }

            public string AxisText
            {
                get
                {
                    if (Axis != null) return $"{Axis.m_strName}[{Axis.m_AxisID}]";
                    if (Grip != null) return $"{Grip.m_strName}[{Grip.m_AxisID}]";
                    return "（未绑定）";
                }
            }

            public string UnitText { get { return IsRotate ? "°" : "mm"; } }

            public void MoveAbs(double pos)
            {
                if (Axis != null) Axis.MoveAbsPosBaseManual(pos);
                else if (Grip != null) Grip.MoveAbsPosBaseManual(pos);
            }
        }

        private Dictionary<DevComponents.Editors.DoubleInput, AxisBind> _bind;

        private void InitAxisBinding()
        {
            APickPutPara.EnsureArrays();
            _bind = new Dictionary<DevComponents.Editors.DoubleInput, AxisBind>();

            //==================== 左侧取放料 Z（左搬运 Z2~Z4）====================
            //流程 GetHeadZ：外壳→Z2、G2→Z3、G3→Z4
            Bind(dinA_外壳取料Z, lblA_外壳取料Z, MainData.LeftCarryZ2, "外壳取料Z");
            Bind(dinA_G2取料Z, lblA_G2取料Z, MainData.LeftCarryZ3, "G2取料Z");
            Bind(dinA_G3取料Z, lblA_G3取料Z, MainData.LeftCarryZ4, "G3取料Z");

            //==================== 左侧取料 R ====================
            //流程 GetHeadR：外壳=左搬运电爪R（电爪旋转）、G2=R3、G3=R4
            BindGripR(dinA_外壳取料R, lblA_外壳取料R, MainData.LeftCarryGripperR, "外壳取料R");
            BindRot(dinA_G2取料R, lblA_G2取料R, MainData.LeftCarryR3, "G2取料R");
            BindRot(dinA_G3取料R, lblA_G3取料R, MainData.LeftCarryR4, "G3取料R");

            //==================== 上料吸嘴拍照位（Z + 拍照R）====================
            //流程 TrayDownPhotoStep：X/Y = 旋转中心页 RPhototX/Y（本页不设），Z = 该吸头的搬运 Z
            Bind(dinFeed1Z, lblFeed1Z, MainData.LeftCarryZ2, "上料夹爪拍照Z");
            BindGripR(dinFeed1R, lblFeed1R, MainData.LeftCarryGripperR, "上料夹爪拍照R");
            Bind(dinFeed2Z, lblFeed2Z, MainData.LeftCarryZ3, "上料G2吸头拍照Z");
            BindRot(dinFeed2R, lblFeed2R, MainData.LeftCarryR3, "上料G2吸头拍照R");
            Bind(dinFeed3Z, lblFeed3Z, MainData.LeftCarryZ4, "上料G3吸头拍照Z");
            BindRot(dinFeed3R, lblFeed3R, MainData.LeftCarryR4, "上料G3吸头拍照R");

            //==================== 上料吸嘴扫码位（左扫码枪 X/Y + 吸头 Z）====================
            //流程 TrayPickScan：X/Y = LeftScanX/LeftScanY，Z = 该吸头下探的扫码高度
            Bind(dinFeedScan1X, lblFeedScan1X, MainData.LeftScanX, "上料夹爪扫码X");
            Bind(dinFeedScan1Y, lblFeedScan1Y, MainData.LeftScanY, "上料夹爪扫码Y");
            Bind(dinFeedScan1Z, lblFeedScan1Z, MainData.LeftCarryZ2, "上料夹爪扫码Z");
            Bind(dinFeedScan2X, lblFeedScan2X, MainData.LeftScanX, "上料G2吸头扫码X");
            Bind(dinFeedScan2Y, lblFeedScan2Y, MainData.LeftScanY, "上料G2吸头扫码Y");
            Bind(dinFeedScan2Z, lblFeedScan2Z, MainData.LeftCarryZ3, "上料G2吸头扫码Z");
            Bind(dinFeedScan3X, lblFeedScan3X, MainData.LeftScanX, "上料G3吸头扫码X");
            Bind(dinFeedScan3Y, lblFeedScan3Y, MainData.LeftScanY, "上料G3吸头扫码Y");
            Bind(dinFeedScan3Z, lblFeedScan3Z, MainData.LeftCarryZ4, "上料G3吸头扫码Z");

            ApplyAxisBindToUi();
        }

        private void Bind(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKAxis axis, string desc)
        {
            _bind[din] = new AxisBind { Axis = axis, Desc = desc, Header = lbl };
        }

        /// <summary>绑定到 R 旋转轴（R3/R4），单位 °</summary>
        private void BindRot(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKAxis axis, string desc)
        {
            _bind[din] = new AxisBind { Axis = axis, Desc = desc, Header = lbl, IsRotate = true };
        }

        /// <summary>绑定到电爪旋转（外壳夹爪），单位 °</summary>
        private void BindGripR(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKGripperRot grip, string desc)
        {
            _bind[din] = new AxisBind { Grip = grip, Desc = desc, Header = lbl, IsRotate = true };
        }

        private bool TryGetBind(DevComponents.Editors.DoubleInput din, out AxisBind bind)
        {
            bind = null;
            return _bind != null && din != null && _bind.TryGetValue(din, out bind);
        }

        /// <summary>把绑定关系写到界面上：表头悬停提示 + 表头字体颜色</summary>
        private void ApplyAxisBindToUi()
        {
            if (_bind == null) return;

            foreach (KeyValuePair<DevComponents.Editors.DoubleInput, AxisBind> kv in _bind)
            {
                AxisBind bind = kv.Value;
                if (bind.Header == null) continue;

                if (!bind.Valid)
                {
                    bind.Header.ForeColor = Color.DimGray;
                    continue;
                }

                bind.Header.ForeColor = Color.FromArgb(0, 51, 102);
                if (toolTip1 != null)
                {
                    toolTip1.SetToolTip(bind.Header,
                        $"{bind.Desc} → 执行器：{bind.AxisText}（{bind.UnitText}）\r\n" +
                        "点标题：该轴走到此值\r\n点「写入」：取该轴当前位置");
                }
            }
        }

        /// <summary>点表头：把该参数框数值对应的绑定执行器走到该位置（弹确认框）</summary>
        private void MoveAxisTo(DevComponents.Editors.DoubleInput din)
        {
            AxisBind bind;
            if (!TryGetBind(din, out bind) || !bind.Valid)
            {
                MessageBox.Show(this, "该参数还没有绑定轴，无法移动！", "提示");
                return;
            }
            if (!BaseConditon()) return;

            double dTar = (double)din.Value;
            if (MessageBox.Show(this, $"确定让【{bind.AxisText}】移动到【{bind.Desc}】（{dTar:F3} {bind.UnitText}）？",
                    "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            bind.MoveAbs(dTar);
        }

        /// <summary>点「写入」：把该参数框更新为绑定执行器的当前位置（只改界面，点「保存」才写文件）</summary>
        private void WriteAxisPosTo(DevComponents.Editors.DoubleInput din)
        {
            AxisBind bind;
            if (!TryGetBind(din, out bind) || !bind.Valid)
            {
                MessageBox.Show(this, "该参数还没有绑定轴，取不到位置！", "提示");
                return;
            }
            if (!MainData.MotionCard0.m_bInitOK)
            {
                MessageBox.Show(this, "控制卡未连上，取不到轴当前位置！", "提示");
                return;
            }

            double dNow = bind.NowPos;
            if (MessageBox.Show(this, $"确认把【{bind.Desc}】更新为【{bind.AxisText}】的当前位置（{dNow:F3} {bind.UnitText}）吗？\r\n（只改界面，点“保存”才写文件）",
                    "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }

            din.Value = dNow;
        }

        /// <summary>数组参数按下标写回，值没变不记变更</summary>
        private void RecordArrayChange(string paramName, double[] arValue, int index, double newVal)
        {
            if (Math.Abs(arValue[index] - newVal) > 0.000001)
            {
                Form_Main.Instance().AddModifyRecord(paramName, arValue[index].ToString("0.000"), newVal.ToString("0.000"));
                arValue[index] = newVal;
            }
        }

        //==================== 表头点击（执行器走到该参数位置）====================
        private void lblA_外壳取料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_外壳取料Z); }
        private void lblA_G2放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G2取料Z); }
        private void lblA_G3放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G3取料Z); }
        private void lblA_外壳取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_外壳取料R); }
        private void lblA_G2取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G2取料R); }
        private void lblA_G3取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G3取料R); }

        private void lblFeed1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed1Z); }
        private void lblFeed1R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed1R); }
        private void lblFeed2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed2Z); }
        private void lblFeed2R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed2R); }
        private void lblFeed3Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed3Z); }
        private void lblFeed3R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed3R); }

        private void lblFeedScan1X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1X); }
        private void lblFeedScan1Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1Y); }
        private void lblFeedScan1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1Z); }
        private void lblFeedScan2X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2X); }
        private void lblFeedScan2Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2Y); }
        private void lblFeedScan2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2Z); }
        private void lblFeedScan3X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3X); }
        private void lblFeedScan3Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3Y); }
        private void lblFeedScan3Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3Z); }

        //==================== 写入按钮（取执行器当前位置填入参数框）====================
        private void btA_外壳取料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_外壳取料Z); }
        private void btA_G2放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G2取料Z); }
        private void btA_G3放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G3取料Z); }
        private void btA_外壳取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_外壳取料R); }
        private void btA_G2取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G2取料R); }
        private void btA_G3取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G3取料R); }

        private void btFeed1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed1Z); }
        private void btFeed1R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed1R); }
        private void btFeed2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed2Z); }
        private void btFeed2R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed2R); }
        private void btFeed3Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed3Z); }
        private void btFeed3R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed3R); }

        private void btFeedScan1X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1X); }
        private void btFeedScan1Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1Y); }
        private void btFeedScan1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1Z); }
        private void btFeedScan2X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2X); }
        private void btFeedScan2Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2Y); }
        private void btFeedScan2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2Z); }
        private void btFeedScan3X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3X); }
        private void btFeedScan3Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3Y); }
        private void btFeedScan3Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3Z); }

        //==================== 到位高亮（执行器停在该参数位置上，表头变绿）====================
        private void ShowInPosState()
        {
            if (_bind == null) return;

            foreach (KeyValuePair<DevComponents.Editors.DoubleInput, AxisBind> kv in _bind)
            {
                AxisBind bind = kv.Value;
                if (bind.Header == null) continue;
                SetLabelInPos(bind.Header, bind.Valid && IsAxisAt(bind, (double)kv.Key.Value));
            }
        }

        private static bool IsAxisAt(AxisBind bind, double tarPos)
        {
            if (bind == null || !bind.Valid) return false;
            return Math.Abs(bind.NowPos - tarPos) <= bind.AllowDeviation;
        }

        private static void SetLabelInPos(DevComponents.DotNetBar.LabelX lbl, bool bInPos)
        {
            if (lbl == null) return;
            Color back = bInPos ? Color.LightGreen : Color.Transparent;
            if (lbl.BackColor != back)
            {
                lbl.BackColor = back;
            }
        }
        #endregion
'''

i = t.rfind("    }\n}")
assert i > 0
t = t[:i] + BIG.lstrip("\n") + "\n" + t[i:]

io.open(P, "w", encoding="utf-8-sig", newline="").write(t.replace("\n", nl))
print("A1 cs patched, lines:", t.count("\n") + 1)
