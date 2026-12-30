using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using Tool;

namespace VisionTool
{
    public class C_CogImgCheck
    {
        public string m_Name = "";

        //搜索区域
        public HRegion m_SearchROI = new HRegion();   //矩形ROI
        public HRegion m_AffineRegion = new HRegion();   //变换以后的二ROI

        //参数
        public double m_dPixelSize = 0.002;   //像素当量

        public double m_dMinThrdVal = 0;        //背景 灰度值
        public double m_dMaxThrdVal = 40;

        public double m_dCodeMinThrdVal = 50;   //码点 灰度值
        public double m_dCodeMaxThrdVal = 200;

        public double m_dMinSize = 4;      //码号颗粒最小尺寸
        public double m_dMaxSize = 20;     //

        public double m_dClosingRadius = 5;      //闭运算半径
        public double m_dOpenningingRadius = 4;     //开运算

        public HTuple m_SearchRec2 = new HTuple();  //搜索ROI的参数

        //输出
        public HObject out_CodeRegion = new HObject();       //码号区域
        public HRegion out_MarkingRegion = new HRegion();     //刻印区域  


        public double out_Row = 0;    //二维码区域中心
        public double out_Column = 0;

        public double out_Dx = 0;
        public double out_Dy = 0;
        public double out_Deg = 0;
        public string out_String = "";

        public HTuple out_ResultHandles = new HTuple();
        public HTuple out_DecodedDataStrings = new HTuple();


        public C_CogImgCheck(string name)
        {
            m_Name = name;
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }


        public bool AlgoDiatance(HImage ScrImg)
        {
            try
            {
                HObject SymbolXLDs = new HObject();
 
                HTuple Row1, Column1, Phi1, Length11, Length12;
                HTuple Row2, Column2, Phi2, Length21, Length22;

                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                HImage ReduceImage = ScrImg.ReduceDomain(m_SearchROI);

                //提高解码率的设置项：
                //'default_parameters', ''enhanced_recognition''
                //、'polarity', 'dark_on_light'
                //、['module_size_min','module_size_max']
                //、挖出二维码区域，挖得越精确越好（周围最好不要有其他黑色像素块干扰）,这一部分我现在只是粗略挖了一下
                //、增强图像对比度，我设计的函数enhanced_contrast （将图像色阶从0 - 255重新映射到Min到Max之间）
                HTuple DataCodeHandleQR;
                HOperatorSet.CreateDataCode2dModel("Data Matrix ECC 200", "default_parameters", "standard_recognition", out DataCodeHandleQR);
                //HOperatorSet.CreateDataCode2dModel('QR Code', [], [], DataCodeHandleQR);
                HOperatorSet.SetDataCode2dParam(DataCodeHandleQR, "default_parameters", "enhanced_recognition");
                HOperatorSet.SetDataCode2dParam(DataCodeHandleQR, "timeout", 1000);
                HOperatorSet.SetDataCode2dParam(DataCodeHandleQR, "polarity", "light_on_dark");
                //码粒像素设置
                HOperatorSet.SetDataCode2dParam(DataCodeHandleQR, (new HTuple("module_size_min")).TupleConcat(
                  "module_size_max"), (new HTuple(m_dMinSize)).TupleConcat(m_dMaxSize));

                //HOperatorSet.SetDataCode2dParam(DataCodeHandleQR, "symbol_size_min", 19);    //二维码尺寸最小值
                //HOperatorSet.SetDataCode2dParam(DataCodeHandleQR, "symbol_size_max", 143);   // 二维码尺寸最大值


                //如果GenParamNames, GenParamValues不填，那么默认只找一个二维码，将'stop_after_result_num'设置为3指最多找3个
                HOperatorSet.FindDataCode2d(ReduceImage, out SymbolXLDs, DataCodeHandleQR, new HTuple(), new HTuple(), out out_ResultHandles, out out_DecodedDataStrings);
                if (out_DecodedDataStrings.Length > 0)
                {
                    HObject ho_CodeRegion;
                    //2维码轮廓转化成区域
                    HOperatorSet.GenRegionContourXld(SymbolXLDs, out ho_CodeRegion, "filled");
                    //二维码区域的中心坐标
                    //area_center(Region, Area, CodeCenterRow1, CodeCenterColumn1)

                    //20231221找2维码区域的外接矩形，并求此外接矩形的角度
                    HOperatorSet.SmallestRectangle2(ho_CodeRegion, out Row1, out Column1, out Phi1, out Length11, out Length12);
                    out_CodeRegion = ho_CodeRegion.Clone();


                    if (true)
                    {
                        //寻找外部黑色区域
                        HRegion reg = ReduceImage.Threshold(m_dMinThrdVal, m_dMaxThrdVal);
                        reg = reg.Connection();
                        //选出最大面积
                        reg = reg.SelectShapeStd("max_area", 99999999);
                        //填充
                        out_MarkingRegion = reg.FillUp();

                        //最小外接接矩形
                        HOperatorSet.SmallestRectangle2(out_MarkingRegion, out Row2, out Column2, out Phi2, out Length12, out Length22);
                    }
                    else
                    {
                        //动态阈值分割，不适用
                        HImage img = ReduceImage.MeanImage(9, 9);
                        HObject MarkingObject;
                        HOperatorSet.DynThreshold(ReduceImage, img, out MarkingObject, 10.0, "dark");
                        //最小外接接矩形
                        HOperatorSet.SmallestRectangle2(MarkingObject, out Row2, out Column2, out Phi2, out Length12, out Length22);
                    }
                    //最小内接矩形
                    //out_MarkingRegion.InnerRectangle(out Row2, out Column2, out Phi2, out Length12, out Length22);
                    //
                    out_MarkingRegion.GenRectangle2(Row2, Column2, Phi2, Length12, Length22);

                    out_Row = Row1.D;
                    out_Column = Column1.D;


                    out_Dx = Math.Abs(Column2.D - Column1.D);
                    out_Dy = Math.Abs(Row2.D - Row1.D);
                    out_Deg = Phi1.TupleDeg().D;

                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Column = 0;

                    out_Dx = 0;
                    out_Dy = 0;
                    out_Deg = 0;

                    out_CodeRegion.GenEmptyObj();
                    out_MarkingRegion.GenEmptyRegion();
                    return false;
                }
            }
            catch
            {
                out_Row = 0;
                out_Column = 0;

                out_Dx = 0;
                out_Dy = 0;
                out_Deg = 0;

                out_CodeRegion.GenEmptyObj();
                out_MarkingRegion.GenEmptyRegion();
                return false;
            }
        }

        public bool AlgoDiatanceEx(HImage ScrImg, HHomMat2D hom_Mat)
        {
            HImage ReduceImage = new HImage();
            HRegion reg2 = new HRegion();
            try
            {
                HTuple Row, Column, Phi, Length1, Length2;

                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                if (hom_Mat[2] != 0.0 && hom_Mat[5] != 0.0)
                {
                    m_AffineRegion = m_SearchROI.AffineTransRegion(hom_Mat, "nearest_neighbor");
                }
                else
                {
                    m_AffineRegion = m_SearchROI.Clone();
                }
                ReduceImage = ScrImg.ReduceDomain(m_AffineRegion);
                reg2 = ReduceImage.Threshold(m_dCodeMinThrdVal, m_dCodeMaxThrdVal);
                //先把灰尘筛除掉
                reg2 = reg2.Connection();
                reg2 = reg2.SelectShape("area", "and", m_dMinSize, m_dMaxSize);
                //再联合
                reg2 = reg2.Union1();
                //膨胀
                reg2 = reg2.ClosingCircle(m_dClosingRadius);
                reg2 = reg2.FillUp();
                //reg2 = reg2.OpeningCircle(m_dOpenningingRadius);
                //再次选出最大面积（不用选择，只有一个二维码，不会有其他东西）
                reg2 = reg2.Connection();
                //reg2 = reg2.SelectShapeStd("max_area",90);
                reg2 = reg2.SelectShape("area", "and", 4000, 9999999);
                out_MarkingRegion = reg2.OpeningCircle(m_dOpenningingRadius);
                //最小外接接矩形
                HOperatorSet.SmallestRectangle2(out_MarkingRegion, out Row, out Column, out Phi, out Length1, out Length2);
                HOperatorSet.GenRectangle2(out out_CodeRegion, Row, Column, Phi, Length1, Length2);

                //最小内接矩形
                //out_MarkingRegion.InnerRectangle(out Row2, out Column2, out Phi2, out Length12, out Length22);
                //out_MarkingRegion.GenRectangle2(Row2, Column2, Phi2, Length12, Length22);

                if (Row.Length > 0)
                {
                    //赋值
                    out_Row = Row.D;
                    out_Column = Column.D;
                    out_Deg = Phi.TupleDeg().D; ;

                    if (out_Deg >= 10)
                    {
                        out_Deg = out_Deg - 90;
                    }
                    else if (out_Deg <= -10)
                    {
                        out_Deg = out_Deg + 90;
                    }
                    ReduceImage.Dispose();
                    reg2.Dispose();
                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Column = 0;
                    out_Deg = 0;
                    ReduceImage.Dispose();
                    reg2.Dispose();
                    return false;
                }
            }
            catch
            {
                out_Row = 0;
                out_Column = 0;
                out_Deg = 0;
                ReduceImage.Dispose();
                reg2.Dispose();
                return false;
            }
        }

        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string m_Section = "CogImgCheck";
            try
            {
                m_dPixelSize = IniOperate.Read_double(m_Section, "m_dPixelSize", strParaPath);

                m_dMinThrdVal = IniOperate.Read_double(m_Section, "m_dMinThrdVal", strParaPath);
                m_dMaxThrdVal = IniOperate.Read_double(m_Section, "m_dMaxThrdVal", strParaPath);

                m_dCodeMinThrdVal = IniOperate.Read_double(m_Section, "m_dCodeMinThrdVal", strParaPath);
                m_dCodeMaxThrdVal = IniOperate.Read_double(m_Section, "m_dCodeMaxThrdVal", strParaPath);

                m_dMinSize = IniOperate.Read_double(m_Section, "m_dMinSize", strParaPath);
                m_dMaxSize = IniOperate.Read_double(m_Section, "m_dMaxSize", strParaPath);

                m_dClosingRadius = IniOperate.Read_double(m_Section, "m_dClosingRadius", strParaPath);
                m_dOpenningingRadius = IniOperate.Read_double(m_Section, "m_dOpenningingRadius", strParaPath);

                m_SearchRec2[0] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_0", strParaPath));
                m_SearchRec2[1] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_1", strParaPath));
                m_SearchRec2[2] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_2", strParaPath));
                m_SearchRec2[3] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_3", strParaPath));
                m_SearchRec2[4] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_4", strParaPath));

                return true;   //不使用
            }
            catch
            {
                return false;
            }
        }

        public bool WritePara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";   //将文件名区分开
            string m_Section = "CogImgCheck";
            try
            {
                if (m_Section != "")
                {
                    IniOperate.Write(m_Section, "m_dPixelSize", m_dPixelSize.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_dMinThrdVal", m_dMinThrdVal.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_dMaxThrdVal", m_dMaxThrdVal.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_dCodeMinThrdVal", m_dCodeMinThrdVal.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_dCodeMaxThrdVal", m_dCodeMaxThrdVal.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_dMinSize", m_dMinSize.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_dMaxSize", m_dMaxSize.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_dClosingRadius", m_dClosingRadius.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_dOpenningingRadius", m_dOpenningingRadius.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_SearchRec2_0", m_SearchRec2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_1", m_SearchRec2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_2", m_SearchRec2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_3", m_SearchRec2[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_4", m_SearchRec2[4].D.ToString("0.000"), strParaPath);

                }
                return true;
            }
            catch
            {
                return false;
            }
        }




    }
}
