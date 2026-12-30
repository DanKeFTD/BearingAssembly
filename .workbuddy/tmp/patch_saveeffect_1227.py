# -*- coding: utf-8 -*-
# 2026-12-27: 新增保存效果图 + 原图/效果图保存格式选择(.bmp/.jpeg) 补丁
import io, sys, os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227"

def load(p):
    with open(os.path.join(ROOT, p), 'r', encoding='utf-8-sig', newline='') as f:
        return f.read()

def save(p, text):
    with open(os.path.join(ROOT, p), 'w', encoding='utf-8-sig', newline='') as f:
        f.write(text)

def rep(text, old, new, cnt=1, tag=""):
    o = old.replace('\r\n', '\n').replace('\n', '\r\n')
    n = new.replace('\r\n', '\n').replace('\n', '\r\n')
    c = text.count(o)
    assert c == cnt, f"[{tag}] expect {cnt} got {c}: {old[:80]!r}"
    return text.replace(o, n)

# ---------------- 1. ImagePosCheck.cs: ImageDataCheck 加字段 + ini 读写 ----------------
p = r"MainCode/VisionTool/SelfDefine/ImagePosCheck.cs"
t = load(p)
t = rep(t,
"""        public bool UseSaveNgImage = false;    //启用NG图像保存
""",
"""        public bool UseSaveNgImage = false;    //启用NG图像保存
        //===== 2026-12-27 修改：新增效果图保存开关与保存图片格式（数据检测页勾选/选择，随 ImageCheck.ini 的 [ImageDataCheck] 存取）=====
        public bool UseSaveEffectImage = false;   //启用效果图保存（保存带检测标注/结果文字的效果图）
        public string ImageFormat = "bmp";        //保存图片格式("bmp"/"jpeg")
""", 1, "ImageDataCheck field")

t = rep(t,
"""                UseSaveNgImage = IniOperate.Read_bool(m_Section, "UseSaveNgImage", strParaPath);
""",
"""                UseSaveNgImage = IniOperate.Read_bool(m_Section, "UseSaveNgImage", strParaPath);
                //===== 2026-12-27 修改：读取效果图保存开关与图片格式（旧 ini 无 ImageFormat 键默认 bmp）=====
                UseSaveEffectImage = IniOperate.Read_bool(m_Section, "UseSaveEffectImage", strParaPath);
                ImageFormat = IniOperate.Read_string(m_Section, "ImageFormat", strParaPath);
                if (ImageFormat == "") ImageFormat = "bmp";
""", 1, "ImageDataCheck ReadPara")

t = rep(t,
"""                    IniOperate.Write(m_Section, "UseSaveNgImage", UseSaveNgImage.ToString(), strParaPath);
""",
"""                    IniOperate.Write(m_Section, "UseSaveNgImage", UseSaveNgImage.ToString(), strParaPath);
                    //===== 2026-12-27 修改：写入效果图保存开关与图片格式 =====
                    IniOperate.Write(m_Section, "UseSaveEffectImage", UseSaveEffectImage.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "ImageFormat", ImageFormat, strParaPath);
""", 1, "ImageDataCheck WritePara")
save(p, t)
print("ok ImagePosCheck.cs")

# ---------------- 2. VisionAbstract.cs ----------------
p = r"MainCode/04—FormCam/VisionPara/VisionAbstract.cs"
t = load(p)
t = rep(t,
"""        public virtual bool UseSaveNgImage { get { return false; } }   //NG图像保存条件（基类默认不保存，由子类按图像对象条件重写）
""",
"""        public virtual bool UseSaveNgImage { get { return false; } }   //NG图像保存条件（基类默认不保存，由子类按图像对象条件重写）
        //===== 2026-12-27 修改：新增效果图保存开关与保存图片格式（按视觉对象取，四个算法类重写读各自 ImageDataCheck；基类默认不保存效果图、bmp）=====
        public virtual bool UseSaveEffectImage { get { return false; } }   //效果图保存条件（基类默认不保存，由子类按图像对象条件重写）
        public virtual string ImageSaveFormat { get { return "bmp"; } }    //保存图片格式（"bmp"/"jpeg"，基类默认 bmp，由子类按图像对象条件重写）
""", 1, "VisionAbstract props")

# Save识别图像 路径+写图
t = rep(t,
"""            string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）

            lock (saveLock)
            {
                Task.Run(() => { Image2.WriteImage("bmp", 0, str四级路径); Image2.Dispose(); });
                //Task.Run(() => { Image2.WriteImage("jpeg", 0, str四级路径); /*Image2.Dispose();*/ });
            }
          
        }
""",
"""            //===== 2026-12-27 修改：保存格式按当前视觉对象的 ImageSaveFormat（bmp/jpeg）决定，文件扩展名同步（原固定 .bmp 旧代码保留在下面注释里）=====
            string str格式 = GetSaveImageFormat();
            string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）

            lock (saveLock)
            {
                Task.Run(() => { Image2.WriteImage(str格式, 0, str四级路径); Image2.Dispose(); });
                //string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）
                //Task.Run(() => { Image2.WriteImage("bmp", 0, str四级路径); Image2.Dispose(); });
                //Task.Run(() => { Image2.WriteImage("jpeg", 0, str四级路径); /*Image2.Dispose();*/ });
            }
          
        }
""", 1, "Save识别图像")

# SaveNG识别图像
t = rep(t,
"""            string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）

            //string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".jpeg";    //第四级 ：文件(文件名称）
            lock (saveLock)
            {
                Task.Run(() => { Image2.WriteImage("bmp", 0, str四级路径); Image2.Dispose(); });
                //Task.Run(() => { Image2.WriteImage("jpeg", 0, str四级路径); /*Image2.Dispose();*/ });
            }

        }
""",
"""            //===== 2026-12-27 修改：保存格式按当前视觉对象的 ImageSaveFormat（bmp/jpeg）决定，文件扩展名同步（原固定 .bmp 旧代码保留在下面注释里）=====
            string str格式 = GetSaveImageFormat();
            string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）

            //string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".jpeg";    //第四级 ：文件(文件名称）
            lock (saveLock)
            {
                Task.Run(() => { Image2.WriteImage(str格式, 0, str四级路径); Image2.Dispose(); });
                //string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）
                //Task.Run(() => { Image2.WriteImage("bmp", 0, str四级路径); Image2.Dispose(); });
                //Task.Run(() => { Image2.WriteImage("jpeg", 0, str四级路径); /*Image2.Dispose();*/ });
            }

        }
""", 1, "SaveNG识别图像")

# 新增效果图保存方法 + 格式规范化（插在“结果文字行距通用计算”注释前）
t = rep(t,
"""        /// <summary>
        /// 结果文字行距通用计算（所有 VisionAbstract 子类共用）：
""",
"""        //===== 2026-12-27 修改：新增保存效果图（取当前显示窗口的画面：图像+轮廓+检测文字标注），
        //  OK 存到 strPath_保存图像路径、NG 存到 strPath_保存NG图像路径；文件名加 str图像类型（调用处传 "_效果图"），格式取 ImageSaveFormat =====
        /// <summary>
        /// 保存OK效果图（当前显示窗口画面，含检测标注与结果文字）
        /// </summary>
        public void SaveOKEffectImage(HWindow_Final hWnd, string str图像类型 = "")
        {
            SaveEffectImage(hWnd, false, str图像类型);
        }

        /// <summary>
        /// 保存NG效果图（当前显示窗口画面，含检测标注与结果文字）
        /// </summary>
        public void SaveNGEffectImage(HWindow_Final hWnd, string str图像类型 = "")
        {
            SaveEffectImage(hWnd, true, str图像类型);
        }

        private void SaveEffectImage(HWindow_Final hWnd, bool bNG, string str图像类型 = "")
        {
            try
            {
                if (hWnd == null || hWnd.hv_window == null) return;
                string FolderPath = bNG ? Para_System.strPath_保存NG图像路径 : Para_System.strPath_保存图像路径;
                if (FolderPath == "")    //如果路径为空，则人工设置一个路径
                {
                    FolderPath = "D:\\\\保存图像";
                }
                if (Directory.Exists(FolderPath) == false)   //第一级 文件夹（文件夹 名称）
                {
                    Directory.CreateDirectory(FolderPath);
                }
                string str二级路径 = FolderPath + "\\\\" + DateTime.Now.ToString("yyyyMMdd");    //第二级 文件夹（时间名称）
                if (Directory.Exists(str二级路径) == false)
                {
                    Directory.CreateDirectory(str二级路径);
                }
                string str三级路径 = str二级路径 + "\\\\" + StrFuncName + "_" + CheckName;    //第三级 文件夹（吸嘴名称）
                if (Directory.Exists(str三级路径) == false)
                {
                    Directory.CreateDirectory(str三级路径);
                }
                string str格式 = GetSaveImageFormat();
                string str四级路径 = str三级路径 + "\\\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）

                //取当前显示窗口画面（含叠加的轮廓/文字），DumpWindowImage 需在 UI 线程执行；取成独立图像后交后台写文件
                HObject ho_Image;
                HOperatorSet.DumpWindowImage(out ho_Image, hWnd.hv_window);
                lock (saveLock)
                {
                    Task.Run(() => { HOperatorSet.WriteImage(ho_Image, str格式, 0, str四级路径); ho_Image.Dispose(); });
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"{StrFuncName}_{CheckName} 保存效果图失败:{ex.Message}");
            }
        }

        /// <summary>
        /// 保存图片格式规范化：仅支持 bmp / jpeg（为空或非法值按 bmp）
        /// </summary>
        private string GetSaveImageFormat()
        {
            string fmt = (ImageSaveFormat ?? "").Trim().ToLower();
            if (fmt == "jpeg" || fmt == "jpg") return "jpeg";
            return "bmp";
        }

        private string GetSaveImageExtension()
        {
            return GetSaveImageFormat() == "jpeg" ? ".jpeg" : ".bmp";
        }

        /// <summary>
        /// 结果文字行距通用计算（所有 VisionAbstract 子类共用）：
""", 1, "VisionAbstract effect methods")
save(p, t)
print("ok VisionAbstract.cs")

# ---------------- 3. DealPosAlgo.cs: 四个类重写两个新属性 ----------------
p = r"MainCode/04—FormCam/VisionPara/LocalAlgo/DealPosAlgo.cs"
t = load(p)
t = rep(t,
"""        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具数据检测页）
        public DealPosAlgo(string strFunName, string checkName)
""",
"""        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具数据检测页）
        //===== 2026-12-27 修改：效果图保存开关与图片格式也按本工具 ImageDataCheck 取（数据检测页“启用效果图保存”/“图片格式”）=====
        public override bool UseSaveEffectImage { get { return ImageDataCheck.UseSaveEffectImage; } }  //效果图保存条件（本工具数据检测页）
        public override string ImageSaveFormat { get { return ImageDataCheck.ImageFormat; } }          //保存图片格式（本工具数据检测页 bmp/jpeg）
        public DealPosAlgo(string strFunName, string checkName)
""", 1, "DealPosAlgo props")

t = rep(t,
"""        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具）
""",
"""        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具）
        //===== 2026-12-27 修改：效果图保存开关与图片格式也按本工具 ImageDataCheck 取（“图像参数”页“图像保存”分组）=====
        public override bool UseSaveEffectImage { get { return ImageDataCheck.UseSaveEffectImage; } }  //效果图保存条件（本工具）
        public override string ImageSaveFormat { get { return ImageDataCheck.ImageFormat; } }          //保存图片格式（本工具 bmp/jpeg）
""", 3, "DealGlau/Ball/Dispense props")
save(p, t)
print("ok DealPosAlgo.cs")

# ---------------- 4. CameraHK.cs: AutoUiUpdate 增加效果图保存 ----------------
p = r"MainCode/12—HardWare/Camera/HK/CameraHK.cs"
t = load(p)
t = rep(t,
"""                else if (l_Inspect.UseSaveOKImage &&l_Inspect.AlgoOK)
                {
                    l_Inspect.Save识别图像(Cam.m_BeforeImg, "_原图");
                }
                //if (Para_System.bNgImageSaveFlag && !l_Inspect.AlgoOK)
""",
"""                else if (l_Inspect.UseSaveOKImage &&l_Inspect.AlgoOK)
                {
                    l_Inspect.Save识别图像(Cam.m_BeforeImg, "_原图");
                }
                //===== 2026-12-27 修改：新增保存效果图（存当前显示窗口画面：图像+检测标注+结果文字，独立开关 UseSaveEffectImage；
                //  OK 走图像保存路径、NG 走NG图像保存路径，图片格式取当前对象 ImageSaveFormat）=====
                if (l_Inspect.UseSaveEffectImage)
                {
                    if (!l_Inspect.AlgoOK)
                    {
                        l_Inspect.SaveNGEffectImage(hWnd, "_效果图");
                    }
                    else
                    {
                        l_Inspect.SaveOKEffectImage(hWnd, "_效果图");
                    }
                }
                //if (Para_System.bNgImageSaveFlag && !l_Inspect.AlgoOK)
""", 1, "CameraHK AutoUiUpdate")
save(p, t)
print("ok CameraHK.cs")

# ---------------- 5. Form_PosCam designer ----------------
p = r"MainCode/04—FormCam/VisionPara/LocalAlgo/Form_PosCam.designer.cs"
t = load(p)
t = rep(t,
"""            this.CB_UseSaveNgImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
""",
"""            this.CB_UseSaveNgImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            //===== 2026-12-27 修改：数据检测页新增“启用效果图保存”勾选与“图片格式”下拉框（bmp/jpeg）=====
            this.CB_UseSaveEffectImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.labelX_ImgFormat = new DevComponents.DotNetBar.LabelX();
            this.cbx_ImageFormat = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.cbi_ImageFormat_bmp = new DevComponents.Editors.ComboItem();
            this.cbi_ImageFormat_jpeg = new DevComponents.Editors.ComboItem();
""", 1, "PosCam designer new")

t = rep(t,
"""            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveNgImage);
""",
"""            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveNgImage);
            //===== 2026-12-27 修改：数据检测页加入效果图保存勾选与图片格式选择控件 =====
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveEffectImage);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_ImgFormat);
            this.gp_ImageDataCheck.Controls.Add(this.cbx_ImageFormat);
""", 1, "PosCam designer add controls")

t = rep(t,
"""            this.CB_UseSaveNgImage.Text = "启用NG图像保存";
""",
"""            this.CB_UseSaveNgImage.Text = "启用NG图像保存";
            // 
            // CB_UseSaveEffectImage
            // 
            //===== 2026-12-27 修改：新增效果图保存勾选 + 图片格式下拉框（放在“数据检测”页最下方，din_LimitDR 下面空位）=====
            this.CB_UseSaveEffectImage.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.CB_UseSaveEffectImage.Location = new System.Drawing.Point(26, 436);
            this.CB_UseSaveEffectImage.Name = "CB_UseSaveEffectImage";
            this.CB_UseSaveEffectImage.Size = new System.Drawing.Size(220, 26);
            this.CB_UseSaveEffectImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.CB_UseSaveEffectImage.TabIndex = 17;
            this.CB_UseSaveEffectImage.Text = "启用效果图保存";
            // 
            // labelX_ImgFormat
            // 
            this.labelX_ImgFormat.BackColor = System.Drawing.Color.Transparent;
            this.labelX_ImgFormat.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_ImgFormat.ForeColor = System.Drawing.Color.Black;
            this.labelX_ImgFormat.Location = new System.Drawing.Point(26, 476);
            this.labelX_ImgFormat.Name = "labelX_ImgFormat";
            this.labelX_ImgFormat.Size = new System.Drawing.Size(100, 21);
            this.labelX_ImgFormat.TabIndex = 18;
            this.labelX_ImgFormat.Text = "图片格式：";
            this.labelX_ImgFormat.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // cbx_ImageFormat
            // 
            this.cbx_ImageFormat.DisplayMember = "Text";
            this.cbx_ImageFormat.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_ImageFormat.ForeColor = System.Drawing.Color.Black;
            this.cbx_ImageFormat.FormattingEnabled = true;
            this.cbx_ImageFormat.ItemHeight = 15;
            this.cbx_ImageFormat.Items.AddRange(new object[] {
            this.cbi_ImageFormat_bmp,
            this.cbi_ImageFormat_jpeg});
            this.cbx_ImageFormat.Location = new System.Drawing.Point(136, 470);
            this.cbx_ImageFormat.Name = "cbx_ImageFormat";
            this.cbx_ImageFormat.Size = new System.Drawing.Size(150, 21);
            this.cbx_ImageFormat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_ImageFormat.TabIndex = 19;
            this.cbx_ImageFormat.Text = "bmp";
            // 
            // cbi_ImageFormat_bmp
            // 
            this.cbi_ImageFormat_bmp.Text = "bmp";
            // 
            // cbi_ImageFormat_jpeg
            // 
            this.cbi_ImageFormat_jpeg.Text = "jpeg";
""", 1, "PosCam designer props")

t = rep(t,
"""        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveNgImage;
""",
"""        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveNgImage;
        //===== 2026-12-27 修改：新增效果图保存勾选与图片格式下拉框字段 =====
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveEffectImage;
        private DevComponents.DotNetBar.LabelX labelX_ImgFormat;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_ImageFormat;
        private DevComponents.Editors.ComboItem cbi_ImageFormat_bmp;
        private DevComponents.Editors.ComboItem cbi_ImageFormat_jpeg;
""", 1, "PosCam designer fields")
save(p, t)
print("ok Form_PosCam.designer.cs")

# ---------------- 6. Form_PosCam.cs: 读写新字段 ----------------
p = r"MainCode/04—FormCam/VisionPara/LocalAlgo/Form_PosCam.cs"
t = load(p)
t = rep(t,
"""            _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
            _ImageDataCheck.BaseImageX = din_BaseImageX.Value;
""",
"""            _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
            //===== 2026-12-27 修改：读取效果图保存勾选与图片格式选择（bmp/jpeg）=====
            _ImageDataCheck.UseSaveEffectImage = CB_UseSaveEffectImage.Checked;
            string strFmt = (cbx_ImageFormat.Text ?? "").Trim().ToLower();
            _ImageDataCheck.ImageFormat = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
            _ImageDataCheck.BaseImageX = din_BaseImageX.Value;
""", 1, "PosCam Get")

t = rep(t,
"""                CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
                din_BaseImageX.Value = _ImageDataCheck.BaseImageX;
""",
"""                CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
                //===== 2026-12-27 修改：显示效果图保存勾选与图片格式（兼容旧 ini 空值/非法值按 bmp）=====
                CB_UseSaveEffectImage.Checked = _ImageDataCheck.UseSaveEffectImage;
                string strFmt = (_ImageDataCheck.ImageFormat ?? "").Trim().ToLower();
                cbx_ImageFormat.Text = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
                din_BaseImageX.Value = _ImageDataCheck.BaseImageX;
""", 1, "PosCam Show")
save(p, t)
print("ok Form_PosCam.cs")

# ---------------- 7. 三个窗体 designer + cs ----------------
for form, panel_cmt in [("Form_BallCam", None), ("Form_GlauCam", None), ("Form_DispenseCheckCam", None)]:
    p = rf"MainCode/04—FormCam/VisionPara/LocalAlgo/{form}.designer.cs"
    t = load(p)
    # 实例化
    t = rep(t,
"""            this.CB_UseSaveNgImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
""",
"""            this.CB_UseSaveNgImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            //===== 2026-12-27 修改：“图像保存”分组新增“启用效果图保存”勾选与“图片格式”下拉框（bmp/jpeg）=====
            this.CB_UseSaveEffectImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.labelX_ImgFormat = new DevComponents.DotNetBar.LabelX();
            this.cbx_ImageFormat = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.cbi_ImageFormat_bmp = new DevComponents.Editors.ComboItem();
            this.cbi_ImageFormat_jpeg = new DevComponents.Editors.ComboItem();
""", 1, form + " designer new")
    # 加入分组
    t = rep(t,
"""            this.gp_SaveImg.Controls.Add(this.CB_UseSaveNgImage);
""",
"""            this.gp_SaveImg.Controls.Add(this.CB_UseSaveNgImage);
            //===== 2026-12-27 修改：“图像保存”分组加入效果图保存勾选与图片格式控件 =====
            this.gp_SaveImg.Controls.Add(this.CB_UseSaveEffectImage);
            this.gp_SaveImg.Controls.Add(this.labelX_ImgFormat);
            this.gp_SaveImg.Controls.Add(this.cbx_ImageFormat);
""", 1, form + " designer add")
    # 加高分组（旧行注释保留）
    t = rep(t,
"""            this.gp_SaveImg.Size = new System.Drawing.Size(285, 96);
""",
"""            //===== 2026-12-27 修改：分组增加效果图勾选+图片格式下拉框，高度 96→180（旧代码保留在下面注释里）=====
            this.gp_SaveImg.Size = new System.Drawing.Size(285, 180);
            //this.gp_SaveImg.Size = new System.Drawing.Size(285, 96);
""", 1, form + " designer size")
    # 属性块
    t = rep(t,
"""            this.CB_UseSaveNgImage.Text = "启用NG图像保存";
""",
"""            this.CB_UseSaveNgImage.Text = "启用NG图像保存";
            // 
            // CB_UseSaveEffectImage
            // 
            //===== 2026-12-27 修改：新增“启用效果图保存”勾选 + “图片格式”下拉框（bmp/jpeg）=====
            this.CB_UseSaveEffectImage.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.CB_UseSaveEffectImage.Location = new System.Drawing.Point(26, 94);
            this.CB_UseSaveEffectImage.Name = "CB_UseSaveEffectImage";
            this.CB_UseSaveEffectImage.Size = new System.Drawing.Size(220, 26);
            this.CB_UseSaveEffectImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.CB_UseSaveEffectImage.TabIndex = 3;
            this.CB_UseSaveEffectImage.Text = "启用效果图保存";
            // 
            // labelX_ImgFormat
            // 
            this.labelX_ImgFormat.BackColor = System.Drawing.Color.Transparent;
            this.labelX_ImgFormat.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_ImgFormat.ForeColor = System.Drawing.Color.Black;
            this.labelX_ImgFormat.Location = new System.Drawing.Point(26, 134);
            this.labelX_ImgFormat.Name = "labelX_ImgFormat";
            this.labelX_ImgFormat.Size = new System.Drawing.Size(100, 21);
            this.labelX_ImgFormat.TabIndex = 4;
            this.labelX_ImgFormat.Text = "图片格式：";
            this.labelX_ImgFormat.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // cbx_ImageFormat
            // 
            this.cbx_ImageFormat.DisplayMember = "Text";
            this.cbx_ImageFormat.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_ImageFormat.ForeColor = System.Drawing.Color.Black;
            this.cbx_ImageFormat.FormattingEnabled = true;
            this.cbx_ImageFormat.ItemHeight = 15;
            this.cbx_ImageFormat.Items.AddRange(new object[] {
            this.cbi_ImageFormat_bmp,
            this.cbi_ImageFormat_jpeg});
            this.cbx_ImageFormat.Location = new System.Drawing.Point(130, 128);
            this.cbx_ImageFormat.Name = "cbx_ImageFormat";
            this.cbx_ImageFormat.Size = new System.Drawing.Size(145, 21);
            this.cbx_ImageFormat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_ImageFormat.TabIndex = 5;
            this.cbx_ImageFormat.Text = "bmp";
            // 
            // cbi_ImageFormat_bmp
            // 
            this.cbi_ImageFormat_bmp.Text = "bmp";
            // 
            // cbi_ImageFormat_jpeg
            // 
            this.cbi_ImageFormat_jpeg.Text = "jpeg";
""", 1, form + " designer props")
    # 字段声明
    t = rep(t,
"""        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveNgImage;
""",
"""        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveNgImage;
        //===== 2026-12-27 修改：新增效果图保存勾选与图片格式下拉框字段 =====
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveEffectImage;
        private DevComponents.DotNetBar.LabelX labelX_ImgFormat;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_ImageFormat;
        private DevComponents.Editors.ComboItem cbi_ImageFormat_bmp;
        private DevComponents.Editors.ComboItem cbi_ImageFormat_jpeg;
""", 1, form + " designer fields")
    save(p, t)
    print("ok", form + ".designer.cs")

    p = rf"MainCode/04—FormCam/VisionPara/LocalAlgo/{form}.cs"
    t = load(p)
    t = rep(t,
"""            _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
        }
""",
"""            _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
            //===== 2026-12-27 修改：读取效果图保存勾选与图片格式选择（bmp/jpeg）=====
            _ImageDataCheck.UseSaveEffectImage = CB_UseSaveEffectImage.Checked;
            string strFmt = (cbx_ImageFormat.Text ?? "").Trim().ToLower();
            _ImageDataCheck.ImageFormat = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
        }
""", 1, form + " Get")
    t = rep(t,
"""                CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
            }
""",
"""                CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
                //===== 2026-12-27 修改：显示效果图保存勾选与图片格式（兼容旧 ini 空值/非法值按 bmp）=====
                CB_UseSaveEffectImage.Checked = _ImageDataCheck.UseSaveEffectImage;
                string strFmt = (_ImageDataCheck.ImageFormat ?? "").Trim().ToLower();
                cbx_ImageFormat.Text = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
            }
""", 1, form + " Show")
    save(p, t)
    print("ok", form + ".cs")

print("ALL DONE")
