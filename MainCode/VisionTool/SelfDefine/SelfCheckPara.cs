using HalconDotNet;
using MotionCardDll;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionTool
{
    public class SelfCheckPara:ToolParaBase
    {

        public SelfCheckPara(string CheckName)
        {
            m_Name = CheckName;
        }

        public string m_Name { get; set; } = "";

        /// <summary>
        /// 大圆半径
        /// </summary>
        public int CheckBigRadiu { get; set; } = 0;
        /// <summary>
        /// 校园半径
        /// </summary>
        public int CheckSmallRadiu { get; set; } = 0;

        /// <summary>
        /// 设置灰度阈值下限
        /// </summary>
        public int GrayMinThre { get; set; } = 0;

        /// <summary>
        /// 设置灰度阈值下限
        /// </summary>
        public int GrayMaxThre { get; set; } = 0;

        /// <summary>
        /// 判断面积阈值
        /// </summary>
        public double AreaThre { get; set; } = 0;

        /// <summary>
        /// 是否启用该功能
        /// </summary>
        public bool UseChek { get; set; } = false;


        public bool IsOkCheck { get; set; } = false;      //是否是OK检测



        public HRegion SeachRegion { get; set; } = new HRegion();



        public HRegion ResOutRegion { get; set; } = new HRegion();

        public double OutArea = 0;

        public bool ReadPara(string strFolderPath, string result = "")
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string m_Section = "AreaCheck";
            try
            {
                CheckBigRadiu = IniOperate.Read_int(m_Section, "CheckBigRadiu", strParaPath);
                CheckSmallRadiu = IniOperate.Read_int(m_Section, "CheckSmallRadiu", strParaPath);

                GrayMinThre = IniOperate.Read_int(m_Section, "GrayMinThre", strParaPath);
                GrayMaxThre = IniOperate.Read_int(m_Section, "GrayMaxThre", strParaPath);
                AreaThre = IniOperate.Read_int(m_Section, "AreaThre", strParaPath);
                UseChek = IniOperate.Read_bool(m_Section, "UseChek", strParaPath);
                IsOkCheck = IniOperate.Read_bool(m_Section, "IsOkCheck", strParaPath);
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
                    IniOperate.Write(m_Section, "CheckBigRadiu", CheckBigRadiu.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "CheckSmallRadiu", CheckSmallRadiu.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "GrayMinThre", GrayMinThre.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "GrayMaxThre", GrayMaxThre.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "AreaThre", AreaThre.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "UseChek", UseChek.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "IsOkCheck", IsOkCheck.ToString(), strParaPath);
                    
                }
                return true;
            }
            catch
            {
                return false;
            }
        }


        public bool GetSearchRegion(double CirCenterRol, double CirCenterCol)
        {
            try
            {
                HRegion SmallCircle = new HRegion();
                HRegion BigCircle = new HRegion();
                BigCircle.GenCircle(CirCenterRol, CirCenterCol, CheckBigRadiu);
                SmallCircle.GenCircle(CirCenterRol, CirCenterCol, CheckSmallRadiu);
                SeachRegion= BigCircle.Difference(SmallCircle);
                return true;
            }
            catch (Exception ex)
            {

                return false ;
            }
        }


        public bool IsOKLensCheck(HImage m_ScrImg)
        {
            try
            {
                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                HImage ReduceImage = m_ScrImg.ReduceDomain(SeachRegion);
                ResOutRegion = ReduceImage.Threshold((double)GrayMinThre, GrayMaxThre);
                double row, col;
                OutArea = ResOutRegion.AreaCenter(out row, out col);
                if (OutArea >= AreaThre)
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
                OutArea = 0;
                ResOutRegion.GenEmptyRegion();
                return false;
            }
        }


        public bool RegionAreaCheck(HImage m_ScrImg)
        {
            try
            {
                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                HImage ReduceImage = m_ScrImg.ReduceDomain(SeachRegion);
                //方法1
                //ResOutRegion = ReduceImage.Threshold((double)GrayMinThre, GrayMaxThre);
                //方法2
                HRegion TempRegion = ReduceImage.Threshold((double)GrayMinThre, GrayMaxThre);
                HRegion TempRegion2 = TempRegion.OpeningCircle(1.0);
                HRegion TempRegion3 = TempRegion2.Connection();
                ResOutRegion = TempRegion3.SelectShapeStd("max_area", 85);


                double row, col;
                OutArea = ResOutRegion.AreaCenter(out row, out col);
                if (IsOkCheck)
                {
                    return OutArea >= AreaThre;
                }
                else
                {
                    return OutArea >= AreaThre?false:true ;
                }
               
            }
            catch
            {
                OutArea = 0;
                ResOutRegion.GenEmptyRegion();
                return false;
            }
        }


        //NGBlob检测
        public bool RegionAreaNGCheck(HImage m_ScrImg)
        {
            try
            {
                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                HImage ReduceImage = m_ScrImg.ReduceDomain(SeachRegion);
                ResOutRegion = ReduceImage.Threshold((double)GrayMinThre, GrayMaxThre);
                double row, col;
                OutArea = ResOutRegion.AreaCenter(out row, out col);
                return OutArea >= AreaThre;
            }
            catch
            {
                OutArea = 0;
                ResOutRegion.GenEmptyRegion();
                return false;
            }
        }
        //OKBlob检测
        public bool RegionAreaOKCheck(HImage m_ScrImg)
        {
            try
            {
                double startTime, endTime;
                startTime = HSystem.CountSeconds();
                HImage ReduceImage = m_ScrImg.ReduceDomain(SeachRegion);
                ResOutRegion = ReduceImage.Threshold((double)GrayMinThre, GrayMaxThre);
                double row, col;
                OutArea = ResOutRegion.AreaCenter(out row, out col);
                return OutArea >= AreaThre;
            }
            catch
            {
                OutArea = 0;
                ResOutRegion.GenEmptyRegion();
                return false;
            }
        }


    }
}
