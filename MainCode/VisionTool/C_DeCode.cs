using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using Tool;

namespace AttachMachine.VisionTool
{
    public class C_DeCode
    {
        private string m_Name = "";

        public HRegion m_SearchRegion = new HRegion();
        public HTuple m_SearchRec2 = new HTuple();  //搜索ROI的参数
        public bool m_bUseDecode = false;

        public string out_strCode = "";
        public HXLDCont out_HD2DXLD = new HXLDCont();

        public C_DeCode(string strName)
        {
            m_Name = strName;
        }


        public bool DM_Decode(HImage IMG)
        {
            string name = "0";
            HTuple ResultHandles, STR, STR1, STR2;
            HDataCode2D HD2D = new HDataCode2D();

            HImage img = new HImage();
            try
            {
                HTuple nams = new HTuple();
                HTuple values = new HTuple();
                img = IMG.ReduceDomain(m_SearchRegion);

                //img = img.Emphasize(m_nMask, m_nMask, m_dfactor);
                HD2D.CreateDataCode2dModel("Data Matrix ECC 200", "default_parameters", "enhanced_recognition");

                ////设置极性 * **白色背景黑码 * **
                //HD2D.SetDataCode2dParam("polarity", "light_on_dark");
                ////设置搜索时间
                //HD2D.SetDataCode2dParam("timeout", 3000);
                //解码
                out_HD2DXLD = img.FindDataCode2d(HD2D, "stop_after_result_num", 2, out ResultHandles, out STR);     //STR为码号
                out_strCode = htu_str(STR);
                img.Dispose();
                HD2D.Dispose();
                return true;
            }
            catch
            {
                HD2D.Dispose();
                img.Dispose();
                out_HD2DXLD.GenEmptyObj();
                out_strCode = "0000";
                return false;
            }
        }
        private string htu_str(HTuple code)
        {
            string str = "";
            try
            {
                int num = code.Length;
                for (int a = 0; a < num; a++)
                {
                    if (a == num - 1)
                    {
                        str = str + code.SArr[a].ToString();
                    }
                    else
                    {
                        str = str + code.SArr[a].ToString() + ",";
                    }
                }
                //LOG.BUGL_LOG("解码", "二维码解码——二维码信息", str);
                return str;
            }
            catch
            {
                //LOG.BUGL_LOG("解码", "二维码解码——二维码分割异常", DateTime.Now.ToString("HH-mm-ss"));
                return str = "-1";
            }
        }

        public bool WritePara(string strFolderPath)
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
            string Section = "Decode";
            try
            {
                IniOperate.Write(Section, "m_bUseDecode", m_bUseDecode.ToString(), strParaPath);

                IniOperate.Write(Section, "m_SearchRec2_0", m_SearchRec2[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "m_SearchRec2_1", m_SearchRec2[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "m_SearchRec2_2", m_SearchRec2[2].D.ToString(), strParaPath);
                IniOperate.Write(Section, "m_SearchRec2_3", m_SearchRec2[3].D.ToString(), strParaPath);
                IniOperate.Write(Section, "m_SearchRec2_4", m_SearchRec2[4].D.ToString(), strParaPath);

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

            string strSection = "Decode";
            try
            {
                m_bUseDecode = IniOperate.Read_bool(strSection, "m_bUseDecode", strParaPath);

                m_SearchRec2[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_0", strParaPath));
                m_SearchRec2[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1", strParaPath));
                m_SearchRec2[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2", strParaPath));
                m_SearchRec2[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3", strParaPath));
                m_SearchRec2[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4", strParaPath));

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
            string strSection = "Decode";
            try
            {
                m_bUseDecode = IniOperate.Read_bool(strSection, "m_bUseDecode", strParaPath);

                m_SearchRec2[0] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_0", strParaPath));
                m_SearchRec2[1] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_1", strParaPath));
                m_SearchRec2[2] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_2", strParaPath));
                m_SearchRec2[3] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_3", strParaPath));
                m_SearchRec2[4] = new HTuple(IniOperate.Read_double(strSection, "m_SearchRec2_4", strParaPath));

                return true;
            }
            catch
            {
                Result += "二维码参数读取失败";
                return false;
            }

        }



    }
}
