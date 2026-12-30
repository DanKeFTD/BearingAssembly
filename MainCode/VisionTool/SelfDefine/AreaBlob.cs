using ChoiceTech.Halcon.Control;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;
/// <summary>
///说明：这是一个斑点分析算法类,目前支持5个区域的斑点分析，如需增加自行添加
///Author：swj
///Time：2026/5/25
/// </summary>
namespace VisionTool
{
    public class CheckAlgo
    {
        //Blob检测
        public const int CheckNum = 5;
        public List<AraBlobData> BlobList = new List<AraBlobData>();
        public  readonly string[] BlobCheckArry = new string[]
        {
              "斑点检测1",
              "斑点检测2",
              "斑点检测3",
              "斑点检测4",
              "斑点检测5",
        };

       

        //还可以添加各种算法工具
        public string m_Name = "";

        public string OutBlobResStr = "";
        public CheckAlgo(string Name)
        {
            m_Name = Name;
            for (int i = 0; i < CheckNum; i++)
            {
                AraBlobData BlobData = new AraBlobData(BlobCheckArry[i]);
                BlobList.Add(BlobData);
            }
        }

        public CheckAlgo()
        { 
        
        
        }


        public bool CheckBlob2(HImage m_ScrImg, HHomMat2D hHomMat2D)
        {
            bool ret = true;
            for (int i = 0; i < BlobList.Count; i++)
            {
                if (!BlobList[i].RegionAreaCheck(m_ScrImg, hHomMat2D))
                {
                    OutBlobResStr = $"{BlobList[i].RemarkName}:NG \r\n";
                    ret=false;
                }
                 if(BlobList[i].UseCheck)
                {
                    OutBlobResStr = $"{BlobList[i].RemarkName}:OK \r\n";
                }
            }
            return ret;
        }
        public bool ResultIsOK(bool Result, ResutAlgo Rusult, int index)
        {
            try
            {
                if (!Result)
                {
                    Rusult.AlgoOK = false;
                    Rusult.AlgoDone = true;
                    Rusult.ResultString[index] += " 斑点NG";
                    return false;
                }
                else
                {
                    Rusult.ResultString[index] += ";斑点OK";
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool CheckBlob(HImage m_ScrImg, HHomMat2D hHomMat2D)
        {
            bool ret = true;
            bool Result = true;
            for (int i = 0; i < BlobList.Count; i++)
            {
                if (BlobList[i].BlboFunction == (int)AraBlobData.BlobFunSelect.BlobThre)
                {
                    ret = BlobList[i].RegionAreaCheck(m_ScrImg, hHomMat2D);
                }
                else if (BlobList[i].BlboFunction == (int)AraBlobData.BlobFunSelect.WhiteAreaCheck)
                {
                    ret = BlobList[i].WhitDefectCheck(m_ScrImg);
                }

                if (!ret)
                {
                    OutBlobResStr = $"{BlobList[i].RemarkName}:NG \r\n";
                    Result = false;
                }
                if (BlobList[i].UseCheck)
                {
                    OutBlobResStr = $"{BlobList[i].RemarkName}:OK \r\n";
                }
            }
            return Result;
        }

        public void ShowUIRusult(HWindow_Final hWnd,int Size,ref int startY , int rowSpacing,string ColorStr)
        {
           
            foreach (var blobData in BlobList.Where(b => b.UseCheck))
            {
                string BlobResult = "";
                if (blobData.BlboFunction == (int)AraBlobData.BlobFunSelect.BlobThre)
                {
                    BlobResult = $"{blobData.RemarkName}: {(blobData.ChekOK ? "OK" : "NG")};面积：{blobData.OutArea}";

                    if (blobData.OutSearchRigion != null&&blobData.OutSearchRigion.Key != IntPtr.Zero)
                    {
                        if (blobData.ChekOK)
                        {
                            hWnd.DispObj(blobData.OutSearchRigion, "green", false);
                        }
                        else
                        {
                            hWnd.DispObj(blobData.OutSearchRigion, "red", false);
                        }

                        if (blobData.OutRigion!= null&&blobData.OutRigion.Key != IntPtr.Zero  )
                        {
                            hWnd.DispObj(blobData.OutRigion, "yellow", true);
                        }

                    }
                }
                else if (blobData.BlboFunction == (int)AraBlobData.BlobFunSelect.WhiteAreaCheck)
                {
                    BlobResult = $"{blobData.RemarkName}: {(blobData.ChekOK ? "OK" : "NG")};个数：{blobData.OurAreaCount}面积：{blobData.OutArea}";
                    if (blobData.OutRigion != null&&blobData.OutRigion.Key != IntPtr.Zero)
                    {
                        hWnd.DispObj(blobData.OutRigion, "yellow", true);
                    }
                }
                hWnd.DispTxt(BlobResult, ColorStr, startY+=rowSpacing, 50, Size);
            }
        }


        public void UpBlobRusutDisplay(HWindow_Final hWnd, int Size, ref int startY, int rowSpacing, string ColorStr)
        {

            foreach (var blobData in BlobList.Where(b => b.UseCheck))
            {
                string BlobResult = "";
                if (blobData.BlboFunction == (int)AraBlobData.BlobFunSelect.BlobThre)
                {
                    BlobResult = $"{blobData.RemarkName}: {(blobData.ChekOK ? "OK" : "NG")};面积：{blobData.OutArea}";

                    if (blobData.OutSearchRigion != null && blobData.OutSearchRigion.Key != IntPtr.Zero)
                    {
                        if (blobData.ChekOK)
                        {
                            hWnd.DispObj(blobData.OutSearchRigion, "green", false);
                        }
                        else
                        {
                            hWnd.DispObj(blobData.OutSearchRigion, "red", false);
                        }

                        if (blobData.CheckName!="斑点检测5" && blobData.OutRigion != null && blobData.OutRigion.Key != IntPtr.Zero)
                        {
                            hWnd.DispObj(blobData.OutRigion, "yellow", true);
                        }

                    }
                }
                else if (blobData.BlboFunction == (int)AraBlobData.BlobFunSelect.WhiteAreaCheck)
                {
                    BlobResult = $"{blobData.RemarkName}: {(blobData.ChekOK ? "OK" : "NG")};个数：{blobData.OurAreaCount}面积：{blobData.OutArea}";
                    if (blobData.OutRigion != null && blobData.OutRigion.Key != IntPtr.Zero)
                    {
                        hWnd.DispObj(blobData.OutRigion, "yellow", true);
                    }
                }
                hWnd.DispTxt(BlobResult, ColorStr, startY += rowSpacing, 100, Size);
            }
        }

        public bool CheckWhiteReigon(HImage m_ScrImg)
        {

            if (!BlobList[0].WhitDefectCheck(m_ScrImg))
            {
                OutBlobResStr = $"{"异色检测"}:NG \r\n";
                return false;
        }

            return true;
        }
        public void WaitArearDisplay(HWindow_Final hWnd, int Size, ref int startY, int rowSpacing, string ColorStr)
        { 
        
            AraBlobData blobData = BlobList[0];
            string BlobResult = $"{"异色检测"}: {(blobData.ChekOK ? "OK" : "NG")};个数：{blobData.OurAreaCount}面积：{blobData.OutArea}";
            hWnd.DispTxt(BlobResult, ColorStr, startY += rowSpacing, 100, Size);

            if (blobData.OutRigion.Key != IntPtr.Zero && blobData.OutRigion.Key != null)
            {
                hWnd.DispObj(blobData.OutRigion, "yellow", true);
            }


        }


        public bool WritePara(string strFolderPath)
        {
            if (System.IO.Directory.Exists(strFolderPath) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(strFolderPath);
            }
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

            if (File.Exists(strParaPath) == false)
            {
                File.Create(strParaPath).Dispose();
            }

            // string strParaPath = strFolderPath;
            if (File.Exists(strParaPath) == false)
            {
                File.Create(strParaPath).Dispose();
            }

            for (int i = 0; i < BlobList.Count; i++)
            {
                BlobList[i].WritePara(strParaPath);
            }

            return true;
        }
        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            for (int i = 0; i < BlobList.Count; i++)
            {
                BlobList[i].ReadPara(strParaPath);
            }
            return true;

        }

    }

    public  class AraBlobData
    {
        public enum BloabCheckStyle
        { 
           greater=0,   //大于阈值
           Less=1,      //小于阈值
        
        }


        public enum BlobFunSelect        // Blob分析方法
        { 
           BlobThre=0,        //基本阈值分割
           WhiteAreaCheck=1,  //动态阈值分割--白色异色查找
        
        }


        public AraBlobData(string name)
        {
            CheckName = name;
        }

        #region 公共参数
        public string RemarkName { get; set; }           //检测项目名字
        public string CheckName { get; set; }            //检测项

        public HRegion SeachRegion = new HRegion();      //搜索区域

        public HTuple SearchRec2 = new HTuple();         //搜索区域存储
        public bool UseCheck { get; set; }               //是否启用
        public bool UseShapeModel { get; set; }          //是否启用模版跟随

        public int BlboFunction { get; set; } = 0;       //默认使用方法1

        #endregion


        #region 通用检测结果
        public HRegion OutRigion = new HRegion();       //输出区域
        public double OutArea { get; set; }             //输出面积

        public int OurAreaCount { get; set; }           //区域个数
        public bool ChekOK { get; set; }                //检测结果

        public HRegion OutSearchRigion = new HRegion();  //输出区域
        #endregion




        #region blob 方法1:BlobThre方法-检测参数


        public double HighGray { get; set; }     //高灰度值

        public double LowGray { get; set; }      //低灰度值

        public double AraThr { get; set; }     //面积阈值

        public int CheckStyle { get; set; }     //大于或者小于阈值检测

        /// <summary>
        /// 检测算法
        /// </summary>
        /// <param name="m_ScrImg">原图</param>
        /// <param name="hHomMat2D">放射变换矩阵：用于模版跟随</param>
        /// <returns></returns>
        public bool RegionAreaCheck(HImage m_ScrImg, HHomMat2D hHomMat2D)
        {


            try
            {
                double startTime, endTime;
                double row, col;
                startTime = HSystem.CountSeconds();

                if (!UseCheck) return true;

                SeachRegion.GenRectangle2(SearchRec2[0].D, SearchRec2[1].D, SearchRec2[2].D, SearchRec2[3].D, SearchRec2[4].D);

                if (UseShapeModel)
                {
                    OutSearchRigion = hHomMat2D.AffineTransRegion(SeachRegion, "nearest_neighbor");
                }
                else
                {
                    HHomMat2D TemphHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                    OutSearchRigion = TemphHomMat2D.AffineTransRegion(SeachRegion, "nearest_neighbor");
                }
                HImage ReduceImage = m_ScrImg.ReduceDomain(OutSearchRigion);

                HRegion TempRegion = ReduceImage.Threshold((double)LowGray, HighGray);

                HRegion TempRegion2 = TempRegion.OpeningCircle(1.0);

                HRegion TempRegion3 = TempRegion2.Connection();

                OutRigion = TempRegion3.SelectShapeStd("max_area", 60);

                OutArea = OutRigion.AreaCenter(out row, out col);

                if (CheckStyle == (int)BloabCheckStyle.greater)
                {
                    ChekOK = OutArea >= AraThr;
                    return ChekOK;
                }
                else if (CheckStyle == (int)BloabCheckStyle.Less)
                {
                    ChekOK = OutArea <= AraThr;
                    return ChekOK;
                }
                return false;
            }
            catch
            {
                OutArea = 0;
                OutRigion.GenEmptyRegion();
                return false;
            }
        }


        #endregion

        #region blob 方法2 ：WhiteAreaCheck-检测参数

        public double ScaleMult { get; set; } = 2.3;  //增强对比度算子
        public double ScaleAdd { get; set; } = -280;

        public double Lightoffset { get; set; } = 100;
        public double AraThr2 { get; set; } = 5;     //面积阈值

        public int AreaCountLimit { get; set; } = 10;

        public double AreaLimit { get; set; } = 100;

        /// <summary>
        /// 检测算法
        /// </summary>
        /// <param name="m_ScrImg">原图</param>
        /// <returns></returns>
        public bool WhitDefectCheck(HImage m_ScrImg)
        {

            if (!UseCheck) return true;
            try
            {
                HObject ho_Image111, ho_Image = null, ho_Region = null;
                HObject ho_RegionFillUp = null, ho_ConnectedRegions = null;
                HObject ho_SelectedRegions = null, ho_RegionErosion = null;
                HObject ho_ImageReduced = null, ho_ImageScaled = null, ho_ImageMean = null;
                HObject ho_RegionDynThresh = null, ho_ConnectedRegions1 = null;
                HObject ho_SelectedRegions1 = null, ho_RegionTrans = null, ho_RegionUnion = null;

                // Local control variables 

                HTuple hv_WindowHandle = new HTuple(), hv_ImageFiles = new HTuple();
                HTuple hv_Index = new HTuple(), hv_Number1 = new HTuple();
                HTuple hv_Area = new HTuple(), hv_Row = new HTuple(), hv_Column = new HTuple();
                HTuple hv_message = new HTuple();
                // Initialize local and output iconic variables 
                HOperatorSet.GenEmptyObj(out ho_Region);
                HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
                HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
                HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
                HOperatorSet.GenEmptyObj(out ho_RegionErosion);
                HOperatorSet.GenEmptyObj(out ho_ImageReduced);
                HOperatorSet.GenEmptyObj(out ho_ImageScaled);
                HOperatorSet.GenEmptyObj(out ho_ImageMean);
                HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
                HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
                HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
                HOperatorSet.GenEmptyObj(out ho_RegionTrans);
                HOperatorSet.GenEmptyObj(out ho_RegionUnion);


                //****区域获取**********************
                HOperatorSet.Threshold(m_ScrImg, out ho_Region, 0, 100);
                ho_RegionFillUp.Dispose();
                HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionFillUp, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions, "max_area", 70);
                ho_RegionErosion.Dispose();
                HOperatorSet.ErosionCircle(ho_SelectedRegions, out ho_RegionErosion, 20);
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(m_ScrImg, ho_RegionErosion, out ho_ImageReduced);

                //*******图像增强*********************
                ho_ImageScaled.Dispose();
                HOperatorSet.ScaleImage(ho_ImageReduced, out ho_ImageScaled, ScaleMult/10.0, ScaleAdd);

                //基于平滑后的图像做背景估计
                ho_ImageMean.Dispose();
                HOperatorSet.MeanImage(ho_ImageScaled, out ho_ImageMean, 31, 31);
                //对比度阈值，可微调
                ho_RegionDynThresh.Dispose();
                HOperatorSet.DynThreshold(ho_ImageScaled, ho_ImageMean, out ho_RegionDynThresh, Lightoffset, "light");
                ho_ConnectedRegions1.Dispose();
                HOperatorSet.Connection(ho_RegionDynThresh, out ho_ConnectedRegions1);
                ho_SelectedRegions1.Dispose();
                HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions1, "area", "and", AraThr2, 99999);
                hv_Number1.Dispose();
                HOperatorSet.CountObj(ho_SelectedRegions1, out hv_Number1);
                ho_RegionTrans.Dispose();
                HOperatorSet.ShapeTrans(ho_SelectedRegions1, out ho_RegionTrans, "outer_circle");
                ho_RegionUnion.Dispose();
                HOperatorSet.Union1(ho_SelectedRegions1, out ho_RegionUnion);
                hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                HOperatorSet.AreaCenter(ho_RegionUnion, out hv_Area, out hv_Row, out hv_Column);

                if (hv_Area.Length == 0)
                {
                    ChekOK = true;
                    OutArea = 0;
                    OurAreaCount = 0;
                    OutRigion = null;
                    return true;

                }

                OutArea = hv_Area;
                OurAreaCount = hv_Number1;
                OutRigion = new HRegion(ho_RegionTrans);

                if (hv_Number1 > AreaCountLimit && hv_Area > AreaLimit)
                {
                    ChekOK = false;
                    return false;
                }
                ChekOK = true;
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }

        #endregion




        #region 参数保存/读写
        public bool ReadPara(string strParaPath)
        {

            string m_Section = CheckName;
            try
            {
                RemarkName = IniOperate.Read_string(m_Section, "RemarkName", strParaPath);
                UseShapeModel = IniOperate.Read_bool(m_Section, "UseShapeModel", strParaPath);
                UseCheck = IniOperate.Read_bool(m_Section, "UseCheck", strParaPath);
                SearchRec2[0] = new HTuple(IniOperate.Read_double(m_Section, "SearchRec2_0", strParaPath));
                SearchRec2[1] = new HTuple(IniOperate.Read_double(m_Section, "SearchRec2_1", strParaPath));
                SearchRec2[2] = new HTuple(IniOperate.Read_double(m_Section, "SearchRec2_2", strParaPath));
                SearchRec2[3] = new HTuple(IniOperate.Read_double(m_Section, "SearchRec2_3", strParaPath));
                SearchRec2[4] = new HTuple(IniOperate.Read_double(m_Section, "SearchRec2_4", strParaPath));

                BlboFunction = IniOperate.Read_int(m_Section, "BlboFunction", strParaPath);
                

                #region BlobThre参数
                HighGray = IniOperate.Read_double(m_Section, "HighGray", strParaPath);
                LowGray = IniOperate.Read_double(m_Section, "LowGray", strParaPath);
                AraThr = IniOperate.Read_double(m_Section, "AraThr", strParaPath);
                CheckStyle = IniOperate.Read_int(m_Section, "CheckStyle", strParaPath);
                #endregion

                #region WhiteAreaCheck 参数
                ScaleMult = IniOperate.Read_double(m_Section, "ScaleMult", strParaPath);
                ScaleAdd = IniOperate.Read_double(m_Section, "ScaleAdd", strParaPath);
                Lightoffset = IniOperate.Read_double(m_Section, "Lightoffset", strParaPath);
                AraThr2 = IniOperate.Read_double(m_Section, "AraThr2", strParaPath);
                AreaCountLimit = IniOperate.Read_int(m_Section, "AreaCountLimit", strParaPath);
                AreaLimit = IniOperate.Read_int(m_Section, "AreaLimit", strParaPath);
                #endregion


                return true;   //不使用
            }
            catch
            {
                return false;
            }
        }

        public bool WritePara(string strParaPath)
        {
            string m_Section = CheckName;
            try
            {
                if (m_Section != "")
                {
                    IniOperate.Write(m_Section, "UseShapeModel", UseShapeModel.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "UseCheck", UseCheck.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "RemarkName", RemarkName.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "SearchRec2_0", SearchRec2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "SearchRec2_1", SearchRec2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "SearchRec2_2", SearchRec2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "SearchRec2_3", SearchRec2[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "SearchRec2_4", SearchRec2[4].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "BlboFunction", BlboFunction.ToString(), strParaPath);

                    #region BlobThre参数
                    IniOperate.Write(m_Section, "HighGray", HighGray.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "LowGray", LowGray.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "AraThr", AraThr.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "CheckStyle", CheckStyle.ToString(), strParaPath);
                    #endregion

                    #region WhiteAreaCheck 参数
                    IniOperate.Write(m_Section, "ScaleMult", ScaleMult.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "ScaleAdd", ScaleAdd.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "Lightoffset", Lightoffset.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "AraThr2", AraThr2.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "AreaCountLimit", AreaCountLimit.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "AreaLimit", AreaLimit.ToString(), strParaPath);
                    #endregion


                }
                return true;
            }
            catch
            {
                return false;
            }
        }



        #endregion


  


    }


}
