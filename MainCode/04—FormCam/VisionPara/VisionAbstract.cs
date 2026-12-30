using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AttachMachine.HardWare;
using HalconDotNet;
using System.IO;
using ChoiceTech.Halcon.Control;
using System.Web.UI.Design;
using System.Windows.Forms;
using VisionTool;

namespace AttachMachine
{

    public abstract class VisionAbstract
    {
        public const int CutNum= 10;                 //六刀切口

        public string StrFuncName { get; set; }     //功能名字,检测项目上一级   工位名称
        public string CheckName { get; set; }      //检测项目名称(例如：soma1 、lens1、soma2、lens2。。。。。。。。。。。。)       吸嘴名称


        public double[] AlgoTime { get; set; } = new double[CutNum];       //算法耗时时间
        public double[] StartTime { get; set; } = new double[CutNum];      //算法计时开始
        public double[] EndTime { get; set; } = new double[CutNum];        //算法计时结束
        public double[] ResultDX { get; set; } = new double[CutNum];
        public double[] ResultDY { get; set; } = new double[CutNum];

        public ResutAlgo AlgoReasult = new ResutAlgo();  //处理结果

        public bool CamAlgo = false;                //相机算法处理标志
        public bool AlgoOK
        {
            get => AlgoReasult.AlgoOK;
            set => AlgoReasult.AlgoOK = value;
        }
        public bool AlgoDone
        {
            get => AlgoReasult.AlgoDone;
            set => AlgoReasult.AlgoDone = value;
        }


        public void ResetALgo()
        {
            CamAlgo = true;
            AlgoOK = false;
            AlgoDone = false;
        }

        //public double[] Row = new double[CutNum];
        //public double[] Col = new double[CutNum];
        //public double[] Rad = new double[CutNum];
        //public double[] Score = new double[CutNum];
        //public string[] ResultString = new string[CutNum];

        //相机硬件参数(曝光/增益)。上提到基类:算法集合可扩展,UI/运行只依赖 VisionAbstract 即可访问
        public CamPara CamPara = new CamPara();
        public bool b读取OK = false;
        //必须是字段(不能用属性):ReadCheckPara 中以 ref 传给各 ReadPara,且需被基类引用读到同一份
        public string ReadResult = "";

        public double CompareImageX { get; set; }    //结果比较图像X(默认相机中心,吸头中心,旋转中心)
        public double CompareImageY { get; set; }    //结果比较图像Y(默认相机中心,吸头中心,旋转中心)

        //===== 2026-12-27 修改：新增按视觉对象取的存图条件（各视觉工具参数页的“启用OK图像保存/启用NG图像保存”勾选），供 CameraHK.AutoUiUpdate 判断用；
        //  2026-12-27 二次修改（用户要求“不要系统总开关”）：基类默认改为 false，不再回退 Para_System.bOkImageSaveFlag/bNgImageSaveFlag；
        //  2026-12-27 三次修改：DealPosAlgo / DealGlauAlgo / DealBallAlgo / DealDispenseCheckAlgo 四个算法都重写这两个属性读各自 ImageDataCheck（旧代码保留在下面注释里）=====
        public virtual bool UseSaveOKImage { get { return false; } }   //OK图像保存条件（基类默认不保存，由子类按图像对象条件重写）
        public virtual bool UseSaveNgImage { get { return false; } }   //NG图像保存条件（基类默认不保存，由子类按图像对象条件重写）
        //===== 2026-12-27 修改：新增效果图保存开关与保存图片格式（按视觉对象取，四个算法类重写读各自 ImageDataCheck；基类默认不保存效果图、bmp）=====
        public virtual bool UseSaveEffectImage { get { return false; } }   //效果图保存条件（基类默认不保存，由子类按图像对象条件重写）
        public virtual string ImageSaveFormat { get { return "bmp"; } }    //保存图片格式（"bmp"/"jpeg"，基类默认 bmp，由子类按图像对象条件重写）
        //public virtual bool UseSaveOKImage { get { return Para_System.bOkImageSaveFlag; } }   //OK图像保存条件（默认沿用系统参数总开关）
        //public virtual bool UseSaveNgImage { get { return Para_System.bNgImageSaveFlag; } }   //NG图像保存条件（默认沿用系统参数总开关）

        /// <summary>
        /// 算法参数保存
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public  abstract bool WriteCheckPara(string ProPath);
        /// <summary>
        /// 算法参数读取
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
       public  abstract bool ReadCheckPara(string ProPath);
        /// <summary>
        /// 算发执行接口
        /// </summary>
        /// <param name="Cam"></param>
       public  abstract  void AlgoProcess(CameraHK Cam);

       /// <summary>
       /// 算发执行接口(带工具下标,Up/Down算法均实现此版本,供CamImageDeal多态调用,无需强转)
       /// </summary>
       public virtual void AlgoProcess(CameraHK Cam, int index)
       {
           //默认空实现,由DealUpAlgo/DealDownAlgo重写
       }

       public  abstract void AutoWindowDisplay(HWindow_Final hWnd, CameraHK Cam,int Size,int index);


        /// <summary>
        /// 设置定位比较中心,管控吸放料精度(吸头中心，旋转中心，相机中心，示教模板中心等等........)
        /// </summary>
        /// <param name="Imagex"></param>
        /// <param name="Imaegy"></param>
        public void SetCompareImagexy(double Imagex, double Imaegy)
        {
            CompareImageX = Imagex;
            CompareImageY = Imaegy;
        }
        //===== 2026-12-27 修改：图像保存路径层级统一为「系统参数设置路径\图像保存\OK|NG\yyyyMMdd\工位_检测项\文件」=====
        /// <summary>系统参数设置的图像保存根路径（兼容旧配置：填成 ...\NG图像保存 或 ...\图像保存 时自动退回上级目录）</summary>
        public static string GetImageSaveRootPath()
        {
            return Para_System.NormalizeImageSaveRootPath(Para_System.strPath_保存NG图像路径);
        }

        /// <summary>OK图像总目录：设置路径\图像保存\OK</summary>
        public static string GetOKImageSaveDir()
        {
            return GetImageSaveRootPath() + "\\图像保存\\OK";
        }

        /// <summary>NG图像总目录：设置路径\图像保存\NG</summary>
        public static string GetNGImageSaveDir()
        {
            return GetImageSaveRootPath() + "\\图像保存\\NG";
        }

        /// <summary>按结果拼出当天该工位的存图目录并创建：图像保存\OK|NG\yyyyMMdd\功能名_检测项</summary>
        private string GetOrCreateImageSaveDir(bool bNG)
        {
            string strDir = (bNG ? GetNGImageSaveDir() : GetOKImageSaveDir()) + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\" + StrFuncName + "_" + CheckName;
            if (Directory.Exists(strDir) == false)
            {
                Directory.CreateDirectory(strDir);
            }
            return strDir;
        }

        private static readonly object saveLock = new object();
        public void Save识别图像(HImage img , string str图像类型 ="")
        {
            HImage Image2 = img.CopyImage();
            //===== 2026-12-27 修改：保存路径改为「设置路径\图像保存\OK\yyyyMMdd\工位_检测项」（原为 strPath_保存图像路径\yyyyMMdd\工位_检测项，旧代码保留在下面注释里）=====
            string str三级路径 = GetOrCreateImageSaveDir(false);
            //string FolderPath = Para_System.strPath_保存图像路径;
            //if (FolderPath == "")    //如果路径为空，则人工设置一个路径
            //{
                //FolderPath = "D:\\保存图像";
            //}
            //if (Directory.Exists(FolderPath) == false)   //第一级 文件夹（文件夹 名称）
            //{
                //Directory.CreateDirectory(FolderPath);
            //}
            //string str二级路径 = FolderPath + "\\" + DateTime.Now.ToString("yyyyMMdd");    //第二级 文件夹（时间名称）
            //if (Directory.Exists(str二级路径) == false)
            //{
                //Directory.CreateDirectory(str二级路径);
            //}
            //string str三级路径 = str二级路径 + "\\" + StrFuncName + "_" + CheckName;    //第三级 文件夹（吸嘴名称）
            //if (Directory.Exists(str三级路径) == false)
            //{
                //Directory.CreateDirectory(str三级路径);
            //}
            //===== 2026-12-27 修改：保存格式按当前视觉对象的 ImageSaveFormat（bmp/jpeg）决定，文件扩展名同步（原固定 .bmp 旧代码保留在下面注释里）=====
            string str格式 = GetSaveImageFormat();
            //===== 2026-12-27 修改：文件名时间改为 2026-12-27_14-26-44（原 yyyyMMdd-HHmmss 连写不易辨认，旧行保留在下面注释里）=====
            string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）
            //string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）

            lock (saveLock)
            {
                Task.Run(() => { Image2.WriteImage(str格式, 0, str四级路径); Image2.Dispose(); });
                //string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）
                //Task.Run(() => { Image2.WriteImage("bmp", 0, str四级路径); Image2.Dispose(); });
                //Task.Run(() => { Image2.WriteImage("jpeg", 0, str四级路径); /*Image2.Dispose();*/ });
            }
          
        }


        public void SaveNG识别图像(HImage img, string str图像类型 = "")
        {
            HImage Image2 = img.CopyImage();
            //===== 2026-12-27 修改：保存路径改为「设置路径\图像保存\NG\yyyyMMdd\工位_检测项\文件」（原为 strPath_保存NG图像路径\yyyyMMdd\工位_检测项，旧代码保留在下面注释里）=====
            string str三级路径 = GetOrCreateImageSaveDir(true);
            //string FolderPath = Para_System.strPath_保存NG图像路径;
            //if (FolderPath == "")    //如果路径为空，则人工设置一个路径
            //{
                //FolderPath = "D:\\保存图像";
            //}
            //if (Directory.Exists(FolderPath) == false)   //第一级 文件夹（文件夹 名称）
            //{
                //Directory.CreateDirectory(FolderPath);
            //}
            //string str二级路径 = FolderPath + "\\" + DateTime.Now.ToString("yyyyMMdd");    //第二级 文件夹（时间名称）
            //if (Directory.Exists(str二级路径) == false)
            //{
                //Directory.CreateDirectory(str二级路径);
            //}
            //string str三级路径 = str二级路径 + "\\" + StrFuncName + "_" + CheckName;    //第三级 文件夹（吸嘴名称）
            //if (Directory.Exists(str三级路径) == false)
            //{
                //Directory.CreateDirectory(str三级路径);
            //}
            //===== 2026-12-27 修改：原格式说明：保存格式按当前视觉对象的 ImageSaveFormat（bmp/jpeg）决定，文件扩展名同步；
            //  2026-12-27 再次修改：图片格式选择只针对OK原图，NG原图固定bmp（本处改固定bmp，旧行保留在下面注释里）=====
            //===== 2026-12-27 修改：NG原图固定用 bmp 保存（图片格式选择只针对OK原图，旧行保留在下面注释里）=====
            string str格式 = "bmp";
            //string str格式 = GetSaveImageFormat();
            //===== 2026-12-27 修改：文件名时间改为 2026-12-27_14-26-44（原 yyyyMMdd-HHmmss 连写不易辨认，旧行保留在下面注释里）=====
            //===== 2026-12-27 修改：NG原图扩展名固定 .bmp（旧行保留在下面注释里）=====
            string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）
            //string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）
            //string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）

            //string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".jpeg";    //第四级 ：文件(文件名称）
            lock (saveLock)
            {
                Task.Run(() => { Image2.WriteImage(str格式, 0, str四级路径); Image2.Dispose(); });
                //string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）
                //Task.Run(() => { Image2.WriteImage("bmp", 0, str四级路径); Image2.Dispose(); });
                //Task.Run(() => { Image2.WriteImage("jpeg", 0, str四级路径); /*Image2.Dispose();*/ });
            }

        }

        //===== 2026-12-27 修改：新增保存效果图（取当前显示窗口的画面：图像+轮廓+检测文字标注），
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
                //===== 2026-12-27 修改：效果图保存路径同样改为「设置路径\图像保存\OK|NG\yyyyMMdd\工位_检测项\文件」（旧代码保留在下面注释里）=====
                string str三级路径 = GetOrCreateImageSaveDir(bNG);
                //string FolderPath = bNG ? Para_System.strPath_保存NG图像路径 : Para_System.strPath_保存图像路径;
                //if (FolderPath == "")    //如果路径为空，则人工设置一个路径
                //{
                    //FolderPath = "D:\\保存图像";
                //}
                //if (Directory.Exists(FolderPath) == false)   //第一级 文件夹（文件夹 名称）
                //{
                    //Directory.CreateDirectory(FolderPath);
                //}
                //string str二级路径 = FolderPath + "\\" + DateTime.Now.ToString("yyyyMMdd");    //第二级 文件夹（时间名称）
                //if (Directory.Exists(str二级路径) == false)
                //{
                    //Directory.CreateDirectory(str二级路径);
                //}
                //string str三级路径 = str二级路径 + "\\" + StrFuncName + "_" + CheckName;    //第三级 文件夹（吸嘴名称）
                //if (Directory.Exists(str三级路径) == false)
                //{
                    //Directory.CreateDirectory(str三级路径);
                //}
                //===== 2026-12-27 修改：效果图(OK/NG)固定用 bmp 保存（图片格式选择只针对OK原图，旧行保留在下面注释里）=====
                string str格式 = "bmp";
                //string str格式 = GetSaveImageFormat();
                //===== 2026-12-27 修改：文件名时间改为 2026-12-27_14-26-44（原 yyyyMMdd-HHmmss 连写不易辨认，旧行保留在下面注释里）=====
                //===== 2026-12-27 修改：效果图扩展名固定 .bmp（旧行保留在下面注释里）=====
                string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + ".bmp";    //第四级 ：文件(文件名称）
                //string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）
                //string str四级路径 = str三级路径 + "\\" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + str图像类型 + GetSaveImageExtension();    //第四级 ：文件(文件名称）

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
        /// 按「当前 Halcon 窗口实际显示比例(zoom) × 字号」换算出图像坐标下的行距与首行起点，
        /// 保证不同窗口尺寸/宽高比/DPI 下屏幕上的行间距恒定（约 字号×lineRate 屏幕像素），不再重叠。
        /// </summary>
        /// <param name="hWnd">显示文字的 HWindow 控件</param>
        /// <param name="fontSize">字号，必须与 DispTxt 传的 size 一致（HALCON 字号单位=窗口像素）</param>
        /// <param name="StaryY">输出：起始行号（图像坐标，负半行）；之后首行 startY += RowDis 正好落在半行处</param>
        /// <param name="RowDis">输出：行距（图像坐标）</param>
        /// <param name="lineRate">屏幕行距/字号 系数，默认 1.6（12 号字≈19px）；觉得挤调小、松调大，建议 1.4~1.8</param>
        protected void GetTxtRowSpacing(HWindow_Final hWnd, int fontSize, ref int StaryY, ref int RowDis, double lineRate = 1.5)
        {
            double zoom = 1.0;   // 1 个屏幕像素 = zoom 个图像像素
            try
            {
                if (hWnd != null && hWnd.hv_window != null && hWnd.hWindowControl != null)
                {
                    //当前窗口显示的是图像里的哪一块（缩放/平移后 ImagePart 会跟着变）
                    int partHeight = hWnd.hWindowControl.ImagePart.Height;  //在 AutoWindowDisplay 中调用 hWnd.HobjectToHimage(AutoImg[0]) 之后读取 ImagePart，拿到的一定是当前实际显示区域；用户缩放或拖动后再重绘，拿到的也是更新后的值。
                    //Halcon 窗口的实际像素高度（不能用 hWnd.Height：那是 HWindow_Final 控件高度，含底部状态栏）
                    int winRow, winCol, winWidth, winHeight;
                    hWnd.hv_window.GetWindowExtents(out winRow, out winCol, out winWidth, out winHeight);
                    if (winHeight <= 0) winHeight = hWnd.hWindowControl.Height;
                    if (winHeight > 0 && partHeight > 0)
                    {
                        zoom = partHeight / (double)winHeight;   //double 除法（旧写法 int/int 会截成 0/1/2…）
                    }
                }
            }
            catch (Exception)
            {
                zoom = 1.0;   //取不到就按 1:1 兜底，保证显示流程不抛异常
            }

            if (fontSize < 1) fontSize = 12;
            if (lineRate <= 0) lineRate = 1.6;
            double lineScreen = fontSize * lineRate;          //期望行距（屏幕像素）
            RowDis = (int)Math.Round(lineScreen * zoom);      //换算到图像坐标（DispTxt 的 row 用的是图像坐标）
            if (RowDis < 1) RowDis = 1;
            StaryY = -(int)Math.Round(RowDis * 0.5);          //保持原逻辑：首行从半行处开始
        }

    }
}
