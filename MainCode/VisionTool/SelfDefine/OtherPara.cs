using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using System.Reflection;
using Tool;
using ChoiceTech.Halcon.Control;

namespace VisionTool
{
    public class OtherPara : ToolParaBase
    {

        public int CamWidth = 1000;  //相机宽度
        public int CamHeight = 1000;  //相机宽度

        public C_Metrology MetroLine = new C_Metrology("MetroLine", C_Metrology.MeasStyle.Line); //直线角度检测
        public ShapeModelMatch2 ShapeModel2 = new ShapeModelMatch2("ShapeModel2");               //角度模板
        public C_MetrologyCircle2 MetroCircle2 = new C_MetrologyCircle2("MetroCircle2");         //圆定位（检测位置）
        public NccModelMatch NccMark = new NccModelMatch("NccMark");                             //NCC定位

        public string m_Name;

        //相机标定距离
        public double MacDistance = 10;

        //计算定位的模式：
        public int nLocateMode = 1;        //定位模式 1：模板定位，2：圆定位 

        //角度模式 
        public int nAngleMode = 1;             //1、无角度   2、模板角度   3、矩形长边角   4、Mark点确定角度
        //计算角度的方式
        public int nAngleMarkType = 1;         //1: 模板匹配  2、形态学  3、NCC  4、直线检测
        //角度基准
        public int nAlgoAngleType = 1;        //计算角度的基准方式(1:X正方向  2：Y正方向 3：X负方向 4：Y负方向)

        public int LightChannel;     //光源通道
        public int LightIntensity;   //光源亮度


        public bool UsePreStyle = false;

        //图像预处理处理参数
        public int nImgScale = 1;   //图像处理比例系数
        public int nImgAdd = 0;     //图像处理

        public int nImgMask = 7;
        public int nImgFactor = 1;



        public double TargetImageDeg = 90;

 
        public OtherPara()
        {

        }

        public OtherPara(int lightChannel)
        {
            m_Name = "OtherPara";

            nLocateMode = 1;
            nAngleMode = 1;
            nAlgoAngleType = 1;


            LightChannel = lightChannel;
            LightIntensity = 50;
        }

        public OtherPara(string strName)
        {
            m_Name = strName;

            nLocateMode = 1;
            nAngleMode = 1;
            nAlgoAngleType = 1;

            LightChannel = 1;
            LightIntensity = 250;
        }

        public void WritePara(string strFolderPath)
        {    
            if (Directory.Exists(strFolderPath) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(strFolderPath);
            }
            string strFilePath = strFolderPath + "\\" + m_Name + ".ini";
            if (File.Exists(strFilePath) == false)
            {
                File.Create(strFilePath).Dispose();
            }

            string Section = "OtherPara";

            IniOperate.Write(Section, "MacDistance", MacDistance.ToString(), strFilePath);

            IniOperate.Write(Section, "nLocateMode", nLocateMode.ToString(), strFilePath);
            IniOperate.Write(Section, "nAlgoAngleType", nAlgoAngleType.ToString(), strFilePath);
            IniOperate.Write(Section, "nAngleMode", nAngleMode.ToString(), strFilePath);
            IniOperate.Write(Section, "nAngleMarkType", nAngleMarkType.ToString(), strFilePath);

            IniOperate.Write(Section, "LightChannel", LightChannel.ToString(), strFilePath);
            IniOperate.Write(Section, "LightIntensity", LightIntensity.ToString(), strFilePath);

            IniOperate.Write(Section, "dImgScale", nImgScale.ToString(), strFilePath);
            IniOperate.Write(Section, "dImgAdd", nImgAdd.ToString(), strFilePath);
            IniOperate.Write(Section, "nImgMask", nImgMask.ToString(), strFilePath);
            IniOperate.Write(Section, "nImgFactor", nImgFactor.ToString(), strFilePath);

            IniOperate.Write(Section, "UsePreStyle", UsePreStyle.ToString(), strFilePath);

            IniOperate.Write(Section, "TargetImageDeg", TargetImageDeg.ToString(), strFilePath);
            
        }

        public bool ReadPara(string StrFolderPath, ref string Result )
        {
            string strFilePath = StrFolderPath + "\\" + m_Name + ".ini";

            string Section = "OtherPara";
            try
            {
                MacDistance = IniOperate.Read_double(Section, "MacDistance", strFilePath);
                //定位方式
                nLocateMode = IniOperate.Read_int(Section, "nLocateMode", strFilePath);
                //角度方式
                nAngleMarkType = IniOperate.Read_int(Section, "nAngleMarkType", strFilePath);
                nAngleMode = IniOperate.Read_int(Section, "nAngleMode", strFilePath);
                nAlgoAngleType = IniOperate.Read_int(Section, "nAlgoAngleType", strFilePath);

                LightChannel = IniOperate.Read_int(Section, "LightChannel", strFilePath);
                LightIntensity = IniOperate.Read_int(Section, "LightIntensity", strFilePath);

                nImgScale = IniOperate.Read_int(Section, "dImgScale", strFilePath);
                nImgAdd = IniOperate.Read_int(Section, "dImgAdd", strFilePath);
                nImgMask = IniOperate.Read_int(Section, "nImgMask", strFilePath);
                nImgFactor = IniOperate.Read_int(Section, "nImgFactor", strFilePath);

                UsePreStyle = IniOperate.Read_bool(Section, "UsePreStyle", strFilePath);

                TargetImageDeg = IniOperate.Read_double(Section, "TargetImageDeg", strFilePath);

                

                return true;
            }
            catch
            {
                Result += ToolParaReadRes;
                return false;
            }
        }


        public bool CheckAngle(HImage hImg, HHomMat2D HomMat, ResutAlgo AlgoRes,int index)
        {

            try
            {
                if (nAngleMode == 1)//无角度
                {
                    AlgoRes.ResultDeg[index] = 0;
                    return true;
                }

                if (nAngleMode == 2)//模板角度
                {
                    HTuple ht_Rad = new HTuple(AlgoRes.Rad[index]);
                    AlgoRes.ResultDeg[index] = ht_Rad.TupleDeg().D;
                    return true;
                }

                if (nAngleMode == 4)//Mark角度
                {
                    if (nAngleMarkType == 4)  //直线检测
                    {
                        if (MetroLine.FindLineMetro(hImg, HomMat))
                        {
                            AlgoRes.ResultDeg[index] = MetroLine.out_Angle;
                            AlgoRes.ResultString[index] += "角度检测OK【直线】";
                        }
                        else 
                        {
                            AlgoRes.RowMark[index] = 0;
                            AlgoRes.ColMark[index] = 0;
                            AlgoRes.ResultDeg[index] = 0;
                            AlgoRes.ResultString[index] += ";角度检测NG【直线】";
                            AlgoRes.AlgoOK = false;
                            AlgoRes.AlgoDone = true;
                            return false;
                        }
                    }
                    if (nAngleMarkType == 3)  //NCC模版
                    {
                        HRegion bigcircle = new HRegion();
                        HRegion Smallcircle = new HRegion();
                        HRegion RollReion = new HRegion();
                        double times = 0;
                        bigcircle.GenCircle(ShapeModel2.m_SearchBigCircle[0].D, ShapeModel2.m_SearchBigCircle[1].D, ShapeModel2.m_SearchBigCircle[2].D);
                        Smallcircle.GenCircle(ShapeModel2.m_SearchSmallCircle[0].D, ShapeModel2.m_SearchSmallCircle[1].D, ShapeModel2.m_SearchSmallCircle[2].D);
                        RollReion = bigcircle.Difference(Smallcircle);
                        ShapeModel2.m_SearchROI = RollReion.AffineTransRegion(HomMat, "nearest_neighbor");
                        HImage RoiImage = hImg.ReduceDomain(ShapeModel2.m_SearchROI);
                        if (NccMark.FindNccModel2(RoiImage, ref times))
                        {
                            AlgoRes.RowMark[index] = NccMark.out_Row;
                            AlgoRes.ColMark[index] = NccMark.out_Column;
                            //计算角度
                            if (nAlgoAngleType == 1)
                            {
                                HTuple ht_Rad;
                                HOperatorSet.AngleLl(new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index]), new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index] + CamWidth / 2),
                                                          new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index]), new HTuple(AlgoRes.RowMark[index]), new HTuple(AlgoRes.ColMark[index]), out ht_Rad);
                                AlgoRes.ResultDeg[index] = ht_Rad.TupleDeg().D;
                                if (AlgoRes.ResultDeg[index] < 0) AlgoRes.ResultDeg[index] += 360;
                            }
                            else if (nAlgoAngleType == 2)
                            {
                                HTuple ht_Rad;
                                HOperatorSet.AngleLl(new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index]), new HTuple(AlgoRes.Row[index] + CamHeight/ 2), new HTuple(AlgoRes.Col[index]),
                                                     new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index]), new HTuple(AlgoRes.RowMark[index]), new HTuple(AlgoRes.ColMark[index]), out ht_Rad);
                                AlgoRes.ResultDeg[index] = ht_Rad.TupleDeg().D;
                                if (AlgoRes.ResultDeg[index] < 0) AlgoRes.ResultDeg[index] += 360;
                            }
                            AlgoRes.ResultString[index] += "角度检测OK【NCC模板】";
                            return true;
                        }
                        else
                        {
                            AlgoRes.RowMark[index] = 0;
                            AlgoRes.ColMark[index] = 0;
                            AlgoRes.ResultDeg[index] = 0;
                            AlgoRes.AlgoOK = false;
                            AlgoRes.ResultString[index]+= "产品角度检测NG【NCC模板】";
                            AlgoRes.AlgoDone = true;
                            return false;
                        }
                    }
                    else if (nAngleMarkType == 1) //形状模板
                    {
                        HRegion bigcircle = new HRegion();
                        HRegion Smallcircle = new HRegion();
                        HRegion RollReion = new HRegion();
                        bigcircle.GenCircle(ShapeModel2.m_SearchBigCircle[0].D, ShapeModel2.m_SearchBigCircle[1].D, ShapeModel2.m_SearchBigCircle[2].D);
                        Smallcircle.GenCircle(ShapeModel2.m_SearchSmallCircle[0].D, ShapeModel2.m_SearchSmallCircle[1].D, ShapeModel2.m_SearchSmallCircle[2].D);
                        RollReion = bigcircle.Difference(Smallcircle);
                        ShapeModel2.m_SearchROI = RollReion.AffineTransRegion(HomMat, "nearest_neighbor");
                        if (ShapeModel2.FindShapeModel(hImg))
                        {
                            AlgoRes.RowMark[index] = ShapeModel2.out_Row;
                            AlgoRes.ColMark[index] = ShapeModel2.out_Col;
                            //计算角度
                            if (nAlgoAngleType == 1)
                            {
                                HTuple ht_Rad;
                                HOperatorSet.AngleLl(new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index]), new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index] + CamWidth / 2),
                                                          new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index]), new HTuple(AlgoRes.RowMark[index]), new HTuple(AlgoRes.ColMark[index]), out ht_Rad);
                                AlgoRes.ResultDeg[index] = ht_Rad.TupleDeg().D;
                                if (AlgoRes.ResultDeg[index] < 0) AlgoRes.ResultDeg[index] += 360;
                            }
                            else if (nAlgoAngleType == 2)
                            {
                                HTuple ht_Rad;
                                HOperatorSet.AngleLl(new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index]), new HTuple(AlgoRes.Row[index] + CamHeight / 2), new HTuple(AlgoRes.Col[index]),
                                                     new HTuple(AlgoRes.Row[index]), new HTuple(AlgoRes.Col[index]), new HTuple(AlgoRes.RowMark[index]), new HTuple(AlgoRes.ColMark[index]), out ht_Rad);
                                AlgoRes.ResultDeg[index] = ht_Rad.TupleDeg().D;
                                if (AlgoRes.ResultDeg[index] < 0) AlgoRes.ResultDeg[index] += 360;
                            }
                            AlgoRes.ResultString[index] += ";角度检测OK【形状】";
                            return true;
                        }
                        else
                        {
                            AlgoRes.RowMark[index] = 0;
                            AlgoRes.ColMark[index] = 0;
                            AlgoRes.ResultDeg[index] = 0;
                            AlgoRes.ResultString[index] += "角度检测NG【形状】";
                            AlgoRes.AlgoOK = false;
                            AlgoRes.AlgoDone = true;
                            return false;
                        }
                    }






                }



                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
           

        }









        public void ShowUIRusult(HWindow_Final hWnd, ResutAlgo AlgoRes,ref int startY, int rowSpacing,int index,int Size)
        {
            try
            {
                int StartX = 50;
                if (nAngleMode == 1)
                {
                    hWnd.DispTxt("不使用角度", "red", startY += rowSpacing, StartX, Size);
                    return;
                }
                if (nAngleMode == 2)
                {
                    hWnd.DispTxt("模板角度:" + AlgoRes.ResultDeg[index].ToString("#0.000"), "red", startY += rowSpacing, StartX, Size);
                    return;
                }
                if (nAngleMode == 4)  //mark角度
                {
                    //显示角度
                    hWnd.DispTxt("角度:" + AlgoRes.ResultDeg[index].ToString("#0.000"), "red", startY += rowSpacing, StartX, Size);

                    if (nAngleMarkType == 4)  //直线获取角度
                    {
                        hWnd.DispObj(MetroLine.out_Line, "red", true);
                        return;
                    }
                    ShowBaseLine(hWnd, AlgoRes, index);
                    //角度直线
                    hWnd.DispArrow("green", (int)AlgoRes.Row[index], (int)AlgoRes.Col[index], (int)AlgoRes.RowMark[index], (int)AlgoRes.ColMark[index], 5);

                    if (nAngleMarkType == 2)
                    {
                        hWnd.DispObj(MetroCircle2.out_Mark, "red", true);     //显示mark区域
                    }
                    if (nAngleMarkType == 3)
                    {
                        hWnd.DispObj(NccMark.out_TransContCheck, "red", true); //显示mark区域
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        public void ShowBaseLine(HWindow_Final hWnd, ResutAlgo AlgoRes, int index)
        {
            //显示角度测量的基准线
            if (nAlgoAngleType == 1)
            {
                hWnd.DispLine("green", (int)AlgoRes.Row[index], (int)AlgoRes.Col[index], (int)AlgoRes.Row[index], (int)(AlgoRes.Col[index] + CamWidth / 2));
            }
            else if (nAlgoAngleType == 2)
            {
                hWnd.DispLine("green", (int)AlgoRes.Row[index], (int)AlgoRes.Col[index], (int)(AlgoRes.Row[index] - CamWidth / 2), (int)AlgoRes.Col[index]);
            }
            else if (nAlgoAngleType == 3)
            {
                hWnd.DispLine("green", (int)AlgoRes.Row[index], (int)AlgoRes.Col[index], (int)AlgoRes.Row[index], (int)(AlgoRes.Col[index] - CamWidth / 2));
            }
            else if (nAlgoAngleType == 4)
            {
                hWnd.DispLine("green", (int)AlgoRes.Row[index], (int)AlgoRes.Col[index], (int)(AlgoRes.Row[index] + CamWidth / 2), (int)AlgoRes.Col[index]);
            }
        }





    }
}
