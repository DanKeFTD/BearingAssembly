using AttachMachine.VisionTool;
using DevComponents.DotNetBar;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;
using VisionTool;

namespace AttachMachine
{

    public interface IPickPutWork
    {
        C_NpointPara UpPoint { get; }
        C_NpointPara DownPoint { get; }
        UpAndDownRealteion UpDownRalte { get; }
        PickPutTrayPara SteadPos { get; }
        C_RotateCenter RotatePara { get; }
    }

    public class PickShellPara: IPickPutWork
    {
        public C_NpointPara UpPoint => MainData.ATrayUpNpoint;
        public C_NpointPara DownPoint => MainData.ATrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.ATrayUpDonwPara;
        public PickPutTrayPara SteadPos => MainData.TPickShellFromTray;
        public C_RotateCenter RotatePara => MainData.LShellRcenter;
    }
    public class PickG2Para : IPickPutWork
    {
        public C_NpointPara UpPoint => MainData.ATrayUpNpoint;
        public C_NpointPara DownPoint => MainData.ATrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.ATrayUpDonwPara;
        public PickPutTrayPara SteadPos => MainData.TPickG2FromTray;
        public C_RotateCenter RotatePara => MainData.LG2Rcenter;
    }

    public class PickG3Para : IPickPutWork
    {
        public C_NpointPara UpPoint => MainData.ATrayUpNpoint;
        public C_NpointPara DownPoint => MainData.ATrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.ATrayUpDonwPara;
        public PickPutTrayPara SteadPos => MainData.TPickG3FromTray;
        public C_RotateCenter RotatePara => MainData.LG3Rcenter;
    }
    public class PickCapPara : IPickPutWork
    {
        public C_NpointPara UpPoint => MainData.BTrayUpNpoint;
        public C_NpointPara DownPoint => MainData.BTrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.BTrayUpDonwPara;
        public PickPutTrayPara SteadPos => MainData.TPickCapFromTray;
        public C_RotateCenter RotatePara => MainData.RCapRcenter;
    }
    public class PutProToTrayPara : IPickPutWork
    {
        public C_NpointPara UpPoint => MainData.BTrayUpNpoint;
        public C_NpointPara DownPoint => MainData.BTrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.BTrayUpDonwPara;
        public PickPutTrayPara SteadPos => MainData.TPutProToTray;
        public C_RotateCenter RotatePara => MainData.RProRcenter;
    }
    public class PutG3ToTrayPara : IPickPutWork
    {
        public C_NpointPara UpPoint => MainData.BTrayUpNpoint;
        public C_NpointPara DownPoint => MainData.BTrayDownNpoint;
        public UpAndDownRealteion UpDownRalte => MainData.BTrayUpDonwPara;
        public PickPutTrayPara SteadPos => MainData.TPutG3ToTray;
        public C_RotateCenter RotatePara => MainData.RG3Rcenter;
    }

    public class PickPutPos
    {
        [Description("固定参数(上下视9点标定、上下视觉关、固定补偿系数)")]
        public C_NpointPara UpPoint;
        public C_NpointPara DownPoint;
        public UpAndDownRealteion UpDownRalte = null;
        public PickPutTrayPara SteadPos = null;
        public C_RotateCenter RotatePara = null;

        [Description("上视的产品图像坐标 上方拍照位置(传入数据)")]
        public double UpImageX= 0;
        public double UpImageY = 0;
        public double UpImageR = 0;

        public double UpPhotoX = 0;
        public double UpPhotoY = 0;

        [Description("只有在往治具里面放料的时候才会传入产品的下方图像数据")]
        public double DownImageX = 0;
        public double DownImageY = 0;
        public double DonwImageR = 0;

        public double DownPhotoX = 0;
        public double DownPhotoY = 0;
        public double DonwPhotoR = 0;


        [Description("计算过程中的上下视的偏差数据(计算过程数据)")]
        public double DownWorldDX = 0;
        public double DownWorldDY = 0;

        public double UpWorldDX = 0;
        public double UpWorldDY = 0;

        [Description("结果数据")]
        public double OutTaregtX;
        public double OutTaregtY;
        public double OutTargetDeg;


        [Description("通过下相机算出的和基准图像的偏差用于放料补偿")]
        public double OutPutOffsetX = 0;
        public double OutPutOffsetY = 0;
        public double OutPutOffsetR = 0;


        //吸头旋转角度
        public double TipRotateDR = 0;
        //示教偏差角度
        public double TeachDR = 0;



        public PickPutPos(IPickPutWork _para) 
        {

            SteadPos = _para.SteadPos;
            RotatePara = _para.RotatePara;
            UpDownRalte = _para.UpDownRalte;
            UpPoint = _para.UpPoint;
            DownPoint = _para.DownPoint;
            RotatePara = _para.RotatePara;
        }

        /// <summary>
        /// 从Tray盘以及取料，以及OK产品 放置调用该方法  NG品放置
        /// </summary>
        /// <param name="_SteadPos"></param>
        /// <param name="UpImagex"></param>
        /// <param name="UpImagey"></param>
        public void FindPickPos()
        {

            double _DownImageX = DownImageX;
            double _DownImageY = DownImageY;

            double _UpImageX = UpImageX;   //由于取料人工示教的原因，这里直接带的是示教图像坐标
            double _UpImageY = UpImageY;
            GetTargetpos(_UpImageX, _UpImageY, _DownImageX, _DownImageY);
        }

        /// <summary>
        /// 上下相机对位的时候
        /// </summary>
        public void FindPutPlatePos()
        {

            double _DownImageX = DownImageX;
            double _DownImageY = DownImageY;

            double _UpImageX = UpImageX;   //由于取料人工示教的原因，这里直接带的是示教图像坐标
            double _UpImageY = UpImageY;

            GetTargetpos(_UpImageX, _UpImageY, _DownImageX, _DownImageY);
        }

        public void GetTargetpos(double _UpImageX,double _UpImageY, double _DownImageX,double _DownImageY)
        {
            double UpWX, UpWY;
            double TUpWX, TUpWY;

            double DownWX, DownWY;
            double TDownWX, TDownWY;


            //1、求解新的旋转中心：拍照位置绑定旋转中心,所以图像旋转中心会随着拍照位置变换而变化(图像坐标和机械坐标系方向一致)

            double CenterdDX = DownPhotoX - RotatePara.RPhototX;
            double CenterdDY = DownPhotoY - RotatePara.RPhototY;

            double NewRotateCenterX = RotatePara.RRotateCenterX + CenterdDX / DownPoint.ReusltData.ToArray()[0];
            double NewRotateCenterY = RotatePara.RRotateCenterY + CenterdDY / DownPoint.ReusltData.ToArray()[4];

            //2、计算旋转之后下方相机产品图像坐标ok

            double outPutR2 = TipRotateDR;
            double dX = _DownImageX - NewRotateCenterX;
            double dY = _DownImageY - NewRotateCenterY;
            double NewDownImageX = dX * Math.Cos(-outPutR2 * Math.PI / 180) - dY * Math.Sin(-outPutR2 * Math.PI / 180) + NewRotateCenterX;
            double NewDownImageY = dX * Math.Sin(-outPutR2 * Math.PI / 180) + dY * Math.Cos(-outPutR2 * Math.PI / 180) + NewRotateCenterY;

            //3、计算下方相机 :产品中心和标定中心偏差(9点标定)ok
            C_HomeMat.CoodTransForm(NewDownImageX, NewDownImageY, DownPoint.ReusltData.ToArray(), 6, out DownWX, out DownWY);
            C_HomeMat.CoodTransForm(UpDownRalte.DownImageX, UpDownRalte.DownImageY, DownPoint.ReusltData.ToArray(), 6, out TDownWX, out TDownWY);

            DownWorldDX = -(DownWX - TDownWX);
            DownWorldDY = -(DownWY - TDownWY);

            //4、计算上方相机 :产品中心和标定中心偏差(9点标定)OK
            C_HomeMat.CoodTransForm(_UpImageX, _UpImageY, UpPoint.ReusltData.ToArray(), 6, out UpWX, out UpWY);
            C_HomeMat.CoodTransForm(UpDownRalte.UpImageX, UpDownRalte.UpImageY, UpPoint.ReusltData.ToArray(), 6, out TUpWX, out TUpWY);

            UpWorldDX = -(UpWX - TUpWX);
            UpWorldDY = -(UpWY - TUpWY);         

            double PhotoDx = UpPhotoX - UpDownRalte.TeachUpPhotoX;
            double PhotoDy = UpPhotoY - UpDownRalte.TeachUpPhotoY;


            //5、计算固定示教补偿：与示教角度的偏差，导致的补偿偏差???????????????????
            double outPutR = TeachDR;
            double NewStdX = SteadPos.SteaDx * Math.Cos(-outPutR * Math.PI / 180) - SteadPos.SteaDy * Math.Sin(-outPutR * Math.PI / 180);
            double NewStdY = SteadPos.SteaDx * Math.Sin(-outPutR * Math.PI / 180) + SteadPos.SteaDy * Math.Cos(-outPutR * Math.PI / 180) ;


            OutTaregtX = DownPhotoX + PhotoDx + DownWorldDX + UpWorldDX + NewStdX + SteadPos.offsetX;
            OutTaregtY = DownPhotoY + PhotoDy + DownWorldDY + UpWorldDY + NewStdY + SteadPos.offsetY;

        }


        


    }





    public class SingleTipPutOpe
    {

        [Description("固定参数(上下视9点标定、上下视觉关、固定补偿系数)")]
        //public C_NpointPara UpPoint;
        //public C_NpointPara DownPoint;
        public double UpScale = 0.01;
        public double DownScale = 0.01;
        public UpDownRelationPara UpDownRalte = null;
        public C_RotateCenter RotatePara = null;

        [Description("上视的产品图像坐标 上方拍照位置")]
        public double UpImageX = 0;
        public double UpImageY = 0;
        public double UpImageR = 0;

        public double UpPhotoX = 0;
        public double UpPhotoY = 0;

        [Description("下方图像数据 下方拍照位置")]
        public double DownImageX = 0;
        public double DownImageY = 0;
        public double DownImageR = 0;

        public double DownPhotoX = 0;
        public double DownPhotoY = 0;
        public double DonwPhotoR = 0;


        [Description("计算过程中的上下视的偏差数据(计算过程数据)")]
        public double DownWorldDX = 0;
        public double DownWorldDY = 0;

        public double UpWorldDX = 0;
        public double UpWorldDY = 0;

        [Description("结果数据")]
        public double OutTaregtX;
        public double OutTaregtY;
        public double OutTargetDeg;


        public double offsetX = 0;
        public double offsetY = 0;

        //吸头旋转角度
        public double TipRotateDR = 0;
        public string m_Name = "";


        public SingleTipPutOpe(string _Name)
        {
            m_Name = _Name;
        }

 

        /// <summary>
        /// 上下相机对位的时候
        /// </summary>
        public void FindPutPos()
        {

            double _DownImageX = DownImageX;
            double _DownImageY = DownImageY;

            double _UpImageX = UpImageX;   //由于取料人工示教的原因，这里直接带的是示教图像坐标
            double _UpImageY = UpImageY;

            GetTargetpos(_UpImageX, _UpImageY, _DownImageX, _DownImageY);
        }


        public void ImageToWorldPos(double Imagx,double Imagey,double scale, ref double WorldX, ref double WorldY)
        {

            WorldX = Imagx * scale;
            WorldY = Imagey * scale;
        }
        public void GetTargetpos(double _UpImageX, double _UpImageY, double _DownImageX, double _DownImageY)
        {
            double UpWX=0, UpWY=0;
            double TUpWX=0, TUpWY=0;

            double DownWX=0, DownWY=0;
            double TDownWX=0, TDownWY=0;


            //1、求解新的旋转中心：拍照位置绑定旋转中心,所以图像旋转中心会随着拍照位置变换而变化(图像坐标和机械坐标系方向一致)

            double CenterdDX = DownPhotoX - DownPhotoX;//RotatePara.RPhototX
            double CenterdDY = DownPhotoY - DownPhotoY;

            //double NewRotateCenterX = RotatePara.RRotateCenterX + CenterdDX / DownScale;
            //double NewRotateCenterY = RotatePara.RRotateCenterY + CenterdDY / DownScale;

            ////2、计算旋转之后下方相机产品图像坐标ok

            //TipRotateDR = 0;//DownImageR - UpImageR

            //double outPutR2 = TipRotateDR;
            //double dX = _DownImageX - NewRotateCenterX;
            //double dY = _DownImageY - NewRotateCenterY;
            //double NewDownImageX = dX * Math.Cos(-outPutR2 * Math.PI / 180) - dY * Math.Sin(-outPutR2 * Math.PI / 180) + NewRotateCenterX;
            //double NewDownImageY = dX * Math.Sin(-outPutR2 * Math.PI / 180) + dY * Math.Cos(-outPutR2 * Math.PI / 180) + NewRotateCenterY;

            double NewDownImageX = _DownImageX;
            double NewDownImageY = _DownImageY;

            //3、计算下方相机 :产品中心和标定中心偏差(9点标定)ok
            ImageToWorldPos(NewDownImageX, NewDownImageY, DownScale, ref DownWX, ref DownWY);
            ImageToWorldPos(UpDownRalte.BottomImgX, UpDownRalte.BottomImgY, DownScale, ref  TDownWX, ref TDownWY);

            DownWorldDX = -(DownWX - TDownWX);
            DownWorldDY = -(DownWY - TDownWY);

            //4、计算上方相机 :产品中心和标定中心偏差(9点标定)OK
            ImageToWorldPos(_UpImageX, _UpImageY, UpScale, ref UpWX, ref UpWY);
            ImageToWorldPos(UpDownRalte.TopImgX, UpDownRalte.TopImgY, UpScale, ref TUpWX, ref TUpWY);

            UpWorldDX = (UpWX - TUpWX);
            UpWorldDY = (UpWY - TUpWY);

            double UpPhotoDx = UpPhotoX - UpDownRalte.TopTakePhotoX;
            double UpPhotoDy = UpPhotoY - UpDownRalte.TopTakePhotoY;


            OutTaregtX = UpDownRalte.AttachPosX + UpPhotoDx + DownWorldDX + UpWorldDX + offsetX;
            OutTaregtY = UpDownRalte.AttachPosY + UpPhotoDy + DownWorldDY + UpWorldDY + offsetY;

        }

    }







}
