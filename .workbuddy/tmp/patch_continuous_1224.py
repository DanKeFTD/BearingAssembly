# -*- coding: utf-8 -*-
"""2026-12-24 连续采集预览改造补丁：
1) CameraHK.cs：新增 PreviewMode / PreviewSeq；CamImageDeal.CamCalBackFun 在预览态跳过自动算法分支、不置 m_bGetImgFinish、递增 PreviewSeq
2) Form_PosCam / Form_BallCam / Form_GlauCam / Form_DispenseCheckCam：
   btn_ContinueGrap_Click 改为本地状态机；新增 StopContinuousGrab() / timer1_Tick()；
   BindDeal / SelectCheckVision / OneShot / ImageTestAll 前先退出连续；OnVisibleChanged / OnHandleDestroyed 兜底退出
3) 4 个 designer：绑定 this.timer1.Tick += timer1_Tick
"""
import os, shutil

ROOT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1224"
FORMDIR = os.path.join(ROOT, "MainCode", "04—FormCam", "VisionPara", "LocalAlgo")
CAMFILE = os.path.join(ROOT, "MainCode", "12—HardWare", "Camera", "HK", "CameraHK.cs")
BAKDIR = os.path.join(ROOT, "Temp", "bak_continuous_1224")
FORMS = ["Form_PosCam.cs", "Form_BallCam.cs", "Form_GlauCam.cs", "Form_DispenseCheckCam.cs"]
DESIGNERS = ["Form_PosCam.designer.cs", "Form_BallCam.designer.cs", "Form_GlauCam.designer.cs", "Form_DispenseCheckCam.designer.cs"]

os.makedirs(BAKDIR, exist_ok=True)


def read_text(path):
    b = open(path, "rb").read()
    bom = b[:3] == b"\xef\xbb\xbf"
    s = b.decode("utf-8-sig").replace("\r\n", "\n")
    return s, bom


def write_text(path, s, bom):
    data = s.replace("\n", "\r\n").encode("utf-8")
    if bom:
        data = b"\xef\xbb\xbf" + data
    open(path, "wb").write(data)


def backup(path):
    dst = os.path.join(BAKDIR, os.path.basename(path) + ".bak")
    if not os.path.exists(dst):
        shutil.copy2(path, dst)


def must_replace(s, old, new, tag, expect=1):
    c = s.count(old)
    if c != expect:
        raise SystemExit("[FAIL] %s : expect %d, got %d" % (tag, expect, c))
    return s.replace(old, new, 1)


# ---------------------------------------------------------------- 窗体通用
NEW_BLOCK_TMPL = r'''        //===== 2026-12-24 修改：新增连续采集预览状态字段（旧实现用读回触发模式当开关，读失败返回0=Continuous会导致按钮行为反转）=====
        private bool _isLive = false;            //true=正在连续采集预览
        private int _prevTrigerMode = 1;         //进入连续采集前的触发模式（默认1软触发），退出时原样恢复
        private long _lastPreviewSeq = -1;       //上一次已显示的预览帧序号

        private void btn_ContinueGrap_Click(object sender, EventArgs e)
        {
            if (Cam == null || !Cam.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            if (CurVisionToolCol == null)
            {
                MessageBox.Show("请加载视觉参数！");
                return;
            }
            if (!Cam.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            if (CurVisionToolCol == null)
            {
                MessageBox.Show("请加载视觉参数！");
                return;
            }
            try
            {
                //===== 2026-12-24 修改：连续采集改为本地状态机 _isLive 控制，退出统一走 StopContinuousGrab()；
                //      旧实现只切换触发模式，timer1 没有 Tick 处理函数界面不刷新，且用读回的触发模式当开关
                //      （读失败返回0恰好等于Continuous，按钮行为会反转）（旧代码保留在下面注释里）=====
{OLD_IFELSE_COMMENTED}
                if (!_isLive)
                {
                    //自动运行中不允许进入连续预览：相机会被切到连续模式，自动流程的软触发/硬触发就取不到图
                    if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
                    {
                        Form_Main.Instance().ShowMessage("自动运行中，不允许连续采集！");
                        return;
                    }
                    //记录进入前的触发模式，退出时原样恢复（旧实现写死恢复成1）
                    _prevTrigerMode = Cam.GetTrigerMode();
                    if (_prevTrigerMode != (int)TriggerModeEnum.Single)
                        _prevTrigerMode = (int)TriggerModeEnum.Single;

                    Cam.StopGrab();
                    Cam.SetTrigerMode(0);  //连续模式
                    Cam.PreviewMode = true;  //先开预览标志再StartGrab，回调从第一帧起就按预览处理
                    Cam.StartGrab();

                    _lastPreviewSeq = System.Threading.Interlocked.Read(ref Cam.PreviewSeq);
                    _isLive = true;
                    btn_ContinueGrap.Checked = true;
                    timer1.Interval = 33;    //约30fps刷新，只显示最新帧，中间帧丢掉无妨
                    timer1.Start();
                }
                else
                {
                    StopContinuousGrab();
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        /// <summary>
        /// 退出连续采集预览：停定时器→停连续→恢复进入前的触发模式；最后一帧已在 Cam.m_CamImg/ho_Img 里，供测试/保存/画ROI使用
        /// </summary>
        private void StopContinuousGrab()
        {
            //===== 2026-12-24 修改：新增统一退出入口（旧实现没有退出恢复逻辑，切检测项/切页/关窗/单帧/测试都不会停连续）=====
            try
            {
                timer1.Stop();
                bool bWasLive = _isLive;
                _isLive = false;
                btn_ContinueGrap.Checked = false;

                if (Cam == null || !Cam.m_IsOpen)
                    return;

                Cam.PreviewMode = false;
                if (bWasLive)
                {
                    Cam.StopGrab();
                    Cam.SetTrigerMode(_prevTrigerMode);  //恢复进入前的触发模式
                    Cam.StartGrab();
                }
            }
            catch
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //===== 2026-12-24 修改：新增连续预览刷新（原来 timer1 只有 Start/Stop 没有 Tick 处理，点了连续画面不刷新）=====
            try
            {
                if (!_isLive || Cam == null || !Cam.m_IsOpen)
                    return;

                //自动运行开始时自动退出连续预览，避免占着相机导致自动流程取不到图
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
                {
                    StopContinuousGrab();
                    return;
                }

                //掩膜编辑中不刷新：HWindow_Final.Image 的 setter 会 EndPaintEdit(false) 把掩膜编辑直接退出
                if (hWindow_Final1.InPaintEditMode)
                    return;

                //只有回调真正来了新图才刷新（用 PreviewSeq 帧序号判断，不再和单帧/自动流程抢 m_bGetImgFinish）
                long lSeq = System.Threading.Interlocked.Read(ref Cam.PreviewSeq);
                if (lSeq == _lastPreviewSeq)
                    return;
                _lastPreviewSeq = lSeq;

                //UI 线程读、回调线程写 m_BeforeImg，必须在锁内取快照；不能把 m_BeforeImg 引用直接传去显示
                HImage hoRaw;
                lock (Cam.m_imgLock)
                {
                    if (Cam.m_BeforeImg == null || Cam.m_BeforeImg.Key == IntPtr.Zero)
                        return;
                    hoRaw = Cam.m_BeforeImg.CopyImage();
                }

                //与单帧一致：ho_BeforeImg=原图快照，启用预处理时处理后的图作为 Cam.m_CamImg/ho_Img，
                //这样停止连续后「总体测试/批量测试/画ROI/保存」直接用的就是最后一帧
                ho_BeforeImg = hoRaw;
                HImage hoPre = (PrePocess == null) ? hoRaw : PrePocess.ScaleImage(ref hoRaw);
                Cam.m_CamImg = hoPre;
                ho_Img = Cam.m_CamImg.CopyImage();

                this.hWindow_Final1.HobjectToHimage(Cam.m_CamImg);

                //十字线用图像实际尺寸（Cam.ImgWidth/ImgHeight 工程里没有赋值恒为0，原来按它们画十字是无效的）
                HTuple imgWidth, imgHeight;
                ho_BeforeImg.GetImageSize(out imgWidth, out imgHeight);
                this.GlobalImgWidth = imgWidth;
                this.GlobalImgHeight = imgHeight;
                HW.SetColor("red");
                if (imgWidth.D >= imgHeight.D)
                    HW.DispCross(imgHeight.D / 2, imgWidth.D / 2, imgWidth.D, 0);
                else
                    HW.DispCross(imgHeight.D / 2, imgWidth.D / 2, imgHeight.D, 0);
            }
            catch
            {
            }
        }

        //===== 2026-12-24 修改：页签切走/窗体隐藏或销毁时自动退出连续预览，避免相机留在连续模式影响自动流程 =====
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!this.Visible && _isLive)
                StopContinuousGrab();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_isLive)
                StopContinuousGrab();
            base.OnHandleDestroyed(e);
        }
'''


def patch_form(path):
    s, bom = read_text(path)
    backup(path)
    orig = s

    # 1) 主方法替换（旧 if/else 原地注释保留）
    start_marker = "        private void btn_ContinueGrap_Click(object sender, EventArgs e)"
    next_marker = "        private void btn_NoneImage_Click"
    i0 = s.find(start_marker)
    i1 = s.find(next_marker, i0)
    if i0 < 0 or i1 < 0:
        raise SystemExit("[FAIL] %s : select btn_ContinueGrap 区域失败" % path)
    block = s[i0:i1]
    j0 = block.index("                if (Cam.GetTrigerMode() != (int)TriggerModeEnum.Continuous)")
    j1 = block.index("\n            }\n            catch", j0)
    old_ifelse = block[j0:j1]
    commented = "\n".join(("//" + ln) if ln.strip() != "" else "//" for ln in old_ifelse.split("\n"))
    new_block = NEW_BLOCK_TMPL.replace("{OLD_IFELSE_COMMENTED}", commented) + "\n\n"
    s = s[:i0] + new_block + s[i1:]

    # 2) BindDeal 开头先退出连续
    s = must_replace(
        s,
        "        public void BindDeal(CamImageDeal deal)\n        {\n            if (deal == null || deal.ToolList == null || deal.ToolList.Count == 0)",
        "        public void BindDeal(CamImageDeal deal)\n        {\n"
        "            //===== 2026-12-24 修改：切换相机/重新绑定算法包前先退出连续预览，否则旧相机会一直被留在连续模式 =====\n"
        "            if (_isLive)\n                StopContinuousGrab();\n"
        "            if (deal == null || deal.ToolList == null || deal.ToolList.Count == 0)",
        path + " BindDeal",
    )

    # 3) 切换检测项目前退出连续
    s = must_replace(
        s,
        "        private void SelectCheckVision_SelectedIndexChanged(object sender, EventArgs e)\n        {\n\n            try",
        "        private void SelectCheckVision_SelectedIndexChanged(object sender, EventArgs e)\n        {\n"
        "            //===== 2026-12-24 修改：切换检测项目前先退出连续预览（不同检测项共用同一台相机，切走后继续刷会错乱）=====\n"
        "            if (_isLive)\n                StopContinuousGrab();\n\n            try",
        path + " SelectCheckVision",
    )

    # 4) 单帧前退出连续
    s = must_replace(
        s,
        "            try\n            {\n                //清除标志位\n                Cam.m_bGetImgFinish = false;",
        "            try\n            {\n"
        "                //===== 2026-12-24 修改：点单帧前先退出连续预览（原来这里只有被注释的 timer1.Stop()，连续采集其实没被停）=====\n"
        "                if (_isLive)\n                    StopContinuousGrab();\n\n"
        "                //清除标志位\n                Cam.m_bGetImgFinish = false;",
        path + " OneShot",
    )

    # 5) 批量/总体测试前退出连续
    s = must_replace(
        s,
        "        private void btn_ImageTestAll_Click(object sender, EventArgs e)\n        {\n\n            try\n            {\n                if (ho_Img.Key == IntPtr.Zero)",
        "        private void btn_ImageTestAll_Click(object sender, EventArgs e)\n        {\n\n            try\n            {\n"
        "                //===== 2026-12-24 修改：测试前先退出连续预览，用冻结下来的最后一帧跑算法 =====\n"
        "                if (_isLive)\n                    StopContinuousGrab();\n\n"
        "                if (ho_Img.Key == IntPtr.Zero)",
        path + " ImageTestAll",
    )

    assert s != orig
    write_text(path, s, bom)
    print("[OK] form", os.path.basename(path), "lines", s.count("\n") + 1)


def patch_designer(path):
    s, bom = read_text(path)
    backup(path)
    s = must_replace(
        s,
        "            this.timer1 = new System.Windows.Forms.Timer(this.components);\n",
        "            this.timer1 = new System.Windows.Forms.Timer(this.components);\n"
        "            //===== 2026-12-24 修改：绑定连续采集预览的定时刷新（原来 timer1 只 Start/Stop，没有 Tick 处理函数）=====\n"
        "            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);\n",
        path + " timer1.Tick",
    )
    write_text(path, s, bom)
    print("[OK] designer", os.path.basename(path))


def patch_camera():
    path = CAMFILE
    s, bom = read_text(path)
    backup(path)

    # 1) 新增字段
    s = must_replace(
        s,
        "        public bool m_bGetImgFinish = false;       //取图完成标志（自动过程中使用）\n",
        "        public bool m_bGetImgFinish = false;       //取图完成标志（自动过程中使用）\n"
        "        //===== 2026-12-24 修改：新增手动连续采集预览标志与预览帧序号（旧代码未改动）=====\n"
        "        public bool PreviewMode = false;            //true=手动连续采集预览中：回调只更新 m_BeforeImg，不走自动流程算法分支、不置 m_bGetImgFinish\n"
        "        public long PreviewSeq = 0;                 //预览帧序号：回调每帧+1，UI 定时器用它判断是否有新帧\n",
        "CameraHK fields",
    )

    # 2) CamCalBackFun：预览态跳过算法分支（旧 for 循环原样注释）
    a = s.index("                bool AutoDeal = false;")
    b = s.index("                if (!AutoDeal)", a)
    seg = s[a:b]
    lines = seg.split("\n")
    if lines and lines[-1] == "":
        lines = lines[:-1]
    # lines[0] = 'bool AutoDeal = false;'，其余为旧 for 循环
    comment_loop = "\n".join(("//" + ln) if ln.strip() != "" else "//" for ln in lines[1:])
    guarded = (
        "                bool AutoDeal = false;\n"
        "                //===== 2026-12-24 修改：手动连续采集预览(Cam.PreviewMode)期间跳过自动流程算法分支，\n"
        "                //      避免 CamAlgo 标志残留时连续模式每帧都起一个 AutoInspect 线程；非预览时逻辑与原代码一致\n"
        "                //      （旧代码保留在下面注释里）=====\n"
        + comment_loop + "\n"
        "                if (!Cam.PreviewMode)\n"
        "                {\n"
        "                    for (int i = 0; i < ToolList.Count; i++)\n"
        "                    {\n"
        "                        VisionAbstract l_Inspect = ToolList[i];   //Up/Down算法通过虚函数AlgoProcess多态分发,无需强转\n"
        "                        if (l_Inspect.CamAlgo == true)\n"
        "                        {\n"
        "                            l_Inspect.CamAlgo = false;   //清除 标志位\n"
        "                            CheckThread[i] = new Thread(() => AutoInspect(i));\n"
        "                            CheckThread[i].Priority = ThreadPriority.Highest;\n"
        "                            CheckThread[i].IsBackground = true;\n"
        "                            CheckThread[i].Start();\n"
        "                            AutoDeal = true;\n"
        "                            break;\n"
        "                        }\n"
        "                    }\n"
        "                }\n"
    )
    s = s[:a] + guarded + s[b:]

    # 3) 预览态不置 m_bGetImgFinish，递增 PreviewSeq
    s = must_replace(
        s,
        "                    //采图完成标志位\n                    Cam.m_bGetImgFinish = true;",
        "                    //采图完成标志位\n"
        "                    //===== 2026-12-24 修改：预览模式不置 m_bGetImgFinish（它被单帧/自动流程共用），改为递增 PreviewSeq 供 UI 定时器判新帧（旧代码保留在下面注释里）=====\n"
        "                    //Cam.m_bGetImgFinish = true;\n"
        "                    if (Cam.PreviewMode)\n"
        "                    {\n"
        "                        Interlocked.Increment(ref Cam.PreviewSeq);\n"
        "                    }\n"
        "                    else\n"
        "                    {\n"
        "                        Cam.m_bGetImgFinish = true;\n"
        "                    }",
        "CamCalBackFun finish flag",
    )

    write_text(path, s, bom)
    print("[OK] camera CameraHK.cs")


if __name__ == "__main__":
    for f in FORMS:
        patch_form(os.path.join(FORMDIR, f))
    for f in DESIGNERS:
        patch_designer(os.path.join(FORMDIR, f))
    patch_camera()
    print("DONE, backup at:", BAKDIR)
