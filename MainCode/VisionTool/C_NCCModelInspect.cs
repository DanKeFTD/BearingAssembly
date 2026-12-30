using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using Tool;

namespace VisionTool
{
   public  class NccModelMatch:ToolParaBase
    {
        public bool m_bUse = true;
        public int m_SearchROIType = 1;  //搜索ROI的类型（1：矩形  2：4个矩形，3：环形ROI）

        public HShapeModel m_ShapeModel = new HShapeModel();       //模板需要保存

        public HNCCModel m_NccModel = new HNCCModel();       //模板需要保存

        public double m_dAngleStart = -15;  //起始角度为度(deg)
        public double m_dAngleExtent = 30;   //角度范围
        //public int m_nContrast = 30;       //对比度
        //public int m_nMinContrast = 20;    //最下对比度
       // public int m_nMinSize = 50;        //最小长度
        public int m_nNumLevels = 4;       //金字塔层级

       // public HRegion m_SearchROI = new HRegion();     //查找模板时的搜索区域Region（全局 的 中间变量）

        public double out_Row = 0;   //搜索模板时，模板中心的位置Row
        public double out_Column = 0;   //搜索模板时，模板中心的位置Col
        public double out_Rad = 0;   //搜索模板时，模板中心的位置Col
        public double out_Score = 0;   //搜索模板时，模板中心的位置Col
        public double out_TimeCheck = 0;    //搜索模板时，模板中心的位置Col
        public HXLDCont out_TransContCheck = new HXLDCont();  //搜索模板时，仿射变换以后的xld轮廓

        public int m_nFindNum = 1;
        public double m_dMiniScore = 0.6;
        public string m_Name = "";            //模板参数ini节名,ini文件名，模板名称
        public NccModelMatch()
        {
            //m_SearchROI.GenEmptyRegion();   //申请内存：内容为空，但是地址不为空
           
        }
        public HXLDCont m_ModelContours = new HXLDCont();          //模板xld轮廓(其位置在零点附近)

        public NccModelMatch(string ModelName)
        {
            m_Name = ModelName;
            ToolName = $"NCC工具[{m_Name}]_";
            //  m_SearchROI.GenEmptyRegion();     //申请内存：内容为空，但是地址不为空

        }
        /// <summary>
        /// 创建模板 ，0：创建成功，1：创建失败
        /// </summary>
        /// <returns></returns>
        public bool CreateNccModel(HImage m_ScrImg, HRegion m_ModelROI, out HXLDCont CurCont, out HTuple CurModeRow, out HTuple CurModeCol)
        {
            try
            {
                HImage TemImg = m_ScrImg.ReduceDomain(m_ModelROI);
                m_NccModel.CreateNccModel(TemImg, "auto", new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, "auto", "use_polarity");
               // m_ModelContours = m_NccModel.GetShapeModelContours(1);
                HTuple ht = 0;
                HTuple ht2 = 0;
                HTuple row, column;
                //以“搜索ROI的中心”来表征 模板位置
                m_ModelROI.AreaCenter(out row, out column);
                HObject CrosXld = new HObject();
                HOperatorSet.GenEmptyObj(out CrosXld);
                HOperatorSet.GenCrossContourXld(out CrosXld, row, column, 20, 0);
                CurCont = new HXLDCont(CrosXld);
                CurModeRow = row;
                CurModeCol = column;
                TemImg.Dispose();
                CrosXld.Dispose();
                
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
        public bool FindNccModel2(HImage m_ScrImg, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                if (m_NccModel == null)
                {
                    return false;
                }
                if (m_NccModel.IsInitialized() == false)
                {
                    return false;
                }

                m_NccModel.FindNccModel(m_ScrImg, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "false", 10, out Row, out Col, out AngRad, out Score);

                // HOperatorSet.FindNccModel(ho_ImageReduced1, hv_ModelID, (new HTuple(0)).TupleRad() , (new HTuple(360)).TupleRad(), 0.9, 1, 0.5, "true", 0, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
                endTime = HSystem.CountSeconds();

                if (Row.Length != 0)
                {
                   // RowCheck = Row[0].D;
                    //ColumnCheck = Col[0].D;
                    //RadCheck = AngRad[0].D;
                    //ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;

                    HObject CrosXld = new HObject();
                    HOperatorSet.GenEmptyObj(out CrosXld);
                    HOperatorSet.GenCrossContourXld(out CrosXld, Row[0].D, Col[0].D, 20, 0);
                    //TransConts = new HXLDCont(CrosXld);

                    out_Row = Row[0].D;
                    out_Column = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    out_TransContCheck = new HXLDCont(CrosXld);

                    CrosXld.Dispose();
                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Column = 0;
                    out_Rad = 0;
                    out_Score = 0;
                    out_TransContCheck.GenEmptyObj();
                    //TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch (Exception ex)
            {
                out_Row = 0;
                out_Column = 0;
                out_Rad = 0;
                out_Score = 0;
                out_TransContCheck.GenEmptyObj();
                //TransConts.GenEmptyObj();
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
        public bool FindNccModel(HImage m_ScrImg, ref double RowCheck, ref double ColumnCheck, ref double RadCheck, ref double ScoreCheck, ref HXLDCont TransConts, ref double TimesUs)
        {
            try
            {
                HHomMat2D hHomMat2D = new HHomMat2D();
                HTuple Row, Col, AngRad, Score;

                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                if (m_NccModel == null)
                {
                    return false;
                }
                if (m_NccModel.IsInitialized() == false)
                {
                    return false;
                }

                m_NccModel.FindNccModel(m_ScrImg, new HTuple(m_dAngleStart).TupleRad().D, new HTuple(m_dAngleExtent).TupleRad().D, m_dMiniScore, m_nFindNum, 0.5, "false",10, out Row, out Col, out AngRad, out Score);

               // HOperatorSet.FindNccModel(ho_ImageReduced1, hv_ModelID, (new HTuple(0)).TupleRad() , (new HTuple(360)).TupleRad(), 0.9, 1, 0.5, "true", 0, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
                endTime = HSystem.CountSeconds();

                if (Row.Length != 0)
                {
                    RowCheck = Row[0].D;
                    ColumnCheck = Col[0].D;
                    RadCheck = AngRad[0].D;
                    ScoreCheck = Score[0].D;
                    TimesUs = (endTime - startTime) * 1000.0;

                    HObject CrosXld = new HObject();
                    HOperatorSet.GenEmptyObj(out CrosXld);
                    HOperatorSet.GenCrossContourXld(out CrosXld, RowCheck, ColumnCheck, 20, 0);
                    TransConts = new HXLDCont(CrosXld);

                    out_Row = Row[0].D;
                    out_Column = Col[0].D;
                    out_Rad = AngRad[0].D;
                    out_Score = Score[0].D;
                    out_TimeCheck = (endTime - startTime) * 1000.0;
                    out_TransContCheck = new HXLDCont(CrosXld);

                    CrosXld.Dispose();
                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Column = 0;
                    out_Rad = 0;
                    out_Score = 0;
                    out_TransContCheck.GenEmptyObj();
                    TransConts.GenEmptyObj();
                    return false;
                }
            }
            catch (Exception ex)
            {
                out_Row = 0;
                out_Column = 0;
                out_Rad = 0;
                out_Score = 0;
                out_TransContCheck.GenEmptyObj();
                TransConts.GenEmptyObj();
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

            string strModelPath = strFolderPath + "\\" + m_Name + ".ncm";

            string strSection = "ShapeModel";
            try
            {
                m_dAngleStart = IniOperate.Read_int(strSection, "m_dAngleStart", strParaPath);
                m_dAngleExtent = IniOperate.Read_int(strSection, "m_dAngleExtent", strParaPath);
                //m_nMinSize = IniOperate.Read_int(strSection, "m_nMinSize", strParaPath);
                //m_nMinContrast = IniOperate.Read_int(strSection, "m_nMinContrast", strParaPath);
                //m_nContrast = IniOperate.Read_int(strSection, "m_nContrast", strParaPath);
                m_nNumLevels = IniOperate.Read_int(strSection, "m_nNumLevels", strParaPath);
                m_nFindNum = IniOperate.Read_int(strSection, "m_nFindNum", strParaPath);
                m_dMiniScore = IniOperate.Read_double(strSection, "m_dMiniScore", strParaPath);
                m_SearchROIType = IniOperate.Read_int(strSection, "m_SearchROIType", strParaPath);
                m_NccModel.ReadNccModel(strModelPath);
                return true;   
            }
            catch
            {
                ToolParaReadRes = ToolName + "参数读取失败";
                Result += ToolParaReadRes;
                return false;
            }
        }

        /// <summary>
        /// 写入参数
        /// </summary>
        /// <param name="strFolderPath"></param>
        /// <returns></returns>
        public int WritePara(string strFolderPath)
        {
            //参数路劲
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            //模板名称
            string strModelPath = strFolderPath + "\\" + m_Name + ".ncm";
            //m_ShapeModel.WriteShapeModel(strFolderPath);
            string strSection = "ShapeModel";
            try
            {
                if (m_Name != "")
                {
                    IniOperate.Write(strSection, "m_dAngleStart", m_dAngleStart.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_dAngleExtent", m_dAngleExtent.ToString(), strParaPath);

                    //IniOperate.Write(strSection, "m_nMinSize", m_nMinSize.ToString(), strParaPath);
                    //IniOperate.Write(strSection, "m_nMinContrast", m_nMinContrast.ToString(), strParaPath);
                    //IniOperate.Write(strSection, "m_nContrast", m_nContrast.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_nNumLevels", m_nNumLevels.ToString(), strParaPath);

                    IniOperate.Write(strSection, "m_nFindNum", m_nFindNum.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_dMiniScore", m_dMiniScore.ToString(), strParaPath);

                    IniOperate.Write(strSection, "m_SearchROIType", m_SearchROIType.ToString(), strParaPath);
                }
                //写模板
                m_NccModel.WriteNccModel(strModelPath);

            }
            catch (Exception ex)
            {
                return 3;
            }
            return 0;
        }




    }
}
