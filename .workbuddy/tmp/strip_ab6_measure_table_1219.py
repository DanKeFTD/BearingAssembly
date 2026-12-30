# -*- coding: utf-8 -*-
# 2026-12-19 A6/B6 工位页：删除 G1「测高」表格（测高X/Y/Z + 移动/写入），并把下方 G2/G3/气缸页签上移
import io, os

root = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程"
base = os.path.join(root, r"MainCode\03—FormStation\MovePara\FormABStationPara")

IDENT = ["tbl_G1", "lbl_G1Title", "lbl_G1Data", "lbl_G1Update",
         "lbl_Header_MeasureX", "lbl_Header_MeasureY", "lbl_Header_MeasureZ",
         "din_MeasureX", "din_MeasureY", "din_MeasureZ",
         "bt_UpDate_MeasureX", "bt_UpDate_MeasureY", "bt_UpDate_MeasureZ"]

MARK = "//===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）====="


def patch_designer(fn):
    f = os.path.join(base, fn)
    lines = io.open(f, "r", encoding="utf-8-sig", newline="").read().split("\r\n")
    out = []
    in_run = False
    cnt = 0
    for l in lines:
        st = l.strip()
        if st == "" or (st.startswith("//") and not in_run):
            out.append(l)
            in_run = False
            continue
        if st.startswith("//"):
            # 已存在的注释行：保持在块内，不重复加 //
            out.append(l)
            continue
        if any(k in l for k in IDENT):
            if not in_run:
                out.append("            " + MARK)
                in_run = True
            out.append("//" + l)
            cnt += 1
        else:
            out.append(l)
            in_run = False
    s = "\r\n".join(out)

    # 版面：G1 删除后 G2/G3/气缸页签整体上移 90
    def rep(old, new):
        nonlocal s
        assert s.count(old) == 1, (fn, old.strip(), s.count(old))
        s = s.replace(old, new)

    mk_g2 = "//===== 2026-12-19 修改：G1 测高表格已删，G2 从 y=188 上移到 y=98（旧位置注释保留）====="
    mk_g3 = "//===== 2026-12-19 修改：G1 测高表格已删，G3 从 y=278 上移到 y=188（旧位置注释保留）====="
    mk_cyl = "//===== 2026-12-19 修改：G1 测高表格已删，气缸页签从 y=368 上移到 y=278（旧位置注释保留）====="
    rep("            this.tbl_G2.Location = new System.Drawing.Point(6, 188);\r\n",
        "            " + mk_g2 + "\r\n"
        "            //this.tbl_G2.Location = new System.Drawing.Point(6, 188);\r\n"
        "            this.tbl_G2.Location = new System.Drawing.Point(6, 98);\r\n")
    rep("            this.tbl_G3.Location = new System.Drawing.Point(6, 278);\r\n",
        "            " + mk_g3 + "\r\n"
        "            //this.tbl_G3.Location = new System.Drawing.Point(6, 278);\r\n"
        "            this.tbl_G3.Location = new System.Drawing.Point(6, 188);\r\n")
    rep("            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);\r\n",
        "            " + mk_cyl + "\r\n"
        "            //this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);\r\n"
        "            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 278);\r\n")

    io.open(f, "w", encoding="utf-8-sig", newline="").write(s)
    print("designer", fn, "commented lines:", cnt)


def patch_cs(fn, sta, axis):
    f = os.path.join(base, fn)
    s = io.open(f, "r", encoding="utf-8-sig", newline="").read()

    def rep(old, new):
        nonlocal s
        assert s.count(old) == 1, (fn, old[:50], s.count(old))
        s = s.replace(old, new)

    # 1) 头部 XML 说明
    rep(
        "    ///   测高X(MeasureX) → %sX\r\n"
        "    ///   测高Y(MeasureY) → %sY\r\n"
        "    ///   测高Z(MeasureZ) → %sZ\r\n" % (axis, axis, axis),
        "    //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（旧说明保留在下面注释里）=====\r\n"
        "//    ///   测高X(MeasureX) → %sX\r\n"
        "//    ///   测高Y(MeasureY) → %sY\r\n"
        "//    ///   测高Z(MeasureZ) → %sZ\r\n" % (axis, axis, axis)
    )

    # 2) ShowParaToUI
    rep(
        "                din_MeasureX.Value = _para.MeasureX;\r\n"
        "                din_MeasureY.Value = _para.MeasureY;\r\n"
        "                din_MeasureZ.Value = _para.MeasureZ;\r\n",
        "                //===== 2026-12-19 修改：『测高』表格已删除，不再刷新测高输入框（旧代码保留在下面注释里）=====\r\n"
        "                //din_MeasureX.Value = _para.MeasureX;\r\n"
        "                //din_MeasureY.Value = _para.MeasureY;\r\n"
        "                //din_MeasureZ.Value = _para.MeasureZ;\r\n"
    )

    # 3) GetParaFromUI
    rep(
        "            RecordParamChange(\"%s—测高X\", _para.MeasureX, (double)din_MeasureX.Value,\r\n"
        "                val => _para.MeasureX = val);\r\n"
        "            RecordParamChange(\"%s—测高Y\", _para.MeasureY, (double)din_MeasureY.Value,\r\n"
        "                val => _para.MeasureY = val);\r\n"
        "            RecordParamChange(\"%s—测高Z\", _para.MeasureZ, (double)din_MeasureZ.Value,\r\n"
        "                val => _para.MeasureZ = val);\r\n" % (sta, sta, sta),
        "            //===== 2026-12-19 修改：『测高』表格已删除，不再从测高输入框收集参数（旧代码保留在下面注释里）=====\r\n"
        "//            RecordParamChange(\"%s—测高X\", _para.MeasureX, (double)din_MeasureX.Value,\r\n"
        "//                val => _para.MeasureX = val);\r\n"
        "//            RecordParamChange(\"%s—测高Y\", _para.MeasureY, (double)din_MeasureY.Value,\r\n"
        "//                val => _para.MeasureY = val);\r\n"
        "//            RecordParamChange(\"%s—测高Z\", _para.MeasureZ, (double)din_MeasureZ.Value,\r\n"
        "//                val => _para.MeasureZ = val);\r\n" % (sta, sta, sta)
    )

    # 4) 点击测高标题移动轴（整段方法）
    rep(
        "        private void lbl_Header_MeasureX_Click(object sender, EventArgs e)\r\n"
        "        {\r\n"
        "            MoveTo(MainData.%sX, din_MeasureX, \"测高X\");\r\n"
        "        }\r\n"
        "\r\n"
        "        private void lbl_Header_MeasureY_Click(object sender, EventArgs e)\r\n"
        "        {\r\n"
        "            MoveTo(MainData.%sY, din_MeasureY, \"测高Y\");\r\n"
        "        }\r\n"
        "\r\n"
        "        private void lbl_Header_MeasureZ_Click(object sender, EventArgs e)\r\n"
        "        {\r\n"
        "            MoveTo(MainData.%sZ, din_MeasureZ, \"测高Z\");\r\n"
        "        }\r\n" % (axis, axis, axis),
        "        //===== 2026-12-19 修改：『测高』表格已删除，测高标题点击移动轴的三个处理一并注释（旧代码保留在下面注释里）=====\r\n"
        "//        private void lbl_Header_MeasureX_Click(object sender, EventArgs e)\r\n"
        "//        {\r\n"
        "//            MoveTo(MainData.%sX, din_MeasureX, \"测高X\");\r\n"
        "//        }\r\n"
        "//\r\n"
        "//        private void lbl_Header_MeasureY_Click(object sender, EventArgs e)\r\n"
        "//        {\r\n"
        "//            MoveTo(MainData.%sY, din_MeasureY, \"测高Y\");\r\n"
        "//        }\r\n"
        "//\r\n"
        "//        private void lbl_Header_MeasureZ_Click(object sender, EventArgs e)\r\n"
        "//        {\r\n"
        "//            MoveTo(MainData.%sZ, din_MeasureZ, \"测高Z\");\r\n"
        "//        }\r\n" % (axis, axis, axis)
    )

    # 5) 测高写入按钮（整段方法）
    rep(
        "        private void bt_UpDate_MeasureX_Click(object sender, EventArgs e)\r\n"
        "        {\r\n"
        "            UpdateFromAxis(din_MeasureX, MainData.%sX, \"测高X\");\r\n"
        "        }\r\n"
        "\r\n"
        "        private void bt_UpDate_MeasureY_Click(object sender, EventArgs e)\r\n"
        "        {\r\n"
        "            UpdateFromAxis(din_MeasureY, MainData.%sY, \"测高Y\");\r\n"
        "        }\r\n"
        "\r\n"
        "        private void bt_UpDate_MeasureZ_Click(object sender, EventArgs e)\r\n"
        "        {\r\n"
        "            UpdateFromAxis(din_MeasureZ, MainData.%sZ, \"测高Z\");\r\n"
        "        }\r\n" % (axis, axis, axis),
        "        //===== 2026-12-19 修改：『测高』表格已删除，测高『写入』按钮的三个处理一并注释（旧代码保留在下面注释里）=====\r\n"
        "//        private void bt_UpDate_MeasureX_Click(object sender, EventArgs e)\r\n"
        "//        {\r\n"
        "//            UpdateFromAxis(din_MeasureX, MainData.%sX, \"测高X\");\r\n"
        "//        }\r\n"
        "//\r\n"
        "//        private void bt_UpDate_MeasureY_Click(object sender, EventArgs e)\r\n"
        "//        {\r\n"
        "//            UpdateFromAxis(din_MeasureY, MainData.%sY, \"测高Y\");\r\n"
        "//        }\r\n"
        "//\r\n"
        "//        private void bt_UpDate_MeasureZ_Click(object sender, EventArgs e)\r\n"
        "//        {\r\n"
        "//            UpdateFromAxis(din_MeasureZ, MainData.%sZ, \"测高Z\");\r\n"
        "//        }\r\n" % (axis, axis, axis)
    )

    # 6) timer1_Tick 到位变色
    rep(
        "                lbl_Header_MeasureX.BackColor = IsPositionMatched(MainData.%sX, (double)din_MeasureX.Value) ? Color.LightGreen : Color.Transparent;\r\n"
        "                lbl_Header_MeasureY.BackColor = IsPositionMatched(MainData.%sY, (double)din_MeasureY.Value) ? Color.LightGreen : Color.Transparent;\r\n"
        "                lbl_Header_MeasureZ.BackColor = IsPositionMatched(MainData.%sZ, (double)din_MeasureZ.Value) ? Color.LightGreen : Color.Transparent;\r\n" % (axis, axis, axis),
        "                //===== 2026-12-19 修改：『测高』表格已删除，不再刷测高标题的到位颜色（旧代码保留在下面注释里）=====\r\n"
        "                //lbl_Header_MeasureX.BackColor = IsPositionMatched(MainData.%sX, (double)din_MeasureX.Value) ? Color.LightGreen : Color.Transparent;\r\n"
        "                //lbl_Header_MeasureY.BackColor = IsPositionMatched(MainData.%sY, (double)din_MeasureY.Value) ? Color.LightGreen : Color.Transparent;\r\n"
        "                //lbl_Header_MeasureZ.BackColor = IsPositionMatched(MainData.%sZ, (double)din_MeasureZ.Value) ? Color.LightGreen : Color.Transparent;\r\n" % (axis, axis, axis)
    )

    io.open(f, "w", encoding="utf-8-sig", newline="").write(s)
    print("cs", fn, "ok")


patch_designer("Form_A6GreasePos.Designer.cs")
patch_designer("Form_B6GreasePos.Designer.cs")
patch_cs("Form_A6GreasePos.cs", "A6组装涂脂工位", "LeftUpGrease")
patch_cs("Form_B6GreasePos.cs", "B6组装涂脂工位", "RightGlue")
print("done")
