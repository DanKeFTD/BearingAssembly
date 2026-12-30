# -*- coding: utf-8 -*-
"""
2026-12-06 第二批：Form_DispensTeach「更新当前位置」+ 嵌入轴操作窗

1) Form_DispensTeach.cs：
   - 新增 #region：轴操作窗嵌入（Form_AxisControlDefine → panel2）、5 个「更新」按钮的事件绑定、
     取 X/Y 当前坐标的辅助方法、按钮处理函数
   - Form_Load 里调用 InitTeachButtons()
   - btn_测试_圆定位_上方_Click 成功时记下吸嘴中心，供「更新图像坐标」用
2) Form_Main.cs：创建三个点胶示教页后，BindAxis(...) 传入本工位轴数组 + X/Y 轴
"""

P_TEACH = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1206\MainCode\05—FormCalibration\DispenseTeach\Form_DispensTeach.cs"
P_MAIN = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1206\MainCode\02—FormMain\Form_Main.cs"


def load(p):
    b = open(p, 'rb').read()
    assert b[:3] == b'\xef\xbb\xbf', p + " 不是 UTF-8 BOM"
    return b.decode('utf-8-sig')


def save(p, s):
    open(p, 'wb').write(b'\xef\xbb\xbf' + s.encode('utf-8'))


def once(s, old, new):
    if old not in s:
        raise SystemExit("锚点未找到: " + old[:70])
    if s.count(old) != 1:
        raise SystemExit("锚点不唯一(%d): %s" % (s.count(old), old[:70]))
    return s.replace(old, new, 1)


def insert_before(s, anchor, block):
    if s.count(anchor) != 1:
        raise SystemExit("锚点不唯一(%d): %s" % (s.count(anchor), anchor[:70]))
    return s.replace(anchor, block + anchor, 1)


def insert_after(s, anchor, block):
    if s.count(anchor) != 1:
        raise SystemExit("锚点不唯一(%d): %s" % (s.count(anchor), anchor[:70]))
    return s.replace(anchor, anchor + block, 1)


# ============================ 1. Form_DispensTeach.cs ============================
t = load(P_TEACH)

# 1.1 Form_Load 里挂按钮事件
t = once(t,
         "            this.InitTeachGrid();\r\n",
         "            //===== 2026-12-06 新增：把 5 个「更新」按钮接到代码里（Designer 里一直没绑 Click，"
         "点了没反应）=====\r\n"
         "            this.InitTeachButtons();\r\n"
         "            this.InitTeachGrid();\r\n")

# 1.2 「测试」成功时记下吸嘴中心，供「更新图像坐标」用
t = insert_after(t,
                 '                    TrayCamHW.WriteString("吸嘴中心：" + "   ImgX:" + hv_Parameter[1].D.ToString("0.000")'
                 ' + "   ImgY:" + hv_Parameter[0].D.ToString("0.000"));\r\n',
                 "\r\n"
                 "                    //===== 2026-12-06 新增：把这次量到的吸嘴中心存下来，"
                 "「更新图像坐标」按钮直接取用 =====\r\n"
                 "                    //      hv_Parameter[1] = 列(Col) = 图像 X，hv_Parameter[0] = 行(Row) = 图像 Y\r\n"
                 "                    m_dLastNozzleImgX = hv_Parameter[1].D;\r\n"
                 "                    m_dLastNozzleImgY = hv_Parameter[0].D;\r\n"
                 "                    m_bHasLastNozzle = true;\r\n")

# 1.3 在「上方相机操作」region 之前插入新 region
NEW_REGION = """        #region ====================== 轴操作窗 + 更新当前位置（2026-12-06 新增）======================
        // 【为什么要新加这一块】
        //  Designer 里「上方示教拍照位 X/Y」「针头示教位 X/Y」这 4 个「更新」按钮，以及「更新图像坐标」，
        //  一直都没有绑 Click 事件（Form_DispensTeach.Designer.cs 里找不到 += new EventHandler），点了没反应。
        //  这里统一在代码里绑（和 dgv_A3 的 DataError / SelectionChanged 一个套路），不去改 Designer.cs。
        //
        // 【轴从哪来】
        //  public AxisX / AxisY 以前声明了但从来没赋过值（Form_Main 建窗体时没传），
        //  现在由 Form_Main.initCallbForm() 调 BindAxis(...) 传进来：
        //    A3 涂脂示教 → MainData.A3AxisArry（左下层涂脂 X/Y）
        //    A6 涂脂示教 → MainData.A6AxisArry（左上层涂脂 X/Y）
        //    B6 点胶示教 → MainData.B6AxisArry（右点胶 X/Y）
        //  同一批轴数组还用来在右侧 panel2 里嵌一个轴操作窗（使能 / Jog / 相对绝对定位），
        //  现场不用来回切页面就能一边 Jog 一边示教。

        /// <summary>嵌在 panel2 里的轴操作窗（本工位 4 支轴）</summary>
        private Form_AxisControlDefine _axisForm = null;

        /// <summary>最近一次「测试」量到的吸嘴中心（图像坐标）</summary>
        private double m_dLastNozzleImgX = 0;
        private double m_dLastNozzleImgY = 0;
        private bool m_bHasLastNozzle = false;

        /// <summary>
        /// 由 Form_Main 创建本页时调用：
        /// axisArry = 本工位全部轴（给右侧轴操作窗用）；axisX / axisY = 取「当前位置」用的两支轴。
        /// </summary>
        public void BindAxis(YKAxis[] axisArry, YKAxis axisX, YKAxis axisY)
        {
            AxisX = axisX;
            AxisY = axisY;

            if (axisArry == null || axisArry.Length == 0) return;
            if (_axisForm != null) return;

            try
            {
                _axisForm = new Form_AxisControlDefine(axisArry);
                _axisForm.TopLevel = false;
                _axisForm.FormBorderStyle = FormBorderStyle.None;
                this.panel2.Controls.Add(_axisForm);
                _axisForm.Location = new Point(
                    Math.Max(0, (this.panel2.Width - _axisForm.Width) / 2),
                    Math.Max(0, (this.panel2.Height - _axisForm.Height) / 2));
                _axisForm.Show();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("点胶示教-轴操作窗嵌入失败", ex);
            }
        }

        /// <summary>5 个「更新」按钮绑事件（先解绑再绑，防止重复进窗口挂两次）</summary>
        private void InitTeachButtons()
        {
            this.btSetPhotoX.Click -= btSetPhotoX_Click;
            this.btSetPhotoX.Click += btSetPhotoX_Click;

            this.btSetPhotoY.Click -= btSetPhotoY_Click;
            this.btSetPhotoY.Click += btSetPhotoY_Click;

            this.btSetTeachX.Click -= btSetTeachX_Click;
            this.btSetTeachX.Click += btSetTeachX_Click;

            this.btSetTeachY.Click -= btSetTeachY_Click;
            this.btSetTeachY.Click += btSetTeachY_Click;

            this.btn_UpdateUpImagex.Click -= btn_UpdateUpImagex_Click;
            this.btn_UpdateUpImagex.Click += btn_UpdateUpImagex_Click;
        }

        /// <summary>
        /// 取 X/Y 轴当前坐标（mm）。
        /// 控制卡没连上 / 设备自动运行中 / 本页没绑轴 都返回 false，并已经弹过提示。
        /// </summary>
        private bool TryGetAxisNowPos(out double dX, out double dY)
        {
            dX = 0;
            dY = 0;

            if (!BaseConditon()) return false;              // 里面已提示：控制卡未连 / 自动运行中

            if (AxisX == null || AxisY == null)
            {
                Form_Main.Instance().ShowMessage("本页没有绑定「" + _para.SecHead + "」的 X/Y 轴，取不到当前位置。");
                return false;
            }

            dX = AxisX.m_NowPosMm;
            dY = AxisY.m_NowPosMm;
            return true;
        }

        /// <summary>「上方示教拍照位X」的更新：把 X 轴现在的位置填进去</summary>
        private void btSetPhotoX_Click(object sender, EventArgs e)
        {
            double dX, dY;
            if (!TryGetAxisNowPos(out dX, out dY)) return;
            dinTeachPhotoX.Value = dX;
        }

        /// <summary>「上方示教拍照位Y」的更新</summary>
        private void btSetPhotoY_Click(object sender, EventArgs e)
        {
            double dX, dY;
            if (!TryGetAxisNowPos(out dX, out dY)) return;
            dinTeachPhotoY.Value = dY;
        }

        /// <summary>「针头示教位X」的更新</summary>
        private void btSetTeachX_Click(object sender, EventArgs e)
        {
            double dX, dY;
            if (!TryGetAxisNowPos(out dX, out dY)) return;
            dinTeachX.Value = dX;
        }

        /// <summary>「针头示教位Y」的更新</summary>
        private void btSetTeachY_Click(object sender, EventArgs e)
        {
            double dX, dY;
            if (!TryGetAxisNowPos(out dX, out dY)) return;
            dinTeachY.Value = dY;
        }

        /// <summary>「更新图像坐标」：取最近一次「测试」量到的吸嘴中心（图像 Row/Col）</summary>
        private void btn_UpdateUpImagex_Click(object sender, EventArgs e)
        {
            if (!m_bHasLastNozzle)
            {
                Form_Main.Instance().ShowMessage("还没有量吸嘴中心，请先点「测试」，再点「更新图像坐标」。");
                return;
            }

            dinTeachUpImageX.Value = m_dLastNozzleImgX;     // 图像 X = 列(Col)
            dinTeachUpImageY.Value = m_dLastNozzleImgY;     // 图像 Y = 行(Row)
        }
        #endregion

"""
t = insert_before(t, "        #region 上方相机操作\r\n", NEW_REGION)

save(P_TEACH, t)
print("Form_DispensTeach.cs OK")

# ============================ 2. Form_Main.cs ============================
m = load(P_MAIN)

old = """            _FormA3DispensTeach = new Form_DispensTeach(MainData.A3DispenseTeach,MainData.AEndCapDispenCamCamDeal);
            _FormA6DispensTeach = new Form_DispensTeach(MainData.A6DispenseTeach, MainData.AG2DispnesCamDeal);
            _FormB6DispensTeach = new Form_DispensTeach(MainData.B6DispenseTeach, MainData.BDispenseCamDeal);
""".replace("\n", "\r\n")

new = """            _FormA3DispensTeach = new Form_DispensTeach(MainData.A3DispenseTeach,MainData.AEndCapDispenCamCamDeal);
            _FormA6DispensTeach = new Form_DispensTeach(MainData.A6DispenseTeach, MainData.AG2DispnesCamDeal);
            _FormB6DispensTeach = new Form_DispensTeach(MainData.B6DispenseTeach, MainData.BDispenseCamDeal);

            //===== 2026-12-06 新增：把本工位的轴传进示教页 =====
            //  以前 Form_DispensTeach 里的 AxisX/AxisY 从来没赋值，所以「更新」按钮取不到当前位置；
            //  现在按工位传「轴数组（给右侧轴操作窗用）+ X/Y 轴（给更新当前位置用）」。
            //  A3 = 左下层涂脂、A6 = 左上层涂脂、B6 = 右点胶，与点胶参数页 DispensePage.BuildAxisArray() 口径一致。
            _FormA3DispensTeach.BindAxis(MainData.A3AxisArry, MainData.LeftDownGreaseX, MainData.LeftDownGreaseY);
            _FormA6DispensTeach.BindAxis(MainData.A6AxisArry, MainData.LeftUpGreaseX, MainData.LeftUpGreaseY);
            _FormB6DispensTeach.BindAxis(MainData.B6AxisArry, MainData.RightGlueX, MainData.RightGlueY);
""".replace("\n", "\r\n")

m = once(m, old, new)
save(P_MAIN, m)
print("Form_Main.cs OK")
