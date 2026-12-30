# -*- coding: utf-8 -*-
import io

P = r"MainCode/03—FormStation/MovePara/FormABStationPara/Form_B1FeedPos.cs"
t = io.open(P, encoding="utf-8-sig").read()
nl = "\r\n" if "\r\n" in t else "\n"
t = t.replace("\r\n", "\n")

def rep(old, new, cnt=1):
    global t
    assert t.count(old) == cnt, "anchor count=%d for: %r" % (t.count(old), old[:80])
    t = t.replace(old, new)

rep("using MotionCardDll.YK;\nusing System;\nusing System.Drawing;",
    "using MotionCardDll.YK;\nusing System;\nusing System.Collections.Generic;\nusing System.Drawing;")

rep("            InitializeComponent();\n            _mainForm = mainForm;\n",
    "            InitializeComponent();\n            _mainForm = mainForm;\n            InitAxisBinding();   //===== 2026-12-29 新增：取放料 B 侧参数表绑定 =====\n")
rep("            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;\n",
    "            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;\n            InitAxisBinding();   //===== 2026-12-29 新增：取放料 B 侧参数表绑定 =====\n")

rep("                din_G2PutR.Value = _para.G2PutR;\n",
'''                din_G2PutR.Value = _para.G2PutR;

                //===== 2026-12-29 新增：取放料 B 侧参数（PickPutPara.ini [BPickPutPara]，原 Form_PickPutPara 页 B 侧三张表）=====
                BPickPutPara.EnsureArrays();
                dinB_G3放料Z.Value = BPickPutPara.G3PutZ;
                dinB_成品放料Z.Value = BPickPutPara.ProPutZ;
                dinB_盖子取料Z.Value = BPickPutPara.PickCapZ;
                //放料R 不单独设：G3放料R = 下拍照位 G3吸头(0) 的拍照R；成品放料R = 下拍照位 夹爪(1) 的拍照R（只读镜像）
                dinB_G3放料R.Value = BPickPutPara.UnFeedDownPhotoR[0];
                dinB_成品放料R.Value = BPickPutPara.UnFeedDownPhotoR[1];
                dinB_盖子取料R.Value = BPickPutPara.PickCapR;
                //下料三吸头的下相机拍照位（下标 0~2 = G3吸头 / 夹爪 / 盖子吸嘴），X/Y 取自旋转中心页，这里只设 Z/R
                dinUnFeed1Z.Value = BPickPutPara.UnFeedDownPhotoZ[0];
                dinUnFeed1R.Value = BPickPutPara.UnFeedDownPhotoR[0];
                dinUnFeed2Z.Value = BPickPutPara.UnFeedDownPhotoZ[1];
                dinUnFeed2R.Value = BPickPutPara.UnFeedDownPhotoR[1];
                dinUnFeed3Z.Value = BPickPutPara.UnFeedDownPhotoZ[2];
                dinUnFeed3R.Value = BPickPutPara.UnFeedDownPhotoR[2];
                //下料扫码位（下标 0 = G3吸头 / 1 = 夹爪，盖子吸嘴不扫码）
                dinUnFeedScan1X.Value = BPickPutPara.UnFeedScanX[0];
                dinUnFeedScan1Y.Value = BPickPutPara.UnFeedScanY[0];
                dinUnFeedScan1Z.Value = BPickPutPara.UnFeedScanZ[0];
                dinUnFeedScan2X.Value = BPickPutPara.UnFeedScanX[1];
                dinUnFeedScan2Y.Value = BPickPutPara.UnFeedScanY[1];
                dinUnFeedScan2Z.Value = BPickPutPara.UnFeedScanZ[1];
''')

rep('''            RecordParamChange("B1上料工位—G2放料R", _para.G2PutR, (double)din_G2PutR.Value,
                val => _para.G2PutR = val);
        }
''',
'''            RecordParamChange("B1上料工位—G2放料R", _para.G2PutR, (double)din_G2PutR.Value,
                val => _para.G2PutR = val);

            //===== 2026-12-29 新增：取放料 B 侧参数（PickPutPara.ini [BPickPutPara]）写回静态参数（有变化才记修改记录）=====
            BPickPutPara.EnsureArrays();
            RecordParamChange("取放料—G3放料Z(B侧)", BPickPutPara.G3PutZ, (double)dinB_G3放料Z.Value,
                val => BPickPutPara.G3PutZ = val);
            RecordParamChange("取放料—成品放料Z", BPickPutPara.ProPutZ, (double)dinB_成品放料Z.Value,
                val => BPickPutPara.ProPutZ = val);
            RecordParamChange("取放料—盖子取料Z", BPickPutPara.PickCapZ, (double)dinB_盖子取料Z.Value,
                val => BPickPutPara.PickCapZ = val);
            //G3放料R / 成品放料R 是只读镜像（= 下拍照R），不在这里写
            RecordParamChange("取放料—盖子取料R", BPickPutPara.PickCapR, (double)dinB_盖子取料R.Value,
                val => BPickPutPara.PickCapR = val);

            //下料三吸头下相机拍照位（拍照Z / 拍照R）
            RecordArrayChange("取放料—下料G3吸头拍照Z", BPickPutPara.UnFeedDownPhotoZ, 0, (double)dinUnFeed1Z.Value);
            RecordArrayChange("取放料—下料G3吸头拍照R", BPickPutPara.UnFeedDownPhotoR, 0, (double)dinUnFeed1R.Value);
            RecordArrayChange("取放料—下料夹爪拍照Z", BPickPutPara.UnFeedDownPhotoZ, 1, (double)dinUnFeed2Z.Value);
            RecordArrayChange("取放料—下料夹爪拍照R", BPickPutPara.UnFeedDownPhotoR, 1, (double)dinUnFeed2R.Value);
            RecordArrayChange("取放料—下料盖子吸嘴拍照Z", BPickPutPara.UnFeedDownPhotoZ, 2, (double)dinUnFeed3Z.Value);
            RecordArrayChange("取放料—下料盖子吸嘴拍照R", BPickPutPara.UnFeedDownPhotoR, 2, (double)dinUnFeed3R.Value);

            //下料扫码位（X / Y / Z，只 G3吸头 / 夹爪）
            RecordArrayChange("取放料—下料G3吸头扫码X", BPickPutPara.UnFeedScanX, 0, (double)dinUnFeedScan1X.Value);
            RecordArrayChange("取放料—下料G3吸头扫码Y", BPickPutPara.UnFeedScanY, 0, (double)dinUnFeedScan1Y.Value);
            RecordArrayChange("取放料—下料G3吸头扫码Z", BPickPutPara.UnFeedScanZ, 0, (double)dinUnFeedScan1Z.Value);
            RecordArrayChange("取放料—下料夹爪扫码X", BPickPutPara.UnFeedScanX, 1, (double)dinUnFeedScan2X.Value);
            RecordArrayChange("取放料—下料夹爪扫码Y", BPickPutPara.UnFeedScanY, 1, (double)dinUnFeedScan2Y.Value);
            RecordArrayChange("取放料—下料夹爪扫码Z", BPickPutPara.UnFeedScanZ, 1, (double)dinUnFeedScan2Z.Value);

            //放料R 运行期直接用该头下拍照R，这里把两个只读字段同步成同一个值，ini 里能对上
            BPickPutPara.G3PutR = BPickPutPara.UnFeedDownPhotoR[0];
            BPickPutPara.ProPutR = BPickPutPara.UnFeedDownPhotoR[1];
        }
''')

rep("                lbl_Header_GripClosePos.BackColor = IsPositionMatched(MainData.RightCarryGripper, (double)din_GripClosePos.Value) ? Color.LightGreen : Color.Transparent;\n",
    "                lbl_Header_GripClosePos.BackColor = IsPositionMatched(MainData.RightCarryGripper, (double)din_GripClosePos.Value) ? Color.LightGreen : Color.Transparent;\n\n                //===== 2026-12-29 新增：取放料 B 侧参数表头到位高亮 =====\n                ShowInPosState();\n")

rep("                GetParaFromUI();\n                _para.WritePara(CPath.StationParaFilePath);\n                C_MessageBoxTimeOut.Show(\"参数保存成功\", \"提示\", 700);\n",
'''                GetParaFromUI();
                _para.WritePara(CPath.StationParaFilePath);

                //===== 2026-12-29 新增：取放料 B 侧参数（PickPutPara.ini）随本页「保存」一起写盘 =====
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

BIG = r'''
        #region 取放料参数（B 侧，PickPutPara.ini）——2026-12-29 从 Form_PickPutPara 迁移到 B1 页

        //===== 2026-12-29 新增：本 region 由 Form_PickPutPara.cs 搬来（只留 B 侧），
        //      取放料参数页签已删除，B 侧 3 张表（右侧取放料Z/R、右侧下相机拍照位、右侧下料扫码位）
        //      放到 B1 参数页，调试时 B1 参数与取放料参数一屏可见；
        //      参数对象仍是 BPickPutPara（PickPutPara.ini [BPickPutPara] 段），经本页「保存」写盘 =====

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
            BPickPutPara.EnsureArrays();
            _bind = new Dictionary<DevComponents.Editors.DoubleInput, AxisBind>();

            //==================== 右侧取放料 Z（右搬运 Z1~Z3）====================
            //流程：Z1=G3吸头（从中转盘取 / 往成品盘放）、Z2=夹爪（成品下料）、Z3=盖子吸嘴（底盖上料）
            Bind(dinB_G3放料Z, lblB_G3放料Z, MainData.RightCarryZ1, "G3放料Z");
            Bind(dinB_成品放料Z, lblB_成品放料Z, MainData.RightCarryZ2, "成品放料Z");
            Bind(dinB_盖子取料Z, lblB_盖子取料Z, MainData.RightCarryZ3, "盖子取料Z");

            //==================== 右侧 R ====================
            //盖子取料R = 右搬运R3；G3放料R / 成品放料R 是只读镜像（= 该头下拍照R），不绑定
            BindRot(dinB_盖子取料R, lblB_盖子取料R, MainData.RightCarryR3, "盖子取料R");

            //==================== 下料吸嘴拍照位（Z + 拍照R）====================
            //流程：X/Y = 旋转中心页 RPhototX/Y（本页不设）；Z1=G3吸头、Z2=夹爪、Z3=盖子吸嘴
            Bind(dinUnFeed1Z, lblUnFeed1Z, MainData.RightCarryZ1, "下料G3吸头拍照Z");
            BindRot(dinUnFeed1R, lblUnFeed1R, MainData.RightCarryR1, "下料G3吸头拍照R");
            Bind(dinUnFeed2Z, lblUnFeed2Z, MainData.RightCarryZ2, "下料夹爪拍照Z");
            BindGripR(dinUnFeed2R, lblUnFeed2R, MainData.RightCarryGripperR, "下料夹爪拍照R");
            Bind(dinUnFeed3Z, lblUnFeed3Z, MainData.RightCarryZ3, "下料盖子吸嘴拍照Z");
            BindRot(dinUnFeed3R, lblUnFeed3R, MainData.RightCarryR3, "下料盖子吸嘴拍照R");

            //==================== 下料吸嘴扫码位（右扫码枪 X/Y + 吸头 Z）====================
            //流程：X/Y = RightScanX/RightScanY；Z1=G3吸头、Z2=夹爪（盖子吸嘴不扫码）
            Bind(dinUnFeedScan1X, lblUnFeedScan1X, MainData.RightScanX, "下料G3吸头扫码X");
            Bind(dinUnFeedScan1Y, lblUnFeedScan1Y, MainData.RightScanY, "下料G3吸头扫码Y");
            Bind(dinUnFeedScan1Z, lblUnFeedScan1Z, MainData.RightCarryZ1, "下料G3吸头扫码Z");
            Bind(dinUnFeedScan2X, lblUnFeedScan2X, MainData.RightScanX, "下料夹爪扫码X");
            Bind(dinUnFeedScan2Y, lblUnFeedScan2Y, MainData.RightScanY, "下料夹爪扫码Y");
            Bind(dinUnFeedScan2Z, lblUnFeedScan2Z, MainData.RightCarryZ2, "下料夹爪扫码Z");

            ApplyAxisBindToUi();
        }

        private void Bind(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKAxis axis, string desc)
        {
            _bind[din] = new AxisBind { Axis = axis, Desc = desc, Header = lbl };
        }

        /// <summary>绑定到 R 旋转轴（R1/R3），单位 °</summary>
        private void BindRot(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKAxis axis, string desc)
        {
            _bind[din] = new AxisBind { Axis = axis, Desc = desc, Header = lbl, IsRotate = true };
        }

        /// <summary>绑定到电爪旋转（成品夹爪），单位 °</summary>
        private void BindGripR(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKGripperRot grip, string desc)
        {
            _bind[din] = new AxisBind { Grip = grip, Desc = desc, Header = lbl, IsRotate = true };
        }

        private bool TryGetBind(DevComponents.Editors.DoubleInput din, out AxisBind bind)
        {
            bind = null;
            return _bind != null && din != null && _bind.TryGetValue(din, out bind);
        }

        /// <summary>把绑定关系写到界面上：表头悬停提示 + 表头字体颜色（未绑定执行器的显示成灰色）</summary>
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
        private void lblB_G3放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinB_G3放料Z); }
        private void lblB_成品放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinB_成品放料Z); }
        private void lblB_盖子取料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinB_盖子取料Z); }
        private void lblB_盖子取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinB_盖子取料R); }

        private void lblUnFeed1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed1Z); }
        private void lblUnFeed1R_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed1R); }
        private void lblUnFeed2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed2Z); }
        private void lblUnFeed2R_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed2R); }
        private void lblUnFeed3Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed3Z); }
        private void lblUnFeed3R_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed3R); }

        private void lblUnFeedScan1X_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan1X); }
        private void lblUnFeedScan1Y_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan1Y); }
        private void lblUnFeedScan1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan1Z); }
        private void lblUnFeedScan2X_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan2X); }
        private void lblUnFeedScan2Y_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan2Y); }
        private void lblUnFeedScan2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan2Z); }

        //==================== 写入按钮（取执行器当前位置填入参数框）====================
        private void btB_G3放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinB_G3放料Z); }
        private void btB_成品放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinB_成品放料Z); }
        private void btB_盖子取料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinB_盖子取料Z); }
        private void btB_盖子取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinB_盖子取料R); }

        private void btUnFeed1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed1Z); }
        private void btUnFeed1R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed1R); }
        private void btUnFeed2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed2Z); }
        private void btUnFeed2R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed2R); }
        private void btUnFeed3Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed3Z); }
        private void btUnFeed3R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed3R); }

        private void btUnFeedScan1X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan1X); }
        private void btUnFeedScan1Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan1Y); }
        private void btUnFeedScan1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan1Z); }
        private void btUnFeedScan2X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan2X); }
        private void btUnFeedScan2Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan2Y); }
        private void btUnFeedScan2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan2Z); }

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
print("B1 cs patched, lines:", t.count("\n") + 1)
