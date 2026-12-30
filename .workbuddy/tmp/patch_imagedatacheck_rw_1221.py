# -*- coding: utf-8 -*-
# 补齐 ImageDataCheck 类的 ReadPara / WritePara（旧代码注释保留）
p = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1221/MainCode/VisionTool/SelfDefine/ImagePosCheck.cs"
raw = open(p, "rb").read()
assert raw[:3] == b"\xef\xbb\xbf"
text = raw.decode("utf-8-sig")
lines = text.split("\r\n")
assert lines[302].strip().startswith("public bool ReadPara"), lines[302]
assert lines[353].strip() == "}", lines[353]
assert "AllowMaxDis" in lines[312]

new_block = '''        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\\\" + m_Name + ".ini";
            string m_Section = "ImageDataCheck";
            try
            {
                UseImageDataCheck = IniOperate.Read_bool(m_Section, "UseImageDataCheck", strParaPath);
                UseSaveOKImage = IniOperate.Read_bool(m_Section, "UseSaveOKImage", strParaPath);
                UseSaveNgImage = IniOperate.Read_bool(m_Section, "UseSaveNgImage", strParaPath);

                BaseImageX = IniOperate.Read_double(m_Section, "BaseImageX", strParaPath);
                BaseImageY = IniOperate.Read_double(m_Section, "BaseImageY", strParaPath);
                BaseImageR = IniOperate.Read_double(m_Section, "BaseImageR", strParaPath);

                LimitDX = IniOperate.Read_double(m_Section, "LimitDX", strParaPath);
                LimitDY = IniOperate.Read_double(m_Section, "LimitDY", strParaPath);
                LimitDR = IniOperate.Read_double(m_Section, "LimitDR", strParaPath);

                //===== 2026-12-21 修改：老 ini 只有 X/Y 共用的 AllowMaxDis，新键 LimitDX/LimitDY 缺失时回退读它（LimitDR 是老类没有的量，缺失保持 0）（旧代码保留在下面注释里）=====
                if (IniOperate.Read_string(m_Section, "LimitDX", strParaPath) == "")
                {
                    LimitDX = IniOperate.Read_double(m_Section, "AllowMaxDis", strParaPath);
                }
                if (IniOperate.Read_string(m_Section, "LimitDY", strParaPath) == "")
                {
                    LimitDY = IniOperate.Read_double(m_Section, "AllowMaxDis", strParaPath);
                }

                return true;
                //UseImageDataCheck = IniOperate.Read_bool(m_Section, "UseImageDataCheck", strParaPath);
                //BaseImageX = IniOperate.Read_double(m_Section, "BaseImageX", strParaPath);
                //BaseImageY = IniOperate.Read_double(m_Section, "BaseImageY", strParaPath);
                //AllowMaxDis = IniOperate.Read_double(m_Section, "AllowMaxDis", strParaPath);
                //return true;   //不使用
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
            string strParaPath = strFolderPath + "\\\\" + m_Name + ".ini";

            if (File.Exists(strParaPath) == false)
            {
                File.Create(strParaPath).Dispose();
            }
            string m_Section = "ImageDataCheck";

            try
            {
                if (m_Section != "")
                {
                    IniOperate.Write(m_Section, "UseImageDataCheck", UseImageDataCheck.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "UseSaveOKImage", UseSaveOKImage.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "UseSaveNgImage", UseSaveNgImage.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "BaseImageX", BaseImageX.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "BaseImageY", BaseImageY.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "BaseImageR", BaseImageR.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "LimitDX", LimitDX.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "LimitDY", LimitDY.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "LimitDR", LimitDR.ToString(), strParaPath);

                    //===== 2026-12-21 修改：改为写新字段（旧代码保留在下面注释里）=====
                    //IniOperate.Write(m_Section, "UseImageDataCheck", UseImageDataCheck.ToString(), strParaPath);
                    //IniOperate.Write(m_Section, "BaseImageX", BaseImageX.ToString(), strParaPath);
                    //IniOperate.Write(m_Section, "BaseImageY", BaseImageY.ToString(), strParaPath);
                    //IniOperate.Write(m_Section, "AllowMaxDis", AllowMaxDis.ToString(), strParaPath);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }'''

new_lines = lines[:302] + new_block.split("\n") + lines[354:]
out = "\r\n".join(new_lines)
open(p, "wb").write(b"\xef\xbb\xbf" + out.encode("utf-8"))
print("lines", len(lines), "->", len(new_lines))
