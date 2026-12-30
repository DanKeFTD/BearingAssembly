using HalconDotNet;
using System.Collections.Generic;
using Tool;
using System.IO;
using System;
using ChoiceTech.Halcon.Control;

namespace VisionTool
{
    public class ShapeModelMatch: ToolParaBase
    {
        public bool m_bUse = true;
        public int m_SearchROIType = 1;  //搜索ROI的类型（1：矩形  2：环形ROI）

        public HShapeModel m_ShapeModel = new HShapeModel();       // 模板需要保存
        public HRegion m_PaintRegion = new HRegion();         //涂抹区域
        public HImage m_ModelImg = new HImage();         //涂抹区域

        public double m_dAngleStart = -15;  //起始角度为度(deg)
        public double m_dAngleExtent = 30;   //角度范围
        public int m_nContrast_Low = 10;    //低对比度
        public int m_nContrast_High = 30;   //高对比度
        public int m_nMinSize = 50;         //最小长度
        public int m_nMetric = 0;          //匹配度量方式  0：不允许变化 "use_polarity"  1：忽略全局 “ignore_global_polarity”  2：忽略局部“ignore_local_polarity”
        public int m_nMinContrast = 10;    //最小对比度（用于寻找模板使用）
        public int m_nNumLevels = 4;       //金字塔层级

        //public int m_nSearchStartX = 100;  
        //public int m_nSearchStartY = 100;
        //public int m_nSearchEndX = 1000;
        //public int m_nSearchEndY = 800;

        public int m_AllowOffsetX = 3;  //允许偏差（单位：mm）
        public int m_AllowOffsetY = 3;  //允许偏差（单位：mm）

        public int m_nFindNum = 1;
        public double m_dMiniScore = 0.6;
        public string m_Name = "";            //模板参数ini节名,ini文件名，模板名称

        public HRegion m_CreateRec2ROI = new HRegion();
        public HTuple m_CreateRec2 = new HTuple();       //创建模板时的区域Tuple，需要保存
        public HRegion m_CreateCirROI = new HRegion();
        public HTuple m_CreateCir = new HTuple();    //创建模板时的区域Tuple，需要保存


        //public List<ViewWindow.Model.ROI> m_SearchROI = new List<ViewWindow.Model.ROI>();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HRegion m_SearchROI = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HTuple m_SearchRec2 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存

        public HRegion m_SearchROI_1 = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HRegion m_SearchROI_2 = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HRegion m_SearchROI_3 = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HRegion m_SearchROI_4 = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）

        public HTuple m_SearchBigCircle = new HTuple();       //查找模板时的大圆搜索区域Tuple，需要保存（暂时不用了）
        public HTuple m_SearchSmallCircle = new HTuple();     //查找模板时的小圆搜索区域Tuple，需要保存（暂时不用了）

        public HTuple m_SearchRec2_1 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存(矩形1)
        public HTuple m_SearchRec2_2 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存(矩形2)
        public HTuple m_SearchRec2_3 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存(矩形3)
        public HTuple m_SearchRec2_4 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存(矩形4)

        public HXLDCont m_ModelContours = new HXLDCont();          //模板xld轮廓(其位置在零点附近)

        //创建模板时：输出 
        public double OriginalRow = 0;   //创建模板时，模板中心的位置Row
        public double OriginalCol = 0;   //创建模板时，模板中心的位置Col
        public double StandRow = 0;   //模板中心修正时，新的中心位置（用来作为参考，观察料中心与吸嘴中心的偏移量）
        public double StandCol = 0;   //模板中心修正时，新的中心位置（用来作为参考，观察料中心与吸嘴中心的偏移量）

        public double LimtMaxOffset = 0.5;   //定位结果相差上限

        //搜索模板时：输出
        public double out_Row = 0;   //搜索模板时，模板中心的位置Row
        public double out_Col = 0;   //搜索模板时，模板中心的位置Col
        public double out_Rad = 0;   //搜索模板时，模板中心的位置Col
        public double out_Score = 0;   //搜索模板时，模板中心的位置Col
        public double out_TimeCheck = 0;    //搜索模板时，模板中心的位置Col
        public HXLDCont out_TransContCheck = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓

        public HXLDCont out_TransContCheck1 = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓
        public HXLDCont out_TransContCheck2 = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓
        public HXLDCont out_TransContCheck3 = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓
        public HXLDCont out_TransContCheck4 = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓


        public ShapeModelMatch()
        {

        }

        public ShapeModelMatch(string ModelName)
        {
            m_Name = ModelName;
            ToolName = $"形状匹配工具[{m_Name}]_";
        }


        public void GetReigon(HRegion SearchRegion,HTuple HtupleSearchRec2)
        {

            SearchRegion.GenRectangle2(HtupleSearchRec2[0].D, HtupleSearchRec2[1].D, HtupleSearchRec2[2].D, HtupleSearchRec2[3].D, HtupleSearchRec2[4].D);

        }

        /// <summary>
        /// 创建模板 ，0：创建成功，1：创建失败
        /// </summary>
        /// <returns></returns>
        public bool CreateShapeModel(HImage m_ScrImg, HRegion m_ModelROI, out HXLDCont CurCont, out HTuple CurModeRow, out HTuple CurModeCol)
        {
            try
            {
                ////创建之前，先清除模板
                //m_ShapeModel.ClearShapeModel();

                //NumLevels： 确定金字塔级别的数量。
                //AngleStart：模板可以旋转的角度起始角
                //AngleExtend：模板可以旋转的角度角度范围
                //AngleStep：角度步长
                //Optimization ：对于大模型，Optimization设置为不同于“none”的值来减少模型点的数量，如果设置为“none”，则存储所有的模型点。
                //               对于小模型，模型点数的减少不会导致搜索的加速，因为在这种情况下，通常必须检查模型的更多潜在实例。如果“优化”设置为“自动”，
                //Metric：不同方式的匹配度量。
                //(1)“use_polarity”:则图像中的对象和模型必须具有相同的对比度
                //(2)“ignore_global_polarity”，则如果对比度全局反转，也会在图像中找到对象
                //(3)“ignore_local_polarity”，则即使局部对比度发生变化，也会找到模型。
                //Contrast： 确定模型点必须具有的对比度。对比度是对对象和背景之间以及对象不同部分之间的局部灰度值差异的度量。可以包含一个值或者两个值，两个值的元组类似于滞后阈值，第一个元素确定下限阈值，而第二个元素确定上限阈值。
                //MinContrast： 该参数将模型与图像中的噪声分离，其值设置应该略大于噪声引起的灰度值变化范围。
                HImage TemImg = m_ScrImg.ReduceDomain(m_ModelROI);
                string strMetric = "use_polarity";
                if(m_nMetric == 0)
                {
                    strMetric = "use_polarity";
                }
                else if (m_nMetric == 1)
                {
                    strMetric = "ignore_global_polarity";
                }
                else if (m_nMetric == 2)
                {
                    strMetric = "ignore_local_polarity";
                }
                m_ShapeModel.CreateShapeModel(TemImg, "auto", new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, "auto", "none", strMetric,
                    new HTuple(m_nContrast_Low).TupleConcat(new HTuple(m_nContrast_High)).TupleConcat(new HTuple(m_nMinSize)), new HTuple(m_nMinContrast));
                //设置模型参数 min_contrast , timeout , border_shape_models
                //m_ShapeModel.SetShapeModelParam(new HTuple("min_contrast"), new HTuple(m_nMinContrast));  //设置最小对比度
                //m_ShapeModel.SetShapeModelParam(new HTuple("timeout"), new HTuple(1000));  //设置超时时间
                //m_ShapeModel.SetShapeModelParam(new HTuple("border_shape_models"), new HTuple("system"));  //是否允许搜索图像以外区域 ,可选 "true","false","system"
                m_ModelContours = m_ShapeModel.GetShapeModelContours(1);
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple ht = 0;
                HTuple ht2 = 0;
                HTuple row, column;
                //以“搜索ROI的中心”来表征 模板位置
                m_ModelROI.AreaCenter(out row, out column);
                hHomMat2D.VectorAngleToRigid(new HTuple(ht), new HTuple(ht2), new HTuple(0.0), row, column, 0);
                CurCont = m_ModelContours.AffineTransContourXld(hHomMat2D);
                CurModeRow = row;
                CurModeCol = column;

                TemImg.Dispose();
            }
            catch
            {
                CurCont = null;
                CurModeRow = 0;
                CurModeCol = 0;
                return false;
            }
            return true;
        }

        /// <summary>
        /// 寻找单个模板   0：成功，1：失败
        /// </summary>
        /// <param name="RowCheck">返回值Row坐标</param>
        /// <param name="ColumnCheck">返回值column坐标</param>
        /// <param name="AngleCheck">返回值Angle,单位：弧度</param>
        /// <param name="ScoreCheck">返回值Score</param>
        /// <param name="ModelCont">模板轮廓</param>
        /// <param name="TimesUs">模板匹配耗时(单位：ms)</param>
        /// <returns></returns>
        public bool FindShapeModel(HImage m_ScrImg)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                //DateTime Timestart = DateTime.Now;
                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                //ReduceImage.WriteImage("bmp", 0, "D:\\" + "3333.bmp");
                endTime = HSystem.CountSeconds();

                //DateTime TimeEnd = DateTime.Now;
                //TimeSpan ts = TimeEnd - Timestart;
                //double time = ts.TotalMilliseconds;
                if (Row.Length != 0)
                {
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, Row, Col, AngRad);
                    out_TransContCheck = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;

                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Col = 0;
                    out_Rad = 0;
                    out_Score = 0;
                    out_TransContCheck.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                out_Row = 0;
                out_Col = 0;
                out_Rad = 0;
                out_Score = 0;
                out_TransContCheck.GenEmptyObj();
                return false;
            }
        }



        /// <summary>
        /// 寻找单个模板   0：成功，1：失败
        /// </summary>
        /// <param name="RowCheck">返回值Row坐标</param>
        /// <param name="ColumnCheck">返回值column坐标</param>
        /// <param name="AngleCheck">返回值Angle,单位：弧度</param>
        /// <param name="ScoreCheck">返回值Score</param>
        /// <param name="ModelCont">模板轮廓</param>
        /// <param name="TimesUs">模板匹配耗时(单位：ms)</param>
        /// <returns></returns>
        public bool FindShapeModel(HImage m_ScrImg, ref double RowCheck, ref double ColumnCheck, ref double RadCheck, ref double ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                //DateTime Timestart = DateTime.Now;
                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                //ReduceImage.WriteImage("bmp", 0, "D:\\" + "3333.bmp");
                endTime = HSystem.CountSeconds();

                //DateTime TimeEnd = DateTime.Now;
                //TimeSpan ts = TimeEnd - Timestart;
                //double time = ts.TotalMilliseconds;
                if (Row.Length != 0)
                {
                    RowCheck = Row[0].D;
                    ColumnCheck = Col[0].D;
                    RadCheck = AngRad[0].D;
                    ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, RowCheck, ColumnCheck, RadCheck);
                    TransConts = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    out_TransContCheck = TransConts;

                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                RadCheck = 0;
                ScoreCheck = 0;
                TransConts.GenEmptyObj();
                TimesUs = -1.0;
                return false;
            }
        }

        /// <summary>
        /// 需要外部判断是否启用模版
        /// </summary>
        /// <param name="m_ScrImg"></param>
        /// <param name="RowCheck"></param>
        /// <param name="ColumnCheck"></param>
        /// <param name="RadCheck"></param>
        /// <param name="ScoreCheck"></param>
        /// <param name="TransConts"></param>
        /// <param name="TimesUs"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public bool FindShapeModelIsUseChck(HImage m_ScrImg, ref double RowCheck, ref double ColumnCheck, ref double RadCheck, ref double ScoreCheck, ref HXLDCont TransConts, ref double TimesUs )
        {
            try
            {
                if (!m_bUse)
                {
                    RowCheck = StandRow;
                    ColumnCheck = StandCol;

                    out_Row = StandRow;
                    out_Col = StandCol;
                    out_Rad = 0;
                    return true;
                }
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                //DateTime Timestart = DateTime.Now;
                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                //ReduceImage.WriteImage("bmp", 0, "D:\\" + "3333.bmp");
                endTime = HSystem.CountSeconds();

                //DateTime TimeEnd = DateTime.Now;
                //TimeSpan ts = TimeEnd - Timestart;
                //double time = ts.TotalMilliseconds;
                if (Row.Length != 0)
                {
                    RowCheck = Row[0].D;
                    ColumnCheck = Col[0].D;
                    RadCheck = AngRad[0].D;
                    ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, RowCheck, ColumnCheck, RadCheck);
                    TransConts = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    out_TransContCheck = TransConts;

                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                RadCheck = 0;
                ScoreCheck = 0;
                TransConts.GenEmptyObj();
                TimesUs = -1.0;
                return false;
            }
        }

        /// <summary>
        /// 寻找单个模板   0：成功，1：失败  （注明：使用外部搜索ROI）
        /// </summary>
        /// <param name="m_ScrImg"></param>
        /// <param name="ROI">外部搜索ROI</param>
        /// <param name="RowCheck"></param>
        /// <param name="ColumnCheck"></param>
        /// <param name="RadCheck"></param>
        /// <param name="ScoreCheck"></param>
        /// <param name="TransConts"></param>
        /// <param name="TimesUs"></param>
        /// <returns></returns>
        public bool FindShapeModel(HImage m_ScrImg, HRegion ROI, ref double RowCheck, ref double ColumnCheck, ref double RadCheck, ref double ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;
                double startTime, endTime;

                startTime = HSystem.CountSeconds();
                HImage ReduceImage = m_ScrImg.ReduceDomain(ROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                //ReduceImage.WriteImage("bmp", 0, "C:\\"+"1.bmp");

                endTime = HSystem.CountSeconds();

                if (Row.Length != 0)
                {
                    RowCheck = Row[0].D;
                    ColumnCheck = Col[0].D;
                    RadCheck = AngRad[0].D;
                    ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, RowCheck, ColumnCheck, RadCheck);
                    TransConts = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    out_TransContCheck = TransConts;

                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                RadCheck = 0;
                ScoreCheck = 0;
                TimesUs = -1.0;
                TransConts.GenEmptyObj();
                return false;
            }
        }

        // 寻找多个模板    0：成功，1：失败
        public bool FindShapeModel(HImage m_ScrImg, ref HTuple RowCheck, ref HTuple ColumnCheck, ref HTuple AngleCheck, ref HTuple ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, Ang, Score;
                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out Ang, out Score);
                endTime = HSystem.CountSeconds();

                if (Row.Length != 0)
                {
                    RowCheck = Row;
                    ColumnCheck = Col;
                    AngleCheck = Ang;
                    ScoreCheck = Score;
                    TimesUs = (endTime - startTime) * 1000.0;

                    HXLDCont shapeModelContours = m_ShapeModel.GetShapeModelContours(1);
                    HXLDCont xldCont = new HXLDCont();
                    TransConts.GenEmptyObj();
                    for (int i = 0; i < ColumnCheck.TupleLength(); i++)
                    {
                        hHomMat2D.VectorAngleToRigid(new HTuple(0), 0, 0, RowCheck[i], ColumnCheck[i], AngleCheck[i]);
                        xldCont = shapeModelContours.AffineTransContourXld(hHomMat2D);
                        TransConts = TransConts.ConcatObj(xldCont);
                    }
                    shapeModelContours.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                AngleCheck = 0;
                ScoreCheck = 0;
                TransConts.GenEmptyObj();
                TimesUs = -1.0;
                return false;
            }
        }

        public bool FindShapeModel(HImage m_ScrImg, int Count, ref HTuple RowCheck, ref HTuple ColumnCheck, ref HTuple AngleCheck, ref HTuple ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, Ang, Score;
                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, Count, 0.5, "least_squares", 8, 0.0, out Row, out Col, out Ang, out Score);
                endTime = HSystem.CountSeconds();

                if (Row.Length != 0)
                {
                    RowCheck = Row;
                    ColumnCheck = Col;
                    AngleCheck = Ang;
                    ScoreCheck = Score;
                    TimesUs = (endTime - startTime) * 1000.0;

                    HXLDCont shapeModelContours = m_ShapeModel.GetShapeModelContours(1);
                    HXLDCont xldCont = new HXLDCont();
                    TransConts.GenEmptyObj();
                    for (int i = 0; i < ColumnCheck.TupleLength(); i++)
                    {
                        hHomMat2D.VectorAngleToRigid(new HTuple(0), 0, 0, RowCheck[i], ColumnCheck[i], AngleCheck[i]);
                        xldCont = shapeModelContours.AffineTransContourXld(hHomMat2D);
                        TransConts = TransConts.ConcatObj(xldCont);
                    }
                    shapeModelContours.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                AngleCheck = 0;
                ScoreCheck = 0;
                TransConts.GenEmptyObj();
                TimesUs = -1.0;
                return false;
            }
        }

        /// <summary>
        /// 设置模板原点
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public bool SetModelOrigin(double row, double column)
        {
            try
            {
                m_ShapeModel.SetShapeModelOrigin(row, column);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 读取 模板参数，1：返回Ok ,1:缺少参数 2：缺少模板搜索区域 3：缺少模板
        /// </summary>
        /// <param name="strParaPath">参数路径</param>
        /// <param name="strSearchRegPath">搜索区域路径</param>
        /// <param name="strModelPath">模板路径</param>
        public bool ReadPara(string strFolderPath, ref string Result )
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string strModelPath = strFolderPath + "\\" + m_Name + ".shm";
            string strPaintRegionPath = strFolderPath + "\\" + m_Name + ".reg";
            string strModelImgPath = strFolderPath + "\\" + m_Name + ".bmp";
            string strSection = "ShapeModel";
            try
            {
                m_dAngleStart = IniOperate.Read_int(strSection, "m_dAngleStart", strParaPath);
                m_dAngleExtent = IniOperate.Read_int(strSection, "m_dAngleExtent", strParaPath);
                m_nMinSize = IniOperate.Read_int(strSection, "m_nMinSize", strParaPath);
                m_nContrast_Low = IniOperate.Read_int(strSection, "m_nContrast_Low", strParaPath);
                m_nContrast_High = IniOperate.Read_int(strSection, "m_nContrast", strParaPath);
                m_nNumLevels = IniOperate.Read_int(strSection, "m_nNumLevels", strParaPath);
                m_nMetric = IniOperate.Read_int(strSection, "m_nMetric", strParaPath);
                m_nMinContrast = IniOperate.Read_int(strSection, "m_nMinContrast", strParaPath);

                m_nFindNum = IniOperate.Read_int(strSection, "m_nFindNum", strParaPath);
                m_dMiniScore = IniOperate.Read_double(strSection, "m_dMiniScore", strParaPath);

                OriginalRow = IniOperate.Read_double(strSection, "OriginalRow", strParaPath);
                OriginalCol = IniOperate.Read_double(strSection, "OriginalCol", strParaPath);

                StandRow = IniOperate.Read_double(strSection, "StandRow", strParaPath);
                StandCol = IniOperate.Read_double(strSection, "StandCol", strParaPath);
                m_bUse = IniOperate.Read_bool(strSection, "m_bUse", strParaPath);

                m_CreateRec2[0] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_0", strParaPath));
                m_CreateRec2[1] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_1", strParaPath));
                m_CreateRec2[2] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_2", strParaPath));
                m_CreateRec2[3] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_3", strParaPath));
                m_CreateRec2[4] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_4", strParaPath));


                m_SearchRec2[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_0", strParaPath));
                m_SearchRec2[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1", strParaPath));
                m_SearchRec2[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2", strParaPath));
                m_SearchRec2[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3", strParaPath));
                m_SearchRec2[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4", strParaPath));


                m_SearchRec2_1[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_0", strParaPath));
                m_SearchRec2_1[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_1", strParaPath));
                m_SearchRec2_1[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_2", strParaPath));
                m_SearchRec2_1[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_3", strParaPath));
                m_SearchRec2_1[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_4", strParaPath));

                m_SearchRec2_2[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_0", strParaPath));
                m_SearchRec2_2[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_1", strParaPath));
                m_SearchRec2_2[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_2", strParaPath));
                m_SearchRec2_2[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_3", strParaPath));
                m_SearchRec2_2[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_4", strParaPath));

                m_SearchRec2_3[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_0", strParaPath));
                m_SearchRec2_3[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_1", strParaPath));
                m_SearchRec2_3[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_2", strParaPath));
                m_SearchRec2_3[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_3", strParaPath));
                m_SearchRec2_3[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_4", strParaPath));

                m_SearchRec2_4[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_0", strParaPath));
                m_SearchRec2_4[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_1", strParaPath));
                m_SearchRec2_4[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_2", strParaPath));
                m_SearchRec2_4[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_3", strParaPath));
                m_SearchRec2_4[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_4", strParaPath));


                m_SearchBigCircle[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchBigCircle_0", strParaPath));
                m_SearchBigCircle[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchBigCircle_1", strParaPath));
                m_SearchBigCircle[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchBigCircle_2", strParaPath));

                m_SearchSmallCircle[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchSmallCircle_0", strParaPath));
                m_SearchSmallCircle[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchSmallCircle_1", strParaPath));
                m_SearchSmallCircle[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchSmallCircle_2", strParaPath));

                m_SearchROIType = IniOperate.Read_int(strSection, "m_SearchROIType", strParaPath);

                LimtMaxOffset = IniOperate.Read_double(strSection, "LimtMaxOffset", strParaPath);
           
                m_ShapeModel.ReadShapeModel(strModelPath);
                this.ReadPaintReg(strPaintRegionPath);
                //this.ReadModelImg(strModelImgPath);

                return true;   //不使用
            }
            catch
            {
                if (!m_bUse)
                {
                    return true;
                }

                ToolParaReadRes = ToolName + "参数读取失败";
                Result += ToolParaReadRes;
                return false;
            }
        }
        public int WritePara(string strFolderPath)
        {
            if (Directory.Exists(strFolderPath) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(strFolderPath);
            }
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini"; ;

            if (File.Exists(strParaPath) == false)
            {
                File.Create(strParaPath).Dispose();
            }

            string strModelPath = strFolderPath + "\\" + m_Name + ".shm";
            string strPaintRegionPath = strFolderPath + "\\" + m_Name + ".reg";
            string strModelImgPath = strFolderPath + "\\" + m_Name + ".bmp";

            string strSection = "ShapeModel";
            try
            {
                if (m_Name != "")
                {
                    IniOperate.Write(strSection, "m_dAngleStart", m_dAngleStart.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_dAngleExtent", m_dAngleExtent.ToString(), strParaPath); 
                    IniOperate.Write(strSection, "m_nContrast_Low", m_nContrast_Low.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nContrast", m_nContrast_High.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nMinSize", m_nMinSize.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nMetric", m_nMetric.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nNumLevels", m_nNumLevels.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nMinContrast", m_nMinContrast.ToString(), strParaPath);

                    IniOperate.Write(strSection, "m_nFindNum", m_nFindNum.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_dMiniScore", m_dMiniScore.ToString(), strParaPath);

                    IniOperate.Write(strSection, "OriginalRow", OriginalRow.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "OriginalCol", OriginalCol.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "StandRow", StandRow.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "StandCol", StandCol.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_bUse", m_bUse.ToString(), strParaPath);

                    IniOperate.Write(strSection, "m_CreateRec2_0", m_CreateRec2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_CreateRec2_1", m_CreateRec2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_CreateRec2_2", m_CreateRec2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_CreateRec2_3", m_CreateRec2[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_CreateRec2_4", m_CreateRec2[4].D.ToString("0.000"), strParaPath);



                    IniOperate.Write(strSection, "m_SearchRec2_0", m_SearchRec2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1", m_SearchRec2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2", m_SearchRec2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3", m_SearchRec2[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4", m_SearchRec2[4].D.ToString("0.000"), strParaPath);


                    IniOperate.Write(strSection, "m_SearchRec2_1_0", m_SearchRec2_1[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1_1", m_SearchRec2_1[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1_2", m_SearchRec2_1[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1_3", m_SearchRec2_1[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1_4", m_SearchRec2_1[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchRec2_2_0", m_SearchRec2_2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2_1", m_SearchRec2_2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2_2", m_SearchRec2_2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2_3", m_SearchRec2_2[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2_4", m_SearchRec2_2[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchRec2_3_0", m_SearchRec2_3[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3_1", m_SearchRec2_3[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3_2", m_SearchRec2_3[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3_3", m_SearchRec2_3[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3_4", m_SearchRec2_3[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchRec2_4_0", m_SearchRec2_4[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4_1", m_SearchRec2_4[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4_2", m_SearchRec2_4[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4_3", m_SearchRec2_4[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4_4", m_SearchRec2_4[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchBigCircle_0", m_SearchBigCircle[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchBigCircle_1", m_SearchBigCircle[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchBigCircle_2", m_SearchBigCircle[2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchSmallCircle_0", m_SearchSmallCircle[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchSmallCircle_1", m_SearchSmallCircle[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchSmallCircle_2", m_SearchSmallCircle[2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchROIType", m_SearchROIType.ToString(), strParaPath);

                    IniOperate.Write(strSection, "LimtMaxOffset", LimtMaxOffset.ToString(), strParaPath);


                }
                //写模板
                m_ShapeModel.WriteShapeModel(strModelPath);
            }
            catch
            {
                return 3;
            }
            return 0;
        }

        public bool WritePaintReg(string strPaintRegPath)
        {
            try
            {
                if(m_PaintRegion!=null)
                m_PaintRegion.WriteRegion(strPaintRegPath);
            }
            catch
            {
                return false;
            }
            return true;
        }
        public bool ReadPaintReg(string strPaintRegPath)
        {
            try
            {

                HOperatorSet.SetSystem("clip_region", "false");
                if (m_PaintRegion != null)
                    m_PaintRegion.ReadRegion(strPaintRegPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool WriteModelImg(string strModeImgPath)
        {
            try
            {
                m_ModelImg.WriteImage("bmp", 0, strModeImgPath);
            }
            catch
            {
                return true;
            }
            return false;
        }
        public bool ReadModelImg(string strModeImgPath)
        {
            try
            {
                m_ModelImg.ReadImage(strModeImgPath);
            }
            catch
            {
                return false;
            }
            return true;
        }





        /// <summary>
        ///  寻找单个模板：根据固定index的ROI （用于 刻码定位）
        /// </summary>
        /// <param name="m_ScrImg"></param>
        /// <param name="index"></param>
        /// <param name="RowCheck"></param>
        /// <param name="ColumnCheck"></param>
        /// <param name="RadCheck"></param>
        /// <param name="ScoreCheck"></param>
        /// <param name="TransConts"></param>
        /// <param name="TimesUs"></param>
        /// <returns></returns>
        public bool FindShapeModelMarkLocate(HImage m_ScrImg, int index, ref double RowCheck, ref double ColumnCheck, ref double RadCheck, ref double ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                //DateTime Timestart = DateTime.Now;
                if (index == 1)
                {
                    m_SearchROI_1.GenRectangle2(m_SearchRec2_1[0].D, m_SearchRec2_1[1].D, m_SearchRec2_1[2].D, m_SearchRec2_1[3].D, m_SearchRec2_1[4].D);
                    HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI_1);
                    m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, 1, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                    ReduceImage.Dispose();
                }
                else if (index == 2)
                {
                    m_SearchROI_2.GenRectangle2(m_SearchRec2_2[0].D, m_SearchRec2_2[1].D, m_SearchRec2_2[2].D, m_SearchRec2_2[3].D, m_SearchRec2_2[4].D);
                    HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI_2);
                    m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, 1, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                    ReduceImage.Dispose();
                }
                else if (index == 3)
                {
                    m_SearchROI_3.GenRectangle2(m_SearchRec2_3[0].D, m_SearchRec2_3[1].D, m_SearchRec2_3[2].D, m_SearchRec2_3[3].D, m_SearchRec2_3[4].D);
                    HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI_3);
                    m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, 1, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                    ReduceImage.Dispose();
                }
                else
                {
                    m_SearchROI_4.GenRectangle2(m_SearchRec2_4[0].D, m_SearchRec2_4[1].D, m_SearchRec2_4[2].D, m_SearchRec2_4[3].D, m_SearchRec2_4[4].D);
                    HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI_4);
                    m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, 1, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                    ReduceImage.Dispose();
                }
                //SortImageCoordinate(ref Row, ref Col, ref AngRad, ref Score);

                //ReduceImage.WriteImage("bmp", 0, "D:\\" + "3333.bmp");
                endTime = HSystem.CountSeconds();

                //DateTime TimeEnd = DateTime.Now;
                //TimeSpan ts = TimeEnd - Timestart;
                //double time = ts.TotalMilliseconds;
                if (Row.Length != 0)
                {
                    RowCheck = Row[0].D;
                    ColumnCheck = Col[0].D;
                    RadCheck = AngRad[0].D;
                    ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, RowCheck, ColumnCheck, RadCheck);
                    TransConts = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    if (index == 1)
                    {
                        out_TransContCheck1 = shapeModelCont.AffineTransContourXld(hHomMat2D);
                    }
                    else if (index == 2)
                    {
                        out_TransContCheck2 = shapeModelCont.AffineTransContourXld(hHomMat2D);
                    }
                    else if (index == 3)
                    {
                        out_TransContCheck3 = shapeModelCont.AffineTransContourXld(hHomMat2D);
                    }
                    else if (index == 4)
                    {
                        out_TransContCheck4 = shapeModelCont.AffineTransContourXld(hHomMat2D);
                    }
                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Col = 0;
                    out_Rad = 0;
                    out_Score = 0;
                    if (index == 1)
                    {
                        out_TransContCheck1.GenEmptyObj();
                    }
                    else if (index == 2)
                    {
                        out_TransContCheck2.GenEmptyObj();
                    }
                    else if (index == 3)
                    {
                        out_TransContCheck3.GenEmptyObj();
                    }
                    else if (index == 4)
                    {
                        out_TransContCheck4.GenEmptyObj();
                    }
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                out_Row = 0;
                out_Col = 0;
                out_Rad = 0;
                out_Score = 0;
                if (index == 1)
                {
                    out_TransContCheck1.GenEmptyObj();
                }
                else if (index == 2)
                {
                    out_TransContCheck2.GenEmptyObj();
                }
                else if (index == 3)
                {
                    out_TransContCheck3.GenEmptyObj();
                }
                else if (index == 4)
                {
                    out_TransContCheck4.GenEmptyObj();
                }
                TransConts.GenEmptyObj();
                return false;
            }
        }

        public static void SortImageCoordinate(ref HTuple RowCheck, ref HTuple ColumnCheck, ref HTuple AngleCheck, ref HTuple Score)
        {
            if (ColumnCheck.Length == 1)
            {

            }
            else if (ColumnCheck.Length == 2 || ColumnCheck.Length == 3 || ColumnCheck.Length == 4)
            {
                //排序
                HTuple row = 0, col = 0, rad = 0, score = 0;
                for (int i = 0; i < ColumnCheck.Length - 1; i++)
                {
                    for (int j = 0; j < ColumnCheck.Length - 1 - i; j++)
                    {
                        if (ColumnCheck[j].D > ColumnCheck[j + 1].D)
                        {
                            row = RowCheck[j];
                            col = ColumnCheck[j];
                            rad = AngleCheck[j];
                            score = Score[j];

                            RowCheck[j] = RowCheck[j + 1];
                            ColumnCheck[j] = ColumnCheck[j + 1];
                            AngleCheck[j] = AngleCheck[j + 1];
                            Score[j] = Score[j + 1];

                            RowCheck[j + 1] = row;
                            ColumnCheck[j + 1] = col;
                            AngleCheck[j + 1] = rad;
                            Score[j + 1] = score;
                        }
                    }
                }

                ////利用halcon中的TupleSortIndex排序
                ////返回 按升序排序后的tuple元素的"索引"
                //HTuple hv_Indices;
                //HOperatorSet.TupleSortIndex(ColumnCheck, out hv_Indices);
                //for (int index = 0; index < ColumnCheck.Length; index++)
                //{
                //    RowCheck[index] = RowCheck[hv_Indices.TupleSelect(index)];
                //    ColumnCheck[index] = ColumnCheck[hv_Indices.TupleSelect(index)];
                //    AngleCheck[index] = AngleCheck[hv_Indices.TupleSelect(index)];
                //    Score[index] = Score[hv_Indices.TupleSelect(index)];
                //}
            }
        }

        public bool ShapeModelScaleMoveToCenter(HShapeModel ShapeModel, HTuple angle, HTuple Scalex, HTuple Scaley, out HXLDCont DownOneModelRegionTrans)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HHomMat2D hHomMat2D2 = new HHomMat2D();
                HHomMat2D hHomMat2D3 = new HHomMat2D();
                HTuple ht = 0;
                HTuple ht2 = 0;
                double row = 0.0;
                double column = 0.0;
                double length = 0.0;
                double length2 = 0.0;
                double phi = angle;
                HXLDCont shapeModelContours = ShapeModel.GetShapeModelContours(1);
                shapeModelContours.GenRectangle2ContourXld(row, column, phi, length, length2);
                hHomMat2D.VectorAngleToRigid(new HTuple(ht), new HTuple(ht2), new HTuple(0.0), 513, 641, angle);
                DownOneModelRegionTrans = shapeModelContours.AffineTransContourXld(hHomMat2D);
                hHomMat2D2 = hHomMat2D.HomMat2dScale(Scalex, Scaley, 513, 641);
                DownOneModelRegionTrans = shapeModelContours.AffineTransContourXld(hHomMat2D2);

                shapeModelContours.Dispose();
                return true;
            }
            catch
            {
                DownOneModelRegionTrans = null;
                return false;
            }
        }

        public bool ResultIsOK(bool Result, ResutAlgo Rusult, int index)
        {
            try
            {
                if (!Result)
                {
                    Rusult.Row[index] = 0.0;
                    Rusult.Col[index] = 0.0;
                    Rusult.Rad[index] = 0.0;
                    Rusult.Score[index] = 0.0;
                    Rusult.AlgoOK = false;
                    Rusult.AlgoDone = true;
                    Rusult.ResultString[index] = "模板NG";
                    return false;
                }
                else
                {
                    Rusult.Row[index] = out_Row;
                    Rusult.Col[index] = out_Col;
                    Rusult.Rad[index] = out_Rad;
                    Rusult.Score[index] = out_Score;
                    Rusult.ResultString[index] = "模板OK";
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public void ShowUIRusult(HWindow_Final hWnd)
        {
            try
            {
                if (out_TransContCheck.Key != IntPtr.Zero && out_TransContCheck.Key != null)
                {
                    hWnd.DispObj(out_TransContCheck);
                }
            }
            catch (Exception ex)
            {

            }
        }



    }


    public class ShapeModelMatch2: ToolParaBase
    {
        public bool m_bUse = true;
        public int m_SearchROIType = 1;  //搜索ROI的类型（1：矩形  2：环形ROI）

        public HShapeModel m_ShapeModel = new HShapeModel();       // 模板需要保存
        public HRegion m_PaintRegion = new HRegion();         //涂抹区域
        public HImage m_ModelImg = new HImage();         //涂抹区域

        public double m_dAngleStart = -15;  //起始角度为度(deg)
        public double m_dAngleExtent = 30;   //角度范围
        public int m_nContrast = 30;       //对比度
        public int m_nMinContrast = 20;    //最小对比度
        public int m_nMinSize = 50;        //最小长度
        public int m_nNumLevels = 4;       //金字塔层级

        //public int m_nSearchStartX = 100;  
        //public int m_nSearchStartY = 100;
        //public int m_nSearchEndX = 1000;
        //public int m_nSearchEndY = 800;

        public int m_AllowOffsetX = 3;  //允许偏差（单位：mm）
        public int m_AllowOffsetY = 3;  //允许偏差（单位：mm）

        public int m_nFindNum = 1;
        public double m_dMiniScore = 0.6;
        public string m_Name = "";            //模板参数ini节名,ini文件名，模板名称

        public HRegion m_CreateRec2ROI = new HRegion();
        public HTuple m_CreateRec2 = new HTuple();       //创建模板时的区域Tuple，需要保存
        public HRegion m_CreateCirROI = new HRegion();
        public HTuple m_CreateCir = new HTuple();    //创建模板时的区域Tuple，需要保存


        //public List<ViewWindow.Model.ROI> m_SearchROI = new List<ViewWindow.Model.ROI>();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HRegion m_SearchROI = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HTuple m_SearchRec2 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存

        public HRegion m_SearchROI_1 = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HRegion m_SearchROI_2 = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HRegion m_SearchROI_3 = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）
        public HRegion m_SearchROI_4 = new HRegion();   //查找模板时的搜索区域Region（全局 的 中间变量）

        public HTuple m_SearchBigCircle = new HTuple();       //查找模板时的大圆搜索区域Tuple，需要保存（暂时不用了）
        public HTuple m_SearchSmallCircle = new HTuple();     //查找模板时的小圆搜索区域Tuple，需要保存（暂时不用了）

        public HTuple m_SearchRec2_1 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存(矩形1)
        public HTuple m_SearchRec2_2 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存(矩形2)
        public HTuple m_SearchRec2_3 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存(矩形3)
        public HTuple m_SearchRec2_4 = new HTuple();    //查找模板时的搜索区域Tuple，需要保存(矩形4)

        public HXLDCont m_ModelContours = new HXLDCont();          //模板xld轮廓(其位置在零点附近)

        //创建模板时：输出 
        public double OriginalRow = 0;   //创建模板时，模板中心的位置Row
        public double OriginalCol = 0;   //创建模板时，模板中心的位置Col
        public double StandRow = 0;   //模板中心修正时，新的中心位置（用来作为参考，观察料中心与吸嘴中心的偏移量）
        public double StandCol = 0;   //模板中心修正时，新的中心位置（用来作为参考，观察料中心与吸嘴中心的偏移量）


        //搜索模板时：输出
        public double out_Row = 0;   //搜索模板时，模板中心的位置Row
        public double out_Col = 0;   //搜索模板时，模板中心的位置Col
        public double out_Rad = 0;   //搜索模板时，模板中心的位置Col
        public double out_Score = 0;   //搜索模板时，模板中心的位置Col
        public double out_TimeCheck = 0;    //搜索模板时，模板中心的位置Col
        public HXLDCont out_TransContCheck = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓

        public HXLDCont out_TransContCheck1 = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓
        public HXLDCont out_TransContCheck2 = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓
        public HXLDCont out_TransContCheck3 = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓
        public HXLDCont out_TransContCheck4 = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓

        public ShapeModelMatch2()
        {

        }

        public ShapeModelMatch2(string ModelName)
        {
            m_Name = ModelName;
            ToolName = $"模版工具[{m_Name}]_";
        }

        /// <summary>
        /// 创建模板 ，0：创建成功，1：创建失败
        /// </summary>
        /// <returns></returns>
        public bool CreateShapeModel(HImage m_ScrImg, HRegion m_ModelROI, out HXLDCont CurCont, out HTuple CurModeRow, out HTuple CurModeCol)
        {
            try
            {
                HImage TemImg = m_ScrImg.ReduceDomain(m_ModelROI);
                m_ShapeModel.CreateShapeModel(TemImg, "auto", new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, "auto", "none", "use_polarity",
                    new HTuple(m_nMinContrast).TupleConcat(new HTuple(m_nContrast)).TupleConcat(new HTuple(m_nMinSize)), new HTuple(m_nMinContrast));
                m_ModelContours = m_ShapeModel.GetShapeModelContours(1);
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple ht = 0;
                HTuple ht2 = 0;
                HTuple row, column;
                //以“搜索ROI的中心”来表征 模板位置
                m_ModelROI.AreaCenter(out row, out column);
                hHomMat2D.VectorAngleToRigid(new HTuple(ht), new HTuple(ht2), new HTuple(0.0), row, column, 0);
                CurCont = m_ModelContours.AffineTransContourXld(hHomMat2D);
                CurModeRow = row;
                CurModeCol = column;

                TemImg.Dispose();
            }
            catch
            {
                CurCont = null;
                CurModeRow = 0;
                CurModeCol = 0;
                return false;
            }
            return true;
        }

        /// <summary>
        /// 寻找单个模板   0：成功，1：失败
        /// </summary>
        /// <param name="RowCheck">返回值Row坐标</param>
        /// <param name="ColumnCheck">返回值column坐标</param>
        /// <param name="AngleCheck">返回值Angle,单位：弧度</param>
        /// <param name="ScoreCheck">返回值Score</param>
        /// <param name="ModelCont">模板轮廓</param>
        /// <param name="TimesUs">模板匹配耗时(单位：ms)</param>
        /// <returns></returns>
        public bool FindShapeModel(HImage m_ScrImg)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                //DateTime Timestart = DateTime.Now;
                //m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);

                //m_SearchROI = m_SearchBigCircle.Difference(m_SearchSmallCircle);
                

                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                //ReduceImage.WriteImage("bmp", 0, "D:\\" + "3333.bmp");
                endTime = HSystem.CountSeconds();

                //DateTime TimeEnd = DateTime.Now;
                //TimeSpan ts = TimeEnd - Timestart;
                //double time = ts.TotalMilliseconds;
                if (Row.Length != 0)
                {
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, Row, Col, AngRad);
                    out_TransContCheck = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;

                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Col = 0;
                    out_Rad = 0;
                    out_Score = 0;
                    out_TransContCheck.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                out_Row = 0;
                out_Col = 0;
                out_Rad = 0;
                out_Score = 0;
                out_TransContCheck.GenEmptyObj();
                return false;
            }
        }



        /// <summary>
        /// 寻找单个模板   0：成功，1：失败
        /// </summary>
        /// <param name="RowCheck">返回值Row坐标</param>
        /// <param name="ColumnCheck">返回值column坐标</param>
        /// <param name="AngleCheck">返回值Angle,单位：弧度</param>
        /// <param name="ScoreCheck">返回值Score</param>
        /// <param name="ModelCont">模板轮廓</param>
        /// <param name="TimesUs">模板匹配耗时(单位：ms)</param>
        /// <returns></returns>
        public bool FindShapeModel(HImage m_ScrImg, ref double RowCheck, ref double ColumnCheck, ref double RadCheck, ref double ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                //DateTime Timestart = DateTime.Now;
                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                //ReduceImage.WriteImage("bmp", 0, "D:\\" + "3333.bmp");
                endTime = HSystem.CountSeconds();

                //DateTime TimeEnd = DateTime.Now;
                //TimeSpan ts = TimeEnd - Timestart;
                //double time = ts.TotalMilliseconds;
                if (Row.Length != 0)
                {
                    RowCheck = Row[0].D;
                    ColumnCheck = Col[0].D;
                    RadCheck = AngRad[0].D;
                    ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, RowCheck, ColumnCheck, RadCheck);
                    TransConts = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    out_TransContCheck = TransConts;

                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                RadCheck = 0;
                ScoreCheck = 0;
                TransConts.GenEmptyObj();
                TimesUs = -1.0;
                return false;
            }
        }


        /// <summary>
        /// 寻找单个模板   0：成功，1：失败  （注明：使用外部搜索ROI）
        /// </summary>
        /// <param name="m_ScrImg"></param>
        /// <param name="ROI">外部搜索ROI</param>
        /// <param name="RowCheck"></param>
        /// <param name="ColumnCheck"></param>
        /// <param name="RadCheck"></param>
        /// <param name="ScoreCheck"></param>
        /// <param name="TransConts"></param>
        /// <param name="TimesUs"></param>
        /// <returns></returns>
        public bool FindShapeModel(HImage m_ScrImg, HRegion ROI, ref double RowCheck, ref double ColumnCheck, ref double RadCheck, ref double ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;
                double startTime, endTime;

                startTime = HSystem.CountSeconds();
                HImage ReduceImage = m_ScrImg.ReduceDomain(ROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                //ReduceImage.WriteImage("bmp", 0, "C:\\"+"1.bmp");

                endTime = HSystem.CountSeconds();

                if (Row.Length != 0)
                {
                    RowCheck = Row[0].D;
                    ColumnCheck = Col[0].D;
                    RadCheck = AngRad[0].D;
                    ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, RowCheck, ColumnCheck, RadCheck);
                    TransConts = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    out_TransContCheck = TransConts;

                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                RadCheck = 0;
                ScoreCheck = 0;
                TimesUs = -1.0;
                TransConts.GenEmptyObj();
                return false;
            }
        }

        // 寻找多个模板    0：成功，1：失败
        public bool FindShapeModel(HImage m_ScrImg, ref HTuple RowCheck, ref HTuple ColumnCheck, ref HTuple AngleCheck, ref HTuple ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, Ang, Score;
                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "least_squares", 8, 0.0, out Row, out Col, out Ang, out Score);
                endTime = HSystem.CountSeconds();

                if (Row.Length != 0)
                {
                    RowCheck = Row;
                    ColumnCheck = Col;
                    AngleCheck = Ang;
                    ScoreCheck = Score;
                    TimesUs = (endTime - startTime) * 1000.0;

                    HXLDCont shapeModelContours = m_ShapeModel.GetShapeModelContours(1);
                    HXLDCont xldCont = new HXLDCont();
                    TransConts.GenEmptyObj();
                    for (int i = 0; i < ColumnCheck.TupleLength(); i++)
                    {
                        hHomMat2D.VectorAngleToRigid(new HTuple(0), 0, 0, RowCheck[i], ColumnCheck[i], AngleCheck[i]);
                        xldCont = shapeModelContours.AffineTransContourXld(hHomMat2D);
                        TransConts = TransConts.ConcatObj(xldCont);
                    }
                    shapeModelContours.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                AngleCheck = 0;
                ScoreCheck = 0;
                TransConts.GenEmptyObj();
                TimesUs = -1.0;
                return false;
            }
        }

        public bool FindShapeModel(HImage m_ScrImg, int Count, ref HTuple RowCheck, ref HTuple ColumnCheck, ref HTuple AngleCheck, ref HTuple ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, Ang, Score;
                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI);
                if (m_ShapeModel == null || m_ShapeModel.IsInitialized() == false)
                {
                    return false;
                }
                m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, Count, 0.5, "least_squares", 8, 0.0, out Row, out Col, out Ang, out Score);
                endTime = HSystem.CountSeconds();

                if (Row.Length != 0)
                {
                    RowCheck = Row;
                    ColumnCheck = Col;
                    AngleCheck = Ang;
                    ScoreCheck = Score;
                    TimesUs = (endTime - startTime) * 1000.0;

                    HXLDCont shapeModelContours = m_ShapeModel.GetShapeModelContours(1);
                    HXLDCont xldCont = new HXLDCont();
                    TransConts.GenEmptyObj();
                    for (int i = 0; i < ColumnCheck.TupleLength(); i++)
                    {
                        hHomMat2D.VectorAngleToRigid(new HTuple(0), 0, 0, RowCheck[i], ColumnCheck[i], AngleCheck[i]);
                        xldCont = shapeModelContours.AffineTransContourXld(hHomMat2D);
                        TransConts = TransConts.ConcatObj(xldCont);
                    }
                    shapeModelContours.Dispose();
                    return true;
                }
                else
                {
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                RowCheck = 0;
                ColumnCheck = 0;
                AngleCheck = 0;
                ScoreCheck = 0;
                TransConts.GenEmptyObj();
                TimesUs = -1.0;
                return false;
            }
        }

        /// <summary>
        /// 设置模板原点
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public bool SetModelOrigin(double row, double column)
        {
            try
            {
                m_ShapeModel.SetShapeModelOrigin(row, column);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 读取 模板参数，1：返回Ok ,1:缺少参数 2：缺少模板搜索区域 3：缺少模板
        /// </summary>
        /// <param name="strParaPath">参数路径</param>
        /// <param name="strSearchRegPath">搜索区域路径</param>
        /// <param name="strModelPath">模板路径</param>
        public bool ReadPara(string strFolderPath, ref string Result)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string strModelPath = strFolderPath + "\\" + m_Name + ".shm";
            string strPaintRegionPath = strFolderPath + "\\" + m_Name + ".reg";
            string strModelImgPath = strFolderPath + "\\" + m_Name + ".bmp";
            string strSection = "ShapeModel";
            try
            {
                m_dAngleStart = IniOperate.Read_int(strSection, "m_dAngleStart", strParaPath);
                m_dAngleExtent = IniOperate.Read_int(strSection, "m_dAngleExtent", strParaPath);
                m_nMinSize = IniOperate.Read_int(strSection, "m_nMinSize", strParaPath);
                m_nMinContrast = IniOperate.Read_int(strSection, "m_nMinContrast", strParaPath);
                m_nContrast = IniOperate.Read_int(strSection, "m_nContrast", strParaPath);
                m_nNumLevels = IniOperate.Read_int(strSection, "m_nNumLevels", strParaPath);
                m_nFindNum = IniOperate.Read_int(strSection, "m_nFindNum", strParaPath);
                m_dMiniScore = IniOperate.Read_double(strSection, "m_dMiniScore", strParaPath);

                OriginalRow = IniOperate.Read_double(strSection, "OriginalRow", strParaPath);
                OriginalCol = IniOperate.Read_double(strSection, "OriginalCol", strParaPath);

                StandRow = IniOperate.Read_double(strSection, "StandRow", strParaPath);
                StandCol = IniOperate.Read_double(strSection, "StandCol", strParaPath);

                //m_CreateRec2[0] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_0", strParaPath));
                //m_CreateRec2[1] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_1", strParaPath));
                //m_CreateRec2[2] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_2", strParaPath));
                //m_CreateRec2[3] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_3", strParaPath));
                //m_CreateRec2[4] = new HTuple(IniOperate.Read_double(strSection, "m_CreateRec2_4", strParaPath));


                m_SearchRec2[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_0", strParaPath));
                m_SearchRec2[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1", strParaPath));
                m_SearchRec2[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2", strParaPath));
                m_SearchRec2[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3", strParaPath));
                m_SearchRec2[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4", strParaPath));


                m_SearchRec2_1[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_0", strParaPath));
                m_SearchRec2_1[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_1", strParaPath));
                m_SearchRec2_1[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_2", strParaPath));
                m_SearchRec2_1[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_3", strParaPath));
                m_SearchRec2_1[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1_4", strParaPath));

                m_SearchRec2_2[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_0", strParaPath));
                m_SearchRec2_2[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_1", strParaPath));
                m_SearchRec2_2[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_2", strParaPath));
                m_SearchRec2_2[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_3", strParaPath));
                m_SearchRec2_2[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2_4", strParaPath));

                m_SearchRec2_3[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_0", strParaPath));
                m_SearchRec2_3[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_1", strParaPath));
                m_SearchRec2_3[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_2", strParaPath));
                m_SearchRec2_3[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_3", strParaPath));
                m_SearchRec2_3[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3_4", strParaPath));

                m_SearchRec2_4[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_0", strParaPath));
                m_SearchRec2_4[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_1", strParaPath));
                m_SearchRec2_4[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_2", strParaPath));
                m_SearchRec2_4[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_3", strParaPath));
                m_SearchRec2_4[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4_4", strParaPath));


                m_SearchBigCircle[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchBigCircle_0", strParaPath));
                m_SearchBigCircle[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchBigCircle_1", strParaPath));
                m_SearchBigCircle[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchBigCircle_2", strParaPath));

                m_SearchSmallCircle[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchSmallCircle_0", strParaPath));
                m_SearchSmallCircle[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchSmallCircle_1", strParaPath));
                m_SearchSmallCircle[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchSmallCircle_2", strParaPath));

                m_SearchROIType = IniOperate.Read_int(strSection, "m_SearchROIType", strParaPath);

                m_ShapeModel.ReadShapeModel(strModelPath);

                //this.ReadPaintReg(strPaintRegionPath);
                //this.ReadModelImg(strModelImgPath);

                return true;   //不使用
            }
            catch
            {
                ToolParaReadRes = ToolName + "参数读取失败";
                Result += ToolParaReadRes;
                return false;
            }
        }
        public int WritePara(string strFolderPath)
        {
            if (Directory.Exists(strFolderPath) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(strFolderPath);
            }
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini"; ;

            if (File.Exists(strParaPath) == false)
            {
                File.Create(strParaPath).Dispose();
            }

            string strModelPath = strFolderPath + "\\" + m_Name + ".shm";
            string strPaintRegionPath = strFolderPath + "\\" + m_Name + ".reg";
            string strModelImgPath = strFolderPath + "\\" + m_Name + ".bmp";

            string strSection = "ShapeModel";
            try
            {
                if (m_Name != "")
                {
                    IniOperate.Write(strSection, "m_dAngleStart", m_dAngleStart.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_dAngleExtent", m_dAngleExtent.ToString(), strParaPath);

                    IniOperate.Write(strSection, "m_nMinSize", m_nMinSize.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nMinContrast", m_nMinContrast.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nContrast", m_nContrast.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nNumLevels", m_nNumLevels.ToString(), strParaPath);

                    IniOperate.Write(strSection, "m_nFindNum", m_nFindNum.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_dMiniScore", m_dMiniScore.ToString(), strParaPath);

                    IniOperate.Write(strSection, "OriginalRow", OriginalRow.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "OriginalCol", OriginalCol.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "StandRow", StandRow.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "StandCol", StandCol.ToString("0.000"), strParaPath);

                    //IniOperate.Write(strSection, "m_CreateRec2_0", m_CreateRec2[0].D.ToString("0.000"), strParaPath);
                    //IniOperate.Write(strSection, "m_CreateRec2_1", m_CreateRec2[1].D.ToString("0.000"), strParaPath);
                    //IniOperate.Write(strSection, "m_CreateRec2_2", m_CreateRec2[2].D.ToString("0.000"), strParaPath);
                    //IniOperate.Write(strSection, "m_CreateRec2_3", m_CreateRec2[3].D.ToString("0.000"), strParaPath);
                    //IniOperate.Write(strSection, "m_CreateRec2_4", m_CreateRec2[4].D.ToString("0.000"), strParaPath);


                    IniOperate.Write(strSection, "m_SearchRec2_0", m_SearchRec2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1", m_SearchRec2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2", m_SearchRec2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3", m_SearchRec2[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4", m_SearchRec2[4].D.ToString("0.000"), strParaPath);


                    IniOperate.Write(strSection, "m_SearchRec2_1_0", m_SearchRec2_1[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1_1", m_SearchRec2_1[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1_2", m_SearchRec2_1[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1_3", m_SearchRec2_1[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_1_4", m_SearchRec2_1[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchRec2_2_0", m_SearchRec2_2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2_1", m_SearchRec2_2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2_2", m_SearchRec2_2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2_3", m_SearchRec2_2[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_2_4", m_SearchRec2_2[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchRec2_3_0", m_SearchRec2_3[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3_1", m_SearchRec2_3[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3_2", m_SearchRec2_3[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3_3", m_SearchRec2_3[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_3_4", m_SearchRec2_3[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchRec2_4_0", m_SearchRec2_4[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4_1", m_SearchRec2_4[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4_2", m_SearchRec2_4[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4_3", m_SearchRec2_4[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchRec2_4_4", m_SearchRec2_4[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchBigCircle_0", m_SearchBigCircle[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchBigCircle_1", m_SearchBigCircle[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchBigCircle_2", m_SearchBigCircle[2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchSmallCircle_0", m_SearchSmallCircle[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchSmallCircle_1", m_SearchSmallCircle[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_SearchSmallCircle_2", m_SearchSmallCircle[2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_SearchROIType", m_SearchROIType.ToString(), strParaPath);
                }
                //写模板
                m_ShapeModel.WriteShapeModel(strModelPath);
                //
                //this.WritePaintReg(strPaintRegionPath);

                //this.WriteModelImg(strModelImgPath);

            }
            catch
            {
                return 3;
            }
            return 0;
        }

        //public bool WritePaintReg(string strPaintRegPath)
        //{
        //    try
        //    {
        //        m_PaintRegion.WriteRegion(strPaintRegPath);
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //    return true;
        //}
        //public bool ReadPaintReg(string strPaintRegPath)
        //{
        //    try
        //    {
        //        HOperatorSet.SetSystem("clip_region", "false");
        //        m_PaintRegion.ReadRegion(strPaintRegPath);
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //    return true;
        //}

        //public bool WriteModelImg(string strModeImgPath)
        //{
        //    try
        //    {
        //        m_ModelImg.WriteImage("bmp", 0, strModeImgPath);
        //    }
        //    catch
        //    {
        //        return true;
        //    }
        //    return false;
        //}
        //public bool ReadModelImg(string strModeImgPath)
        //{
        //    try
        //    {
        //        m_ModelImg.ReadImage(strModeImgPath);
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //    return true;
        //}





        /// <summary>
        ///  寻找单个模板：根据固定index的ROI （用于 刻码定位）
        /// </summary>
        /// <param name="m_ScrImg"></param>
        /// <param name="index"></param>
        /// <param name="RowCheck"></param>
        /// <param name="ColumnCheck"></param>
        /// <param name="RadCheck"></param>
        /// <param name="ScoreCheck"></param>
        /// <param name="TransConts"></param>
        /// <param name="TimesUs"></param>
        /// <returns></returns>
        public bool FindShapeModelMarkLocate(HImage m_ScrImg, int index, ref double RowCheck, ref double ColumnCheck, ref double RadCheck, ref double ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                //DateTime Timestart = DateTime.Now;
                if (index == 1)
                {
                    m_SearchROI_1.GenRectangle2(m_SearchRec2_1[0].D, m_SearchRec2_1[1].D, m_SearchRec2_1[2].D, m_SearchRec2_1[3].D, m_SearchRec2_1[4].D);
                    HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI_1);
                    m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, 1, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                    ReduceImage.Dispose();
                }
                else if (index == 2)
                {
                    m_SearchROI_2.GenRectangle2(m_SearchRec2_2[0].D, m_SearchRec2_2[1].D, m_SearchRec2_2[2].D, m_SearchRec2_2[3].D, m_SearchRec2_2[4].D);
                    HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI_2);
                    m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, 1, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                    ReduceImage.Dispose();
                }
                else if (index == 3)
                {
                    m_SearchROI_3.GenRectangle2(m_SearchRec2_3[0].D, m_SearchRec2_3[1].D, m_SearchRec2_3[2].D, m_SearchRec2_3[3].D, m_SearchRec2_3[4].D);
                    HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI_3);
                    m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, 1, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                    ReduceImage.Dispose();
                }
                else
                {
                    m_SearchROI_4.GenRectangle2(m_SearchRec2_4[0].D, m_SearchRec2_4[1].D, m_SearchRec2_4[2].D, m_SearchRec2_4[3].D, m_SearchRec2_4[4].D);
                    HImage ReduceImage = m_ScrImg.ReduceDomain(m_SearchROI_4);
                    m_ShapeModel.FindShapeModel(ReduceImage, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, 1, 0.5, "least_squares", 8, 0.0, out Row, out Col, out AngRad, out Score);
                    ReduceImage.Dispose();
                }
                //SortImageCoordinate(ref Row, ref Col, ref AngRad, ref Score);

                //ReduceImage.WriteImage("bmp", 0, "D:\\" + "3333.bmp");
                endTime = HSystem.CountSeconds();

                //DateTime TimeEnd = DateTime.Now;
                //TimeSpan ts = TimeEnd - Timestart;
                //double time = ts.TotalMilliseconds;
                if (Row.Length != 0)
                {
                    RowCheck = Row[0].D;
                    ColumnCheck = Col[0].D;
                    RadCheck = AngRad[0].D;
                    ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;
                    HXLDCont shapeModelCont = m_ShapeModel.GetShapeModelContours(1);
                    hHomMat2D.VectorAngleToRigid(0, 0, 0, RowCheck, ColumnCheck, RadCheck);
                    TransConts = shapeModelCont.AffineTransContourXld(hHomMat2D);

                    out_Row = Row[0].D;
                    out_Col = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    if (index == 1)
                    {
                        out_TransContCheck1 = shapeModelCont.AffineTransContourXld(hHomMat2D);
                    }
                    else if (index == 2)
                    {
                        out_TransContCheck2 = shapeModelCont.AffineTransContourXld(hHomMat2D);
                    }
                    else if (index == 3)
                    {
                        out_TransContCheck3 = shapeModelCont.AffineTransContourXld(hHomMat2D);
                    }
                    else if (index == 4)
                    {
                        out_TransContCheck4 = shapeModelCont.AffineTransContourXld(hHomMat2D);
                    }
                    shapeModelCont.Dispose();
                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Col = 0;
                    out_Rad = 0;
                    out_Score = 0;
                    if (index == 1)
                    {
                        out_TransContCheck1.GenEmptyObj();
                    }
                    else if (index == 2)
                    {
                        out_TransContCheck2.GenEmptyObj();
                    }
                    else if (index == 3)
                    {
                        out_TransContCheck3.GenEmptyObj();
                    }
                    else if (index == 4)
                    {
                        out_TransContCheck4.GenEmptyObj();
                    }
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch
            {
                out_Row = 0;
                out_Col = 0;
                out_Rad = 0;
                out_Score = 0;
                if (index == 1)
                {
                    out_TransContCheck1.GenEmptyObj();
                }
                else if (index == 2)
                {
                    out_TransContCheck2.GenEmptyObj();
                }
                else if (index == 3)
                {
                    out_TransContCheck3.GenEmptyObj();
                }
                else if (index == 4)
                {
                    out_TransContCheck4.GenEmptyObj();
                }
                TransConts.GenEmptyObj();
                return false;
            }
        }

        public static void SortImageCoordinate(ref HTuple RowCheck, ref HTuple ColumnCheck, ref HTuple AngleCheck, ref HTuple Score)
        {
            if (ColumnCheck.Length == 1)
            {

            }
            else if (ColumnCheck.Length == 2 || ColumnCheck.Length == 3 || ColumnCheck.Length == 4)
            {
                //排序
                HTuple row = 0, col = 0, rad = 0, score = 0;
                for (int i = 0; i < ColumnCheck.Length - 1; i++)
                {
                    for (int j = 0; j < ColumnCheck.Length - 1 - i; j++)
                    {
                        if (ColumnCheck[j].D > ColumnCheck[j + 1].D)
                        {
                            row = RowCheck[j];
                            col = ColumnCheck[j];
                            rad = AngleCheck[j];
                            score = Score[j];

                            RowCheck[j] = RowCheck[j + 1];
                            ColumnCheck[j] = ColumnCheck[j + 1];
                            AngleCheck[j] = AngleCheck[j + 1];
                            Score[j] = Score[j + 1];

                            RowCheck[j + 1] = row;
                            ColumnCheck[j + 1] = col;
                            AngleCheck[j + 1] = rad;
                            Score[j + 1] = score;
                        }
                    }
                }

                ////利用halcon中的TupleSortIndex排序
                ////返回 按升序排序后的tuple元素的"索引"
                //HTuple hv_Indices;
                //HOperatorSet.TupleSortIndex(ColumnCheck, out hv_Indices);
                //for (int index = 0; index < ColumnCheck.Length; index++)
                //{
                //    RowCheck[index] = RowCheck[hv_Indices.TupleSelect(index)];
                //    ColumnCheck[index] = ColumnCheck[hv_Indices.TupleSelect(index)];
                //    AngleCheck[index] = AngleCheck[hv_Indices.TupleSelect(index)];
                //    Score[index] = Score[hv_Indices.TupleSelect(index)];
                //}
            }
        }

        public bool ShapeModelScaleMoveToCenter(HShapeModel ShapeModel, HTuple angle, HTuple Scalex, HTuple Scaley, out HXLDCont DownOneModelRegionTrans)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HHomMat2D hHomMat2D2 = new HHomMat2D();
                HHomMat2D hHomMat2D3 = new HHomMat2D();
                HTuple ht = 0;
                HTuple ht2 = 0;
                double row = 0.0;
                double column = 0.0;
                double length = 0.0;
                double length2 = 0.0;
                double phi = angle;
                HXLDCont shapeModelContours = ShapeModel.GetShapeModelContours(1);
                shapeModelContours.GenRectangle2ContourXld(row, column, phi, length, length2);
                hHomMat2D.VectorAngleToRigid(new HTuple(ht), new HTuple(ht2), new HTuple(0.0), 513, 641, angle);
                DownOneModelRegionTrans = shapeModelContours.AffineTransContourXld(hHomMat2D);
                hHomMat2D2 = hHomMat2D.HomMat2dScale(Scalex, Scaley, 513, 641);
                DownOneModelRegionTrans = shapeModelContours.AffineTransContourXld(hHomMat2D2);

                shapeModelContours.Dispose();
                return true;
            }
            catch
            {
                DownOneModelRegionTrans = null;
                return false;
            }
        }


        public bool ResultIsOK(bool Result, ResutAlgo Rusult,int index)
        {
            try
            {
                if (!Result)
                {
                    Rusult.Row[index] = 0.0;
                    Rusult.Col[index] = 0.0;
                    Rusult.Rad[index] = 0.0;
                    Rusult.Score[index] = 0.0;
                    Rusult.AlgoOK = false;
                    Rusult.AlgoDone = true;
                    Rusult.ResultString[index] = "模板NG";
                    return false;
                }
                else
                {
                    Rusult.Row[index] = out_Row;
                    Rusult.Col[index] = out_Col;
                    Rusult.Rad[index] = out_Rad;
                    Rusult.Score[index] = out_Score;
                    Rusult.ResultString[index] = "模板OK";
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public void ShowUIRusult(HWindow_Final hWnd)
        {
            try
            {
                if (out_TransContCheck.Key != IntPtr.Zero && out_TransContCheck.Key != null)
                {
                    hWnd.DispObj(out_TransContCheck);
                }
            }
            catch (Exception ex)
            {

                
            }
        
        }


    }
}
