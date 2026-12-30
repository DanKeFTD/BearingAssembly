using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AttachMachine;
using AttachMachine.VisionTool;
using HalconDotNet;
using AttachMachine.HardWare;
using VisionTool;
using ChoiceTech.Halcon.Control;
//////////////////////////////////////////////////
/// 该类为定位算法工具集合                      //
/// Author：swj   Date：2005/01/16              //
//////////////////////////////////////////////////
namespace AttachMachine
{
    //定位引导
   public  class DealPosAlgo : VisionAbstract
    {
        //预处理
        public DealPreProcess PreAlgo = new DealPreProcess("PreAlgo");
        //定位
        public ShapeModelMatch ShapeModel = new ShapeModelMatch("ShapeModel");               //模板参数
        public C_MetrologyCircle MetroCircle = new C_MetrologyCircle("MetroCircle");         //圆定位（检测位置）
        //角度定位算法
        public OtherPara OtherPara = new OtherPara("OtherPara");
        public ImageDataCheck ImageDataCheck = new ImageDataCheck("ImageCheck");              //图像定位数据检测
        //===== 2026-12-27 修改：存图条件改取本工具自己的 ImageDataCheck（数据检测页 CB_UseSaveOKImage/CB_UseSaveNgImage 勾选，随 ImageCheck.ini 存取），不再用系统参数总开关 =====
    
        //斑点检测工具
        public CheckAlgo BlobCheck = new CheckAlgo("BloCheck");                             //斑点分析工具

        //处理图像
        public HImage []AutoImg=new HImage[4];
        public override bool UseSaveOKImage { get { return ImageDataCheck.UseSaveOKImage; } }   //OK图像保存条件（本工具数据检测页）
        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具数据检测页）
        //===== 2026-12-27 修改：效果图保存开关与图片格式也按本工具 ImageDataCheck 取（数据检测页“启用效果图保存”/“图片格式”）=====
        public override bool UseSaveEffectImage { get { return ImageDataCheck.UseSaveEffectImage; } }  //效果图保存条件（本工具数据检测页）
        public override string ImageSaveFormat { get { return ImageDataCheck.ImageFormat; } }          //保存图片格式（本工具数据检测页 bmp/jpeg）
        public DealPosAlgo(string strFunName, string checkName)
        {
            this.CheckName = checkName;
            this.StrFuncName = strFunName;
        }

        /// <summary>
        /// 算法入口
        /// </summary>
        /// <param name="Cam"></param>
        /// <param name="index"></param>
        public override void AlgoProcess(CameraHK Cam, int index)
        {
            HXLDCont cont = new HXLDCont();
            double RowCheck = 0, ColumnCheck = 0, RadCheck = 0, ModelScore = 0;
            double times = 0;
            HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));  //模板跟随变换矩阵

            StartTime[index] = TimeDelay.GetCurrentTimeMsStatic();

            HImage Image = Cam.m_BeforeImg.CopyImage();

            //预处理
            AutoImg[0] = PreAlgo.PreAlgoImage(ref Image);
            HImage hImg = AutoImg[0];
            AlgoReasult.ResultString[index] = "";
            //空跑执行
            if (Para_System.bSimulaiton)
            {
                SimuLationDefaultData(Cam, index);
                return;
            }

            //模版工具获取结果
            bool bRet = ShapeModel.FindShapeModelIsUseChck(hImg, ref RowCheck, ref ColumnCheck, ref RadCheck, ref ModelScore, ref cont, ref times);
            if (!ShapeModel.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }
            hHomMat2D.VectorAngleToRigid(ShapeModel.StandRow, ShapeModel.StandCol, 0, RowCheck, ColumnCheck, RadCheck);
            //圆形卡尺工具获取结果
            if (MetroCircle.m_useMetrology)
            {
                bRet = MetroCircle.FindCircleMetro(hImg, hHomMat2D);
                if (!MetroCircle.ResultIsOK(bRet, AlgoReasult, index))
                {
                    return;
                }
            }
            //mark角度工具
            if(!OtherPara.CheckAngle(hImg, hHomMat2D, AlgoReasult,  index))
            {
                return;
            }
            //Blob斑点工具
            bRet = BlobCheck.CheckBlob(hImg, hHomMat2D);
            if (!BlobCheck.ResultIsOK(bRet,AlgoReasult,index))
            {
                return;
            }
            //定位数据偏差管控
            bRet = ImageDataCheck.ImageResCheck(AlgoReasult.Col[index], AlgoReasult.Row[index], AlgoReasult.ResultDeg[index], ImageScale: Cam.dScale);
            if (!ImageDataCheck.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }

            AlgoReasult.AlgoOK = true;
            AlgoReasult.AlgoDone = true;
            EndTime[index] = TimeDelay.GetCurrentTimeMsStatic();  //算法计时结束
            AlgoTime[index] = EndTime[index] - StartTime[index];
            return;

        }
        public override void AlgoProcess(CameraHK Cam)
        {
            //单个相机对应多张图片
        }

        /// <summary>
        /// 自动窗口显示
        /// </summary>
        /// <param name="hWnd"></param>
        /// <param name="Cam"></param>
        /// <param name="Size"></param>
        /// <param name="index"></param>
        public override void AutoWindowDisplay(HWindow_Final hWnd, CameraHK Cam, int Size, int index)
        {
            string ColorStr = "red";
            if (AlgoReasult.AlgoOK) ColorStr = "green";
            //设置字体
            string strFont = hWnd.hv_window.GetFont();
            string[] FontInfo = strFont.Split('-');
            string Font = FontInfo[1];
            hWnd.hv_window.SetFont(string.Format("{0}-{1}-{2}", FontInfo[0], Font, 8));
            //设置线宽
            hWnd.hv_window.SetLineWidth(1);
            hWnd.hv_window.SetColor("green");
            hWnd.hv_window.SetDraw("margin");
            //显示图像和轮廓
            hWnd.HobjectToHimage(AutoImg[0]);

            //模板显示
            ShapeModel.ShowUIRusult(hWnd);
            //卡尺显示
            MetroCircle.ShowUIRusult(hWnd);
            int rowSpacing = 0;
            int startY = 0;
            int startX = 50;
            GetTxtRowSpacing(hWnd, Size, ref startY, ref rowSpacing);
            //显示中心
            hWnd.DispCross(ColorStr, (int)AlgoReasult.Row[index], (int)AlgoReasult.Col[index], 100, 0);
            //显示其他数据
            hWnd.DispTxt($"X:{AlgoReasult.Col[index].ToString("#0.00")}  Y:{AlgoReasult.Row[index].ToString("#0.00")}", ColorStr, startY += rowSpacing, startX, Size);
            string ResutStr = $"[分数] :{AlgoReasult.Score[index].ToString("#0.00")};" + "  [时间]:" + AlgoTime[index].ToString("#0.0") + "ms ;" + $" [Dx]{AlgoReasult.ResultDX[index].ToString("#0.000")} [Dy]{AlgoReasult.ResultDY[index].ToString("#0.000")} [Dr]{AlgoReasult.ResultDR[index].ToString("#0.000")}";
            hWnd.DispTxt(ResutStr, ColorStr, startY += rowSpacing, startX, Size);
            hWnd.DispTxt("结果 :" + AlgoReasult.ResultString[index], ColorStr, startY += rowSpacing, startX, Size);
            //斑点工具集合显示结果
            BlobCheck.ShowUIRusult(hWnd, Size, ref startY, rowSpacing, ColorStr);
            //角度工具显示
            OtherPara.ShowUIRusult(hWnd, AlgoReasult, ref startY, rowSpacing, index, Size);

        }

        /// <summary>
        /// 空跑算法结果返回
        /// </summary>
        /// <param name="Cam"></param>
        /// <param name="index"></param>
        public void SimuLationDefaultData(CameraHK Cam, int index)
        {
            AlgoReasult.Row[index] = Cam.ImgHeight / 2;
            AlgoReasult.Col[index] = Cam.ImgWidth / 2;
            AlgoReasult.Rad[index] = 0.0;
            AlgoReasult.Score[index] = 1;
            AlgoReasult.ResultString[index] = "模拟OK";
            AlgoReasult.AlgoOK = true;
            AlgoReasult.AlgoDone = true;
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public override bool WriteCheckPara(string ProPath)
        {
            try
            {
                string CheckPath = ProPath + "\\" + StrFuncName + "\\" + CheckName;
                PreAlgo.WritePara(CheckPath);
                ShapeModel.WritePara(CheckPath);
                MetroCircle.WritePara(CheckPath);
                CamPara.WritePara(CheckPath);

                OtherPara.WritePara(CheckPath);

                OtherPara.ShapeModel2.WritePara(CheckPath);
                OtherPara.NccMark.WritePara(CheckPath);
                OtherPara.MetroLine.WritePara(CheckPath);
                ImageDataCheck.WritePara(CheckPath);
                BlobCheck.WritePara(CheckPath);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 参数读取
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public override bool ReadCheckPara(string ProPath)
        {
            try
            {
                string CheckPath = ProPath + "\\" + StrFuncName + "\\" + CheckName;
                bool ret = true;
                ReadResult = "";
                if (!PreAlgo.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!ShapeModel.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!MetroCircle.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!CamPara.ReadPara(CheckPath, ref ReadResult)) ret = false;

                if (!OtherPara.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.ShapeModel2.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.NccMark.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.MetroLine.ReadPara(CheckPath)) ret = false;
                if (!ImageDataCheck.ReadPara(CheckPath)) ret = false;
                if (!BlobCheck.ReadPara(CheckPath)) ret = false;

                return ret;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

    }
    //涂脂引导检测
    public class DealGlauAlgo : VisionAbstract
    {
        //预处理
        public DealPreProcess PreAlgo = new DealPreProcess("PreAlgo");
        //定位
        public ShapeModelMatch ShapeModel = new ShapeModelMatch("ShapeModel");               //模板参数
        public C_MetrologyCircle MetroCircle = new C_MetrologyCircle("MetroCircle");         //圆定位（检测位置）
        //角度定位算法
        public OtherPara OtherPara = new OtherPara("OtherPara");
        //===== 2026-12-27 修改：图像数据检测改用新 ImageDataCheck 类（与 DealPosAlgo 一致，支持 OK/NG 存图勾选）；旧类 ImagePosCheck 行保留在下面注释里 =====
        public ImageDataCheck ImageDataCheck = new ImageDataCheck("ImageCheck");              //图像定位数据检测
        //public ImagePosCheck ImageDataCheck = new ImagePosCheck("ImageCheck");              //图像定位数据检测
        //===== 2026-12-27 修改：存图条件取本工具 ImageDataCheck 的 OK/NG 存图勾选（对应窗体“图像参数”页“图像保存”分组）=====
        public override bool UseSaveOKImage { get { return ImageDataCheck.UseSaveOKImage; } }   //OK图像保存条件（本工具）
        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具）
        //===== 2026-12-27 修改：效果图保存开关与图片格式也按本工具 ImageDataCheck 取（“图像参数”页“图像保存”分组）=====
        public override bool UseSaveEffectImage { get { return ImageDataCheck.UseSaveEffectImage; } }  //效果图保存条件（本工具）
        public override string ImageSaveFormat { get { return ImageDataCheck.ImageFormat; } }          //保存图片格式（本工具 bmp/jpeg）
        //斑点检测工具
        public CheckAlgo BlobCheck = new CheckAlgo("BloCheck");                             //斑点分析工具

        //处理图像
        public HImage[] AutoImg = new HImage[4];

        public DealGlauAlgo(string strFunName, string checkName)
        {
            this.CheckName = checkName;
            this.StrFuncName = strFunName;
        }

        /// <summary>
        /// 算法入口
        /// </summary>
        /// <param name="Cam"></param>
        /// <param name="index"></param>
        public override void AlgoProcess(CameraHK Cam, int index)
        {
            HXLDCont cont = new HXLDCont();
            double RowCheck = 0, ColumnCheck = 0, RadCheck = 0, ModelScore = 0;
            double times = 0;
            HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));  //模板跟随变换矩阵

            StartTime[index] = TimeDelay.GetCurrentTimeMsStatic();

            HImage Image = Cam.m_BeforeImg.CopyImage();

            //预处理
            AutoImg[0] = PreAlgo.PreAlgoImage(ref Image);
            HImage hImg = AutoImg[0];
            AlgoReasult.ResultString[index] = "";
            //空跑执行
            if (Para_System.bSimulaiton)
            {
                SimuLationDefaultData(Cam, index);
                return;
            }

            //模版工具获取结果
            bool bRet = ShapeModel.FindShapeModelIsUseChck(hImg, ref RowCheck, ref ColumnCheck, ref RadCheck, ref ModelScore, ref cont, ref times);
            if (!ShapeModel.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }
            hHomMat2D.VectorAngleToRigid(ShapeModel.StandRow, ShapeModel.StandCol, 0, RowCheck, ColumnCheck, RadCheck);
            //圆形卡尺工具获取结果
            if (MetroCircle.m_useMetrology)
            {
                bRet = MetroCircle.FindCircleMetro(hImg, hHomMat2D);
                if (!MetroCircle.ResultIsOK(bRet, AlgoReasult, index))
                {
                    return;
                }
            }
            //mark角度工具
            if (!OtherPara.CheckAngle(hImg, hHomMat2D, AlgoReasult, index))
            {
                return;
            }
            //Blob斑点工具
            bRet = BlobCheck.CheckBlob(hImg, hHomMat2D);
            if (!BlobCheck.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }
            //定位数据偏差管控
            bRet = ImageDataCheck.ImageResCheck(AlgoReasult.Col[index], AlgoReasult.Row[index], AlgoReasult.ResultDeg[index], ImageScale: Cam.dScale);
            if (!ImageDataCheck.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }

            AlgoReasult.AlgoOK = true;
            AlgoReasult.AlgoDone = true;
            EndTime[index] = TimeDelay.GetCurrentTimeMsStatic();  //算法计时结束
            AlgoTime[index] = EndTime[index] - StartTime[index];
            return;

        }
        public override void AlgoProcess(CameraHK Cam)
        {
            //单个相机对应多张图片
        }

        /// <summary>
        /// 自动窗口显示
        /// </summary>
        /// <param name="hWnd"></param>
        /// <param name="Cam"></param>
        /// <param name="Size"></param>
        /// <param name="index"></param>
        public override void AutoWindowDisplay(HWindow_Final hWnd, CameraHK Cam, int Size, int index)
        {
            string ColorStr = "red";
            if (AlgoReasult.AlgoOK) ColorStr = "green";
            //设置字体
            string strFont = hWnd.hv_window.GetFont();
            string[] FontInfo = strFont.Split('-');
            string Font = FontInfo[1];
            hWnd.hv_window.SetFont(string.Format("{0}-{1}-{2}", FontInfo[0], Font, 8));
            //设置线宽
            hWnd.hv_window.SetLineWidth(1);
            hWnd.hv_window.SetColor("green");
            hWnd.hv_window.SetDraw("margin");
            //显示图像和轮廓
            hWnd.HobjectToHimage(AutoImg[0]);

            //模板显示
            ShapeModel.ShowUIRusult(hWnd);
            //卡尺显示
            MetroCircle.ShowUIRusult(hWnd);
            int rowSpacing = 0;
            int startY = 0;
            int startX = 50;
            GetTxtRowSpacing(hWnd, Size, ref startY, ref rowSpacing);
            //显示中心
            hWnd.DispCross(ColorStr, (int)AlgoReasult.Row[index], (int)AlgoReasult.Col[index], 100, 0);
            //显示其他数据
            hWnd.DispTxt($"X:{AlgoReasult.Col[index].ToString("#0.00")}  Y:{AlgoReasult.Row[index].ToString("#0.00")}", ColorStr, startY += rowSpacing, startX, Size);
            string ResutStr = $"[分数] :{AlgoReasult.Score[index].ToString("#0.00")};" + "  [时间]:" + AlgoTime[index].ToString("#0.0") + "ms ;" + $" [Dx]{AlgoReasult.ResultDX[index].ToString("#0.000")} [Dy]{AlgoReasult.ResultDY[index].ToString("#0.000")} [Dr]{AlgoReasult.ResultDR[index].ToString("#0.000")}";
            hWnd.DispTxt(ResutStr, ColorStr, startY += rowSpacing, startX, Size);
            hWnd.DispTxt("结果 :" + AlgoReasult.ResultString[index], ColorStr, startY += rowSpacing, startX, Size);
            //斑点工具集合显示结果
            BlobCheck.ShowUIRusult(hWnd, Size, ref startY, rowSpacing, ColorStr);
            //角度工具显示
            OtherPara.ShowUIRusult(hWnd, AlgoReasult, ref startY, rowSpacing, index, Size);

        }

        /// <summary>
        /// 空跑算法结果返回
        /// </summary>
        /// <param name="Cam"></param>
        /// <param name="index"></param>
        public void SimuLationDefaultData(CameraHK Cam, int index)
        {
            AlgoReasult.Row[index] = Cam.ImgHeight / 2;
            AlgoReasult.Col[index] = Cam.ImgWidth / 2;
            AlgoReasult.Rad[index] = 0.0;
            AlgoReasult.Score[index] = 1;
            AlgoReasult.ResultString[index] = "模拟OK";
            AlgoReasult.AlgoOK = true;
            AlgoReasult.AlgoDone = true;
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public override bool WriteCheckPara(string ProPath)
        {
            try
            {
                string CheckPath = ProPath + "\\" + StrFuncName + "\\" + CheckName;
                PreAlgo.WritePara(CheckPath);
                ShapeModel.WritePara(CheckPath);
                MetroCircle.WritePara(CheckPath);
                CamPara.WritePara(CheckPath);

                OtherPara.WritePara(CheckPath);

                OtherPara.ShapeModel2.WritePara(CheckPath);
                OtherPara.NccMark.WritePara(CheckPath);
                OtherPara.MetroLine.WritePara(CheckPath);
                ImageDataCheck.WritePara(CheckPath);
                BlobCheck.WritePara(CheckPath);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 参数读取
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public override bool ReadCheckPara(string ProPath)
        {
            try
            {
                string CheckPath = ProPath + "\\" + StrFuncName + "\\" + CheckName;
                bool ret = true;
                ReadResult = "";
                if (!PreAlgo.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!ShapeModel.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!MetroCircle.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!CamPara.ReadPara(CheckPath, ref ReadResult)) ret = false;

                if (!OtherPara.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.ShapeModel2.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.NccMark.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.MetroLine.ReadPara(CheckPath)) ret = false;
                if (!ImageDataCheck.ReadPara(CheckPath)) ret = false;
                if (!BlobCheck.ReadPara(CheckPath)) ret = false;

                return ret;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

    }
    //珠子装配引导检测
    public class DealBallAlgo : VisionAbstract
    {
        //预处理
        public DealPreProcess PreAlgo = new DealPreProcess("PreAlgo");
        //定位
        public ShapeModelMatch ShapeModel = new ShapeModelMatch("ShapeModel");               //模板参数
        public C_MetrologyCircle MetroCircle = new C_MetrologyCircle("MetroCircle");         //圆定位（检测位置）
        //角度定位算法
        public OtherPara OtherPara = new OtherPara("OtherPara");
        //===== 2026-12-27 修改：图像数据检测改用新 ImageDataCheck 类（与 DealPosAlgo 一致，支持 OK/NG 存图勾选）；旧类 ImagePosCheck 行保留在下面注释里 =====
        public ImageDataCheck ImageDataCheck = new ImageDataCheck("ImageCheck");              //图像定位数据检测
        //public ImagePosCheck ImageDataCheck = new ImagePosCheck("ImageCheck");              //图像定位数据检测
        //===== 2026-12-27 修改：存图条件取本工具 ImageDataCheck 的 OK/NG 存图勾选（对应窗体“图像参数”页“图像保存”分组）=====
        public override bool UseSaveOKImage { get { return ImageDataCheck.UseSaveOKImage; } }   //OK图像保存条件（本工具）
        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具）
        //===== 2026-12-27 修改：效果图保存开关与图片格式也按本工具 ImageDataCheck 取（“图像参数”页“图像保存”分组）=====
        public override bool UseSaveEffectImage { get { return ImageDataCheck.UseSaveEffectImage; } }  //效果图保存条件（本工具）
        public override string ImageSaveFormat { get { return ImageDataCheck.ImageFormat; } }          //保存图片格式（本工具 bmp/jpeg）
        //斑点检测工具
        public CheckAlgo BlobCheck = new CheckAlgo("BloCheck");                             //斑点分析工具

        //处理图像
        public HImage[] AutoImg = new HImage[4];

        public DealBallAlgo(string strFunName, string checkName)
        {
            this.CheckName = checkName;
            this.StrFuncName = strFunName;
        }

        /// <summary>
        /// 算法入口
        /// </summary>
        /// <param name="Cam"></param>
        /// <param name="index"></param>
        public override void AlgoProcess(CameraHK Cam, int index)
        {
            HXLDCont cont = new HXLDCont();
            double RowCheck = 0, ColumnCheck = 0, RadCheck = 0, ModelScore = 0;
            double times = 0;
            HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));  //模板跟随变换矩阵

            StartTime[index] = TimeDelay.GetCurrentTimeMsStatic();

            HImage Image = Cam.m_BeforeImg.CopyImage();

            //预处理
            AutoImg[0] = PreAlgo.PreAlgoImage(ref Image);
            HImage hImg = AutoImg[0];
            AlgoReasult.ResultString[index] = "";
            //空跑执行
            if (Para_System.bSimulaiton)
            {
                SimuLationDefaultData(Cam, index);
                return;
            }

            //模版工具获取结果
            bool bRet = ShapeModel.FindShapeModelIsUseChck(hImg, ref RowCheck, ref ColumnCheck, ref RadCheck, ref ModelScore, ref cont, ref times);
            if (!ShapeModel.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }
            hHomMat2D.VectorAngleToRigid(ShapeModel.StandRow, ShapeModel.StandCol, 0, RowCheck, ColumnCheck, RadCheck);
            //圆形卡尺工具获取结果
            if (MetroCircle.m_useMetrology)
            {
                bRet = MetroCircle.FindCircleMetro(hImg, hHomMat2D);
                if (!MetroCircle.ResultIsOK(bRet, AlgoReasult, index))
                {
                    return;
                }
            }
            //mark角度工具
            if (!OtherPara.CheckAngle(hImg, hHomMat2D, AlgoReasult, index))
            {
                return;
            }
            //Blob斑点工具
            bRet = BlobCheck.CheckBlob(hImg, hHomMat2D);
            if (!BlobCheck.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }
            //定位数据偏差管控
            bRet = ImageDataCheck.ImageResCheck(AlgoReasult.Col[index], AlgoReasult.Row[index], AlgoReasult.ResultDeg[index], ImageScale: Cam.dScale);
            if (!ImageDataCheck.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }

            AlgoReasult.AlgoOK = true;
            AlgoReasult.AlgoDone = true;
            EndTime[index] = TimeDelay.GetCurrentTimeMsStatic();  //算法计时结束
            AlgoTime[index] = EndTime[index] - StartTime[index];
            return;

        }
        public override void AlgoProcess(CameraHK Cam)
        {
            //单个相机对应多张图片
        }

        /// <summary>
        /// 自动窗口显示
        /// </summary>
        /// <param name="hWnd"></param>
        /// <param name="Cam"></param>
        /// <param name="Size"></param>
        /// <param name="index"></param>
        public override void AutoWindowDisplay(HWindow_Final hWnd, CameraHK Cam, int Size, int index)
        {
            string ColorStr = "red";
            if (AlgoReasult.AlgoOK) ColorStr = "green";
            //设置字体
            string strFont = hWnd.hv_window.GetFont();
            string[] FontInfo = strFont.Split('-');
            string Font = FontInfo[1];
            hWnd.hv_window.SetFont(string.Format("{0}-{1}-{2}", FontInfo[0], Font, 8));
            //设置线宽
            hWnd.hv_window.SetLineWidth(1);
            hWnd.hv_window.SetColor("green");
            hWnd.hv_window.SetDraw("margin");
            //显示图像和轮廓
            hWnd.HobjectToHimage(AutoImg[0]);

            //模板显示
            ShapeModel.ShowUIRusult(hWnd);
            //卡尺显示
            MetroCircle.ShowUIRusult(hWnd);
            int rowSpacing = 0;
            int startY = 0;
            int startX = 50;
            GetTxtRowSpacing(hWnd, Size, ref startY, ref rowSpacing);
            //显示中心
            hWnd.DispCross(ColorStr, (int)AlgoReasult.Row[index], (int)AlgoReasult.Col[index], 100, 0);
            //显示其他数据
            hWnd.DispTxt($"X:{AlgoReasult.Col[index].ToString("#0.00")}  Y:{AlgoReasult.Row[index].ToString("#0.00")}", ColorStr, startY += rowSpacing, startX, Size);
            string ResutStr = $"[分数] :{AlgoReasult.Score[index].ToString("#0.00")};" + "  [时间]:" + AlgoTime[index].ToString("#0.0") + "ms ;" + $" [Dx]{AlgoReasult.ResultDX[index].ToString("#0.000")} [Dy]{AlgoReasult.ResultDY[index].ToString("#0.000")} [Dr]{AlgoReasult.ResultDR[index].ToString("#0.000")}";
            hWnd.DispTxt(ResutStr, ColorStr, startY += rowSpacing, startX, Size);
            hWnd.DispTxt("结果 :" + AlgoReasult.ResultString[index], ColorStr, startY += rowSpacing, startX, Size);
            //斑点工具集合显示结果
            BlobCheck.ShowUIRusult(hWnd, Size, ref startY, rowSpacing, ColorStr);
            //角度工具显示
            OtherPara.ShowUIRusult(hWnd, AlgoReasult, ref startY, rowSpacing, index, Size);

        }

        /// <summary>
        /// 空跑算法结果返回
        /// </summary>
        /// <param name="Cam"></param>
        /// <param name="index"></param>
        public void SimuLationDefaultData(CameraHK Cam, int index)
        {
            AlgoReasult.Row[index] = Cam.ImgHeight / 2;
            AlgoReasult.Col[index] = Cam.ImgWidth / 2;
            AlgoReasult.Rad[index] = 0.0;
            AlgoReasult.Score[index] = 1;
            AlgoReasult.ResultString[index] = "模拟OK";
            AlgoReasult.AlgoOK = true;
            AlgoReasult.AlgoDone = true;
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public override bool WriteCheckPara(string ProPath)
        {
            try
            {
                string CheckPath = ProPath + "\\" + StrFuncName + "\\" + CheckName;
                PreAlgo.WritePara(CheckPath);
                ShapeModel.WritePara(CheckPath);
                MetroCircle.WritePara(CheckPath);
                CamPara.WritePara(CheckPath);

                OtherPara.WritePara(CheckPath);

                OtherPara.ShapeModel2.WritePara(CheckPath);
                OtherPara.NccMark.WritePara(CheckPath);
                OtherPara.MetroLine.WritePara(CheckPath);
                ImageDataCheck.WritePara(CheckPath);
                BlobCheck.WritePara(CheckPath);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 参数读取
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public override bool ReadCheckPara(string ProPath)
        {
            try
            {
                string CheckPath = ProPath + "\\" + StrFuncName + "\\" + CheckName;
                bool ret = true;
                ReadResult = "";
                if (!PreAlgo.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!ShapeModel.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!MetroCircle.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!CamPara.ReadPara(CheckPath, ref ReadResult)) ret = false;

                if (!OtherPara.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.ShapeModel2.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.NccMark.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.MetroLine.ReadPara(CheckPath)) ret = false;
                if (!ImageDataCheck.ReadPara(CheckPath)) ret = false;
                if (!BlobCheck.ReadPara(CheckPath)) ret = false;

                return ret;
            }
            catch (Exception ex)
            {

                return false;
            }
        }
    }
    //点胶效果检测
    public class DealDispenseCheckAlgo : VisionAbstract
    {

        //预处理
        public DealPreProcess PreAlgo = new DealPreProcess("PreAlgo");
        //定位
        public ShapeModelMatch ShapeModel = new ShapeModelMatch("ShapeModel");               //模板参数
        public C_MetrologyCircle MetroCircle = new C_MetrologyCircle("MetroCircle");         //圆定位（检测位置）
        //角度定位算法
        public OtherPara OtherPara = new OtherPara("OtherPara");
        //===== 2026-12-27 修改：图像数据检测改用新 ImageDataCheck 类（与 DealPosAlgo 一致，支持 OK/NG 存图勾选）；旧类 ImagePosCheck 行保留在下面注释里 =====
        public ImageDataCheck ImageDataCheck = new ImageDataCheck("ImageCheck");              //图像定位数据检测
        //public ImagePosCheck ImageDataCheck = new ImagePosCheck("ImageCheck");              //图像定位数据检测
        //===== 2026-12-27 修改：存图条件取本工具 ImageDataCheck 的 OK/NG 存图勾选（对应窗体“图像参数”页“图像保存”分组）=====
        public override bool UseSaveOKImage { get { return ImageDataCheck.UseSaveOKImage; } }   //OK图像保存条件（本工具）
        public override bool UseSaveNgImage { get { return ImageDataCheck.UseSaveNgImage; } }   //NG图像保存条件（本工具）
        //===== 2026-12-27 修改：效果图保存开关与图片格式也按本工具 ImageDataCheck 取（“图像参数”页“图像保存”分组）=====
        public override bool UseSaveEffectImage { get { return ImageDataCheck.UseSaveEffectImage; } }  //效果图保存条件（本工具）
        public override string ImageSaveFormat { get { return ImageDataCheck.ImageFormat; } }          //保存图片格式（本工具 bmp/jpeg）
        //斑点检测工具
        public CheckAlgo BlobCheck = new CheckAlgo("BloCheck");                             //斑点分析工具

        //处理图像
        public HImage[] AutoImg = new HImage[4];

        public DealDispenseCheckAlgo(string strFunName, string checkName)
        {
            this.CheckName = checkName;
            this.StrFuncName = strFunName;
        }

        /// <summary>
        /// 算法入口
        /// </summary>
        /// <param name="Cam"></param>
        /// <param name="index"></param>
        public override void AlgoProcess(CameraHK Cam, int index)
        {
            HXLDCont cont = new HXLDCont();
            double RowCheck = 0, ColumnCheck = 0, RadCheck = 0, ModelScore = 0;
            double times = 0;
            HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));  //模板跟随变换矩阵

            StartTime[index] = TimeDelay.GetCurrentTimeMsStatic();

            HImage Image = Cam.m_BeforeImg.CopyImage();

            //预处理
            AutoImg[0] = PreAlgo.PreAlgoImage(ref Image);
            HImage hImg = AutoImg[0];
            AlgoReasult.ResultString[index] = "";
            //空跑执行
            if (Para_System.bSimulaiton)
            {
                SimuLationDefaultData(Cam, index);
                return;
            }

            //模版工具获取结果
            bool bRet = ShapeModel.FindShapeModelIsUseChck(hImg, ref RowCheck, ref ColumnCheck, ref RadCheck, ref ModelScore, ref cont, ref times);
            if (!ShapeModel.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }
            hHomMat2D.VectorAngleToRigid(ShapeModel.StandRow, ShapeModel.StandCol, 0, RowCheck, ColumnCheck, RadCheck);
            //圆形卡尺工具获取结果
            if (MetroCircle.m_useMetrology)
            {
                bRet = MetroCircle.FindCircleMetro(hImg, hHomMat2D);
                if (!MetroCircle.ResultIsOK(bRet, AlgoReasult, index))
                {
                    return;
                }
            }
            //mark角度工具
            if (!OtherPara.CheckAngle(hImg, hHomMat2D, AlgoReasult, index))
            {
                return;
            }
            //Blob斑点工具
            bRet = BlobCheck.CheckBlob(hImg, hHomMat2D);
            if (!BlobCheck.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }
            //定位数据偏差管控
            bRet = ImageDataCheck.ImageResCheck(AlgoReasult.Col[index], AlgoReasult.Row[index], AlgoReasult.ResultDeg[index], ImageScale: Cam.dScale);
            if (!ImageDataCheck.ResultIsOK(bRet, AlgoReasult, index))
            {
                return;
            }

            AlgoReasult.AlgoOK = true;
            AlgoReasult.AlgoDone = true;
            EndTime[index] = TimeDelay.GetCurrentTimeMsStatic();  //算法计时结束
            AlgoTime[index] = EndTime[index] - StartTime[index];
            return;

        }
        public override void AlgoProcess(CameraHK Cam)
        {
            //单个相机对应多张图片
        }

        /// <summary>
        /// 自动窗口显示
        /// </summary>
        /// <param name="hWnd"></param>
        /// <param name="Cam"></param>
        /// <param name="Size"></param>
        /// <param name="index"></param>
        public override void AutoWindowDisplay(HWindow_Final hWnd, CameraHK Cam, int Size, int index)
        {
            string ColorStr = "red";
            if (AlgoReasult.AlgoOK) ColorStr = "green";
            //设置字体
            string strFont = hWnd.hv_window.GetFont();
            string[] FontInfo = strFont.Split('-');
            string Font = FontInfo[1];
            hWnd.hv_window.SetFont(string.Format("{0}-{1}-{2}", FontInfo[0], Font, 8));
            //设置线宽
            hWnd.hv_window.SetLineWidth(1);
            hWnd.hv_window.SetColor("green");
            hWnd.hv_window.SetDraw("margin");
            //显示图像和轮廓
            hWnd.HobjectToHimage(AutoImg[0]);

            //模板显示
            ShapeModel.ShowUIRusult(hWnd);
            //卡尺显示
            MetroCircle.ShowUIRusult(hWnd);
            int rowSpacing = 0;
            int startY = 0;
            int startX = 50;
            GetTxtRowSpacing(hWnd, Size, ref startY, ref rowSpacing);
            //显示中心
            hWnd.DispCross(ColorStr, (int)AlgoReasult.Row[index], (int)AlgoReasult.Col[index], 100, 0);
            //显示其他数据
            hWnd.DispTxt($"X:{AlgoReasult.Col[index].ToString("#0.00")}  Y:{AlgoReasult.Row[index].ToString("#0.00")}", ColorStr, startY += rowSpacing, startX, Size);
            string ResutStr = $"[分数] :{AlgoReasult.Score[index].ToString("#0.00")};" + "  [时间]:" + AlgoTime[index].ToString("#0.0") + "ms ;" + $" [Dx]{AlgoReasult.ResultDX[index].ToString("#0.000")} [Dy]{AlgoReasult.ResultDY[index].ToString("#0.000")} [Dr]{AlgoReasult.ResultDR[index].ToString("#0.000")}";
            hWnd.DispTxt(ResutStr, ColorStr, startY += rowSpacing, startX, Size);
            hWnd.DispTxt("结果 :" + AlgoReasult.ResultString[index], ColorStr, startY += rowSpacing, startX, Size);
            //斑点工具集合显示结果
            BlobCheck.ShowUIRusult(hWnd, Size, ref startY, rowSpacing, ColorStr);
            //角度工具显示
            OtherPara.ShowUIRusult(hWnd, AlgoReasult, ref startY, rowSpacing, index, Size);

        }

        /// <summary>
        /// 空跑算法结果返回
        /// </summary>
        /// <param name="Cam"></param>
        /// <param name="index"></param>
        public void SimuLationDefaultData(CameraHK Cam, int index)
        {
            AlgoReasult.Row[index] = Cam.ImgHeight / 2;
            AlgoReasult.Col[index] = Cam.ImgWidth / 2;
            AlgoReasult.Rad[index] = 0.0;
            AlgoReasult.Score[index] = 1;
            AlgoReasult.ResultString[index] = "模拟OK";
            AlgoReasult.AlgoOK = true;
            AlgoReasult.AlgoDone = true;
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public override bool WriteCheckPara(string ProPath)
        {
            try
            {
                string CheckPath = ProPath + "\\" + StrFuncName + "\\" + CheckName;
                PreAlgo.WritePara(CheckPath);
                ShapeModel.WritePara(CheckPath);
                MetroCircle.WritePara(CheckPath);
                CamPara.WritePara(CheckPath);

                OtherPara.WritePara(CheckPath);

                OtherPara.ShapeModel2.WritePara(CheckPath);
                OtherPara.NccMark.WritePara(CheckPath);
                OtherPara.MetroLine.WritePara(CheckPath);
                ImageDataCheck.WritePara(CheckPath);
                BlobCheck.WritePara(CheckPath);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 参数读取
        /// </summary>
        /// <param name="ProPath"></param>
        /// <returns></returns>
        public override bool ReadCheckPara(string ProPath)
        {
            try
            {
                string CheckPath = ProPath + "\\" + StrFuncName + "\\" + CheckName;
                bool ret = true;
                ReadResult = "";
                if (!PreAlgo.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!ShapeModel.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!MetroCircle.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!CamPara.ReadPara(CheckPath, ref ReadResult)) ret = false;

                if (!OtherPara.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.ShapeModel2.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.NccMark.ReadPara(CheckPath, ref ReadResult)) ret = false;
                if (!OtherPara.MetroLine.ReadPara(CheckPath)) ret = false;
                if (!ImageDataCheck.ReadPara(CheckPath)) ret = false;
                if (!BlobCheck.ReadPara(CheckPath)) ret = false;

                return ret;
            }
            catch (Exception ex)
            {

                return false;
            }
        }










    }

}

