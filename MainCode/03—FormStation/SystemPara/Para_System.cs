using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;

namespace AttachMachine
{

    public static class Para_System
    {
        //===== 2026-12-27 修改：图像保存根路径规范化（空则默认 D:\LOG；去末尾斜杠；旧配置 ...\NG图像保存 / ...\图像保存 退回上级目录）=====
        public static string NormalizeImageSaveRootPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return "D:\\LOG";
            }
            path = path.Trim().TrimEnd('\\', '/');
            if (path.EndsWith("\\NG图像保存", StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring(0, path.Length - "\\NG图像保存".Length);
            }
            else if (path.EndsWith("\\图像保存", StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring(0, path.Length - "\\图像保存".Length);
            }
            path = path.TrimEnd('\\', '/');
            if (string.IsNullOrWhiteSpace(path))
            {
                return "D:\\LOG";
            }
            return path;
        }


        //芯片上料模式
        public enum ChipFeedStyle  
        { 
           normal=0,
           openLid=1,
           pulgIn=2
        }

        public static bool bSimulaiton = false;                   //模拟运行（空运行）
        public static bool bManualSingleFeed = false;              //人工上料




        public static bool bOkImageSaveFlag = false;         //OK图像保存标志    
        public static bool bNgImageSaveFlag = false;         //NG图像保存标志


        public static bool b启用数据记录 = false;

        public static bool bCheckPickVac = false;               //启用取料真空检知


        public static bool b屏蔽蜂鸣器 = false;
        public static bool b屏蔽安全门 = false;


        public static bool b屏蔽上相机 = false;
        public static bool b屏蔽下相机 = false;


        public static bool bUseScaneCheck = false;               //是否启用扫码枪
        public static int PhotoContinueNGLimit = 2;              //连续拍照NG报警上限

        public static bool bUseA3ImagAlign = false;              //A3 启用视觉引导
        public static bool bUseMeasureHigh = false;              //启用测高

        public static bool bUseSencondPhoto = false;             //下相机启用二次拍照功能





        public static int n图片保存时间 = 2;
        public static int n数据保存时间 = 5;
        public static string str设备编号 = "";
        public static string strPath_保存日志路径 = "D:\\LOG";                 //LOG文件夹的路径:（1）报警日志（2）测试数据（3）产品数据（4）生产数据
        //===== 2026-12-27 修改：图像保存路径改为统一根路径（其下自动建 图像保存\OK 与 图像保存\NG\日期），默认值由 D:\LOG\NG图像保存 改为 D:\LOG；
        //  字段名与 ini 键名沿用旧名以兼容旧配置，实际含义已是根路径；旧行保留在下面注释里 =====
        public static string strPath_保存NG图像路径 = "D:\\LOG";
        //public static string strPath_保存NG图像路径 = "D:\\LOG\\NG图像保存";
        public static string strPath_保存表格数据路径 = "D:\\Message";         //MES上传数据的存储文件夹
        public static string strPath_保存图像路径 = "D:\\LOG\\图像保存";


        public static int n早班开始时间 = 8;
        public static int n晚班开始时间 = 8;

        public static bool b设备操作权限会自动登出 = true;    //常态下，会自动登出

 

        public static int i上方相机定位NG次数 = 0;
        public static int i下方相机定位NG次数 = 0;

        public static bool WritePara(string strPath)
        {
            try
            {
                string Section = "系统参数";

                IniOperate.Write(Section, "bOkImageSaveFlag", Para_System.bOkImageSaveFlag.ToString(), strPath);
                IniOperate.Write(Section, "bNgImageSaveFlag", Para_System.bNgImageSaveFlag.ToString(), strPath);

                IniOperate.Write(Section, "b屏蔽蜂鸣器", Para_System.b屏蔽蜂鸣器.ToString(), strPath);
                IniOperate.Write(Section, "b屏蔽安全门", Para_System.b屏蔽安全门.ToString(), strPath);
                IniOperate.Write(Section, "b启用数据记录", Para_System.b启用数据记录.ToString(), strPath);
                

                IniOperate.Write(Section, "n图片保存时间", Para_System.n图片保存时间.ToString(), strPath);
                IniOperate.Write(Section, "n数据保存时间", Para_System.n数据保存时间.ToString(), strPath);
                IniOperate.Write(Section, "str设备编号", Para_System.str设备编号.ToString(), strPath);
                IniOperate.Write(Section, "保存日志数据路径", Para_System.strPath_保存日志路径.ToString(), strPath);
                IniOperate.Write(Section, "保存表格数据路径", Para_System.strPath_保存表格数据路径.ToString(), strPath);
                IniOperate.Write(Section, "保存NG图像路径", Para_System.strPath_保存NG图像路径.ToString(), strPath);


                IniOperate.Write(Section, "n早班开始时间", Para_System.n早班开始时间.ToString(), strPath);
                IniOperate.Write(Section, "n晚班开始时间", Para_System.n晚班开始时间.ToString(), strPath);

                IniOperate.Write(Section, "PhotoContinueNGLimit", Para_System.PhotoContinueNGLimit.ToString(), strPath);
                IniOperate.Write(Section, "bCheckPickVac", Para_System.bCheckPickVac.ToString(), strPath);

                IniOperate.Write(Section, "bUseScaneCheck", Para_System.bUseScaneCheck.ToString(), strPath);
                IniOperate.Write(Section, "bUseA3ImagAlign", Para_System.bUseA3ImagAlign.ToString(), strPath);
                IniOperate.Write(Section, "bUseMeasureHigh", Para_System.bUseMeasureHigh.ToString(), strPath);

                IniOperate.Write(Section, "bUseSencondPhoto", Para_System.bUseSencondPhoto.ToString(), strPath);


                

                IniOperate.Write(Section, "i上方相机定位NG次数", Para_System.i上方相机定位NG次数.ToString(), strPath);
                IniOperate.Write(Section, "i下方相机定位NG次数", Para_System.i下方相机定位NG次数.ToString(), strPath);
                
                IniOperate.Write(Section, "b屏蔽上相机", Para_System.b屏蔽上相机.ToString(), strPath);
                IniOperate.Write(Section, "b屏蔽下相机", Para_System.b屏蔽下相机.ToString(), strPath);
                
            }
            catch
            {
                return false;
            }
            return true;
        }

        public static bool ReadPara(string strPath)
        {
            try
            {
                string Section = "系统参数";
                bOkImageSaveFlag = IniOperate.Read_bool(Section, "bOkImageSaveFlag", strPath);
                bNgImageSaveFlag = IniOperate.Read_bool(Section, "bNgImageSaveFlag", strPath);


                b屏蔽蜂鸣器 = IniOperate.Read_bool(Section, "b屏蔽蜂鸣器", strPath);
                b屏蔽安全门 = IniOperate.Read_bool(Section, "b屏蔽安全门", strPath);
                b启用数据记录 = IniOperate.Read_bool(Section, "b启用数据记录", strPath);

                str设备编号 = IniOperate.Read_string(Section, "str设备编号", strPath);
                n数据保存时间 = IniOperate.Read_int(Section, "n数据保存时间", strPath);
                n图片保存时间 = IniOperate.Read_int(Section, "n图片保存时间", strPath);
                strPath_保存日志路径 = IniOperate.Read_string(Section, "保存日志数据路径", strPath);
                strPath_保存表格数据路径 = IniOperate.Read_string(Section, "保存表格数据路径",strPath);
                strPath_保存NG图像路径 = IniOperate.Read_string(Section, "保存NG图像路径", strPath);
                //===== 2026-12-27 修改：读取后规范化为根路径（旧 ini 里存的是 ...\NG图像保存，这里自动退回上一级）=====
                strPath_保存NG图像路径 = NormalizeImageSaveRootPath(strPath_保存NG图像路径);


                n早班开始时间 = IniOperate.Read_int(Section, "n早班开始时间", strPath);
                n晚班开始时间 = IniOperate.Read_int(Section, "n晚班开始时间", strPath);

                PhotoContinueNGLimit = IniOperate.Read_int(Section, "PhotoContinueNGLimit", strPath);

                bUseScaneCheck = IniOperate.Read_bool(Section, "bUseScaneCheck", strPath);
                bUseA3ImagAlign = IniOperate.Read_bool(Section, "bUseA3ImagAlign", strPath);
                bUseMeasureHigh = IniOperate.Read_bool(Section, "bUseMeasureHigh", strPath);
                bUseSencondPhoto = IniOperate.Read_bool(Section, "bUseSencondPhoto", strPath);

                i上方相机定位NG次数 = IniOperate.Read_int(Section, "i上方相机定位NG次数", strPath);
                i下方相机定位NG次数 = IniOperate.Read_int(Section, "i下方相机定位NG次数", strPath);

                b屏蔽上相机 = IniOperate.Read_bool(Section, "b屏蔽上相机", strPath);
                b屏蔽下相机 = IniOperate.Read_bool(Section, "b屏蔽下相机", strPath);

                Logger.GetInstance().UpdateBaseDirectory(Para_System.strPath_保存日志路径);

                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
           
        }
    }
}
