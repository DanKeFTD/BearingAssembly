using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using System.Reflection;
using Tool;


namespace VisionTool
{
    public class C_FourPoint
    {
        public string m_Name = "";
        //图像裁剪区域
        public HRegion m_ReduceReg = new HRegion();

        //4个圆圈 搜索区域 
        public C_Circle[] m_Circle = new C_Circle[6];
        public HTuple[] m_htCircle = new HTuple[6];
        //参数
        public double m_dThrdVal = 20;
        public double m_Height = 10;
        public double m_Width = 5;  
        public int m_MeasureNum = 10;      //测量数量
        public string m_MeasureSelect = "negative";    //测量方式
        public double m_MinScore = 0.3;    //测量分数

        public bool m_ShowMetro = false;  //显示卡尺
        public bool m_CheckType = false;  //4点 ：true   2点：false


        //输出：4个定位点
        public HTuple[] hv_Parameter = new HTuple[4];
        //输出：2条 线
        public C_Line[] m_LineCheck = new C_Line[2];
        //输出：1个中心点
        public double ImgXCheck = 0;
        public double ImgYCheck = 0;
        //输出：轮廓，参数
        public HObject[] ho_CountourCircle = new HObject[4];
        public HObject[] ho_CountourMetro = new HObject[4];


        public C_FourPoint(string Name)
        {
            m_Name = Name;

            for (int i = 0; i <= 5; i++)
            {
                m_htCircle[i] = new HTuple();
            }

            for (int i = 0; i <= 3; i++)
            {
                hv_Parameter[i] = new HTuple();
                ho_CountourCircle[i] = new HObject();
                ho_CountourMetro[i] = new HObject();

                ho_CountourCircle[i].GenEmptyObj();
                ho_CountourMetro[i].GenEmptyObj();
            }
        }

        public bool FindPosBase4Point(HObject ho_Image)
        {
            try
            {
                bool bRet1 = FindPosBaseCircleMetro1(0, ho_Image, out ho_CountourCircle[0], out ho_CountourMetro[0], out hv_Parameter[0]);
                bool bRet2 = FindPosBaseCircleMetro1(1, ho_Image, out ho_CountourCircle[1], out ho_CountourMetro[1], out hv_Parameter[1]);
                bool bRet3 = FindPosBaseCircleMetro1(2, ho_Image, out ho_CountourCircle[2], out ho_CountourMetro[2], out hv_Parameter[2]);
                bool bRet4 = FindPosBaseCircleMetro1(3, ho_Image, out ho_CountourCircle[3], out ho_CountourMetro[3], out hv_Parameter[3]);

                if (bRet1 && bRet2 && bRet3 && bRet4)
                {
                    m_LineCheck[0].dStartX = hv_Parameter[0][1].D;
                    m_LineCheck[0].dStartY = hv_Parameter[0][0].D;
                    m_LineCheck[0].dEndX = hv_Parameter[3][1].D;
                    m_LineCheck[0].dEndY = hv_Parameter[3][0].D;

                    m_LineCheck[1].dStartX = hv_Parameter[2][1].D;
                    m_LineCheck[1].dStartY = hv_Parameter[2][0].D;
                    m_LineCheck[1].dEndX = hv_Parameter[1][1].D;
                    m_LineCheck[1].dEndY = hv_Parameter[1][0].D;

                    MeasureCenterPosBase4Point();

                    return true;
                }
                else
                {
                    m_LineCheck[0].Clear();
                    m_LineCheck[1].Clear();

                    ImgXCheck = 0;
                    ImgYCheck = 0;

                    return false;
                }
            }
            catch
            {
                for(int i = 0;i<=3; i++)
                {
                    ho_CountourCircle[i].GenEmptyObj();
                    ho_CountourMetro[i].GenEmptyObj();    
                }
                m_LineCheck[0].Clear();
                m_LineCheck[1].Clear();
                return false;
            }
        }

        public bool FindPosBase2Point(HObject ho_Image)
        {
            try
            {
                FindPosBaseCircleMetro1(4, ho_Image, out ho_CountourCircle[0], out ho_CountourMetro[0], out hv_Parameter[0]);
                FindPosBaseCircleMetro1(5, ho_Image, out ho_CountourCircle[1], out ho_CountourMetro[1], out hv_Parameter[1]);

                m_LineCheck[0].dStartX = hv_Parameter[0][1].D;
                m_LineCheck[0].dStartY = hv_Parameter[0][0].D;
                m_LineCheck[0].dEndX = hv_Parameter[1][1].D;
                m_LineCheck[0].dEndY = hv_Parameter[1][0].D;

                MeasureCenterPosBase2Point();
                return true;
            }
            catch
            {
                for (int i = 0; i <= 1; i++)
                {
                    ho_CountourCircle[i].GenEmptyObj();
                    ho_CountourMetro[i].GenEmptyObj();
                }
                m_LineCheck[0].Clear();
                return false;
            }
        }


        public bool FindPosBaseCircleMetro1(int index ,HObject ho_Image,out HObject ho_CircleContour, out HObject ho_MetroContours,out HTuple hv_Parameter)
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
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, m_htCircle[index][0], m_htCircle[index][1], m_htCircle[index][2], m_Height,m_Width, 1, m_dThrdVal,
                   (new HTuple("num_measures")).TupleConcat(new HTuple("min_score")), 
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);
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
                return true;
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out ho_CircleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContours);
                hv_Parameter = null;
                return false;
            }

        }

        public bool MeasureCenterPosBase4Point()
        {
            C_Line line1 = m_LineCheck[0];
            C_Line line2 = m_LineCheck[1];
            try
            {
                HTuple IsOverLapping = 0;
                HTuple ht_Row, ht_Col;
                HOperatorSet.IntersectionLines(line1.dStartY, line1.dStartX, line1.dEndY, line1.dEndX, line2.dStartY, line2.dStartX, line2.dEndY, line2.dEndX, out ht_Row, out ht_Col, out IsOverLapping);

                ImgYCheck = ht_Row[0].D;
                ImgXCheck = ht_Col[0].D;
                return true;
            }
            catch
            {
                ImgYCheck = 0;
                ImgXCheck = 0;
                return false;
            }

        }

        public void MeasureCenterPosBase2Point()
        {
            C_Line line1 = m_LineCheck[0];

            ImgYCheck = (line1.dStartY + line1.dEndY) / 2;
            ImgXCheck = (line1.dStartX + line1.dEndX) / 2;
        }



        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

            string strSection = m_Name;
            try
            {
                m_dThrdVal = IniOperate.Read_double(strSection, "m_dThrdVal", strParaPath);
                m_Width = IniOperate.Read_double(strSection, "m_Width", strParaPath);
                m_Height = IniOperate.Read_double(strSection, "m_Height", strParaPath);
                m_MeasureNum = IniOperate.Read_int(strSection, "m_MeasureNum", strParaPath);
                m_MeasureSelect = IniOperate.Read_string(strSection, "m_MeasureSelect", strParaPath);
                m_MinScore = IniOperate.Read_double(strSection, "m_MinScore", strParaPath);


                m_CheckType = IniOperate.Read_bool(strSection, "m_CheckType", strParaPath);

                m_htCircle[0][0] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_0_0", strParaPath));
                m_htCircle[0][1] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_0_1", strParaPath));
                m_htCircle[0][2] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_0_2", strParaPath));

                m_htCircle[1][0] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_1_0", strParaPath));
                m_htCircle[1][1] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_1_1", strParaPath));
                m_htCircle[1][2] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_1_2", strParaPath));

                m_htCircle[2][0] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_2_0", strParaPath));
                m_htCircle[2][1] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_2_1", strParaPath));
                m_htCircle[2][2] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_2_2", strParaPath));

                m_htCircle[3][0] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_3_0", strParaPath));
                m_htCircle[3][1] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_3_1", strParaPath));
                m_htCircle[3][2] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_3_2", strParaPath));

                m_htCircle[4][0] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_4_0", strParaPath));
                m_htCircle[4][1] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_4_1", strParaPath));
                m_htCircle[4][2] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_4_2", strParaPath));

                m_htCircle[5][0] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_5_0", strParaPath));
                m_htCircle[5][1] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_5_1", strParaPath));
                m_htCircle[5][2] = new HTuple(IniOperate.Read_double(strSection, "m_htCircle_5_2", strParaPath));

                return true;   //不使用
            }
            catch
            {
                return false;
            }
        }

        public int WritePara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

            string strSection = m_Name;
            try
            {
                if (m_Name != "")
                {
                    IniOperate.Write(strSection, "m_dThrdVal", m_dThrdVal.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_Width", m_Width.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_Height", m_Height.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_MeasureNum", m_MeasureNum.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_MeasureSelect", m_MeasureSelect.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_MinScore", m_MinScore.ToString(), strParaPath);

                    IniOperate.Write(strSection, "m_CheckType", m_CheckType.ToString(), strParaPath);

                    IniOperate.Write(strSection, "m_htCircle_0_0", m_htCircle[0][0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_0_1", m_htCircle[0][1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_0_2", m_htCircle[0][2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_htCircle_1_0", m_htCircle[1][0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_1_1", m_htCircle[1][1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_1_2", m_htCircle[1][2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_htCircle_2_0", m_htCircle[2][0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_2_1", m_htCircle[2][1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_2_2", m_htCircle[2][2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_htCircle_3_0", m_htCircle[3][0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_3_1", m_htCircle[3][1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_3_2", m_htCircle[3][2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_htCircle_4_0", m_htCircle[4][0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_4_1", m_htCircle[4][1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_4_2", m_htCircle[4][2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(strSection, "m_htCircle_5_0", m_htCircle[5][0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_5_1", m_htCircle[5][1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(strSection, "m_htCircle_5_2", m_htCircle[5][2].D.ToString("0.000"), strParaPath);

                }
            }
            catch
            {
                return 3;
            }
            return 0;
        }



    }
}
