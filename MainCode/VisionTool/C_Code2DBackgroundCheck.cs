using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using Tool;

namespace AttachMachine
{
    public class C_Code2DBackgroundCheck
    {
        public string  m_Name;

        //搜索区域
        public HRegion m_SearchROI = new HRegion();   //矩形ROI

        //背景灰度
        public double m_dMinThrdVal = 0;
        public double m_dMaxThrdVal = 40;
        //开运算半径
        public double m_OpeningRadius = 0;
        //内接圆半径
        public double m_dMinInnerRadius = 85;
        public double m_dMaxInnerRadius = 105;
        //面积范围
        public double m_dMinArea = 20000;
        public double m_dMaxArea = 40000;
        //基准中心位置
        public double StandRow = 300;
        public double StandCol = 300;
        //搜索区域参数
        public HTuple m_SearchRec2 = new HTuple();  //搜索ROI的参数

        //输出
        public double out_Row = 0;
        public double out_Column = 0;
        public HObject out_Xld = new HObject();


        public C_Code2DBackgroundCheck(string strName)
        {
            m_Name = strName;
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }



        public bool FindCodeBackground(HImage ScrImg,double dImgScale, double dImgAdd)
        {
            HImage ScaleImage = new HImage();
            HImage ReduceImage = new HImage();
            HRegion reg2 = new HRegion();
            try
            {
                HTuple Row, Column, Radius ;

                m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                ReduceImage = ScrImg.ReduceDomain(m_SearchROI);
                ScaleImage = ReduceImage.ScaleImage(dImgScale, dImgAdd);
                reg2 = ScaleImage.Threshold(m_dMinThrdVal, m_dMaxThrdVal);
                reg2 = reg2.FillUp();
                reg2 = reg2.OpeningCircle(m_OpeningRadius);
                reg2 = reg2.Connection();
                //利用内接圆筛选出方块区域
                reg2 = reg2.SelectShape(new HTuple("area").TupleConcat(new HTuple("inner_radius")), "and", new HTuple(m_dMinArea).TupleConcat(new HTuple(m_dMinInnerRadius)), new HTuple(m_dMaxArea).TupleConcat(new HTuple(m_dMaxInnerRadius)));
                //再筛选出最大面积
                reg2 = reg2.SelectShapeStd("max_area", 85);
                //求外接圆（不使用外接矩形，避免角落的干扰）
                reg2.SmallestCircle(out Row, out Column, out Radius);
       
                if (Row.Length > 0)
                {
                    //生成外接圆轮廓
                    HOperatorSet.GenCircleContourXld(out out_Xld, Row, Column, Radius, 0, 6.28318, "positive", 1);
                    //赋值
                    out_Row = Row.D;
                    out_Column = Column.D;
                    ReduceImage.Dispose();
                    ScaleImage.Dispose();
                    reg2.Dispose();
                    return true;
                }
                else
                {
                    out_Row = 0;
                    out_Column = 0;
                    ReduceImage.Dispose();
                    ScaleImage.Dispose();
                    reg2.Dispose();
                    return false;
                }
            }
            catch
            {
                out_Row = 0;
                out_Column = 0;
                ReduceImage.Dispose();
                ScaleImage.Dispose();
                reg2.Dispose();
                return false;
            }
        }




        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string m_Section = "Code2DBackCheck";
            try
            {
                m_dMinThrdVal     = IniOperate.Read_double(m_Section, "m_dMinThrdVal", strParaPath);
                m_dMaxThrdVal     = IniOperate.Read_double(m_Section, "m_dMaxThrdVal", strParaPath);

                m_OpeningRadius   = IniOperate.Read_double(m_Section, "m_OpeningRadius", strParaPath);

                m_dMinInnerRadius = IniOperate.Read_double(m_Section, "m_dMinInnerRadius", strParaPath);
                m_dMaxInnerRadius = IniOperate.Read_double(m_Section, "m_dMaxInnerRadius", strParaPath);

                m_dMinArea = IniOperate.Read_double(m_Section, "m_dMinArea", strParaPath);
                m_dMaxArea = IniOperate.Read_double(m_Section, "m_dMaxArea", strParaPath);

                StandRow = IniOperate.Read_double(m_Section, "StandRow", strParaPath);
                StandCol = IniOperate.Read_double(m_Section, "StandCol", strParaPath);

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
            string m_Section = "Code2DBackCheck";
            try
            {
                if (m_Section != "")
                {
                    IniOperate.Write(m_Section, "m_dMinThrdVal", m_dMinThrdVal.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_dMaxThrdVal", m_dMaxThrdVal.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_OpeningRadius", m_OpeningRadius.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_dMinInnerRadius", m_dMinInnerRadius.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_dMaxInnerRadius", m_dMaxInnerRadius.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_dMinArea", m_dMinArea.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_dMaxArea", m_dMaxArea.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "StandRow", StandRow.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "StandCol", StandCol.ToString(), strParaPath);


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
