using AttachMachine.VisionTool;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;
using VisionTool;

namespace AttachMachine
{
    public class ImagePosCheck
    {

        public string m_Name = "";


        public bool UseImageDataCheck = false; //启用图像数据检查
        public double BaseImageX = 0;   //基准图像X
        public double BaseImageY = 0;   //基准图像Y
        public double AllowMaxDis = 1;   //容许最大的机械偏差


        public C_NpointPara Point;        //N点标定
        public double ImageScale = 0.01;  //像素比例


        public double OutDX = 0;         //物理偏差DX
        public double OutDY = 0;         //物理偏差DY


        public ImagePosCheck(string name)
        {
            m_Name = name;
        }

        public bool ImageResCheck(double CurIamgeX, double CurImageY, C_NpointPara Point)
        {
            try
            {
                if (!UseImageDataCheck) return true;

                double CurWX = 0, CurWY = 0;
                double BaseWX = 0, BaseWY = 0;

                C_HomeMat.CoodTransForm(CurIamgeX, CurImageY, Point.ReusltData.ToArray(), 6, out CurWX, out CurWY);
                C_HomeMat.CoodTransForm(BaseImageX, BaseImageY, Point.ReusltData.ToArray(), 6, out BaseWX, out BaseWY);

                OutDX = CurWX - BaseWX;
                OutDY = CurWY - BaseWY;
                if (Math.Abs(OutDX) > AllowMaxDis || Math.Abs(OutDY) > AllowMaxDis)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ImageResCheck(double CurIamgeX, double CurImageY, double  ImageScale)
        {
            try
            {
                if (!UseImageDataCheck) return true;

                double CurWX = 0, CurWY = 0;
                double BaseWX = 0, BaseWY = 0;

                C_HomeMat.CoodTransForm(CurIamgeX, CurImageY, Point.ReusltData.ToArray(), 6, out CurWX, out CurWY);
                C_HomeMat.CoodTransForm(BaseImageX, BaseImageY, Point.ReusltData.ToArray(), 6, out BaseWX, out BaseWY);

                OutDX = (CurIamgeX - BaseImageX) * ImageScale;
                OutDY = (CurImageY - BaseImageY) * ImageScale;

                if (Math.Abs(OutDX) > AllowMaxDis || Math.Abs(OutDY) > AllowMaxDis)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }


        }

        public bool ResultIsOK(bool Result, ResutAlgo Rusult, int index)
        {

            try
            {
                ////计算DX,DY
                Rusult.ResultDX[index] = OutDX;
                Rusult.ResultDY[index] = OutDY;
                if (!Result)
                {
                    Rusult.AlgoOK = false;
                    Rusult.AlgoDone = true;
                    Rusult.ResultString[index] += "精度NG";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }




        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string m_Section = "ImageDataCheck";
            try
            {
                UseImageDataCheck = IniOperate.Read_bool(m_Section, "UseImageDataCheck", strParaPath);
                
                BaseImageX = IniOperate.Read_double(m_Section, "BaseImageX", strParaPath);
                BaseImageY = IniOperate.Read_double(m_Section, "BaseImageY", strParaPath);
                AllowMaxDis = IniOperate.Read_double(m_Section, "AllowMaxDis", strParaPath);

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
            string m_Section = "ImageDataCheck";

            try
            {
                if (m_Section != "")
                {
                    IniOperate.Write(m_Section, "UseImageDataCheck", UseImageDataCheck.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "BaseImageX", BaseImageX.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "BaseImageY", BaseImageY.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "AllowMaxDis", AllowMaxDis.ToString(), strParaPath);
                    

                }
                return true;
            }
            catch
            {
                return false;
            }
        }








    }




    public class ImageDataCheck
    {

        public string m_Name = "";



        //需要保存
        public bool UseImageDataCheck = false; //启用图像数据检查
        public bool UseSaveOKImage = false;    //启用OK图像保存
        public bool UseSaveNgImage = false;    //启用NG图像保存
        //===== 2026-12-27 修改：新增效果图保存开关与保存图片格式（数据检测页勾选/选择，随 ImageCheck.ini 的 [ImageDataCheck] 存取）=====
        public bool UseSaveEffectImage = false;   //启用效果图保存（保存带检测标注/结果文字的效果图）
        public string ImageFormat = "bmp";        //保存图片格式("bmp"/"jpeg")

        public double BaseImageX = 0;   //基准图像X
        public double BaseImageY = 0;   //基准图像Y
        public double BaseImageR = 0;   //基准图像R

        public double LimitDX = 0;   //上限X
        public double LimitDY = 0;   //上限Y
        public double LimitDR = 0;   //上限R





        //过程数据不需要保存
        public C_NpointPara Point;        //N点标定
        public double ImageScale = 0.01;  //像素比例

        public double OutDX = 0;         //物理偏差DX
        public double OutDY = 0;         //物理偏差DY
        public double OutDR = 0;         //物理偏差DR




        public ImageDataCheck(string name)
        {
            m_Name = name;
        }

        public bool ImageResCheck(double CurIamgeX, double CurImageY, C_NpointPara Point)
        {
            try
            {
                if (!UseImageDataCheck) return true;

                double CurWX = 0, CurWY = 0;
                double BaseWX = 0, BaseWY = 0;

                C_HomeMat.CoodTransForm(CurIamgeX, CurImageY, Point.ReusltData.ToArray(), 6, out CurWX, out CurWY);
                C_HomeMat.CoodTransForm(BaseImageX, BaseImageY, Point.ReusltData.ToArray(), 6, out BaseWX, out BaseWY);

                OutDX = CurWX - BaseWX;
                OutDY = CurWY - BaseWY;
                if (Math.Abs(OutDX) > LimitDX || Math.Abs(OutDY) > LimitDY)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ImageResCheck(double CurIamgeX, double CurImageY,double CurDeg,double ImageScale)
        {
            try
            {
                OutDX = -(CurIamgeX - BaseImageX) * ImageScale;
                OutDY = -(CurImageY - BaseImageY) * ImageScale;
                OutDR = -(CurDeg - BaseImageR);
                if (!UseImageDataCheck) return true;
                if (Math.Abs(OutDX) > LimitDX || Math.Abs(OutDY) > LimitDY || Math.Abs(OutDR) > LimitDR)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }


        }

        public bool ResultIsOK(bool bResult, ResutAlgo Rusult, int index)
        {

            try
            {
                ////计算DX,DY
                Rusult.ResultDX[index] = OutDX;
                Rusult.ResultDY[index] = OutDY;
                Rusult.ResultDR[index] = OutDR;
                if (!bResult)
                {
                    Rusult.AlgoOK = false;
                    Rusult.AlgoDone = true;
                    Rusult.ResultString[index] += "精度NG";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }




        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            string m_Section = "ImageDataCheck";
            try
            {
                UseImageDataCheck = IniOperate.Read_bool(m_Section, "UseImageDataCheck", strParaPath);
                UseSaveOKImage = IniOperate.Read_bool(m_Section, "UseSaveOKImage", strParaPath);
                UseSaveNgImage = IniOperate.Read_bool(m_Section, "UseSaveNgImage", strParaPath);
                //===== 2026-12-27 修改：读取效果图保存开关与图片格式（旧 ini 无 ImageFormat 键默认 bmp）=====
                UseSaveEffectImage = IniOperate.Read_bool(m_Section, "UseSaveEffectImage", strParaPath);
                ImageFormat = IniOperate.Read_string(m_Section, "ImageFormat", strParaPath);
                if (ImageFormat == "") ImageFormat = "bmp";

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
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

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
                    //===== 2026-12-27 修改：写入效果图保存开关与图片格式 =====
                    IniOperate.Write(m_Section, "UseSaveEffectImage", UseSaveEffectImage.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "ImageFormat", ImageFormat, strParaPath);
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
        }








    }




}
