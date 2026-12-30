using AttachMachine.HardWare;
using HalconDotNet;
using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;

namespace AttachMachine
{

    public abstract class UpDownNeedConfig
    {
        public abstract YKAxis AxisX { get; }
        public abstract YKAxis AxisY { get; }
        public abstract YKAxis AxisZ { get; }
        public abstract CameraHK UpCamera { get; }
        public abstract CameraHK DownCamera { get; }
    }
    //*****表达式体属性，惰性求值，每次访问才去取当下的引用。既不依赖静态初始化顺序，也不会变成引用快照，而且天然只读（没有 setter，UI 改不了*******//
    /// <summary>A 工位：左搬运轴 + A 料盘上下相机</summary>
    public sealed class ATrayUpDownConfig : UpDownNeedConfig
    {
        public override YKAxis AxisX => MainData.LeftCarryX;
        public override YKAxis AxisY => MainData.LeftCarryY;
        public override YKAxis AxisZ => MainData.LeftCarryZ1;
        public override CameraHK UpCamera => MainData.ATrayUpCam;
        public override CameraHK DownCamera => MainData.ATrayDonwnCam;   //Donwn 为历史拼写，勿改
    }
    /// <summary>B 工位：右搬运轴 + B 料盘上下相机</summary>
    public sealed class BTrayUpDownConfig : UpDownNeedConfig
    {
        public override YKAxis AxisX => MainData.RightCarryX;
        public override YKAxis AxisY => MainData.RightCarryY;
        public override YKAxis AxisZ => MainData.RightCarryZ1;
        public override CameraHK UpCamera => MainData.BTrayUpCam;
        public override CameraHK DownCamera => MainData.BTrayDownCam;
    }

    /// <summary>
    /// 上下相机标定关系(主要针对多吸头情况)
    /// </summary>
    public class UpAndDownRealteion
    {
        public string m_strType { get; set; } = "";  //类型

        public double TeachUpPhotoX { get; set; } = 0; //示教拍照位置X
        public double TeachUpPhotoY { get; set; } = 0; //示教拍照位置Y
        public double TeachUpPhotoZ { get; set; } = 0; //示教拍照位置Z


        public double UpImageX = 0;                    //上方图像坐标X
        public double UpImageY = 0;

        public double DownImageX = 0;                  //下方图像坐标X     
        public double DownImageY = 0;


        public double ChipTipDownPhotoX { get; set; } = 0;   //芯片吸头下方拍照位置
        public double ChipTipDownPhotoY { get; set; } = 0;

        public double LensGripDownPhotoX { get; set; } = 0;  //镜头夹爪下方拍照位置
        public double LensGripDownPhotoY { get; set; } = 0;

        public double ProGripDownPhotoX { get; set; } = 0;   //成品头夹爪下方拍照位置
        public double ProGripDownPhotoY { get; set; } = 0;


        public UpAndDownRealteion(string strType)
        {
            m_strType = strType;
        }
        public bool WritePara(string strpath2)
        {
            try
            {
                string strpath = strpath2 + "\\" + m_strType + ".ini";
                if (File.Exists(strpath) == false)
                {
                    File.Create(strpath).Dispose();
                }
                IniOperate.Write(m_strType, "TeachUpPhotoX", TeachUpPhotoX.ToString(), strpath);
                IniOperate.Write(m_strType, "TeachUpPhotoY", TeachUpPhotoY.ToString(), strpath);
                IniOperate.Write(m_strType, "TeachUpPhotoZ", TeachUpPhotoZ.ToString(), strpath);
                IniOperate.Write(m_strType, "UpImageX", UpImageX.ToString(), strpath);
                IniOperate.Write(m_strType, "UpImageY", UpImageY.ToString(), strpath);
                IniOperate.Write(m_strType, "DownImageX", DownImageX.ToString(), strpath);
                IniOperate.Write(m_strType, "DownImageY", DownImageY.ToString(), strpath);

                IniOperate.Write(m_strType, "ChipTipDownPhotoX", ChipTipDownPhotoX.ToString(), strpath);
                IniOperate.Write(m_strType, "ChipTipDownPhotoY", ChipTipDownPhotoY.ToString(), strpath);

                IniOperate.Write(m_strType, "LensGripDownPhotoX", LensGripDownPhotoX.ToString(), strpath);
                IniOperate.Write(m_strType, "LensGripDownPhotoY", LensGripDownPhotoY.ToString(), strpath);

                IniOperate.Write(m_strType, "ProGripDownPhotoX", ProGripDownPhotoX.ToString(), strpath);
                IniOperate.Write(m_strType, "ProGripDownPhotoY", ProGripDownPhotoY.ToString(), strpath);

                return true;
            }
            catch (Exception err)
            {
                return false;
            }
        }

        public bool ReadPara(string strpath2)
        {
            try
            {
                string strpath = strpath2 + "\\" + m_strType + ".ini";

                TeachUpPhotoX = IniOperate.Read_double(m_strType, "TeachUpPhotoX", strpath);
                TeachUpPhotoY = IniOperate.Read_double(m_strType, "TeachUpPhotoY", strpath);
                TeachUpPhotoZ = IniOperate.Read_double(m_strType, "TeachUpPhotoZ", strpath);

                UpImageX = IniOperate.Read_double(m_strType, "UpImageX", strpath);
                UpImageY = IniOperate.Read_double(m_strType, "UpImageY", strpath);

                ChipTipDownPhotoX = IniOperate.Read_double(m_strType, "ChipTipDownPhotoX", strpath);
                ChipTipDownPhotoY = IniOperate.Read_double(m_strType, "ChipTipDownPhotoY", strpath);

                LensGripDownPhotoX = IniOperate.Read_double(m_strType, "LensGripDownPhotoX", strpath);
                LensGripDownPhotoY = IniOperate.Read_double(m_strType, "LensGripDownPhotoY", strpath);

                ProGripDownPhotoX = IniOperate.Read_double(m_strType, "ProGripDownPhotoX", strpath);
                ProGripDownPhotoY = IniOperate.Read_double(m_strType, "ProGripDownPhotoY", strpath);

                DownImageX = IniOperate.Read_double(m_strType, "DownImageX", strpath);
                DownImageY = IniOperate.Read_double(m_strType, "DownImageY", strpath);


                return true;
            }
            catch (Exception err)
            {
                return false;
            }
        }


    }

    /// <summary>
    /// 取放料示教
    /// </summary>
    public class PickPutTrayPara
    {

        public string m_strType { get; set; } = "";  //类型
        public string m_Name { get; set; } = "";     //注释名字

        public double PhotoX = 0;
        public double PhotoY = 0;
       
        public double SteaDx = 0;          //固定偏差Dx
        public double SteaDy = 0;

        public double offsetX = 0;         //补偿X,Y,R;
        public double offsetY = 0;
        public double offsetR = 0;


        public double UpBaseImageR = 0;            //上方图像基准角度
        public double DownBaseImageR = 0;          //下方图像基准角度

        public double TeachBaseR = 0;              //吸头取放料示教机械角度
        public double TeachDownBaseR = 0;          //吸头下方示教机械角度



        public PickPutTrayPara(string strType)
        {
            m_strType = strType;
        }
        public PickPutTrayPara(string strType,string Name)
        {
            m_strType = strType;
            m_Name= Name;
        }
        public bool WritePara(string strpath2)
        {
            try
            {
                string strpath = strpath2 + "\\" + "SteadyPickPut" + ".ini";
                if (File.Exists(strpath) == false)
                {
                    File.Create(strpath).Dispose();
                }
                IniOperate.Write(m_strType, "SteaDx", SteaDx.ToString(), strpath);
                IniOperate.Write(m_strType, "SteaDy", SteaDy.ToString(), strpath);

                IniOperate.Write(m_strType, "offsetX", offsetX.ToString(), strpath);
                IniOperate.Write(m_strType, "offsetY", offsetY.ToString(), strpath);
                IniOperate.Write(m_strType, "offsetR", offsetR.ToString(), strpath);

                IniOperate.Write(m_strType, "UpBaseImageR", UpBaseImageR.ToString(), strpath);
                IniOperate.Write(m_strType, "DownBaseImageR", DownBaseImageR.ToString(), strpath);
                IniOperate.Write(m_strType, "TeachBaseR", TeachBaseR.ToString(), strpath);
                IniOperate.Write(m_strType, "TeachDownBaseR", TeachDownBaseR.ToString(), strpath);

                return true;
            }
            catch (Exception err)
            {
                return false;
            }
        }

        public bool ReadPara(string strpath2)
        {
            try
            {
                string strpath = strpath2 + "\\" + "SteadyPickPut" + ".ini";

                SteaDx = IniOperate.Read_double(m_strType, "SteaDx", strpath);
                SteaDy = IniOperate.Read_double(m_strType, "SteaDy", strpath);

                offsetX = IniOperate.Read_double(m_strType, "offsetX", strpath);
                offsetY = IniOperate.Read_double(m_strType, "offsetY", strpath);
                offsetR = IniOperate.Read_double(m_strType, "offsetR", strpath);

                UpBaseImageR = IniOperate.Read_double(m_strType, "UpBaseImageR", strpath);
                DownBaseImageR = IniOperate.Read_double(m_strType, "DownBaseImageR", strpath);
                TeachBaseR = IniOperate.Read_double(m_strType, "TeachBaseR", strpath);
                TeachDownBaseR = IniOperate.Read_double(m_strType, "TeachDownBaseR", strpath);

                return true;
            }
            catch (Exception err)
            {
                return false;
            }
        }
    }






}
