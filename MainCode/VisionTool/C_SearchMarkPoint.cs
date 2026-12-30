using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using Tool;

namespace AttachMachine
{
    /// <summary>
    /// 寻找刻印区域
    /// </summary>
    public class C_SearchMarkPoint
    {
        public string m_Name;
        //搜索区域
        public HRegion m_SearchROI_1 = new HRegion();   //矩形ROI
        public HRegion m_SearchROI_2 = new HRegion();   //矩形ROI
        public HRegion m_SearchROI_3 = new HRegion();   //矩形ROI
        public HRegion m_SearchROI_4 = new HRegion();   //矩形ROI



        //背景灰度
        public double m_dMinThrdVal = 0;
        public double m_dMaxThrdVal = 40;
        //搜索区域的数据
        public HTuple m_SearchRec2_1 = new HTuple();   //矩形ROI
        public HTuple m_SearchRec2_2 = new HTuple();   //矩形ROI
        public HTuple m_SearchRec2_3 = new HTuple();   //矩形ROI
        public HTuple m_SearchRec2_4 = new HTuple();   //矩形ROI

        //输出数据
        public double out_Row1, out_Col1;
        public double out_Row2, out_Col2;
        public double out_Row3, out_Col3;
        public double out_Row4, out_Col4;
        public HRegion out_Reg1 = new HRegion();
        public HRegion out_Reg2 = new HRegion();
        public HRegion out_Reg3 = new HRegion();
        public HRegion out_Reg4 = new HRegion();

        public C_SearchMarkPoint(string strName)
        {
            m_Name = strName;
        }


        public bool Find(HImage ScrImg, int index)
        {
            HImage ReduceImage = new HImage();
            HRegion reg = new HRegion();
            try
            {
                if (index == 1)
                {
                    m_SearchROI_1.GenRectangle2(m_SearchRec2_1[0].D, m_SearchRec2_1[1].D, m_SearchRec2_1[2].D, m_SearchRec2_1[3].D, m_SearchRec2_1[4].D);
                    ReduceImage = ScrImg.ReduceDomain(m_SearchROI_1);
                    reg = ReduceImage.Threshold(m_dMinThrdVal, m_dMaxThrdVal);
                    reg = reg.Connection();
                    out_Reg1 = reg.SelectShape("rectangularity","and",0.6,1);
                    out_Reg1.AreaCenter(out out_Row1, out out_Col1);
                    if (out_Row1 != 0 && out_Col1 != 0)
                    {
                        ReduceImage.Dispose();
                        reg.Dispose();
                        return true;
                    }
                    else
                    {
                        ReduceImage.Dispose();
                        reg.Dispose();
                        return false;
                    }
                }
                else if (index == 2)
                {
                    m_SearchROI_2.GenRectangle2(m_SearchRec2_2[0].D, m_SearchRec2_2[1].D, m_SearchRec2_2[2].D, m_SearchRec2_2[3].D, m_SearchRec2_2[4].D);
                    ReduceImage = ScrImg.ReduceDomain(m_SearchROI_2);
                    reg = ReduceImage.Threshold(m_dMinThrdVal, m_dMaxThrdVal);
                    reg = reg.Connection();
                    out_Reg2 = reg.SelectShape("rectangularity", "and", 0.6, 1);
                    out_Reg2.AreaCenter(out out_Row2, out out_Col2);
                    if (out_Row2 != 0 && out_Col2 != 0)
                    {
                        ReduceImage.Dispose();
                        reg.Dispose();
                        return true;
                    }
                    else
                    {
                        ReduceImage.Dispose();
                        reg.Dispose();
                        return false;
                    }
                }
                else if (index == 3)
                {
                    m_SearchROI_3.GenRectangle2(m_SearchRec2_3[0].D, m_SearchRec2_3[1].D, m_SearchRec2_3[2].D, m_SearchRec2_3[3].D, m_SearchRec2_3[4].D);
                    ReduceImage = ScrImg.ReduceDomain(m_SearchROI_3);
                    reg = ReduceImage.Threshold(m_dMinThrdVal, m_dMaxThrdVal);
                    reg = reg.Connection();
                    out_Reg3 = reg.SelectShape("rectangularity", "and", 0.6, 1);
                    out_Reg3.AreaCenter(out out_Row3, out out_Col3);
                    if (out_Row3 != 0 && out_Col3 != 0)
                    {
                        ReduceImage.Dispose();
                        reg.Dispose();
                        return true;
                    }
                    else
                    {
                        ReduceImage.Dispose();
                        reg.Dispose();
                        return false;
                    }
                }
                else 
                {
                    m_SearchROI_4.GenRectangle2(m_SearchRec2_4[0].D, m_SearchRec2_4[1].D, m_SearchRec2_4[2].D, m_SearchRec2_4[3].D, m_SearchRec2_4[4].D);
                    ReduceImage = ScrImg.ReduceDomain(m_SearchROI_4);
                    reg = ReduceImage.Threshold(m_dMinThrdVal, m_dMaxThrdVal);
                    reg = reg.Connection();
                    out_Reg4 = reg.SelectShape("rectangularity", "and", 0.6, 1);
                    out_Reg4.AreaCenter(out out_Row4, out out_Col4);
                    if (out_Row4 != 0 && out_Col4 != 0)
                    {
                        ReduceImage.Dispose();
                        reg.Dispose();
                        return true;
                    }
                    else
                    {
                        ReduceImage.Dispose();
                        reg.Dispose();
                        return false;
                    }
                }
           
            }
            catch
            {
                ReduceImage.Dispose();
                reg.Dispose();
                if (index == 1)
                {
                    out_Row1 = 0; out_Col1 = 0;
                    out_Reg1.GenEmptyRegion();
                }
                else if (index == 2)
                {
                    out_Row2 = 0; out_Col2 = 0;
                    out_Reg2.GenEmptyRegion();
                }
                else if (index == 3)
                {
                    out_Row3 = 0; out_Col3 = 0;
                    out_Reg3.GenEmptyRegion();
                }
                else 
                {
                    out_Row4 = 0; out_Col4 = 0;
                    out_Reg4.GenEmptyRegion();
                }
                return false;
            }
        }

        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

            string strSection = "SearchMarkPoint";
            try
            {
                m_dMinThrdVal = IniOperate.Read_double(strSection, "m_dMinThrdVal", strParaPath);
                m_dMaxThrdVal = IniOperate.Read_double(strSection, "m_dMaxThrdVal", strParaPath);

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

                return true;   //不使用
            }
            catch
            {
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

            string strSection = "SearchMarkPoint";
            try
            {
                if (m_Name != "")
                {
                    IniOperate.Write(strSection, "m_dMinThrdVal", m_dMinThrdVal.ToString(), strParaPath);
                    IniOperate.Write(strSection, "m_dMaxThrdVal", m_dMaxThrdVal.ToString(), strParaPath);
             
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
