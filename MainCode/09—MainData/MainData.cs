using csLTDMC;
using HalconDotNet;
using MotionCardDll.Adlink;
using MotionCardDll.DMC;
using MotionCardDll.DMCE;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using ViewROI;
using MvCamCtrl.NET;
using AttachMachine.HardWare;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tool;
using AttachMachine.VisionTool;
using VisionTool;
using System.Collections.Generic;
using System.Linq;
using MotionCardDll.YK;
using DevComponents.DotNetBar.Rendering;

namespace AttachMachine
{
    public static partial class MainData
    {
        //=========================================保存在MachinePara============================

        ////上下相机相对参数(多吸头的情况+单吸嘴)
        public static UpAndDownRealteion ATrayUpDonwPara = new UpAndDownRealteion("ATrayTeachPara");
        public static UpAndDownRealteion BTrayUpDonwPara = new UpAndDownRealteion("BTrayTeachPara");


        public static UpDownNeedConfig AUpDownConfig = new ATrayUpDownConfig(); //参数配置
        public static UpDownNeedConfig BUpDownConfig = new BTrayUpDownConfig();

        ////上下相机相对参数(多吸头的情况)

        public static UpDownRelationPara AG2AttachUpDonwPara =  new UpDownRelationPara("AG2AttachUpDonwPara");
        public static UpDownRelationPara BCapAttachUpDonwPara = new UpDownRelationPara("BCapAttachUpDonwPara");
        



        //N点标定参数

        public static C_NpointPara ATrayUpNpoint = new C_NpointPara("ATrayUpCamNCalb","左侧上料Up相机");
        public static C_NpointPara ATrayDownNpoint = new C_NpointPara("ATrayDownCamNCalb", "左侧上料Down相机");

        public static C_NpointPara BTrayUpNpoint = new C_NpointPara("BTrayUpCamNCalb", "右侧上料Up相机");
        public static C_NpointPara BTrayDownNpoint = new C_NpointPara("BTrayDownCamNCalb", "右侧上料Down相机");

        public static C_NpointPara[] NPointParaArry;




        //===========================================保存在Propara====================================

        //点胶示教-绑定项目
        public static DisPenseTeachPara A3DispenseTeach = new DisPenseTeachPara("A3DispensePara");
        public static DisPenseTeachPara A6DispenseTeach = new DisPenseTeachPara("A6DispensePara");
        public static DisPenseTeachPara B6DispenseTeach = new DisPenseTeachPara("B6DispenseTeach");

        public static DisPenseTeachPara[] DisPenseTeachArry = new DisPenseTeachPara[] { A3DispenseTeach, A6DispenseTeach, B6DispenseTeach };


        ////各个吸嘴取放料示教参数-绑定项目

        public static PickPutTrayPara TPickShellFromTray = new PickPutTrayPara("TPickShellFromTray", "取壳子示教");    //取外壳示教
        public static PickPutTrayPara TPickG2FromTray = new PickPutTrayPara("TPickG2FromTray", "取G2示教");            //取G2镜头示教
        public static PickPutTrayPara TPickG3FromTray = new PickPutTrayPara("TPickG3FromTray", "取G3示教");            //取G3镜头示教

        public static PickPutTrayPara TPickCapFromTray = new PickPutTrayPara("TPickCapFromTray", "取底盖示教");        //取底盖示教育


        public static PickPutTrayPara TPutProToTray = new PickPutTrayPara("TPutProToTray", "Tray盘放成品示教");        
        public static PickPutTrayPara TPutG3ToTray = new PickPutTrayPara("TPutG3ToTray", "Tray盘放G3示教");        




        public static PickPutTrayPara[] TeachParArry = new PickPutTrayPara[] { TPickShellFromTray, TPickG2FromTray, TPickG3FromTray,TPickCapFromTray, TPutProToTray , TPutG3ToTray };


        //调用计算算法参数
        public static PickPutPos PickShell = new PickPutPos(new PickShellPara());
        public static PickPutPos PickG2 = new PickPutPos(new PickG2Para());
        public static PickPutPos PickG3 = new PickPutPos(new PickG3Para());
        public static PickPutPos PickCapPro = new PickPutPos(new PickCapPara());

        public static PickPutPos PutProToTray = new PickPutPos(new PutProToTrayPara());
        public static PickPutPos PutG3ToTray = new PickPutPos(new PutG3ToTrayPara());



        public static SingleTipPutOpe AttachG2 = new SingleTipPutOpe("AttachG2");
        public static SingleTipPutOpe AttachCap = new SingleTipPutOpe("AttachCap");



        #region =====================设备参数读写=============================

        public static bool ReadMachineParaFromFile(string CalibrateParaFileFolder)
        {
            //上下相机关系
            bool ReadOK = true;
            if (!ATrayUpDonwPara.ReadPara(CalibrateParaFileFolder))
            {
                ReadOK = false;
                Logger.GetInstance().Error("【左侧上下料Tary盘】上下相机标定参数读取失败");
            }
            if (!BTrayUpDonwPara.ReadPara(CalibrateParaFileFolder))
            {
                ReadOK = false;
                Logger.GetInstance().Error("【左侧上下料Tary盘】上下相机标定参数读取失败");
            }

            if (!AG2AttachUpDonwPara.ReadPara(CalibrateParaFileFolder))
            {
                ReadOK = false;
                Logger.GetInstance().Error("【G2镜头组装】上下相机标定参数读取失败");
            }

            if (!BCapAttachUpDonwPara.ReadPara(CalibrateParaFileFolder))
            {
                ReadOK = false;
                Logger.GetInstance().Error("【底盖组装】上下相机标定参数读取失败");
            }
            if (!ReadNPointParaFromFile(ref MainData.ATrayUpNpoint))
            {
                Logger.GetInstance().Error($"{MainData.ATrayUpNpoint.ReamrkString}N点标定参数参数获取失败");
                ReadOK = false;
            }
            if (!ReadNPointParaFromFile(ref MainData.ATrayDownNpoint))
            {
                Logger.GetInstance().Error($"{MainData.ATrayDownNpoint.ReamrkString}N点标定参数参数获取失败");
                ReadOK = false;
            }
            if (!ReadNPointParaFromFile(ref MainData.BTrayUpNpoint))
            {
                Logger.GetInstance().Error($"{MainData.BTrayUpNpoint.ReamrkString}N点标定参数参数获取失败");
                ReadOK = false;
            }
            if (!ReadNPointParaFromFile(ref MainData.BTrayDownNpoint))
            {
                Logger.GetInstance().Error($"{MainData.BTrayDownNpoint.ReamrkString}N点标定参数参数获取失败");
                ReadOK = false;
            }
            NPointParaArry = new C_NpointPara[] { ATrayUpNpoint, ATrayDownNpoint, BTrayUpNpoint, BTrayDownNpoint };




            return ReadOK;
        }

  

        public static bool WriteNPointParaToFile(C_NpointPara NpointPara)
        {
            try
            {
                string NopintPath = Path.Combine(Machine.CalibrateParaFileFolder, NpointPara.StationMessage + ".txt");
                if (File.Exists(NopintPath) == false)
                {
                    File.Create(NopintPath).Dispose();
                }
                var TempcamNpoint = NpointPara.ToSaveJson(NopintPath, true);
                if (TempcamNpoint == null)
                {
                    Form_Main.Instance().ShowMessageFront("工位参数保存失败");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessageFront("工位参数保存失败(catch)" + ex.ToString());
                return false;
            }
        }
        public static bool ReadNPointParaFromFile(ref C_NpointPara NpointPara)
        {
            try
            {
                string NopintPath = Path.Combine(Machine.CalibrateParaFileFolder, NpointPara.StationMessage + ".txt");
                var TempNpointPara = JsonHelper.FromJsonPath<C_NpointPara>(NopintPath);
                if (TempNpointPara == null)
                {
                    Logger.GetInstance().Error("N点标定参数读取失败");
                    Form_Main.Instance().ShowMessageFront("N点标定参数读取失败");
                    return false;
                }
                NpointPara = TempNpointPara;
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("N点标定参数读取失败cach" + ex.ToString());
                return false;
            }
        }

        //===== 2026-11-26 新增：旋转中心参数读取（把值拷回原对象，不换引用）=====
        /// <summary>
        /// 读旋转中心参数到 para 本身。
        /// 不能用 MotPara.ReadRCenterParaFromFile(ref para,...)：那个方法是整对象替换，
        /// 换完之后 MainData.HeadRotateArry[i] / 各 Config.Para 指向的还是旧对象（全 0），
        /// 页面里读到的就永远是 0。
        /// </summary>
        public static bool ReadRCenterParaInto(C_RotateCenter para)
        {
            if (para == null) return false;
            try
            {
                string path = Path.Combine(CPath.RoateParaFilePath, para.StationMessage + ".txt");
                if (!File.Exists(path)) return false;

                C_RotateCenter loaded = JsonHelper.FromJsonPath<C_RotateCenter>(path);
                if (loaded == null) return false;

                //逐个字段拷回（StationMessage/RemarkString 不覆盖，避免文件名和显示名被旧文件改掉）
                para.RPhototX = loaded.RPhototX;
                para.RPhototY = loaded.RPhototY;
                para.RPhototZ = loaded.RPhototZ;
                para.RCenterX = loaded.RCenterX;
                para.RCenterY = loaded.RCenterY;
                para.RRotateCenterX = loaded.RRotateCenterX;
                para.RRotateCenterY = loaded.RRotateCenterY;
                para.RPickDX = loaded.RPickDX;
                para.RPickDY = loaded.RPickDY;
                para.RPickDR = loaded.RPickDR;
                para.RPutDX = loaded.RPutDX;
                para.RPutDY = loaded.RPutDY;
                para.RPutkDR = loaded.RPutkDR;
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"旋转中心参数读取失败：{para.StationMessage}", ex);
                return false;
            }
        }

    
        #endregion

        #region =====================项目工程Product参数读写=================
        /// <summary>
        /// 读取产品参数（不包括设备参数）  
        /// </summary>
        /// <returns></returns>
        public static bool ReadProductParamFromFile()
        {
             Logic.OpenProjectSucess = true;
            try
            {
                //工位参数
                if (!MotPara.ReadStationPara(CPath.StationParaFilePath))
                {
                    Form_Main.Instance().ShowMessage("设备的某一个或多个工位参数读取失败！");
                    Logger.GetInstance().Error("设备的某一个或多个工位参数读取失败！");
                    Logic.OpenProjectSucess = false;
                }
                //视觉参数
                if (!VisionParaInterface.ReadVisionPara(CPath.VisionParaFolderPath))
                {
                    Logger.GetInstance().Error("图像视觉参数读取失败！");
                    Logic.OpenProjectSucess = false;
                }
                //轴参数
                if (!Read_AxisMacPara(CPath.AxisParaFilePath))            
                {
                    Form_Main.Instance().ShowMessage("轴参数读取失败！");
                    Logger.GetInstance().Error("轴参数读取失败！");
                    Logic.OpenProjectSucess = false;
                }
                
                //生产数据
                if(!MainData.ProductOpe.ReadProcuctData(CPath.ProductionDataPath))
                {
                    Form_Main.Instance().ShowMessage("生产数据读取失败！");
                    Logger.GetInstance().Error("生产数据读取失败！");
                    Logic.OpenProjectSucess = false;
                }

                // 旋转中心
                for (int i = 0; i < MainData.HeadRotateArry.Length; i++)
                {
                    if (!ReadRCenterParaInto(MainData.HeadRotateArry[i]))
                    {
                        //首次开机还没标定过，属于正常情况，只记日志不阻断开项目
                        Logger.GetInstance().Info($"【{MainData.HeadRotateArry[i].RemarkString} {MainData.HeadRotateArry[i].StationMessage}】旋转中心参数未读取(可能还没标定)");
                    }
                }
                //绑定产品的示教参数读取
                string Path = CPath.ProductFolderPath;
                for (int i = 0; i < MainData.TeachParArry.Length; i++)
                {
                    if (!MainData.TeachParArry[i].ReadPara(Path))
                    {
                        Logger.GetInstance().Error($"【{MainData.TeachParArry[i].m_Name}】读取失败！");
                    }
                }

                //绑定产品的点胶示教参数读取
                for (int i = 0; i < DisPenseTeachArry.Length; i++)
                {
                    if (!DisPenseTeachArry[i].ReadFromFile(Path))
                    {
                        Logger.GetInstance().Error($"{DisPenseTeachArry[i].SecHead}点胶(点脂)示教参数参数获取失败！");
                    }
                }


                if (Logic.OpenProjectSucess == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                //===== 2026-12-27 修改：日志统一改走 Logger.GetInstance()，旧 UpdateProductLog 调用改为 Logger.GetInstance().Error（旧代码保留在下面注释里）=====
                //Form_Main.Instance().UpdateProductLog("参数读取失败catch！");
                Logger.GetInstance().Error("参数读取失败catch！");
                Logic.OpenProjectSucess = false;
                return false;
            }
        }

        #endregion


        /// <summary> 
        /// 通过圆形卡尺寻找中心
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="len1">卡尺宽度</param>
        /// <param name="len2">卡尺高度</param>
        /// <param name="threshold">阈值</param>
        /// <param name="num">卡尺数量</param>
        /// <param name="ho_CircleContour">圆形卡尺测得轮廓</param>
        /// <param name="ho_MetroContours">卡尺</param>
        /// <param name="hv_Row"></param>
        /// <param name="hv_Column"></param>
        /// <param name="hv_Radius"></param>
        /// <param name="hv_Parameter"></param>
        /// <returns></returns>
        public static bool FindPosBaseCircleMetro(HObject ho_Image, HTuple len1, HTuple len2, HTuple threshold, HTuple num, HTuple transition, out HObject ho_CircleContour, out HObject ho_MetroContours,
                   HTuple hv_Row, HTuple hv_Column, HTuple hv_Radius, out HTuple hv_Parameter)
        {
            HTuple hv_MetrologyHandle = null, hv_Index1 = null;
            HTuple hv_Row1 = null, hv_Column1 = null;
            try
            {
                HOperatorSet.GenEmptyObj(out ho_MetroContours);   //分配 内存
                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                //**将测量对象（圆形，矩形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, hv_Row, hv_Column, hv_Radius, len1, len2, 1,
                    threshold, (new HTuple("num_measures")).TupleConcat("measure_transition").TupleConcat("min_score"), (num).TupleConcat(transition).TupleConcat(0.2), out hv_Index1);
                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out ho_MetroContours, hv_MetrologyHandle,"all", "all", out hv_Row1, out hv_Column1);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type","all_param", out hv_Parameter);
                //**获取测量结果的轮廓
                HOperatorSet.GetMetrologyObjectResultContour(out ho_CircleContour, hv_MetrologyHandle,"all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                if (hv_Parameter.Length != 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContours);
                hv_Parameter = null;
                return false;
            }

        }


        /// <summary>
        /// 通过圆形卡尺寻找中心
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="len1">卡尺宽度</param>
        /// <param name="len2">卡尺高度</param>
        /// <param name="threshold">阈值</param>
        /// <param name="num">卡尺数量</param>
        /// <param name="ho_CircleContour">圆形卡尺测得轮廓</param>
        /// <param name="ho_MetroContours">卡尺</param>
        /// <param name="hv_Row"></param>
        /// <param name="hv_Column"></param>
        /// <param name="hv_Radius"></param>
        /// <param name="hv_Parameter"></param>
        /// <returns></returns>
        public static bool FindPosBaseCircleMetro(HObject ho_Image, HTuple len1, HTuple len2, HTuple threshold, HTuple num, out HObject ho_CircleContour, out HObject ho_MetroContours,
                   HTuple hv_Row, HTuple hv_Column, HTuple hv_Radius, out HTuple hv_Parameter)
        {
            HTuple hv_MetrologyHandle = null, hv_Index1 = null;
            HTuple hv_Row1 = null, hv_Column1 = null;
            try
            {
                HOperatorSet.GenEmptyObj(out ho_MetroContours);   //分配 内存
                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                //**将测量对象（圆形，矩形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, hv_Row, hv_Column, hv_Radius, len1, len2, 1,
                    threshold, (new HTuple("num_measures")).TupleConcat("min_score"), (num).TupleConcat(0.2), out hv_Index1);
                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out ho_MetroContours, hv_MetrologyHandle, "all", "all", out hv_Row1, out hv_Column1);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓
                HOperatorSet.GetMetrologyObjectResultContour(out ho_CircleContour, hv_MetrologyHandle, "all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                if (hv_Parameter.Length != 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContours);
                hv_Parameter = null;
                return false;
            }

        }
        /// <summary>
        /// 通过矩形卡尺寻找中心
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="measure_len1"></param>
        /// <param name="measure_len2"></param>
        /// <param name="threshold"></param>
        /// <param name="ho_RectangleContour"></param>
        /// <param name="ho_MetroContours"></param>
        /// <param name="hv_Row"></param>
        /// <param name="hv_Column"></param>
        /// <param name="hv_Phi"></param>
        /// <param name="hv_len1"></param>
        /// <param name="hv_len2"></param>
        /// <param name="hv_Parameter"></param>
        /// <returns></returns>
        public static bool FindPosBaseRectangleMetro(HObject ho_Image, HTuple measure_len1, HTuple measure_len2, HTuple threshold, HTuple num, out HObject ho_RectangleContour, out HObject ho_MetroContours,
             HTuple hv_Row, HTuple hv_Column, HTuple hv_Phi, HTuple hv_len1, HTuple hv_len2, out HTuple ht_Rows, out HTuple ht_Cols, out HTuple hv_Parameter)
        {
            HTuple hv_MetrologyHandle = null, hv_Index1 = null;
            HTuple hv_Row1 = null, hv_Column1 = null;
            try
            {
                HOperatorSet.GenEmptyObj(out ho_MetroContours);
                HOperatorSet.GenEmptyObj(out ho_RectangleContour);
                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                //**将测量对象（圆形，矩形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectRectangle2Measure(hv_MetrologyHandle, hv_Row, hv_Column, hv_Phi, hv_len1, hv_len2, measure_len1, measure_len2, 1,
                    threshold, (new HTuple("num_measures")).TupleConcat("min_score"), (num).TupleConcat(0.3), out hv_Index1);
                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out ho_MetroContours, hv_MetrologyHandle, "all", "all", out ht_Rows, out ht_Cols);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓
                HOperatorSet.GetMetrologyObjectResultContour(out ho_RectangleContour, hv_MetrologyHandle, "all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                return true;
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out ho_RectangleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContours);
                ht_Rows = null;
                ht_Cols = null;
                hv_Parameter = null;
                return false;
            }

        }


     


    }

}
