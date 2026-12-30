using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ViewROI;
using HalconDotNet;
using Tool;
using VisionTool;
using System.IO;
using System.Windows.Forms;




namespace AttachMachine
{







    /// <summary>
    /// 上下视对位关系 标定参数
    /// </summary>
    public class UpDownRelationPara
    {
        //(1)下方相机中：    a、计算“菲林片中心”（图像坐标,可以利用9点标定，将其转化为”某一坐标系下的机械坐标“) 
        //                   b、记下“拍照位置”（机械坐标）
        //(2)上方相机中：    a、计算“菲林片中心”(图像坐标,可以利用9点标定，将其转化为”某一坐标系下的机械坐标“) 
        //                   b、记下“拍照位置”（机械坐标）
        //(3)下帖时 ：记下X1Y1的位置（机械坐标）

        //(4)计算“吸嘴中心”对准“下视相机中心”时，吸嘴的机械位置 // （4）计算“吸嘴中心”与“下视相机中心”之间的间距

        public string m_Name;  //类型

        //参数
        public double BottomImgX = 0;                 //下方：识别菲林片中心位置的图像坐标
        public double BottomImgY = 0;

        public double BottomTakePhotoX = 0;           //下方：拍照机械坐标(X轴不在吸嘴上面，没有X轴)  
        public double BottomTakePhotoY = 0;           //下方：拍照机械坐标 

        public double BottomTakePhotoZ = 0;



        public double BottomMacDx = 0;
        public double BottomMacDy = 0;

        public double AttachPosX = 0;      //吸头停留位置（吸嘴X轴）
        public double AttachPosY = 0;      //吸头停留位置（吸嘴Y轴）
        public double AttachPosZ = 0;      

        public double AttachPosZSpeed = 0;      //

        public double TopImgX = 0;           
        public double TopImgY = 0;

        public double TopTakePhotoX = 0;           //上方：拍照机械坐标
        public double TopTakePhotoY = 0;

        public double TopTakePhotoZ = 0;
        public double TopTakePhotoX平台 = 0;       

        public double TopMacDx = 0;             //
        public double TopMacDy = 0;

        public double 吸嘴中心ImgX = 0;
        public double 吸嘴中心ImgY = 0;

        public double d预设上相机拍照位置X_平台 = 0;   //
        public double d预设上相机拍照位置X = 0;   //
        public double d预设上相机拍照位置Y = 0;   //
        public double d预设上相机拍照位置2X_平台 = 0;
        public double d预设上相机拍照位置2X = 0;   //
        public double d预设上相机拍照位置2Y = 0;   //
        public double d预设上相机图像坐标X = 0;   //
        public double d预设上相机图像坐标Y = 0;   //

        public double d曝光_上方 = 1000;
        public double d增益_上方 = 1;

        public double d曝光_下方 = 1000;
        public double d增益_下方 = 1;

        public C_MetrologyCircle MetroCircle_上方 = new C_MetrologyCircle("上方");
        public C_MetrologyCircle MetroCircle_下方 = new C_MetrologyCircle("下方");

        public ShapeModelMatch ShapeModel_上方 = new ShapeModelMatch("ShapeModelTop");
        public ShapeModelMatch ShapeModel_下方 = new ShapeModelMatch("ShapeModelBottom");

 

        public double TopImgX_生产 = 0;               //
        public double TopImgY_生产 = 0;
        public double TopMacDx_生产 = 0;             //
        public double TopMacDy_生产 = 0;


        public UpDownRelationPara(string strName)
        {
            m_Name = strName;
        }

        public bool WritePara(string strpath2)
        {
            try
            {
                string strpath = strpath2 + "\\" + m_Name + ".ini";
                if (File.Exists(strpath) == false)
                {
                    File.Create(strpath).Dispose();
                }


                IniOperate.Write(m_Name, "UpTarImgX", BottomImgX.ToString(), strpath);
                IniOperate.Write(m_Name, "UpTarImgY", BottomImgY.ToString(), strpath);
                IniOperate.Write(m_Name, "UpTarMacX", BottomTakePhotoX.ToString(), strpath);
                IniOperate.Write(m_Name, "UpTarMacY", BottomTakePhotoY.ToString(), strpath);
                IniOperate.Write(m_Name, "BottomTakePhotoZ", BottomTakePhotoZ.ToString(), strpath);
                IniOperate.Write(m_Name, "UpMacDx", BottomMacDx.ToString(), strpath);
                IniOperate.Write(m_Name, "UpMacDy", BottomMacDy.ToString(), strpath);

                IniOperate.Write(m_Name, "CalibrationAttachPosX", AttachPosX.ToString(), strpath);
                IniOperate.Write(m_Name, "CalibrationAttachPosY", AttachPosY.ToString(), strpath);
                IniOperate.Write(m_Name, "AttachPosZ", AttachPosZ.ToString(), strpath);
                IniOperate.Write(m_Name, "AttachPosZSpeed", AttachPosZSpeed.ToString(), strpath);

                IniOperate.Write(m_Name, "DownTarImgX", TopImgX.ToString(), strpath);
                IniOperate.Write(m_Name, "DownTarImgY", TopImgY.ToString(), strpath);
                IniOperate.Write(m_Name, "DownTarMacX", TopTakePhotoX.ToString(), strpath);
                IniOperate.Write(m_Name, "DownTarMacY", TopTakePhotoY.ToString(), strpath);
                IniOperate.Write(m_Name, "TopTakePhotoZ", TopTakePhotoZ.ToString(), strpath);
                IniOperate.Write(m_Name, "DownMacDx", TopMacDx.ToString(), strpath);
                IniOperate.Write(m_Name, "DownMacDy", TopMacDy.ToString(), strpath);


                IniOperate.Write(m_Name, "吸嘴中心ImgX", 吸嘴中心ImgX.ToString(), strpath);
                IniOperate.Write(m_Name, "吸嘴中心ImgY", 吸嘴中心ImgY.ToString(), strpath);

                IniOperate.Write(m_Name, "d预设上相机拍照位置X", d预设上相机拍照位置X.ToString(), strpath);
                IniOperate.Write(m_Name, "d预设上相机拍照位置Y", d预设上相机拍照位置Y.ToString(), strpath);
                IniOperate.Write(m_Name, "d预设上相机拍照位置X_平台", d预设上相机拍照位置X_平台.ToString(), strpath);
                IniOperate.Write(m_Name, "d预设上相机拍照位置2X", d预设上相机拍照位置2X.ToString(), strpath);
                IniOperate.Write(m_Name, "d预设上相机拍照位置2Y", d预设上相机拍照位置2Y.ToString(), strpath);
                IniOperate.Write(m_Name, "d预设上相机拍照位置2X_平台", d预设上相机拍照位置2X_平台.ToString(), strpath);
                IniOperate.Write(m_Name, "d预设上相机图像坐标X", d预设上相机图像坐标X.ToString(), strpath);
                IniOperate.Write(m_Name, "d预设上相机图像坐标Y", d预设上相机图像坐标Y.ToString(), strpath);


                IniOperate.Write(m_Name, "d曝光_上方", d曝光_上方.ToString(), strpath);
                IniOperate.Write(m_Name, "d增益_上方", d增益_上方.ToString(), strpath);
                IniOperate.Write(m_Name, "ht_InCirclePara1_上方", MetroCircle_上方.ht_InCirclePara[0].D.ToString(), strpath);
                IniOperate.Write(m_Name, "ht_InCirclePara2_上方", MetroCircle_上方.ht_InCirclePara[1].D.ToString(), strpath);
                IniOperate.Write(m_Name, "ht_InCirclePara3_上方", MetroCircle_上方.ht_InCirclePara[2].D.ToString(), strpath);
                IniOperate.Write(m_Name, "m_Height_上方", MetroCircle_上方.m_Height.ToString(), strpath);
                IniOperate.Write(m_Name, "m_Width_上方", MetroCircle_上方.m_Width.ToString(), strpath);
                IniOperate.Write(m_Name, "m_dThrdVal_上方", MetroCircle_上方.m_dThrdVal.ToString(), strpath);
                IniOperate.Write(m_Name, "m_MeasureNum_上方", MetroCircle_上方.m_MeasureNum.ToString(), strpath);
                IniOperate.Write(m_Name, "m_MeasureTransition_上方", MetroCircle_上方.m_MeasureTransition.ToString(), strpath);
                IniOperate.Write(m_Name, "m_MinScore_上方", MetroCircle_上方.m_MinScore.ToString(), strpath);

                IniOperate.Write(m_Name, "m_dAngleStart_上方", ShapeModel_上方.m_dAngleStart.ToString(), strpath);
                IniOperate.Write(m_Name, "m_dAngleExtent_上方", ShapeModel_上方.m_dAngleExtent.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nContrast_Low_上方", ShapeModel_上方.m_nContrast_Low.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nContrast_上方", ShapeModel_上方.m_nContrast_High.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nMinSize_上方", ShapeModel_上方.m_nMinSize.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nMetric_上方", ShapeModel_上方.m_nMetric.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nNumLevels_上方", ShapeModel_上方.m_nNumLevels.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nMinContrast_上方", ShapeModel_上方.m_nMinContrast.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nFindNum_上方", ShapeModel_上方.m_nFindNum.ToString(), strpath);
                IniOperate.Write(m_Name, "m_dMiniScore_上方", ShapeModel_上方.m_dMiniScore.ToString(), strpath);
                IniOperate.Write(m_Name, "OriginalRow_上方", ShapeModel_上方.OriginalRow.ToString("0.000"), strpath);
                IniOperate.Write(m_Name, "OriginalCol_上方", ShapeModel_上方.OriginalCol.ToString("0.000"), strpath);
                //写模板
                string strModelPath = Application.StartupPath + "\\MachineParameter" + "\\CalibratePara\\" + m_Name + "\\" + ShapeModel_上方.m_Name + ".shm";
                if(!Directory.Exists(Application.StartupPath + "\\MachineParameter" + "\\CalibratePara\\" + m_Name))
                {
                    Directory.CreateDirectory(Application.StartupPath + "\\MachineParameter" + "\\CalibratePara\\" + m_Name);
                }
                ShapeModel_上方.m_ShapeModel.WriteShapeModel(strModelPath);


                IniOperate.Write(m_Name, "d曝光_下方", d曝光_下方.ToString(), strpath);
                IniOperate.Write(m_Name, "d增益_下方", d增益_下方.ToString(), strpath);
                IniOperate.Write(m_Name, "ht_InCirclePara1_下方", MetroCircle_下方.ht_InCirclePara[0].D.ToString(), strpath);
                IniOperate.Write(m_Name, "ht_InCirclePara2_下方", MetroCircle_下方.ht_InCirclePara[1].D.ToString(), strpath);
                IniOperate.Write(m_Name, "ht_InCirclePara3_下方", MetroCircle_下方.ht_InCirclePara[2].D.ToString(), strpath);
                IniOperate.Write(m_Name, "m_Height_下方", MetroCircle_下方.m_Height.ToString(), strpath);
                IniOperate.Write(m_Name, "m_Width_下方", MetroCircle_下方.m_Width.ToString(), strpath);
                IniOperate.Write(m_Name, "m_dThrdVal_下方", MetroCircle_下方.m_dThrdVal.ToString(), strpath);
                IniOperate.Write(m_Name, "m_MeasureNum_下方", MetroCircle_上方.m_MeasureNum.ToString(), strpath);
                IniOperate.Write(m_Name, "m_MeasureTransition_下方", MetroCircle_下方.m_MeasureTransition.ToString(), strpath);
                IniOperate.Write(m_Name, "m_MinScore_下方", MetroCircle_下方.m_MinScore.ToString(), strpath);

                IniOperate.Write(m_Name, "m_dAngleStart_下方", ShapeModel_下方.m_dAngleStart.ToString(), strpath);
                IniOperate.Write(m_Name, "m_dAngleExtent_下方", ShapeModel_下方.m_dAngleExtent.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nContrast_Low_下方", ShapeModel_下方.m_nContrast_Low.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nContrast_下方", ShapeModel_下方.m_nContrast_High.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nMinSize_下方", ShapeModel_下方.m_nMinSize.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nMetric_下方", ShapeModel_下方.m_nMetric.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nNumLevels_下方", ShapeModel_下方.m_nNumLevels.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nMinContrast_下方", ShapeModel_下方.m_nMinContrast.ToString(), strpath);
                IniOperate.Write(m_Name, "m_nFindNum_下方", ShapeModel_下方.m_nFindNum.ToString(), strpath);
                IniOperate.Write(m_Name, "m_dMiniScore_下方", ShapeModel_下方.m_dMiniScore.ToString(), strpath);
                IniOperate.Write(m_Name, "OriginalRow_下方", ShapeModel_下方.OriginalRow.ToString("0.000"), strpath);
                IniOperate.Write(m_Name, "OriginalCol_下方", ShapeModel_下方.OriginalCol.ToString("0.000"), strpath);
                //写模板
                string strModelPath2 = Application.StartupPath + "\\MachineParameter" + "\\CalibratePara\\" + m_Name + "\\" + ShapeModel_下方.m_Name + ".shm";
                if (!Directory.Exists(Application.StartupPath + "\\MachineParameter" + "\\CalibratePara\\" + m_Name))
                {
                    Directory.CreateDirectory(Application.StartupPath + "\\MachineParameter" + "\\CalibratePara\\" + m_Name);
                }
                ShapeModel_下方.m_ShapeModel.WriteShapeModel(strModelPath2);

                return true;
            }
            catch (Exception err)
            {
                string str = err.StackTrace;
                return false;
            }
        }

        public bool ReadPara(string strpath2)
        {
            try
            {
                string strpath = strpath2 + "\\" + m_Name + ".ini";
                BottomImgX = IniOperate.Read_double(m_Name, "UpTarImgX", strpath);
                BottomImgY = IniOperate.Read_double(m_Name, "UpTarImgY", strpath);
                BottomTakePhotoX = IniOperate.Read_double(m_Name, "UpTarMacX", strpath);
                BottomTakePhotoY = IniOperate.Read_double(m_Name, "UpTarMacY", strpath);
                BottomTakePhotoZ = IniOperate.Read_double(m_Name, "BottomTakePhotoZ", strpath);
                BottomMacDx = IniOperate.Read_double(m_Name, "UpMacDx", strpath);
                BottomMacDy = IniOperate.Read_double(m_Name, "UpMacDy", strpath);

                AttachPosX = IniOperate.Read_double(m_Name, "CalibrationAttachPosX", strpath);
                AttachPosY = IniOperate.Read_double(m_Name, "CalibrationAttachPosY", strpath);
                AttachPosZ = IniOperate.Read_double(m_Name, "AttachPosZ", strpath);
                AttachPosZSpeed = IniOperate.Read_double(m_Name, "AttachPosZSpeed", strpath);

                TopImgX = IniOperate.Read_double(m_Name, "DownTarImgX", strpath);
                TopImgY = IniOperate.Read_double(m_Name, "DownTarImgY", strpath);
                TopTakePhotoX = IniOperate.Read_double(m_Name, "DownTarMacX", strpath);
                TopTakePhotoY = IniOperate.Read_double(m_Name, "DownTarMacY", strpath);
                TopTakePhotoZ = IniOperate.Read_double(m_Name, "TopTakePhotoZ", strpath);
                TopMacDx = IniOperate.Read_double(m_Name, "DownMacDx", strpath);
                TopMacDy = IniOperate.Read_double(m_Name, "DownMacDy", strpath);


                吸嘴中心ImgX = IniOperate.Read_double(m_Name, "吸嘴中心ImgX", strpath);
                吸嘴中心ImgY = IniOperate.Read_double(m_Name, "吸嘴中心ImgY", strpath);

                d预设上相机拍照位置X = IniOperate.Read_double(m_Name, "d预设上相机拍照位置X", strpath);
                d预设上相机拍照位置Y = IniOperate.Read_double(m_Name, "d预设上相机拍照位置Y", strpath);
                d预设上相机拍照位置X_平台 = IniOperate.Read_double(m_Name, "d预设上相机拍照位置X_平台", strpath);
                d预设上相机拍照位置2X = IniOperate.Read_double(m_Name, "d预设上相机拍照位置2X", strpath);
                d预设上相机拍照位置2Y = IniOperate.Read_double(m_Name, "d预设上相机拍照位置2Y", strpath);
                d预设上相机拍照位置2X_平台 = IniOperate.Read_double(m_Name, "d预设上相机拍照位置2X_平台", strpath);
                d预设上相机图像坐标X = IniOperate.Read_double(m_Name, "d预设上相机图像坐标X", strpath);
                d预设上相机图像坐标Y = IniOperate.Read_double(m_Name, "d预设上相机图像坐标Y", strpath);


                d曝光_上方 = IniOperate.Read_double(m_Name, "d曝光_上方", strpath);
                d增益_上方 = IniOperate.Read_double(m_Name, "d增益_上方", strpath);
                MetroCircle_上方.ht_InCirclePara[0] = new HTuple(IniOperate.Read_double(m_Name, "ht_InCirclePara1_上方", strpath));
                MetroCircle_上方.ht_InCirclePara[1] = new HTuple(IniOperate.Read_double(m_Name, "ht_InCirclePara2_上方", strpath));
                MetroCircle_上方.ht_InCirclePara[2] = new HTuple(IniOperate.Read_double(m_Name, "ht_InCirclePara3_上方", strpath));
                MetroCircle_上方.m_Height = IniOperate.Read_double(m_Name, "m_Height_上方", strpath);
                MetroCircle_上方.m_Width = IniOperate.Read_double(m_Name, "m_Width_上方", strpath);
                MetroCircle_上方.m_dThrdVal = IniOperate.Read_double(m_Name, "m_dThrdVal_上方", strpath);
                MetroCircle_上方.m_MeasureNum = IniOperate.Read_int(m_Name, "m_MeasureNum_上方", strpath);
                MetroCircle_上方.m_MeasureTransition = IniOperate.Read_string(m_Name, "m_MeasureTransition_上方", strpath);
                MetroCircle_上方.m_MinScore = IniOperate.Read_double(m_Name, "m_MinScore_上方", strpath);

  
                ShapeModel_上方.m_dAngleStart = IniOperate.Read_int(m_Name, "m_dAngleStart_上方", strpath);
                ShapeModel_上方.m_dAngleExtent = IniOperate.Read_int(m_Name, "m_dAngleExtent_上方", strpath);
                ShapeModel_上方.m_nMinSize = IniOperate.Read_int(m_Name, "m_nMinSize_上方", strpath);
                ShapeModel_上方.m_nContrast_Low = IniOperate.Read_int(m_Name, "m_nContrast_Low_上方", strpath);
                ShapeModel_上方.m_nContrast_High = IniOperate.Read_int(m_Name, "m_nContrast_上方", strpath);
                ShapeModel_上方.m_nNumLevels = IniOperate.Read_int(m_Name, "m_nNumLevels_上方", strpath);
                ShapeModel_上方.m_nMetric = IniOperate.Read_int(m_Name, "m_nMetric_上方", strpath);
                ShapeModel_上方.m_nMinContrast = IniOperate.Read_int(m_Name, "m_nMinContrast_上方", strpath);
                ShapeModel_上方.m_nFindNum = IniOperate.Read_int(m_Name, "m_nFindNum_上方", strpath);
                ShapeModel_上方.m_dMiniScore = IniOperate.Read_double(m_Name, "m_dMiniScore_上方", strpath);
                ShapeModel_上方.OriginalRow = IniOperate.Read_double(m_Name, "OriginalRow_上方", strpath);
                ShapeModel_上方.OriginalCol = IniOperate.Read_double(m_Name, "OriginalCol_上方", strpath);
                ShapeModel_上方.StandRow = ShapeModel_上方.OriginalRow;
                ShapeModel_上方.StandCol = ShapeModel_上方.OriginalCol;

               string strModelPath = Application.StartupPath + "\\MachineParameter" + "\\CalibratePara\\" + m_Name + "\\"  + ShapeModel_上方.m_Name + ".shm";
                ShapeModel_上方.m_ShapeModel.ReadShapeModel(strModelPath);


                d曝光_下方 = IniOperate.Read_double(m_Name, "d曝光_下方", strpath);
                d增益_下方 = IniOperate.Read_double(m_Name, "d增益_下方", strpath);
                MetroCircle_下方.ht_InCirclePara[0] = new HTuple(IniOperate.Read_double(m_Name, "ht_InCirclePara1_下方", strpath));
                MetroCircle_下方.ht_InCirclePara[1] = new HTuple(IniOperate.Read_double(m_Name, "ht_InCirclePara2_下方", strpath));
                MetroCircle_下方.ht_InCirclePara[2] = new HTuple(IniOperate.Read_double(m_Name, "ht_InCirclePara3_下方", strpath));
                MetroCircle_下方.m_Height = IniOperate.Read_double(m_Name, "m_Height_下方", strpath);
                MetroCircle_下方.m_Width = IniOperate.Read_double(m_Name, "m_Width_下方", strpath);
                MetroCircle_下方.m_dThrdVal = IniOperate.Read_double(m_Name, "m_dThrdVal_下方", strpath);
                MetroCircle_下方.m_MeasureNum = IniOperate.Read_int(m_Name, "m_MeasureNum_下方", strpath);
                MetroCircle_下方.m_MeasureTransition = IniOperate.Read_string(m_Name, "m_MeasureTransition_下方", strpath);
                MetroCircle_下方.m_MinScore = IniOperate.Read_double(m_Name, "m_MinScore_下方", strpath);


                ShapeModel_下方.m_dAngleStart = IniOperate.Read_int(m_Name, "m_dAngleStart_下方", strpath);
                ShapeModel_下方.m_dAngleExtent = IniOperate.Read_int(m_Name, "m_dAngleExtent_下方", strpath);
                ShapeModel_下方.m_nMinSize = IniOperate.Read_int(m_Name, "m_nMinSize_下方", strpath);
                ShapeModel_下方.m_nContrast_Low = IniOperate.Read_int(m_Name, "m_nContrast_Low_下方", strpath);
                ShapeModel_下方.m_nContrast_High = IniOperate.Read_int(m_Name, "m_nContrast_下方", strpath);
                ShapeModel_下方.m_nNumLevels = IniOperate.Read_int(m_Name, "m_nNumLevels_下方", strpath);
                ShapeModel_下方.m_nMetric = IniOperate.Read_int(m_Name, "m_nMetric_下方", strpath);
                ShapeModel_下方.m_nMinContrast = IniOperate.Read_int(m_Name, "m_nMinContrast_下方", strpath);
                ShapeModel_下方.m_nFindNum = IniOperate.Read_int(m_Name, "m_nFindNum_下方", strpath);
                ShapeModel_下方.m_dMiniScore = IniOperate.Read_double(m_Name, "m_dMiniScore_下方", strpath);
                ShapeModel_下方.OriginalRow = IniOperate.Read_double(m_Name, "OriginalRow_下方", strpath);
                ShapeModel_下方.OriginalCol = IniOperate.Read_double(m_Name, "OriginalCol_下方", strpath);
                ShapeModel_下方.StandRow = ShapeModel_下方.OriginalRow;
                ShapeModel_下方.StandCol = ShapeModel_下方.OriginalCol;
                string strModelPath2 = Application.StartupPath + "\\MachineParameter" + "\\CalibratePara\\" + m_Name + "\\" + ShapeModel_下方.m_Name + ".shm";
                ShapeModel_下方.m_ShapeModel.ReadShapeModel(strModelPath2);


                return true;
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
                return false;
            }
        }
    }


    
}
