using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using Tool;
using ChoiceTech.Halcon.Control;

namespace VisionTool
{

    //剪口定位-数据设置
    public class CutLoctionData
    {

        //保存
        public double StandImagePos = 0;  //基准图像坐标
        public double OffsetLimit = 0;    //偏差偏离值
        //输出
        public double OffsetDisImage = 0;  //与基准偏差值
        public double CutImageX = 0;
        public double CutImageY = 0;

        public bool CheckOffsetLimit()
        {
            try
            {
                if (Math.Abs(OffsetDisImage) > OffsetLimit ) return false;

                return true;
            }
            catch (Exception )
            {

                return false;
            }
        }

        public bool WritePara(string strParaPath)
        {
            try
            {
                string Section = "CutLoctionData";
                IniOperate.Write(Section, "StandImagePos", StandImagePos.ToString(), strParaPath);
                IniOperate.Write(Section, "OffsetLimit", OffsetLimit.ToString(), strParaPath);
             
                return true;
            }
            catch
            {
                return false;
            }

        }
        public bool ReadPara(string strParaPath)
        {
            try
            {
                string Section = "CutLoctionData";
                StandImagePos = IniOperate.Read_double(Section,  "StandImagePos", strParaPath);
                OffsetLimit = IniOperate.Read_double(Section, "OffsetLimit", strParaPath);
                return true;
            }
            catch
            {
                return false;
            }

        }

    }

    //剪口检查-数据设置
    public class CutCheckData
    {

        //保存
        public double StandDis = 0;      //标准剪口距离
        public double OffsetLimit = 0;   //剪口距离偏移上限值
        //输出
        public double OutDis = 0;        //实际剪口距离
        public double OutoffsetDis = 0;  //实际偏差距离

        public bool CheckOffsetLimit()
        {
            try
            {
                OutoffsetDis = OutDis - StandDis;
                if (OutDis > (StandDis+ OffsetLimit) || OutDis < (StandDis- OffsetLimit)) return false;

                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }
        public bool WritePara(string strParaPath)
        {
            try
            {
                string Section = "CutCheckData";
                IniOperate.Write(Section, "StandDis", StandDis.ToString(), strParaPath);
                IniOperate.Write(Section, "OffsetLimit", OffsetLimit.ToString(), strParaPath);

                return true;
            }
            catch
            {
                return false;
            }

        }
        public bool ReadPara(string strParaPath)
        {
            try
            {
                string Section = "CutCheckData";
                StandDis = IniOperate.Read_double(Section, "StandDis", strParaPath);
                OffsetLimit = IniOperate.Read_double(Section, "OffsetLimit", strParaPath);
                return true;
            }
            catch
            {
                return false;
            }



        }
    }


    public class C_Metrology
    {
        public enum MeasStyle
        {
            CirCle = 0,
            Rec = 1,
            Line = 2

        }
        private string m_Name = "";
        private MeasStyle measStyle = 0;

        public C_Metrology(string strName,MeasStyle _meaStyle)
        {
            m_Name = strName;
            measStyle = _meaStyle;
        }

        public HTuple ht_InLinePara = new HTuple(0.0, 0.0, 0.0, 0.0);          //直线参数//参数

       
        public double m_Height = 10;      //半高,垂直于边界的测量区域的一半长度
        public double m_Width = 5;        //半宽,相切于边界的测量区域的一半长度
        public double m_dThrdVal = 20;    //阈值
        public int m_MeasureNum = 10;     //测量数量
        public string m_MeasureSelect = "first";            //边缘端点的选择('last'、'first') 
        public string m_MeasureTransition = "negative";    //测量方式 negative ：由内到外  positive：由外到内
        public string m_MeasureInterpolation = "nearest_neighbor";       //测量插值类型 ：uniform， nearest_neighbor ，bilinear，bicubic
        public double m_MinScore = 0.7;    //测量分数（默认参数 0.7）

        public bool m_ShowMetrology = false;             //显示测量工具
        public bool m_useMetrology = false;              //启用卡尺测量

        public double m_StandImgX;   //参考中心
        public double m_StandImgY;

        public double FootRow = 0;    //点到直线的距离(垂足)
        public double FootCol = 0;

        //输出变量：测试点，拟合中心点，轮廓，测量
        public HTuple hv_OutMetrologyRow = null, hv_OutMetrologyColumn = null;    //很多个 黑白分界点坐标
        public HObject out_Line = new HObject();       //测试结果圆
        public HObject out_Metro = new HObject();      //测试卡尺
        public double[] out_Row = new double[2];        //输出点
        public double[] out_Col = new double[2];

        public double out_Angle = 0;



        //剪口定位对象
        public CutLoctionData CutLoation = new CutLoctionData();
        //剪口检查对象
        public CutCheckData CutCheck = new CutCheckData();

        public bool FindLineMetro(HObject ho_Image, HHomMat2D hom_Mat)
        {
            HTuple hv_Index1 = null;
            HTuple hv_MetrologyHandle = null;
            HTuple hv_Parameter = null;
            try
            {
                //仿射变换
                HTuple htRow, htCol;
                HTuple htRow2, htCol2;
                hom_Mat.AffineTransPixel(ht_InLinePara[0], ht_InLinePara[1], out htRow, out htCol);
                hom_Mat.AffineTransPixel(ht_InLinePara[2], ht_InLinePara[3], out htRow2, out htCol2);
                HTuple LineAngle;
                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);

                //**将测量对象（直线）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, htRow, htCol, htRow2, htCol2, m_Height, m_Width, 1, m_dThrdVal,
                   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);

                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（直线的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out out_Metro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓(ho_OutCountourRegion是一个集合)
                HOperatorSet.GetMetrologyObjectResultContour(out out_Line, hv_MetrologyHandle, "all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                hv_MetrologyHandle = null;

                out_Row[0] = hv_Parameter[0].D;
                out_Col[0] = hv_Parameter[1].D;

                out_Row[1] = hv_Parameter[2].D;
                out_Col[1] = hv_Parameter[3].D;

                if (out_Row[0] != 0 && out_Row[1] != 0)
                {
                    HTuple RadAngle = 0;
                    HOperatorSet.AngleLx(out_Row[0], out_Col[0], out_Row[1], out_Col[1], out RadAngle);
                    //HOperatorSet.AngleLl(out_Row[0], out_Col[0], out_Row[1], out_Col[1],  0,0,0,1024, out RadAngle);
                    HOperatorSet.TupleDeg(RadAngle, out LineAngle);
                    out_Angle = LineAngle.D;

                }
                return true;
            }
            catch (Exception err)
            {
                hv_Parameter = new HTuple(0);
                out_Row[0] = 0;
                out_Col[0] = 0;
                out_Row[1] = 0;
                out_Col[1] = 0;
                return false;
            }

        }



        public bool FindPosLineMetro(HObject ho_Image, HHomMat2D hom_Mat, out HObject ho_LineContour, out HObject ho_MetroContour, out HTuple hv_Parameter)
        {
            HTuple hv_Index1 = null;
            HTuple hv_MetrologyHandle = null;

            try
            {
                //仿射变换
                HTuple htRow, htCol;
                HTuple htRow2, htCol2;
                hom_Mat.AffineTransPixel(ht_InLinePara[0], ht_InLinePara[1], out htRow, out htCol);
                hom_Mat.AffineTransPixel(ht_InLinePara[2], ht_InLinePara[3], out htRow2, out htCol2);
                HTuple LineAngle;
                HOperatorSet.GenEmptyObj(out ho_LineContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContour);
                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);

                //**将测量对象（直线）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, htRow, htCol, htRow2, htCol2, m_Height, m_Width, 1, m_dThrdVal,
                   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);

                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（直线的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out out_Metro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓(ho_OutCountourRegion是一个集合)
                HOperatorSet.GetMetrologyObjectResultContour(out out_Line, hv_MetrologyHandle, "all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                hv_MetrologyHandle = null;

                ho_MetroContour = out_Metro;
                ho_LineContour = out_Line;
                out_Row[0] = hv_Parameter[0].D;
                out_Col[0] = hv_Parameter[1].D;

                out_Row[1] = hv_Parameter[2].D;
                out_Col[1] = hv_Parameter[3].D;

                if (out_Row[0] != 0 && out_Row[1] != 0)
                {
                    HTuple RadAngle = 0;
                    HOperatorSet.AngleLx(out_Row[0], out_Col[0], out_Row[1], out_Col[1], out RadAngle);
                    //HOperatorSet.AngleLl(out_Row[0], out_Col[0], out_Row[1], out_Col[1],  0,0,0,1024, out RadAngle);
                    HOperatorSet.TupleDeg(RadAngle,out LineAngle);
                    out_Angle = LineAngle.D;

                }
                return true;
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out ho_LineContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContour);
                hv_Parameter = new HTuple(0);
                out_Row[0] = 0;
                out_Col[0] = 0;
                out_Row[1] = 0;
                out_Col[1] = 0;
                return false;
            }

        }


        /// <summary>
        /// 获取点到直线的垂足
        /// </summary>
        /// <param name="hv_Parameter"></param>
        /// <param name="TargetRow"></param>
        /// <param name="TargetCol"></param>
        /// <returns></returns>
        public bool GetFeetPoint(HTuple hv_Parameter,double TargetRow,double TargetCol)
        {

            try
            {
                double PointRow = TargetRow;
                double PointCol = TargetCol;
                double Row1 = hv_Parameter[0];
                double Col1 = hv_Parameter[1];
                double Row2 = hv_Parameter[2];
                double Col2 = hv_Parameter[3];
                //* 计算点到直线的垂足
                //*计算向量 v 和向量 P1P0
                double vx = Col2 - Col1;
                double vy = Row2 - Row1;
                double p1p0x = PointCol - Col1;
                double p1p0y = PointRow - Row1;

                //*计算投影长度 t
                double t = (p1p0x * vx + p1p0y * vy) / (1.0*(vx * vx + vy * vy));

                FootRow = Row1 + vy * t;
                FootCol = Col1 + vx * t;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }




        }


        public bool WritePara(string strFolderPath)
        {

            if (Directory.Exists(strFolderPath) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(strFolderPath);
            }

            string strParaPath = strFolderPath + "\\" + m_Name + ".ini"; //参数按"文件"保存，“文件名称”与“参数名称”一样
            if (File.Exists(strParaPath) == false)//如果不存在就创建ini文件
            {
                File.Create(strParaPath).Dispose();
            }
            string Section = "MetrologyModel";
            try
            {
                IniOperate.Write(Section, "m_dThrdVal", m_dThrdVal.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Width", m_Width.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Height", m_Height.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureNum", m_MeasureNum.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureSelect", m_MeasureSelect.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureTransition", m_MeasureTransition.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MinScore", m_MinScore.ToString(), strParaPath);

                IniOperate.Write(Section, "m_useMetrology", m_useMetrology.ToString(), strParaPath);

                IniOperate.Write(Section, "m_StandImgX", m_StandImgX.ToString(), strParaPath);
                IniOperate.Write(Section, "m_StandImgY", m_StandImgY.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InLinePara_0", ht_InLinePara[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_1", ht_InLinePara[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_2", ht_InLinePara[2].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_3", ht_InLinePara[3].D.ToString(), strParaPath);

                CutLoation.WritePara(strParaPath);
                CutCheck.WritePara(strParaPath);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

            string strSection = "MetrologyModel";
            try
            {
            
                m_dThrdVal = IniOperate.Read_double(strSection, "m_dThrdVal", strParaPath);
                m_Width = IniOperate.Read_double(strSection, "m_Width", strParaPath);
                m_Height = IniOperate.Read_double(strSection, "m_Height", strParaPath);
                m_MeasureNum = IniOperate.Read_int(strSection, "m_MeasureNum", strParaPath);
                m_MeasureSelect = IniOperate.Read_string(strSection, "m_MeasureSelect", strParaPath);
                m_MeasureTransition = IniOperate.Read_string(strSection, "m_MeasureTransition", strParaPath);
                m_MinScore = IniOperate.Read_double(strSection, "m_MinScore", strParaPath);

                m_useMetrology = IniOperate.Read_bool(strSection, "m_useMetrology", strParaPath);

                m_StandImgX = IniOperate.Read_double(strSection, "m_StandImgX", strParaPath);
                m_StandImgY = IniOperate.Read_double(strSection, "m_StandImgY", strParaPath);

                ht_InLinePara[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_0", strParaPath));
                ht_InLinePara[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_1", strParaPath));
                ht_InLinePara[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_2", strParaPath));
                ht_InLinePara[3] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_3", strParaPath));

                CutLoation.ReadPara(strParaPath);
                CutCheck.ReadPara(strParaPath);

                return true;
            }
            catch
            {
                return false;
            }
        }



    }





    public class C_MetrologyCircle: ToolParaBase
    {
        private string m_Name = "";

        public HRegion m_ModelSearchROI = new HRegion();

        //测量工具 参数
        //圆形：[0]:Row [1]:Col [2]:radius
        //一类矩形：[0]:Row [1]:Col [2]:len1  [3]:len2
        //二类矩形：[0]:Row [1]:Col [2]:phi [3]:len1  [4]:len2
        //直线：[0]:StartRow  [1]:StartRow  [2]:EndRow  [3]:EndCol 
        public HTuple ht_InRec2Para = new HTuple(0.0, 0.0, 0.0, 0.0, 0.0);     //输入参数
        public HTuple ht_InCirclePara = new HTuple(0.0, 0.0, 0.0);             //输入参数
        public HTuple ht_InLinePara = new HTuple(0.0, 0.0, 0.0, 0.0);          //输入参数

        public int nCheckType = 0;     //0：None   1：圆形   2：二类矩形   3：直线
                                    
        //参数
        public double m_Height = 10;      //半高,垂直于边界的测量区域的一半长度
        public double m_Width = 5;        //半宽,相切于边界的测量区域的一半长度
        public double m_dThrdVal = 20;    //阈值
        public int m_MeasureNum = 10;     //测量数量
        public string m_MeasureSelect = "first";            //边缘端点的选择('last'、'first') 
        public string m_MeasureTransition = "negative";    //测量方式 negative ：由内到外  positive：由外到内
        public string m_MeasureInterpolation = "nearest_neighbor";       //测量插值类型 ：uniform， nearest_neighbor ，bilinear，bicubic
        public double m_MinScore = 0.7;    //测量分数（默认参数 0.7）

        public bool m_ShowMetrology = false;             //显示测量工具
        public bool m_useMetrology = false;              //启用卡尺测量

        public double m_StandImgX;   //参考中心
        public double m_StandImgY;


         public bool IsOkCheck { get; set; } = false;      //是否是OK检测



        //输出变量：测试点，拟合中心点，轮廓，测量
        public HTuple hv_OutMetrologyRow = null, hv_OutMetrologyColumn = null;    //很多个 黑白分界点坐标
        public HObject out_Cricle = new HObject();     //测试结果圆
        public HObject out_Metro = new HObject();      //测试卡尺
        public double out_Row ;   //输出点
        public double out_Col ;
        public double out_Radius ;

        public C_MetrologyCircle()
        {
            m_Name = "";
            //**创建测量几何形状所需的计量模型
            //HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);   
            out_Cricle.GenEmptyObj();
            out_Metro.GenEmptyObj();
        }

        public C_MetrologyCircle(string strName)
        {
            m_Name = strName;
            ToolName = $"测圆工具[{m_Name}]_";
            //**创建测量几何形状所需的计量模型
            //HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);   
            out_Cricle.GenEmptyObj();
            out_Metro.GenEmptyObj();
        }
        public bool FindPosBaseCircleMetro(HObject ho_Image, HHomMat2D hom_Mat)
        {
            HTuple hv_Index1 = null;
            HTuple hv_MetrologyHandle = null;
            HTuple hv_Parameter = null;
            HObject ho_MetroContour = null;
            HObject ho_CircleContour = null;
            try
            {
                //仿射变换
                HTuple htRow, htCol;
                hom_Mat.AffineTransPixel(ht_InCirclePara[0], ht_InCirclePara[1], out htRow, out htCol);

                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);

                //**将测量对象（椭圆）添加到“计量模型”中  
                //HOperatorSet.AddMetrologyObjectEllipseMeasure(hv_MetrologyHandle, htRow, htCol,0, ht_InCirclePara[2], ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                //   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                //   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);


                //**将测量对象（圆形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);


                //HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,new HTuple("num_measures"), new HTuple(m_MeasureNum), out hv_Index1);
                ////HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", m_MeasureNum);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", m_MeasureTransition);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", m_MeasureSelect);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", m_MinScore);

                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out ho_MetroContour, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓(ho_OutCountourRegion是一个集合)
                HOperatorSet.GetMetrologyObjectResultContour(out ho_CircleContour, hv_MetrologyHandle, "all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                hv_MetrologyHandle = null;


                out_Metro = ho_MetroContour;
                out_Cricle = ho_CircleContour;
                out_Row = hv_Parameter[0].D;
                out_Col = hv_Parameter[1].D;
                out_Radius = hv_Parameter[2];

                return true;
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out out_Metro);
                HOperatorSet.GenEmptyObj(out out_Cricle);
                out_Row = 0;
                out_Col = 0;
                out_Radius = 0;
                return false;
            }

        }


        public bool FindCircleMetro(HObject ho_Image, HHomMat2D hom_Mat)
        {
            
            HTuple hv_MetrologyHandle = null;
            HTuple hv_Parameter = null;
            HTuple hv_Index1 = null;
            try
            {
                //仿射变换
                HTuple htRow, htCol;
                hom_Mat.AffineTransPixel(ht_InCirclePara[0], ht_InCirclePara[1], out htRow, out htCol);

                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);

                //**将测量对象（圆形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);

                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out out_Metro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓(ho_OutCountourRegion是一个集合)
                HOperatorSet.GetMetrologyObjectResultContour(out out_Cricle, hv_MetrologyHandle, "all", "all", 1.5);

                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                hv_MetrologyHandle = null;

                out_Row = hv_Parameter[0].D;
                out_Col = hv_Parameter[1].D;
                out_Radius = hv_Parameter[2].D;

                return true;
            }
            catch (Exception err)
            {

                hv_Parameter = new HTuple(0);
                out_Row = 0;
                out_Col = 0;
                out_Radius = 0;
                return false;
            }

        }


        public bool ResultIsOK(bool Result, ResutAlgo Rusult, int index)
        {

            try
            {
                if (!Result)
                {
                    Rusult.AlgoOK = false;
                    Rusult.AlgoDone = true;
                    Rusult.ResultString[index] += "卡尺NG";
                    return false;
                }
                else
                {
                    Rusult.Row[index] = out_Row;
                    Rusult.Col[index] = out_Col;
                    Rusult.ResultString[index] += ";卡尺OK";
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
                if (m_useMetrology)
                {
                    if (out_Cricle.Key != IntPtr.Zero && out_Cricle.Key != null)
                    {
                        hWnd.DispObj(out_Cricle);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        public bool FindPosBaseCircleMetro(HObject ho_Image, HHomMat2D hom_Mat, out HObject ho_CircleContour, out HObject ho_MetroContour, out HTuple hv_Parameter)
        {
            HTuple hv_Index1 = null ;
            HTuple hv_MetrologyHandle = null;

            try
            {
                //仿射变换
                HTuple htRow, htCol;
                hom_Mat.AffineTransPixel(ht_InCirclePara[0], ht_InCirclePara[1], out htRow, out htCol);
 
                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContour);
                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);

                //**将测量对象（椭圆）添加到“计量模型”中  
                //HOperatorSet.AddMetrologyObjectEllipseMeasure(hv_MetrologyHandle, htRow, htCol,0, ht_InCirclePara[2], ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                //   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                //   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);


                //**将测量对象（圆形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);


                //HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,new HTuple("num_measures"), new HTuple(m_MeasureNum), out hv_Index1);
                ////HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", m_MeasureNum);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", m_MeasureTransition);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", m_MeasureSelect);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", m_MinScore);

                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out out_Metro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓(ho_OutCountourRegion是一个集合)
                HOperatorSet.GetMetrologyObjectResultContour(out out_Cricle, hv_MetrologyHandle, "all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                hv_MetrologyHandle = null;


                ho_MetroContour = out_Metro;
                ho_CircleContour = out_Cricle;
                out_Row = hv_Parameter[0].D;
                out_Col = hv_Parameter[1].D;
                out_Radius = hv_Parameter[2];

                return true;
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContour);
                hv_Parameter = new HTuple(0);
                out_Row = 0;
                out_Col = 0;
                out_Radius = 0;
                return false;
            }

        }
 

        //public bool FindPosBaseRectangle2Metro(HObject ho_Image, HHomMat2D hom_Mat, out HObject ho_RectangleContour, out HObject ho_MetroContour, out HTuple hv_Parameter, out HTuple ht_Row, out HTuple ht_Col)
        //{
        //    HTuple  hv_Index1 = null;
        //    HTuple hv_MetrologyHandle = null;
        //    try
        //    {
        //        HTuple htRow, htCol, htPhi, htlen1, htlen2;
        //        if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
        //        {
        //            hom_Mat.AffineTransPixel(ht_InRec2Para[0], ht_InRec2Para[1], out htRow, out htCol);
        //            htPhi = hom_Mat[2];
        //            htlen1 = ht_InRec2Para[3];
        //            htlen2 = ht_InRec2Para[4];
        //        }
        //        else
        //        {
        //            htRow = ht_InRec2Para[0];
        //            htCol = ht_InRec2Para[1];
        //            htPhi = ht_InRec2Para[2];
        //            htlen1 = ht_InRec2Para[3];
        //            htlen2 = ht_InRec2Para[4];
        //        }

        //        //**将测量对象（圆形，矩形）添加到“计量模型”中
        //        HOperatorSet.AddMetrologyObjectRectangle2Measure(hv_MetrologyHandle, htRow, htCol, htPhi, htlen1, htlen2, m_Height, m_Width, 1,
        //            m_dThrdVal, (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
        //           (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)),out hv_Index1);
        //        //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", m_MeasureNum);
        //        //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", m_MeasureTransition);
        //        //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", m_MeasureSelect);
        //        //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", m_MinScore);
        //        // **将“计量模型”应用于“图像”中
        //        HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

        //        //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环轮廓,以及各个点的位置）
        //        HOperatorSet.GetMetrologyObjectMeasures(out ho_OutCountourMetro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
        //        //**获取计量模型的测量结果
        //        HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
        //        //**获取测量结果的轮廓
        //        HOperatorSet.GetMetrologyObjectResultContour(out ho_OutCountourRegion, hv_MetrologyHandle, "all", "all", 1.5);
        //        //清除卡尺
        //        HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
        //        hv_MetrologyHandle = null;

        //        ho_MetroContour = ho_OutCountourMetro;
        //        ho_RectangleContour = ho_OutCountourRegion;
        //        ht_Row = hv_OutMetrologyRow;
        //        ht_Col = hv_OutMetrologyColumn;

        //        return true;
        //    }
        //    catch (Exception err)
        //    {
        //        HOperatorSet.GenEmptyObj(out ho_RectangleContour);
        //        HOperatorSet.GenEmptyObj(out ho_MetroContour);
        //        hv_Parameter = new HTuple(0);
        //        ht_Row = 0;
        //        ht_Col = 0;

        //        return false;
        //    }
        //}

        //public bool FindLineBaseLineMetro(HObject ho_Image, HHomMat2D hom_Mat, out HObject ho_LineContour, out HObject ho_MetroContour, out HTuple hv_Parameter, out HTuple ht_Row, out HTuple ht_Col)
        //{
        //    HTuple hv_Index1;

        //    if (hv_MetrologyHandle == null)
        //    {
        //        HOperatorSet.GenEmptyObj(out ho_LineContour);
        //        HOperatorSet.GenEmptyObj(out ho_MetroContour);
        //        hv_Parameter = new HTuple();
        //        ht_Row = new HTuple();
        //        ht_Col = new HTuple();

        //        return false;
        //    }
        //    try
        //    {
        //        //仿射变换
        //        HTuple htStartRow, htStartCol;
        //        HTuple htEndRow, htEndCol;

        //        if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
        //        {
        //            hom_Mat.AffineTransPixel(ht_InLinePara[0], ht_InLinePara[1], out htStartRow, out htStartCol);
        //            hom_Mat.AffineTransPixel(ht_InLinePara[2], ht_InLinePara[3], out htEndRow, out htEndCol);
        //        }
        //        else
        //        {
        //            htStartRow = ht_InCirclePara[0];
        //            htStartCol = ht_InCirclePara[1];
        //            htEndRow = ht_InCirclePara[2];
        //            htEndCol = ht_InCirclePara[3];
        //        }

        //        //**将测量对象（圆形，矩形）添加到“计量模型”中
        //        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, htStartRow, htStartCol, htEndRow, htEndCol, m_Height, m_Width, 1, m_dThrdVal,
        //           (new HTuple("num_measures")).TupleConcat(new HTuple("min_score")),
        //           (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);
        //        // **将“计量模型”应用于“图像”中
        //        HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

        //        //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
        //        HOperatorSet.GetMetrologyObjectMeasures(out ho_OutCountourMetro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
        //        //**获取计量模型的测量结果
        //        HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
        //        //**获取测量结果的轮廓
        //        HOperatorSet.GetMetrologyObjectResultContour(out ho_OutCountourRegion, hv_MetrologyHandle, "all", "all", 1.5);

        //        ho_MetroContour = ho_OutCountourMetro;
        //        ho_LineContour = ho_OutCountourRegion;

        //        ht_Row = hv_Parameter[0];
        //        ht_Col = hv_Parameter[1];

        //        return true;
        //    }
        //    catch (Exception err)
        //    {
        //        HOperatorSet.GenEmptyObj(out ho_LineContour);
        //        HOperatorSet.GenEmptyObj(out ho_MetroContour);
        //        hv_Parameter = new HTuple();
        //        ht_Row = new HTuple();
        //        ht_Col = new HTuple();

        //        return false;
        //    }

        //}


        public bool WritePara(string strFolderPath)
        {

            if (Directory.Exists(strFolderPath) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(strFolderPath);
            }

            string strParaPath = strFolderPath + "\\" + m_Name + ".ini"; //参数按"文件"保存，“文件名称”与“参数名称”一样
            if (File.Exists(strParaPath) == false)//如果不存在就创建ini文件
            {
                File.Create(strParaPath).Dispose();
            }
            //string[] SerachRegPath = new string[4];
            //string[] ReduceRegPath = new string[4];
            //for (int i = 0; i <= 3; i++)
            //{
            //    SerachRegPath[i] = "SerachReg_" + i.ToString();
            //    ReduceRegPath[i] = "ReduceReg_" + i.ToString();
            //}
            string Section = "MetrologyModel";
            try
            {
                IniOperate.Write(Section, "nCheckType", nCheckType.ToString(), strParaPath);
                IniOperate.Write(Section, "IsOkCheck", IsOkCheck.ToString(), strParaPath);

                IniOperate.Write(Section, "m_dThrdVal", m_dThrdVal.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Width", m_Width.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Height", m_Height.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureNum", m_MeasureNum.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureSelect", m_MeasureSelect.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureTransition", m_MeasureTransition.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MinScore", m_MinScore.ToString(), strParaPath);

                IniOperate.Write(Section, "m_useMetrology", m_useMetrology.ToString(), strParaPath);

                IniOperate.Write(Section, "m_StandImgX", m_StandImgX.ToString(), strParaPath);
                IniOperate.Write(Section, "m_StandImgY", m_StandImgY.ToString(), strParaPath);


                IniOperate.Write(Section, "ht_InRec2Para_0", ht_InRec2Para[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_1", ht_InRec2Para[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_2", ht_InRec2Para[2].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_3", ht_InRec2Para[3].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_4", ht_InRec2Para[4].D.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InCirclePara_0", ht_InCirclePara[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InCirclePara_1", ht_InCirclePara[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InCirclePara_2", ht_InCirclePara[2].D.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InLinePara_0", ht_InLinePara[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_2", ht_InLinePara[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_2", ht_InLinePara[2].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_3", ht_InLinePara[3].D.ToString(), strParaPath);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ReadPara(string strFolderPath, ref string Result )
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

            string strSection = "MetrologyModel";
            try
            {
                nCheckType = IniOperate.Read_int(strSection, "nCheckType", strParaPath);

                m_dThrdVal = IniOperate.Read_double(strSection, "m_dThrdVal", strParaPath);
                m_Width = IniOperate.Read_double(strSection, "m_Width", strParaPath);
                m_Height = IniOperate.Read_double(strSection, "m_Height", strParaPath);
                m_MeasureNum = IniOperate.Read_int(strSection, "m_MeasureNum", strParaPath);
                m_MeasureSelect = IniOperate.Read_string(strSection, "m_MeasureSelect", strParaPath);
                m_MeasureTransition = IniOperate.Read_string(strSection, "m_MeasureTransition", strParaPath);
                m_MinScore = IniOperate.Read_double(strSection, "m_MinScore", strParaPath);

                m_useMetrology = IniOperate.Read_bool(strSection, "m_useMetrology", strParaPath);

                m_StandImgX = IniOperate.Read_double(strSection, "m_StandImgX", strParaPath);
                m_StandImgY = IniOperate.Read_double(strSection, "m_StandImgY", strParaPath);

                IsOkCheck = IniOperate.Read_bool(strSection, "IsOkCheck", strParaPath);

                ht_InRec2Para[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_0" , strParaPath));
                ht_InRec2Para[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_1" , strParaPath));
                ht_InRec2Para[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_2" , strParaPath));
                ht_InRec2Para[3] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_3" , strParaPath));
                ht_InRec2Para[4] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_4" , strParaPath));

                ht_InCirclePara[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_0", strParaPath));
                ht_InCirclePara[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_1", strParaPath));
                ht_InCirclePara[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_2", strParaPath));

                ht_InLinePara[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_0", strParaPath));
                ht_InLinePara[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_1", strParaPath));
                ht_InLinePara[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_2", strParaPath));
                ht_InLinePara[3] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_3", strParaPath));

       

                return true;
            }
            catch
            {
                ToolParaReadRes = ToolName + "参数读取失败";
                Result += ToolParaReadRes;
                return false;
            }
        }

    }


    public class C_MetrologyCircle2: ToolParaBase
    {
        private string m_Name = "";

        public HRegion m_SearchReg = new HRegion();

        //测量工具 参数
        //圆形：[0]:Row [1]:Col [2]:radius
        //一类矩形：[0]:Row [1]:Col [2]:len1  [3]:len2
        //二类矩形：[0]:Row [1]:Col [2]:phi [3]:len1  [4]:len2
        //直线：[0]:StartRow  [1]:StartRow  [2]:EndRow  [3]:EndCol 
        public HTuple ht_InRec2Para = new HTuple(0.0, 0.0, 0.0, 0.0, 0.0);     //输入参数
        public HTuple ht_InCirclePara = new HTuple(0.0, 0.0, 0.0);             //输入参数
        public HTuple ht_InLinePara = new HTuple(0.0, 0.0, 0.0, 0.0);          //输入参数

        public int nCheckType = 0;     //0：None   1：圆形   2：二类矩形   3：直线

        //参数
        public double m_Height = 10;      //半高,垂直于边界的测量区域的一半长度
        public double m_Width = 5;        //半宽,相切于边界的测量区域的一半长度
        public double m_dThrdVal = 20;    //阈值
        public int m_MeasureNum = 10;     //测量数量
        public string m_MeasureSelect = "first";            //边缘端点的选择('last'、'first') 
        public string m_MeasureTransition = "negative";    //测量方式 negative ：由内到外  positive：由外到内
        public string m_MeasureInterpolation = "nearest_neighbor";       //测量插值类型 ：uniform， nearest_neighbor ，bilinear，bicubic
        public double m_MinScore = 0.7;    //测量分数（默认参数 0.7）

        public bool m_ShowMetrology = false;             //显示测量工具

        public bool m_useMetrology = false;              //启用卡尺测量

        public double m_d内缩范围 = 5;
        public double m_d最小灰度 = 0;
        public double m_d最大灰度 = 50;
        public double m_Mark点膨胀 = 5;

        //输出变量：测试点，拟合中心点，轮廓，测量
        public HTuple hv_OutMetrologyRow = null, hv_OutMetrologyColumn = null;    //很多个 黑白分界点坐标
        public HObject out_Cricle = new HObject();     //测试结果圆
        public HObject out_Metro = new HObject();      //测试卡尺
        public double out_Row;   //输出点
        public double out_Col;
        public double out_Radius;

        public HObject out_Mark = new HObject();   //Mark点
        public double out_Row_Mark;   //输出点
        public double out_Col_Mark;



        public C_MetrologyCircle2()
        {
            m_Name = "";
            //**创建测量几何形状所需的计量模型
            //HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);   
            out_Cricle.GenEmptyObj();
            out_Metro.GenEmptyObj();
        }

        public C_MetrologyCircle2(string strName)
        {
            m_Name = strName;
            ToolName = $"测圆工具[{m_Name}]_";
            //**创建测量几何形状所需的计量模型
            //HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);   
            out_Cricle.GenEmptyObj();
            out_Metro.GenEmptyObj();
        }
        public bool FindPosBaseCircleMetro(HObject ho_Image, HHomMat2D hom_Mat)
        {
            HTuple hv_Index1 = null;
            HTuple hv_MetrologyHandle = null;
            HTuple hv_Parameter = null;
            HObject ho_MetroContour = null;
            HObject ho_CircleContour = null;
            try
            {
                //仿射变换
                HTuple htRow, htCol;
                hom_Mat.AffineTransPixel(ht_InCirclePara[0], ht_InCirclePara[1], out htRow, out htCol);

                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);

                //**将测量对象（椭圆）添加到“计量模型”中  
                //HOperatorSet.AddMetrologyObjectEllipseMeasure(hv_MetrologyHandle, htRow, htCol,0, ht_InCirclePara[2], ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                //   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                //   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);


                //**将测量对象（圆形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);


                //HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,new HTuple("num_measures"), new HTuple(m_MeasureNum), out hv_Index1);
                ////HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", m_MeasureNum);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", m_MeasureTransition);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", m_MeasureSelect);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", m_MinScore);

                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out ho_MetroContour, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓(ho_OutCountourRegion是一个集合)
                HOperatorSet.GetMetrologyObjectResultContour(out ho_CircleContour, hv_MetrologyHandle, "all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                hv_MetrologyHandle = null;


                out_Metro = ho_MetroContour;
                out_Cricle = ho_CircleContour;
                out_Row = hv_Parameter[0].D;
                out_Col = hv_Parameter[1].D;
                out_Radius = hv_Parameter[2];

                return true;
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out out_Metro);
                HOperatorSet.GenEmptyObj(out out_Cricle);
                out_Row = 0;
                out_Col = 0;
                out_Radius = 0;
                return false;
            }

        }

        public bool FindPosBaseCircleMetro(HObject ho_Image, HHomMat2D hom_Mat, out HObject ho_CircleContour, out HObject ho_MetroContour, out HTuple hv_Parameter)
        {
            HTuple hv_Index1 = null;
            HTuple hv_MetrologyHandle = null;

            try
            {
                //仿射变换
                HTuple htRow, htCol;
                hom_Mat.AffineTransPixel(ht_InCirclePara[0], ht_InCirclePara[1], out htRow, out htCol);

                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContour);
                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);

                //**将测量对象（椭圆）添加到“计量模型”中  
                //HOperatorSet.AddMetrologyObjectEllipseMeasure(hv_MetrologyHandle, htRow, htCol,0, ht_InCirclePara[2], ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                //   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                //   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);


                //**将测量对象（圆形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
                   (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);


                //HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,new HTuple("num_measures"), new HTuple(m_MeasureNum), out hv_Index1);
                ////HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "num_measures", m_MeasureNum);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_transition", m_MeasureTransition);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "measure_select", m_MeasureSelect);
                //HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, "all", "min_score", m_MinScore);

                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
                HOperatorSet.GetMetrologyObjectMeasures(out out_Metro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓(ho_OutCountourRegion是一个集合)
                HOperatorSet.GetMetrologyObjectResultContour(out out_Cricle, hv_MetrologyHandle, "all", "all", 1.5);
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                hv_MetrologyHandle = null;


                ho_MetroContour = out_Metro;
                ho_CircleContour = out_Cricle;
                out_Row = hv_Parameter[0].D;
                out_Col = hv_Parameter[1].D;
                out_Radius = hv_Parameter[2];

                return true;
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContour);
                hv_Parameter = new HTuple(0);
                out_Row = 0;
                out_Col = 0;
                out_Radius = 0;
                return false;
            }

        }

        public bool FindMark(HImage ho_Image,int GapDis=1)
        {
            try
            {
                HRegion hr_外圆 = new HRegion();
                hr_外圆.GenCircle(out_Row, out_Col, out_Radius - GapDis);
                HRegion ho_内圆 = new HRegion();
                ho_内圆.GenCircle(out_Row, out_Col, out_Radius - GapDis - m_d内缩范围);
                m_SearchReg = hr_外圆.Difference(ho_内圆);

                HImage Image = ho_Image.ReduceDomain(m_SearchReg);

                //在产品上面 抓取白色条纹的面积，均值，均方差
                HRegion Region1 = Image.Threshold(m_d最小灰度, m_d最大灰度);
                if (Region1 != null)
                {
                    //先闭运算
                    HRegion Region2 = Region1.ClosingCircle(m_Mark点膨胀);
                    //再分割
                    HRegion Region3 = Region2.Connection();
                    //最后筛选面积最大的
                    Region3 = Region3.SelectShapeStd("max_area", 70);

                    if (Region3 != null)
                    {
                        out_Mark = new HObject(Region3);
                        HTuple htArea = Region3.AreaCenter(out out_Row_Mark, out out_Col_Mark);
                        return true;
                    }
                    else
                    {
                        out_Mark.GenEmptyObj();
                        out_Row_Mark = 0;
                        out_Col_Mark = 0;
                        return false;
                    }
                }
                else
                {
                    out_Mark.GenEmptyObj();
                    out_Row_Mark = 0;
                    out_Col_Mark = 0;
                    return false;
                }
            }
            catch (Exception ex)
            {
                out_Mark.GenEmptyObj();
                out_Row_Mark = 0;
                out_Col_Mark = 0;
                return false;
            }
        }

        public bool FindBarryMark(HImage ho_Image, int GapDis = 1)
        {
            try
            {
                HRegion hr_外圆 = new HRegion();
                hr_外圆.GenCircle(out_Row, out_Col, out_Radius - GapDis);
                HRegion ho_内圆 = new HRegion();
                ho_内圆.GenCircle(out_Row, out_Col, out_Radius- m_d内缩范围);
                m_SearchReg = hr_外圆.Difference(ho_内圆);

                HImage Image = ho_Image.ReduceDomain(m_SearchReg);

                //在产品上面 抓取白色条纹的面积，均值，均方差
                HRegion Region1 = Image.Threshold(m_d最小灰度, m_d最大灰度);
                if (Region1 != null)
                {
                    //先闭运算
                    HRegion Region2 = Region1.ClosingCircle(m_Mark点膨胀);
                    //再分割
                    HRegion Region3 = Region2.Connection();
                    //最后筛选面积最大的
                    Region3 = Region3.SelectShapeStd("max_area", 70);

                    if (Region3 != null)
                    {
                        out_Mark = new HObject(Region3);
                        HTuple htArea = Region3.AreaCenter(out out_Row_Mark, out out_Col_Mark);
                        return true;
                    }
                    else
                    {
                        out_Mark.GenEmptyObj();
                        out_Row_Mark = 0;
                        out_Col_Mark = 0;
                        return false;
                    }
                }
                else
                {
                    out_Mark.GenEmptyObj();
                    out_Row_Mark = 0;
                    out_Col_Mark = 0;
                    return false;
                }
            }
            catch (Exception ex)
            {
                out_Mark.GenEmptyObj();
                out_Row_Mark = 0;
                out_Col_Mark = 0;
                return false;
            }
        }
        public bool WritePara(string strFolderPath)
        {
            if (Directory.Exists(strFolderPath) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(strFolderPath);
            }

            string strParaPath = strFolderPath + "\\" + m_Name + ".ini"; //参数按"文件"保存，“文件名称”与“参数名称”一样
            if (File.Exists(strParaPath) == false)//如果不存在就创建ini文件
            {
                File.Create(strParaPath).Dispose();
            }
            //string[] SerachRegPath = new string[4];
            //string[] ReduceRegPath = new string[4];
            //for (int i = 0; i <= 3; i++)
            //{
            //    SerachRegPath[i] = "SerachReg_" + i.ToString();
            //    ReduceRegPath[i] = "ReduceReg_" + i.ToString();
            //}
            string Section = "MetrologyModel";
            try
            {
                IniOperate.Write(Section, "nCheckType", nCheckType.ToString(), strParaPath);

                IniOperate.Write(Section, "m_dThrdVal", m_dThrdVal.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Width", m_Width.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Height", m_Height.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureNum", m_MeasureNum.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureSelect", m_MeasureSelect.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureTransition", m_MeasureTransition.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MinScore", m_MinScore.ToString(), strParaPath);

                IniOperate.Write(Section, "m_useMetrology", m_useMetrology.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InRec2Para_0", ht_InRec2Para[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_1", ht_InRec2Para[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_2", ht_InRec2Para[2].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_3", ht_InRec2Para[3].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_4", ht_InRec2Para[4].D.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InCirclePara_0", ht_InCirclePara[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InCirclePara_1", ht_InCirclePara[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InCirclePara_2", ht_InCirclePara[2].D.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InLinePara_0", ht_InRec2Para[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_2", ht_InRec2Para[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_2", ht_InRec2Para[2].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_3", ht_InRec2Para[3].D.ToString(), strParaPath);

                IniOperate.Write(Section, "m_d内缩范围", m_d内缩范围.ToString(), strParaPath);
                IniOperate.Write(Section, "m_d最小灰度", m_d最小灰度.ToString(), strParaPath);
                IniOperate.Write(Section, "m_d最大灰度", m_d最大灰度.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Mark点膨胀", m_Mark点膨胀.ToString(), strParaPath);


                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ReadPara(string strFolderPath, ref string Result)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

            string strSection = "MetrologyModel";
            try
            {
                nCheckType = IniOperate.Read_int(strSection, "nCheckType", strParaPath);

                m_dThrdVal = IniOperate.Read_double(strSection, "m_dThrdVal", strParaPath);
                m_Width = IniOperate.Read_double(strSection, "m_Width", strParaPath);
                m_Height = IniOperate.Read_double(strSection, "m_Height", strParaPath);
                m_MeasureNum = IniOperate.Read_int(strSection, "m_MeasureNum", strParaPath);
                m_MeasureSelect = IniOperate.Read_string(strSection, "m_MeasureSelect", strParaPath);
                m_MeasureTransition = IniOperate.Read_string(strSection, "m_MeasureTransition", strParaPath);
                m_MinScore = IniOperate.Read_double(strSection, "m_MinScore", strParaPath);

                m_useMetrology = IniOperate.Read_bool(strSection, "m_useMetrology", strParaPath);


                ht_InRec2Para[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_0", strParaPath));
                ht_InRec2Para[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_1", strParaPath));
                ht_InRec2Para[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_2", strParaPath));
                ht_InRec2Para[3] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_3", strParaPath));
                ht_InRec2Para[4] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_4", strParaPath));

                ht_InCirclePara[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_0", strParaPath));
                ht_InCirclePara[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_1", strParaPath));
                ht_InCirclePara[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_2", strParaPath));

                ht_InLinePara[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_0", strParaPath));
                ht_InLinePara[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_1", strParaPath));
                ht_InLinePara[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_2", strParaPath));
                ht_InLinePara[3] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_3", strParaPath));

                m_d内缩范围 = IniOperate.Read_double(strSection, "m_d内缩范围", strParaPath);
                m_d最小灰度 = IniOperate.Read_double(strSection, "m_d最小灰度", strParaPath);
                m_d最大灰度 = IniOperate.Read_double(strSection, "m_d最大灰度", strParaPath);
                m_Mark点膨胀 = IniOperate.Read_double(strSection, "m_Mark点膨胀", strParaPath);

                return true;
            }
            catch
            {
                ToolParaReadRes = ToolName + "参数读取失败";
                Result += ToolParaReadRes;
                return false;
            }
        }

    }
}
