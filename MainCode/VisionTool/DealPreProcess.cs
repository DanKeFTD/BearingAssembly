using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using Tool;
//////////////////////////////////////////////////
/// 该类为图像预处理类：包含了算法参数、算法方法//
/// Author：swj   Date：2005/01/16              //
//////////////////////////////////////////////////
namespace VisionTool
{
   public class DealPreProcess: ToolParaBase
    {

        
        [Description("启用预处理")]
        public bool UsePreEnable { get; set; } = false;


        [Description("灰度线性变换-Mult")]
        public double ImageMult { get; set; } = 10;

        [Description("灰度线性变换-Add")]
        public double ImageAdd { get; set; } = 0;


        [Description("灰度线性变换-ImageMask")]
        public int ImageMask { get; set; } = 10;

        [Description("灰度线性变换-Factor")]
        public double ImageFactor { get; set; } = 0;


        [Description("算法名字")]
        public String AlgoName { get; set; } = "";


        //角度模式 
        public int nAngleMode = 1;        //1、无角度   2、模板角度   3、矩形长边角   4、Mark点确定角度
        //计算角度的方式
        public int nAngleMarkType = 1;   //1: 模板匹配  2、形态学
        //角度基准
        public int nAlgoAngleType = 1;        //计算角度的基准方式(1:X正方向  2：Y正方向 3：X负方向 4：Y负方向)

        public DealPreProcess(string strName)
        {
            AlgoName = strName;
            ToolName = $"预处理工具[{AlgoName}]_";
        }

        public DealPreProcess()
        {
            
        }




        public HImage PreAlgoImage(ref HImage SourceImg)
        {
            try
            {
                HImage ScaleResult = null;
                HImage EmphasizeResult = null;
                ScaleResult = ScaleImage(ref SourceImg);
                EmphasizeResult = EmphasizeImage(ref ScaleResult);

                return EmphasizeResult;
            }
            catch (Exception ex)
            {
                return SourceImg;
            }
        }



        /// <summary>
        /// 线性拉伸变换
        /// </summary>
        /// <param name="SourceImg">原图</param>
        /// <returns></returns>
        public HImage ScaleImage(ref HImage SourceImg)
        {
            try
            {
                if (UsePreEnable)
                {
                    if (ImageMult == 0) ImageMult = 10;
                     HImage ResImage = SourceImg.ScaleImage(ImageMult / 10.0, ImageAdd);
                    return ResImage;
                }
                return SourceImg;
            }
            catch (Exception ex)
            {

                return SourceImg;
            }   
        }
        /// <summary>
        /// 增强对比度
        /// </summary>
        /// <param name="SourceImg"></param>
        /// <returns></returns>
        public HImage EmphasizeImage(ref HImage SourceImg)
        {
            try
            {
                if (UsePreEnable)
                {
                    if (ImageMask <=0) ImageMask = 1;
                    HImage ResImage = SourceImg.Emphasize(ImageMask, ImageMask, ImageFactor / 10.0);
                    return ResImage;
                }
                return SourceImg;
            }
            catch (Exception ex)
            {

                return SourceImg;
            }
        
        }



        public void WritePara(string strFolderPath)
        {
            if (Directory.Exists(strFolderPath) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(strFolderPath);
            }
            string strFilePath = strFolderPath + "\\" + AlgoName + ".ini";
            if (File.Exists(strFilePath) == false)
            {
                File.Create(strFilePath).Dispose();
            }

            string Section = "DealPrePara";
            IniOperate.Write(Section, "ImageMult", ImageMult.ToString(), strFilePath);
            IniOperate.Write(Section, "ImageAdd", ImageAdd.ToString(), strFilePath);
            IniOperate.Write(Section, "ImageMask", ImageMask.ToString(), strFilePath);
            IniOperate.Write(Section, "ImageFactor", ImageFactor.ToString(), strFilePath);
            IniOperate.Write(Section, "UsePreEnable", UsePreEnable.ToString(), strFilePath);
            IniOperate.Write(Section, "nAlgoAngleType", nAlgoAngleType.ToString(), strFilePath);
            IniOperate.Write(Section, "nAngleMode", nAngleMode.ToString(), strFilePath);
            IniOperate.Write(Section, "nAngleMarkType", nAngleMarkType.ToString(), strFilePath);
        }
        public bool ReadPara(string StrFolderPath, ref string Result)
        {
            string strFilePath = StrFolderPath + "\\" + AlgoName + ".ini";
            string Section = "DealPrePara";
            try
            {
                ImageMult = IniOperate.Read_double(Section, "ImageMult", strFilePath);
                ImageAdd = IniOperate.Read_int(Section, "ImageAdd", strFilePath);
                ImageMask = IniOperate.Read_int(Section, "ImageMask", strFilePath);
                ImageFactor = IniOperate.Read_int(Section, "ImageFactor", strFilePath);
                UsePreEnable = IniOperate.Read_bool(Section, "UsePreStyle", strFilePath);
                //角度方式
                nAngleMarkType = IniOperate.Read_int(Section, "nAngleMarkType", strFilePath);
                nAngleMode = IniOperate.Read_int(Section, "nAngleMode", strFilePath);
                nAlgoAngleType = IniOperate.Read_int(Section, "nAlgoAngleType", strFilePath);

                return true;
            }
            catch
            {
                ToolParaReadRes = ToolName + "参数读取失败";
                Result = ToolParaReadRes;
                return false;
            }
        }



    }
}
