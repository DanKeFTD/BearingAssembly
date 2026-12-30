using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using Tool;
using System.IO;



namespace VisionTool
{
    public class C_AreaCheck
    {
        public string m_Name = "";

        public bool bUseOrNot = false;   //是否启用

        //搜索区域
        public HRegion m_SearchROI = new HRegion();   //矩形
        public HRegion m_SearchCirROI = new HRegion();  //大圆形
        public HRegion m_SearchSmallCirROI = new HRegion();  //小圆形

        //参数
        public double m_dThrdVal =20;
        public double m_dMaxThrdVal = 40;
        public double m_MinArea = 10;    //（1）最小允许面积（检测Mark点的位置） （2）最大允许面积（检测隔片是否放好） 
        public HTuple m_SearchRec2 = new HTuple();  //计算面积时，需要使用的矩形框
        public HTuple m_SearchCir = new HTuple();   //计算面积时，需要使用的圆形框
        public HTuple m_SearchSmallCir = new HTuple();   //计算面积时，需要使用的圆形框

        public HRegion out_AffineSearchReg = new HRegion();
        public HRegion out_reg = new HRegion();
        public double out_Area = 0;


        public C_AreaCheck(string name)
        {
            m_Name = name;
        }

        public bool JudgeArea(HImage m_ScrImg, out double Area, ref HRegion reg)
        {
            try
            {
                double startTime, endTime;
                startTime = HSystem.CountSeconds();

                //m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                m_SearchCirROI.GenCircle(m_SearchCir[0].D, m_SearchCir[1].D, m_SearchCir[2].D);
                m_SearchSmallCirROI.GenCircle(m_SearchSmallCir[0].D, m_SearchSmallCir[1].D, m_SearchSmallCir[2].D);

                HRegion UnionRingReg = m_SearchCirROI.Difference(m_SearchSmallCirROI);
                //HRegion UnionReg = UnionRingReg.Union2(m_SearchROI);
                HImage ReduceImage = m_ScrImg.ReduceDomain(UnionRingReg);

                reg = ReduceImage.Threshold(m_dThrdVal, m_dMaxThrdVal);
                double row, col;
                Area = reg.AreaCenter(out row, out col);
                if (Area >= m_MinArea)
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
                Area = 0;
                reg.GenEmptyRegion();
                return false;
            }
        }
        public bool JudgeArea_隔片检测(HImage m_ScrImg, out double Area, ref HRegion reg)
        {
            try
            {
                double startTime, endTime;
                startTime = HSystem.CountSeconds();

                //m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                m_SearchCirROI.GenCircle(m_SearchCir[0].D, m_SearchCir[1].D, m_SearchCir[2].D);
                m_SearchSmallCirROI.GenCircle(m_SearchSmallCir[0].D, m_SearchSmallCir[1].D, m_SearchSmallCir[2].D);

                HRegion UnionRingReg = m_SearchCirROI.Difference(m_SearchSmallCirROI);
                //HRegion UnionReg = UnionRingReg.Union2(m_SearchROI);
                HImage ReduceImage = m_ScrImg.ReduceDomain(UnionRingReg);

                reg = ReduceImage.Threshold(m_dThrdVal, m_dMaxThrdVal);
                if(reg.Key == IntPtr.Zero)
                {
                    Area = 0;
                    return true;
                }
                double row, col;
                Area = reg.AreaCenter(out row, out col);
                if (Area >= m_MinArea)   //最大允许面积（用于检测隔片是否放好）
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch
            {
                Area = 0;
                reg.GenEmptyRegion();
                return false;
            }
        }


        public bool JudgeArea(HImage m_ScrImg,HHomMat2D hom_Mat)
        {
            HRegion UnionRingReg = new HRegion();
            HRegion UnionReg = new HRegion();
            HImage ReduceImage = new HImage();
            
            try
            {
                if (!bUseOrNot)
                {
                    out_reg.GenEmptyObj();
                    out_Area = 0;
                    return true;
                }

                double startTime, endTime;
                startTime = HSystem.CountSeconds();

                //m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                m_SearchCirROI.GenCircle(m_SearchCir[0].D, m_SearchCir[1].D, m_SearchCir[2].D);
                m_SearchSmallCirROI.GenCircle(m_SearchSmallCir[0].D, m_SearchSmallCir[1].D, m_SearchSmallCir[2].D);

                UnionRingReg = m_SearchCirROI.Difference(m_SearchSmallCirROI);
                HRegion h_reg = UnionRingReg.AffineTransRegion(hom_Mat, "nearest_neighbor");
                //UnionReg = UnionRingReg.Union2(m_SearchROI);
                ReduceImage = m_ScrImg.ReduceDomain(h_reg);


                out_reg = ReduceImage.Threshold(m_dThrdVal, m_dMaxThrdVal);
                double row, col;
                out_Area = out_reg.AreaCenter(out row, out col);
                if (out_Area >= m_MinArea)
                {
                    UnionRingReg.Dispose();
                    UnionReg.Dispose();
                    ReduceImage.Dispose();
                    return true;
                }
                else
                {
                    UnionRingReg.Dispose();
                    UnionReg.Dispose();
                    ReduceImage.Dispose();
                    return false;
                }
            }
            catch
            {
                UnionRingReg.Dispose();
                UnionReg.Dispose();
                ReduceImage.Dispose();
                out_Area = 0;
                out_reg.GenEmptyRegion();
                return false;
            }
        }
        public bool JudgeArea_隔片检测(HImage m_ScrImg, HHomMat2D hom_Mat)
        {
            HRegion UnionRingReg = new HRegion();
            HRegion UnionReg = new HRegion();
            HImage ReduceImage = new HImage();

            try
            {
                //if (!bUseOrNot)
                //{
                //    out_reg.GenEmptyObj();
                //    out_Area = 0;
                //    return true;
                //}

                double startTime, endTime;
                startTime = HSystem.CountSeconds();

                //m_SearchROI.GenRectangle2(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D, m_SearchRec2[4].D);
                m_SearchCirROI.GenCircle(m_SearchCir[0].D, m_SearchCir[1].D, m_SearchCir[2].D);
                m_SearchSmallCirROI.GenCircle(m_SearchSmallCir[0].D, m_SearchSmallCir[1].D, m_SearchSmallCir[2].D);

                UnionRingReg = m_SearchCirROI.Difference(m_SearchSmallCirROI);
                out_AffineSearchReg = UnionRingReg.AffineTransRegion(hom_Mat, "nearest_neighbor");
                //UnionReg = UnionRingReg.Union2(m_SearchROI);
                ReduceImage = m_ScrImg.ReduceDomain(out_AffineSearchReg);

                out_reg = ReduceImage.Threshold(m_dThrdVal, m_dMaxThrdVal);
                if (out_reg.Key == IntPtr.Zero)
                {
                    out_Area = 0;
                    return true;
                }
                double row, col;
                out_Area = out_reg.AreaCenter(out row, out col);
                if (out_Area >= m_MinArea)   //最大允许面积（用于检测隔片是否放好）
                {
                    UnionRingReg.Dispose();
                    UnionReg.Dispose();
                    ReduceImage.Dispose();
                    return false;
                }
                else
                {
                    UnionRingReg.Dispose();
                    UnionReg.Dispose();
                    ReduceImage.Dispose();
                    return true;
                }
            }
            catch
            {
                UnionRingReg.Dispose();
                UnionReg.Dispose();
                ReduceImage.Dispose();
                out_Area = 0;
                out_reg.GenEmptyRegion();
                return false;
            }
        }

        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string m_Section = "AreaCheck";
            try
            {
                m_dThrdVal = IniOperate.Read_double(m_Section, "m_dThrdVal", strParaPath);
                m_dMaxThrdVal = IniOperate.Read_double(m_Section, "m_dMaxThrdVal", strParaPath);

                m_MinArea = IniOperate.Read_double(m_Section, "m_MinArea", strParaPath);

                m_SearchRec2[0] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_0", strParaPath));
                m_SearchRec2[1] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_1", strParaPath));
                m_SearchRec2[2] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_2", strParaPath));
                m_SearchRec2[3] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_3", strParaPath));
                m_SearchRec2[4] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_4", strParaPath));

                m_SearchCir[0] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchCir_0", strParaPath));
                m_SearchCir[1] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchCir_1", strParaPath));
                m_SearchCir[2] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchCir_2", strParaPath));

                m_SearchSmallCir[0] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchSmallCir_0", strParaPath));
                m_SearchSmallCir[1] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchSmallCir_1", strParaPath));
                m_SearchSmallCir[2] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchSmallCir_2", strParaPath));

                bUseOrNot = IniOperate.Read_bool(m_Section, "bUseOrNot", strParaPath);

                return true;   //不使用
            }
            catch
            {
                return false;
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


            string m_Section = "AreaCheck";

            try
            {
                if (m_Section != "")
                {
                    IniOperate.Write(m_Section, "m_dThrdVal", m_dThrdVal.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_dMaxThrdVal", m_dMaxThrdVal.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_MinArea", m_MinArea.ToString(), strParaPath);

                    IniOperate.Write(m_Section, "m_SearchRec2_0", m_SearchRec2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_1", m_SearchRec2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_2", m_SearchRec2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_3", m_SearchRec2[3].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_4", m_SearchRec2[4].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(m_Section, "m_SearchCir_0", m_SearchCir[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchCir_1", m_SearchCir[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchCir_2", m_SearchCir[2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(m_Section, "m_SearchSmallCir_0", m_SearchSmallCir[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchSmallCir_1", m_SearchSmallCir[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchSmallCir_2", m_SearchSmallCir[2].D.ToString("0.000"), strParaPath);

                    IniOperate.Write(m_Section, "bUseOrNot", bUseOrNot.ToString(), strParaPath);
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
