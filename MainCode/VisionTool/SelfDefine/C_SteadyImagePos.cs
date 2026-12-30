using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;

namespace AttachMachine
{

    /// <summary>
    /// 该类包含了固定的生产产品图像坐标--用途：当识别NG需要摆盘或者盲摆的时候，给计算摆料位置的公式给定的虚拟图像坐标
    /// </summary>
    public class C_SteadyImagePos
    {
        
        public string m_Name = "";

        public double SteadyImageX = 0;
        public double SteadyImageY = 0;

  
        public C_SteadyImagePos(string name)
        {
            m_Name = name;
        }

        public bool CheckSteadyImagePos()
        {
            if (SteadyImageX <= 0 || SteadyImageY <= 0) return false;
            return true;
        }


        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string m_Section = "SteadyImagePos";
            try
            {
                SteadyImageX = IniOperate.Read_double(m_Section, "SteadyImageX", strParaPath);
                SteadyImageY = IniOperate.Read_double(m_Section, "SteadyImageY", strParaPath);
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
            string m_Section = "SteadyImagePos";

            try
            {
                if (m_Section != "")
                {
                    IniOperate.Write(m_Section, "SteadyImageX", SteadyImageX.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "SteadyImageY", SteadyImageY.ToString(), strParaPath);
                    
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
