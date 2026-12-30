using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;

namespace AttachMachine
{

    public class TrayPara
    {
        /// <summary>
        /// 本类参数在 INI 文件中的分区名称（与 TraySetPara 的"料盘参数"分区同在 MatName.ini 里）
        /// </summary>
        public const string IniSection = "BasePosPara";

        public int WrokingMatCount { get; set; } = 0; //当前料盘物料计数(不保存零时参数)

        public TraySetPara FeedTray = new TraySetPara();
        public List<BasePos> BasePosList = new List<BasePos>();
        public string MatName = "";

        public double[] OutPhotoX = new double[2];
        public double[] OutPhotoY = new double[2];
        public TrayPara(string[] BaseName, string _MatName)
        {
            MatName = _MatName;
            FeedTray.MatName = _MatName;      //料盘参数与容器同名，写到同一个 MatName.ini
            for (int i = 0; i < BaseName.Length; i++)
            {
                BasePos temp = new BasePos($"{BaseName[i]}");
                BasePosList.Add(temp);
            }
        }



        /// <summary>
        /// 根据穴位号查找位置
        /// </summary>
        /// <param name="PhotoCount"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public bool  FindTrayTargetPos(int PhotoCount,int index)
        {
            return FeedTray.FindTrayTargetPos(PhotoCount, BasePosList[index].PosX, BasePosList[index].PosY, BasePosList[index].TempRow, BasePosList[index].TempCol, index);
        }


        public bool CheckTrayAllDone()  //判断是否完成
        {
            try
            {
                for (int i = 1; i <= FeedTray.ColNo * FeedTray.RowNo; i++)
                {
                    if (FeedTray.Status生产盘[i] == (int)LFMapUserControl.LFStatus.Init)
                    {
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {

                return true;
            }
        }

        /// <summary>
        /// 中转放料穴位
        /// </summary>
        /// <param name="PutIndex"></param>
        /// <returns></returns>
        public bool FindTempPutNum(ref int PutIndex)
        {
            try
            {
                for (int i = 1; i <= FeedTray.ColNo * FeedTray.RowNo; i++)
                {
                    if (FeedTray.Status生产盘[i] == (int)LFMapUserControl.LFStatus.Init)
                    {
                        PutIndex = i;
                        return true;
                    }
                }
                return  true;
            }
            catch (Exception ex)
            {
                 return  false;
            }
        }
        //中转放料完成传入数据
        public bool SetTempPutDone( int PutIndex,string Code)
        {
            try
            {
                if (PutIndex > FeedTray.ColNo * FeedTray.RowNo || PutIndex <= 0)
                {
                    return false;
                }
                FeedTray.Status生产盘[PutIndex] = (int)LFMapUserControl.LFStatus.Done;
                FeedTray.G3CodeString[PutIndex] = Code;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        /// <summary>
        /// 中转下料穴位
        /// </summary>
        /// <param name="PutIndex"></param>
        /// <returns></returns>
        public bool FindTempPickNum(ref int PutIndex,string Code)
        {
            try
            {
                bool IsFindCode = false;
                for (int i = 1; i <= FeedTray.ColNo * FeedTray.RowNo; i++)
                {
                    IsFindCode = FeedTray.G3CodeString[i] == Code ? true : false;
                    if (FeedTray.Status生产盘[i] == (int)LFMapUserControl.LFStatus.Done&& IsFindCode)
                    {
                        PutIndex = i;
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    

        public int FindTempEmptyNum()
        {
            try
            {
                int EmptyNum = 0;
                for (int i = 1; i <= FeedTray.ColNo * FeedTray.RowNo; i++)
                {
                    if (FeedTray.Status生产盘[i] == (int)LFMapUserControl.LFStatus.Init)
                    {
                        EmptyNum++;
                    }
                }
                return EmptyNum;
            }
            catch (Exception ex)
            {
                return 0;
            }


        }
        //中转下料复位数据
        public bool ReSetTempPickDone(int PutIndex)
        {
            try
            {
                if (PutIndex > FeedTray.ColNo * FeedTray.RowNo || PutIndex <= 0)
                {
                    return false;
                }
                FeedTray.Status生产盘[PutIndex] = (int)LFMapUserControl.LFStatus.Init;
                FeedTray.G3CodeString[PutIndex] ="";
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }



        public void InitialTrayData()
        {
            WrokingMatCount = 0;
            FeedTray.InitlalTrayData();
        }
        /// <summary>
        /// 参数文件完整路径（例如 ...\TraySetPara\外壳Tray.ini）
        /// </summary>
        /// <param name="strPath2">参数文件夹路径（CPath.TrayParaFolderPath）</param>
        public string GetParaFilePath(string strPath2)
        {
            return strPath2 + "\\" + MatName + ".ini";
        }

        /// <summary>
        /// 保存参数：基准点列表 + 料盘行列/间距/状态盘（WrokingMatCount 为零时参数，不保存）
        /// </summary>
        /// <param name="strPath2">参数文件夹路径（CPath.TrayParaFolderPath）</param>
        public bool WritePara(string strPath2)
        {
            try
            {
                if (Directory.Exists(strPath2) == false)
                {
                    Directory.CreateDirectory(strPath2);
                }
                string strPath = GetParaFilePath(strPath2);
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }

                //======================= 1、料盘容器参数 + 基准点列表 =======================
                string strSection = IniSection;
                //MatName 由构造函数传入，基准点数量即 BasePosList.Count，无需写入文件

                for (int i = 0; i < BasePosList.Count; i++)
                {
                    string strPre = "BasePos[" + i.ToString() + "]";
                    IniOperate.Write(strSection, strPre + ".MatName", BasePosList[i].MatName, strPath);
                    IniOperate.Write(strSection, strPre + ".TempRow", BasePosList[i].TempRow.ToString(), strPath);
                    IniOperate.Write(strSection, strPre + ".TempCol", BasePosList[i].TempCol.ToString(), strPath);
                    IniOperate.Write(strSection, strPre + ".PosX", BasePosList[i].PosX.ToString(), strPath);
                    IniOperate.Write(strSection, strPre + ".PosY", BasePosList[i].PosY.ToString(), strPath);
                    IniOperate.Write(strSection, strPre + ".PosZ", BasePosList[i].PosZ.ToString(), strPath);
                }

                //======================= 2、料盘行列/间距/起始点/状态盘（TraySetPara） =======================
                if (!FeedTray.WritePara(strPath2))
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 读取参数：文件不存在时保持默认值，返回 false
        /// </summary>
        /// <param name="strPath2">参数文件夹路径（CPath.TrayParaFolderPath）</param>
        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = GetParaFilePath(strPath2);
                if (File.Exists(strPath) == false)
                {
                    return false;                                       //没有参数文件：保持构造函数默认值
                }

                string strSection = IniSection;

                //======================= 1、料盘容器参数 + 基准点列表 =======================
                //MatName 由构造函数传入，基准点数量即 BasePosList.Count（构造时按 BaseName 建立），均无需从文件读取
                for (int i = 0; i < BasePosList.Count; i++)
                {
                    string strPre = "BasePos[" + i.ToString() + "]";
                    string strName = IniOperate.Read_string(strSection, strPre + ".MatName", strPath);
                    if (strName == "") continue;                        //该条基准点未保存过，跳过

                    BasePosList[i].MatName = strName;
                    BasePosList[i].TempRow = IniOperate.Read_int(strSection, strPre + ".TempRow", strPath);
                    BasePosList[i].TempCol = IniOperate.Read_int(strSection, strPre + ".TempCol", strPath);
                    BasePosList[i].PosX = IniOperate.Read_double(strSection, strPre + ".PosX", strPath);
                    BasePosList[i].PosY = IniOperate.Read_double(strSection, strPre + ".PosY", strPath);
                    BasePosList[i].PosZ = IniOperate.Read_double(strSection, strPre + ".PosZ", strPath);
                }

                //======================= 2、料盘行列/间距/起始点/状态盘（TraySetPara） =======================
                //只有该分区确实保存过才读取，避免旧文件缺分区时把行列数等冲成 0
                if (IniOperate.Read_int(FeedTray.MstrSection, "RowNo", strPath) > 0)
                {
                    FeedTray.ReadPara(strPath2);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

     

    }

    public class BasePos
    {
        public string MatName { get; set; } = "";

        public int TempCol = 1;
        public int TempRow = 1;

        public double PosX = 0;
        public double PosY = 0;
        public double PosZ = 0;

        public BasePos(string Name)
        {
            MatName = Name;
        }
    }

    public class TraySetPara
    {
        /// <summary>
        /// 起始点位置类型  为"左上角"......
        /// </summary>
        public enum StartPointType : int
        {
            [Description("左上角")]
            LeftTop = 1,
            [Description("右上角")]
            RightTop = 2,
            [Description("左下角")]
            LeftBottom = 3,
            [Description("右下角")]
            RightBottom = 4,
        }
        /// <summary>
        /// 循环方式
        /// </summary>
        public enum CirlceType : int
        {
            [Description("左右")]
            LeftToRight = 1,
            [Description("左右循环")]
            LeftToRightCircle = 2,
            [Description("上下")]
            UpToDown = 3,
            [Description("上下循环")]
            UpToDownCircle = 4,
        }
        /// <summary>
        /// 错位方式
        /// </summary>
        public enum DislocationType : int
        {
            [Description("不错位")]
            None = 0,
            [Description("第二行相对于第一行往左边错位")]
            Left = 1,
            [Description("第二行相对于第一行往右边错位")]
            Right = 2,
            [Description("第二列相对于第一列往上面错位")]
            Up = 3,
            [Description("第二列相对于第一列往下面错位")]
            Down = 4,
        }
        [Description("料盘名称:Lens1,Lens2")]
        public string MatName { get; set; } = "";
        [Description("启用该料盘:Lens1,Lens2")]
        public bool bUseTray { get; set; } = true;
        [Description("存储节点")]
        public string MstrSection { get; set; } = "TrayPara";
        public int RowNo { get; set; } = 5;                   //料盘行数
        public int ColNo { get; set; } = 5;                   //料盘列数
        public int m_StartPointType { get; set; } = 1;        //方式起始点
        public int m_CirlceType { get; set; } = 1;            //循环方式
        public int m_DislocationType { get; set; } = 0;       //错位方式
        public double RowSpace { get; set; } = 0;             //单个Tray盘内  产品与产品之间的行间距
        public double ColSpace { get; set; } = 0;             //单个Tray盘内  产品与产品之间的列间距
        public int RefProRowCoor { get; set; } = 0;           //参考产品坐标
        public int RefProColCoor { get; set; } = 0;           //参考产品坐标

        public int[] Status设置盘 = new int[100 * 100];      //单个Tray盘内不产品状态

        public int[] Status生产盘 = new int[100 * 100];      //单个Tray盘内不产品状态

        // 与 Status生产盘 同尺寸：穴位号从 1 起，索引 0 不用，避免 16 格盘写第 16 格时越界
        public string[] G3CodeString = new string[100 * 100];


        public double FirstPhotoX { get; set; } = 10;        //单个料盘拍照位置X       
        public double FirstPhotoY { get; set; } = 10;        //单个料盘拍照位置Y  
        public double FirstPhotoZ { get; set; } = 5;         //单个料盘拍照位置Z


       


        public int UnintRowCount { get; set; } = 2;                     //单元行数

        public double UintRowDis { get; set; } = 100;                   //单元行间距


        public int UnintColCount { get; set; } = 2;                    //单元列数

        public double UnintColDis { get; set; } = 100;                 //单元列间距


        //==============================================================================

        public int OutPhotoRow { get; set; } = 0;        //需要拍照的行数
        public int OutPhotoCol { get; set; } = 0;         //需要拍照的列数

        public double OutTargetX { get; set; } = 0;      //拍照的位置X
        public double OutTargetY { get; set; } = 0;      //拍照的位置Y

        public double OutTargetZ { get; set; } = 0;      //拍照位置Z

        public double[] TargetXArry = new double[2];
        public double[] TargetYArry = new double[2];





        /// <summary>
        /// 初始化料盘
        /// </summary>
        public void InitlalTrayData()
        {
            Array.Copy(Status设置盘, Status生产盘, Status设置盘.Length);

            Array.Clear(G3CodeString, 0, G3CodeString.Length);
            //for (int i = 0; i < G3CodeString.Length; i++)
            //{
            //    G3CodeString[i] = "";
            //}
        }

        public TraySetPara()
        {
            
        }

        public TraySetPara(string Name)
        {
            MatName = Name;
        }

        public TraySetPara(string Name, string strSection)
        {
            MatName = Name;
        }

        public bool WritePara(string strPath2)
        {
            try
            {
                string strPath = strPath2 + "\\" + MatName + ".ini";
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                string strSection = MstrSection;
                IniOperate.Write(strSection, "RowNo", RowNo.ToString(), strPath);
                IniOperate.Write(strSection, "ColNo", ColNo.ToString(), strPath);
                IniOperate.Write(strSection, "StartPointType", m_StartPointType.ToString(), strPath);
                IniOperate.Write(strSection, "CirlceType", m_CirlceType.ToString(), strPath);
                IniOperate.Write(strSection, "DislocationType", m_DislocationType.ToString(), strPath);

                IniOperate.Write(strSection, "RefProRowCoor", RefProRowCoor.ToString(), strPath);
                IniOperate.Write(strSection, "RefProColCoor", RefProColCoor.ToString(), strPath);
                IniOperate.Write(strSection, "RowSpace", RowSpace.ToString(), strPath);
                IniOperate.Write(strSection, "ColSpace", ColSpace.ToString(), strPath);

                IniOperate.Write(strSection, "bUseTray", bUseTray.ToString(), strPath);

                IniOperate.Write(strSection, "FirstPhotoX", FirstPhotoX.ToString(), strPath);
                IniOperate.Write(strSection, "FirstPhotoY", FirstPhotoY.ToString(), strPath);
                IniOperate.Write(strSection, "FirstPhotoZ", FirstPhotoZ.ToString(), strPath);


                //======================================================
                //写入 设置盘的状态
                for (int RowIndex = 0; RowIndex < RowNo; RowIndex++)
                {
                    for (int ColIndex = 0; ColIndex < ColNo; ColIndex++)
                    {
                        //从第1个开始读取，没有0位置
                        int index = ColIndex + ColNo * RowIndex + 1;
                        IniOperate.Write(strSection, "Status设置盘[" + index.ToString() + "]", Status设置盘[index].ToString(), strPath);
                    }
                }

            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool ReadPara(string strPath2)
        {
            try
            {
                string strPath = strPath2 + "\\" + MatName + ".ini";
                string strSection = MstrSection;
                RowNo = IniOperate.Read_int(strSection, "RowNo", strPath);
                ColNo = IniOperate.Read_int(strSection, "ColNo", strPath);
                m_StartPointType = IniOperate.Read_int(strSection, "StartPointType", strPath);
                m_CirlceType = IniOperate.Read_int(strSection, "CirlceType", strPath);
                m_DislocationType = IniOperate.Read_int(strSection, "DislocationType", strPath);

                RowSpace = IniOperate.Read_double(strSection, "RowSpace", strPath);
                ColSpace = IniOperate.Read_double(strSection, "ColSpace", strPath);
                RefProRowCoor = IniOperate.Read_int(strSection, "RefProRowCoor", strPath);
                RefProColCoor = IniOperate.Read_int(strSection, "RefProColCoor", strPath);
                ColSpace = IniOperate.Read_double(strSection, "ColSpace", strPath);
                RefProRowCoor = IniOperate.Read_int(strSection, "RefProRowCoor", strPath);
                bUseTray = IniOperate.Read_bool(strSection, "bUseTray", strPath);

                FirstPhotoX = IniOperate.Read_double(strSection, "FirstPhotoX", strPath);
                FirstPhotoY = IniOperate.Read_double(strSection, "FirstPhotoY", strPath);
                FirstPhotoZ = IniOperate.Read_double(strSection, "FirstPhotoZ", strPath);

                for (int RowIndex = 0; RowIndex < RowNo; RowIndex++)
                {
                    for (int ColIndex = 0; ColIndex < ColNo; ColIndex++)
                    {
                        int index = ColIndex + ColNo * RowIndex + 1;
                        Status设置盘[index] = IniOperate.Read_int(strSection, "Status设置盘[" + index.ToString() + "]", strPath);
                        Status生产盘[index] = IniOperate.Read_int(strSection, "Status设置盘[" + index.ToString() + "]", strPath);

                    }
                }
            }
            catch
            {
                return false;
            }
            return true;
        }


        public bool FindTrayTargetPos(int PhotoPosNum,  double BaseX,  double BaseY, int Row,int Col,int index)
        {

            try
            {
                FirstPhotoX = BaseX;
                FirstPhotoY = BaseY;
                RefProColCoor = Col;
                RefProRowCoor = Row;

                int TemPhotoNum = PhotoPosNum - 1;   //定义一个中间值，便于计算
                int NeedPhotoRow = -1;
                int NeedPhotoCol = -1;
                if (m_CirlceType == (int)CirlceType.LeftToRight)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.LeftToRightCircle)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                    if (NeedPhotoRow % 2 == 0)   //偶数行,列号需要交换
                    {
                        NeedPhotoCol = (ColNo + 1) - ((TemPhotoNum % ColNo) + 1);
                    }
                }
                else if (m_CirlceType == (int)CirlceType.UpToDown)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.UpToDownCircle)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                    if (NeedPhotoCol % 2 == 0)   //偶数列,行号需要交换
                    {
                        NeedPhotoRow = (RowNo + 1) - ((TemPhotoNum % RowNo) + 1);
                    }
                }

                //计算距离参考位置有多远
                double DisFromFirstPosX = 0, DisFromFirstPosY = 0;
                if (m_DislocationType == 0)   //不错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                }
                else if (m_DislocationType == (int)DislocationType.Left)  //左错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Right)  //右错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右需要区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Up)  //上错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Down)  //下错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                    }
                }
                //旋转后的XY偏离值
                double TrayAngle = 0;
                double TargetX = 0, TargetY = 0;
                double DisAfterRotX = 0.0, DisAfterRotY = 0.0;
                MathFunc.AlgoPosAfterRotate(TrayAngle, 0, 0, DisFromFirstPosX, DisFromFirstPosY, ref DisAfterRotX, ref DisAfterRotY);
                //计算每一个料盘的参考拍照位置 （在函数外部已经将参考位置计算出来）
                double RefTakeImgPosX = FirstPhotoX;
                double RefTakeImgPosY = FirstPhotoY;
                //计算拍照位置
                if (m_StartPointType == (int)StartPointType.LeftTop)   //第一个产品位于左上角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightTop)   //第一个产品位于右上角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.LeftBottom)   //第一个产品位于左下角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightBottom)  //第一个产品位于右下角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                TargetXArry[index] = Math.Round(TargetX, 2);
                TargetYArry[index] = Math.Round(TargetY, 2);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }


        public bool FindTrayPhotoPos(int PhotoPosNum, double FirstPosX, double FirstPosY)
        {
            try
            {
                int TemPhotoNum = PhotoPosNum - 1;   //定义一个中间值，便于计算
                int NeedPhotoRow = -1;
                int NeedPhotoCol = -1;

                double TargetX = 0;
                double TargetY = 0;

                int RowGroupIndex = 0;
                int RowRefIdx = 0;

                int ColGroupIndex = 0;
                int ColRefIdx = 0;

                if (m_CirlceType == (int)CirlceType.LeftToRight || true)  //从左到右 ====》确定需要的拍照行列
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                }

                //double DisFromFirstPosX = 0, DisFromFirstPosY = 0;
                if (m_DislocationType == 0 || true)   //不错位    //计算距离参考位置有多远====》根据行列计算
                {
                    //DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    //DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;

                    // 行第几组
                    RowGroupIndex = (NeedPhotoRow - 1) / UnintRowCount + 1;   //   1  2==> 1     3 4==> 2  
                    // 行组内序号 1/2/3
                    RowRefIdx = (NeedPhotoRow - 1) % UnintRowCount + 1;       //   1  2==>1  2   3 4==>1  2
                    // 列第几组
                    ColGroupIndex = (NeedPhotoCol - 1) / UnintColCount + 1;   //   1  2==> 1     3 4==> 2  
                    // 列组内序号 1/2/3
                    ColRefIdx = (NeedPhotoCol - 1) % UnintColCount + 1;       //   1  2==>1  2   3 4==>1  2

                    //开始位置
                    double startY = FirstPosY + (RowGroupIndex - 1) * UintRowDis;
                    double startX = FirstPosX + (ColGroupIndex - 1) * UnintColDis;

                    //偏移位置
                    double offsetX = (ColRefIdx - RefProColCoor) * ColSpace;
                    double offsetY = (RowRefIdx - RefProRowCoor) * RowSpace;

                    TargetX = startX + offsetX;
                    TargetY = startY + offsetY;
                }

                //输出拍照的行列数目
                OutPhotoRow = NeedPhotoRow;
                OutPhotoCol = NeedPhotoCol;
                ////旋转后的XY偏离值
                //double DisAfterRotX = 0.0, DisAfterRotY = 0.0;
                //MathFunc.AlgoPosAfterRotate(TrayAngle, 0, 0, DisFromFirstPosX, DisFromFirstPosY, ref DisAfterRotX, ref DisAfterRotY);
                ////计算每一个料盘的参考拍照位置 （在函数外部已经将参考位置计算出来）
                //double RefTakeImgPosX = FirstPhotoX;
                //double RefTakeImgPosY = FirstPhotoY;

                //第一个产品位于左下角
                //if (m_StartPointType == (int)StartPointType.LeftBottom||true)   
                //{
                //    ////开始位置
                //    //double startX = FirstPhotoX + (ColGroupIndex - 1) * UnintColDis;
                //    //double startY = FirstPhotoY + (RowGroupIndex - 1) * UintRowDis;
                //    ////偏移位置
                //    //double offsetX = (ColRefIdx - RefProColCoor) * ColSpace;
                //    //double offsetY = (RowRefIdx - RefProRowCoor) * RowSpace;

                //    TargetX = startX + offsetX;
                //    TargetY = startY + offsetY;

                //    //TargetX = RefTakeImgPosX + DisAfterRotX;
                //    //TargetY = RefTakeImgPosY + DisAfterRotY;
                //}

                OutTargetX = Math.Round(TargetX, 2);
                OutTargetY = Math.Round(TargetY, 2);

                return true;
            }
            catch (Exception ex)
            {

                return false;
            }





        }



     


        /// <summary>
        /// 根据计数计算拍照位置(LensSoma) （相机随着Y轴移动）
        /// </summary>
        /// <param name="PhotoPosNum"></param>
        /// <param name="TargetX"></param>
        /// <param name="TargetY"></param>
        /// <param name="TrayAngle"></param>
        /// <returns></returns>
        public bool FindBarryAttachTrayPhotoPos(int PhotoPosNum, ref double TargetX, ref double TargetY, double TrayAngle = 0)
        {

            try
            {
                int TemPhotoNum = PhotoPosNum - 1;   //定义一个中间值，便于计算
                int NeedPhotoRow = -1;
                int NeedPhotoCol = -1;
                if (m_CirlceType == (int)CirlceType.LeftToRight)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.LeftToRightCircle)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                    if (NeedPhotoRow % 2 == 0)   //偶数行,列号需要交换
                    {
                        NeedPhotoCol = (ColNo + 1) - ((TemPhotoNum % ColNo) + 1);
                    }
                }
                else if (m_CirlceType == (int)CirlceType.UpToDown)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.UpToDownCircle)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                    if (NeedPhotoCol % 2 == 0)   //偶数列,行号需要交换
                    {
                        NeedPhotoRow = (RowNo + 1) - ((TemPhotoNum % RowNo) + 1);
                    }
                }

                //计算距离参考位置有多远
                double DisFromFirstPosX = 0, DisFromFirstPosY = 0;
                if (m_DislocationType == 0)   //不错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                }
                else if (m_DislocationType == (int)DislocationType.Left)  //左错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Right)  //右错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右需要区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Up)  //上错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Down)  //下错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                    }
                }
                //输出拍照的行列数目
                OutPhotoRow = NeedPhotoRow;
                OutPhotoCol = NeedPhotoCol;
                //旋转后的XY偏离值
                double DisAfterRotX = 0.0, DisAfterRotY = 0.0;
                MathFunc.AlgoPosAfterRotate(TrayAngle, 0, 0, DisFromFirstPosX, DisFromFirstPosY, ref DisAfterRotX, ref DisAfterRotY);
                //计算每一个料盘的参考拍照位置 （在函数外部已经将参考位置计算出来）
                double RefTakeImgPosX = FirstPhotoX;
                double RefTakeImgPosY = FirstPhotoY;
                //计算拍照位置
                if (m_StartPointType == (int)StartPointType.LeftTop)   //第一个产品位于左上角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightTop)   //第一个产品位于右上角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.LeftBottom)   //第一个产品位于左下角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightBottom)  //第一个产品位于右下角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                TargetX = Math.Round(TargetX, 2);
                TargetY = Math.Round(TargetY, 2);

                //WorkPro.CurPhotoX = TargetX;
                //WorkPro.CurPhotoY = TargetY;
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }

        /// <summary>
        /// 根据计数计算Tray盘拍照位置
        /// </summary>
        /// <param name="PhotoPosNum"></param>
        /// <param name="TargetX"></param>
        /// <param name="TargetY"></param>
        /// <param name="TrayAngle"></param>
        /// <returns></returns>
        public bool FindBoxPut(int PhotoPosNum, ref double TargetX, ref double TargetY, double TrayAngle = 0)
        {

            try
            {
                int TemPhotoNum = PhotoPosNum - 1;   //定义一个中间值，便于计算
                int NeedPhotoRow = -1;
                int NeedPhotoCol = -1;
                if (m_CirlceType == (int)CirlceType.LeftToRight)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.LeftToRightCircle)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                    if (NeedPhotoRow % 2 == 0)   //偶数行,列号需要交换
                    {
                        NeedPhotoCol = (ColNo + 1) - ((TemPhotoNum % ColNo) + 1);
                    }
                }
                else if (m_CirlceType == (int)CirlceType.UpToDown)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.UpToDownCircle)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                    if (NeedPhotoCol % 2 == 0)   //偶数列,行号需要交换
                    {
                        NeedPhotoRow = (RowNo + 1) - ((TemPhotoNum % RowNo) + 1);
                    }
                }

                //计算距离参考位置有多远
                double DisFromFirstPosX = 0, DisFromFirstPosY = 0;
                if (m_DislocationType == 0)   //不错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                }
                else if (m_DislocationType == (int)DislocationType.Left)  //左错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Right)  //右错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右需要区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Up)  //上错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Down)  //下错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                    }
                }
                //旋转后的XY偏离值
                double DisAfterRotX = 0.0, DisAfterRotY = 0.0;
                MathFunc.AlgoPosAfterRotate(TrayAngle, 0, 0, DisFromFirstPosX, DisFromFirstPosY, ref DisAfterRotX, ref DisAfterRotY);
                //计算每一个料盘的参考拍照位置 （在函数外部已经将参考位置计算出来）
                double RefTakeImgPosX = FirstPhotoX;
                double RefTakeImgPosY = FirstPhotoY;
                //计算拍照位置
                if (m_StartPointType == (int)StartPointType.LeftTop)   //第一个产品位于左上角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightTop)   //第一个产品位于右上角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.LeftBottom)   //第一个产品位于左下角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightBottom)  //第一个产品位于右下角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                TargetX = Math.Round(TargetX, 2);
                TargetY = Math.Round(TargetY, 2);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }

        /// <summary>
        /// 根据计数计算Tray盘拍照位置
        /// </summary>
        /// <param name="PhotoPosNum"></param>
        /// <param name="TargetX"></param>
        /// <param name="TargetY"></param>
        /// <param name="TrayAngle"></param>
        /// <returns></returns>
        public bool FindTrayPhotoPos(int PhotoPosNum, ref double TargetX, ref double TargetY, double TrayAngle = 0)
        {

            try
            {
                int TemPhotoNum = PhotoPosNum - 1;   //定义一个中间值，便于计算
                int NeedPhotoRow = -1;
                int NeedPhotoCol = -1;
                if (m_CirlceType == (int)CirlceType.LeftToRight)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.LeftToRightCircle)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                    if (NeedPhotoRow % 2 == 0)   //偶数行,列号需要交换
                    {
                        NeedPhotoCol = (ColNo + 1) - ((TemPhotoNum % ColNo) + 1);
                    }
                }
                else if (m_CirlceType == (int)CirlceType.UpToDown)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.UpToDownCircle)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                    if (NeedPhotoCol % 2 == 0)   //偶数列,行号需要交换
                    {
                        NeedPhotoRow = (RowNo + 1) - ((TemPhotoNum % RowNo) + 1);
                    }
                }

                //计算距离参考位置有多远
                double DisFromFirstPosX = 0, DisFromFirstPosY = 0;
                if (m_DislocationType == 0)   //不错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                }
                else if (m_DislocationType == (int)DislocationType.Left)  //左错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Right)  //右错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右需要区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Up)  //上错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Down)  //下错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                    }
                }
                //旋转后的XY偏离值
                double DisAfterRotX = 0.0, DisAfterRotY = 0.0;
                MathFunc.AlgoPosAfterRotate(TrayAngle, 0, 0, DisFromFirstPosX, DisFromFirstPosY, ref DisAfterRotX, ref DisAfterRotY);
                //计算每一个料盘的参考拍照位置 （在函数外部已经将参考位置计算出来）
                double RefTakeImgPosX = FirstPhotoX;
                double RefTakeImgPosY = FirstPhotoY;
                //计算拍照位置
                if (m_StartPointType == (int)StartPointType.LeftTop)   //第一个产品位于左上角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightTop)   //第一个产品位于右上角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.LeftBottom)   //第一个产品位于左下角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightBottom)  //第一个产品位于右下角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                TargetX = Math.Round(TargetX, 2);
                TargetY = Math.Round(TargetY, 2);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }

        /// <summary>
        /// 根据计数计算拍照位置(LensSoma)眼在手上+XY移动
        /// </summary>
        /// <param name="PhotoPosNum"></param>
        /// <param name="TargetX"></param>
        /// <param name="TargetY"></param>
        /// <param name="TrayAngle"></param>
        /// <returns></returns>
        public bool FindPressTrayPhotoPos(int PhotoPosNum, ref double TargetX, ref double TargetY, double TrayAngle = 0)
        {

            try
            {
                int TemPhotoNum = PhotoPosNum - 1;   //定义一个中间值，便于计算
                int NeedPhotoRow = -1;
                int NeedPhotoCol = -1;
                if (m_CirlceType == (int)CirlceType.LeftToRight)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.LeftToRightCircle)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                    if (NeedPhotoRow % 2 == 0)   //偶数行,列号需要交换
                    {
                        NeedPhotoCol = (ColNo + 1) - ((TemPhotoNum % ColNo) + 1);
                    }
                }
                else if (m_CirlceType == (int)CirlceType.UpToDown)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.UpToDownCircle)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                    if (NeedPhotoCol % 2 == 0)   //偶数列,行号需要交换
                    {
                        NeedPhotoRow = (RowNo + 1) - ((TemPhotoNum % RowNo) + 1);
                    }
                }

                //计算距离参考位置有多远
                double DisFromFirstPosX = 0, DisFromFirstPosY = 0;
                if (m_DislocationType == 0)   //不错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                }
                else if (m_DislocationType == (int)DislocationType.Left)  //左错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Right)  //右错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右需要区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Up)  //上错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Down)  //下错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                    }
                }
                //旋转后的XY偏离值
                double DisAfterRotX = 0.0, DisAfterRotY = 0.0;
                MathFunc.AlgoPosAfterRotate(TrayAngle, 0, 0, DisFromFirstPosX, DisFromFirstPosY, ref DisAfterRotX, ref DisAfterRotY);
                //计算每一个料盘的参考拍照位置 （在函数外部已经将参考位置计算出来）
                double RefTakeImgPosX = FirstPhotoX;
                double RefTakeImgPosY = FirstPhotoY;
                //计算拍照位置
                if (m_StartPointType == (int)StartPointType.LeftTop)   //第一个产品位于左上角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightTop)   //第一个产品位于右上角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY - DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.LeftBottom)   //第一个产品位于左下角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightBottom)  //第一个产品位于右下角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                TargetX = Math.Round(TargetX, 2);
                TargetY = Math.Round(TargetY, 2);

                //WorkPro.CurPhotoX = TargetX;
                //WorkPro.CurPhotoY = TargetY;
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }

        /// <summary>
        /// 根据计数计算拍照位置(LensSoma)(眼在手外+XY移动)
        /// </summary>
        /// <param name="PhotoPosNum"></param>
        /// <param name="TargetX"></param>
        /// <param name="TargetY"></param>
        /// <param name="TrayAngle"></param>
        /// <returns></returns>
        public bool FindLensTrayPhotoPos(int PhotoPosNum, ref double TargetX, ref double TargetY, double TrayAngle = 0)
        {

            try
            {
                int TemPhotoNum = PhotoPosNum - 1;   //定义一个中间值，便于计算
                int NeedPhotoRow = -1;
                int NeedPhotoCol = -1;
                if (m_CirlceType == (int)CirlceType.LeftToRight)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.LeftToRightCircle)
                {
                    NeedPhotoRow = (int)(TemPhotoNum / ColNo) + 1;
                    NeedPhotoCol = (TemPhotoNum % ColNo) + 1;
                    if (NeedPhotoRow % 2 == 0)   //偶数行,列号需要交换
                    {
                        NeedPhotoCol = (ColNo + 1) - ((TemPhotoNum % ColNo) + 1);
                    }
                }
                else if (m_CirlceType == (int)CirlceType.UpToDown)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                }
                else if (m_CirlceType == (int)CirlceType.UpToDownCircle)
                {
                    NeedPhotoRow = (TemPhotoNum % RowNo) + 1;
                    NeedPhotoCol = (int)(TemPhotoNum / RowNo) + 1;
                    if (NeedPhotoCol % 2 == 0)   //偶数列,行号需要交换
                    {
                        NeedPhotoRow = (RowNo + 1) - ((TemPhotoNum % RowNo) + 1);
                    }
                }

                //计算距离参考位置有多远
                double DisFromFirstPosX = 0, DisFromFirstPosY = 0;
                if (m_DislocationType == 0)   //不错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                }
                else if (m_DislocationType == (int)DislocationType.Left)  //左错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Right)  //右错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoRow % 2 == 0)  //偶数行
                    {
                        //左右需要区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.LeftBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace + 0.5 * ColSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.RightTop || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace - 0.5 * ColSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Up)  //上错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                    }
                }
                else if (m_DislocationType == (int)DislocationType.Down)  //下错位
                {
                    DisFromFirstPosX = (NeedPhotoCol - RefProColCoor) * ColSpace;
                    DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace;
                    if (NeedPhotoCol % 2 == 0)  //偶数列
                    {
                        //上下区分
                        if (m_StartPointType == (int)StartPointType.LeftTop || m_StartPointType == (int)StartPointType.RightTop)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace + 0.5 * RowSpace;
                        }
                        else if (m_StartPointType == (int)StartPointType.LeftBottom || m_StartPointType == (int)StartPointType.RightBottom)
                        {
                            DisFromFirstPosY = (NeedPhotoRow - RefProRowCoor) * RowSpace - 0.5 * RowSpace;
                        }
                    }
                }
                //旋转后的XY偏离值
                double DisAfterRotX = 0.0, DisAfterRotY = 0.0;
                MathFunc.AlgoPosAfterRotate(TrayAngle, 0, 0, DisFromFirstPosX, DisFromFirstPosY, ref DisAfterRotX, ref DisAfterRotY);
                //计算每一个料盘的参考拍照位置 （在函数外部已经将参考位置计算出来）
                double RefTakeImgPosX = FirstPhotoX;
                double RefTakeImgPosY = FirstPhotoY;
                //计算拍照位置
                if (m_StartPointType == (int)StartPointType.LeftTop)   //第一个产品位于左上角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightTop)   //第一个产品位于右上角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.LeftBottom)   //第一个产品位于左下角
                {
                    TargetX = RefTakeImgPosX + DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                else if (m_StartPointType == (int)StartPointType.RightBottom)  //第一个产品位于右下角
                {
                    TargetX = RefTakeImgPosX - DisAfterRotX;
                    TargetY = RefTakeImgPosY + DisAfterRotY;
                }
                TargetX = Math.Round(TargetX, 2);
                TargetY = Math.Round(TargetY, 2);

                //WorkPro.CurPhotoX = TargetX;
                //WorkPro.CurPhotoY = TargetY;
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }


        }

        ///// <summary>
        ///// 检查料盘是否工作完成：为了确保料盘生产末尾屏蔽的料，直接判断是否完成，而不是通过个数去判别是否完成料盘
        ///// </summary>
        ///// <returns></returns>
        public bool CheckTrayWorkDone(int WrokingMatCount)
        {
            int TempMatCount = WrokingMatCount + 1;

            while (TempMatCount <= ColNo * RowNo)
            {
                if (Status生产盘[TempMatCount] != (int)LFMapUserControl.LFStatus.ManualNoMat)
                {
                    break;
                }
                TempMatCount = TempMatCount + 1;

            }
            if (TempMatCount <= ColNo * RowNo)
            {

                return false;
            }
            else
            {
                return true;

            }
        }

        /// <summary>
        /// 初始化料盘
        /// </summary>
    }




    public class SiloFeedPosArry
    {
        public TrayFeedPos A1UpTrayPos   = new TrayFeedPos("A1UpTrayPos");
        public TrayFeedPos A1DownTrayPos = new TrayFeedPos("A1DownTrayPos");

        public TrayFeedPos A2UpTrayPos   = new TrayFeedPos("A2UpTrayPos");
        public TrayFeedPos A2DownTrayPos = new TrayFeedPos("A2DownTrayPos");

        public TrayFeedPos B1UpTrayPos   = new TrayFeedPos("B1UpTrayPos");
        public TrayFeedPos B1DownTrayPos = new TrayFeedPos("B1DownTrayPos");

        public TrayFeedPos B2UpTrayPos   = new TrayFeedPos("B2UpTrayPos");
        public TrayFeedPos B2DownTrayPos = new TrayFeedPos("B2DownTrayPos");

        public List<TrayFeedPos> PosList;

        public SiloFeedPosArry()
        {
            PosList = new List<TrayFeedPos>
            {
                A1UpTrayPos, A1DownTrayPos,
                A2UpTrayPos, A2DownTrayPos,
                B1UpTrayPos, B1DownTrayPos,
                B2UpTrayPos, B2DownTrayPos,
            };
        }

        public bool WritePara(string strPath)
        {
            bool ret = true;
            foreach (var pos in PosList)
            {
                if (!pos.WritePara(strPath)) ret = false;
            }
            return ret;
        }

        public bool ReadPara(string strPath)
        {
            bool ret = true;
            foreach (var pos in PosList)
            {
                if (!pos.ReadPara(strPath)) ret = false;
            }
            return ret;
        }
    }





    /// <summary>
    /// Tray盘供料机械位置
    /// </summary>
    public class TrayFeedPos
    {

        /// <summary>
        /// INI文件分区名称
        /// </summary>
        public string Section { get; set; } = "TrayFeedPos";

        /// <summary>
        /// 接料位置Y
        /// </summary>
        public double GetMatPosY { get; set; } = 0;

        /// <summary>
        /// 等待位置Y
        /// </summary>
        public double WaitPosY { get; set; } = 0;

        /// <summary>
        /// 工作位置Y（供料位置）
        /// </summary>
        public double WorkPosY { get; set; } = 0;

        public TrayFeedPos() { }

        public TrayFeedPos(string section)
        {
            Section = section;
        }

        /// <summary>
        /// 将参数写入INI文件
        /// </summary>
        /// <param name="strPath">INI文件完整路径</param>
        /// <returns>写入成功返回true，失败返回false</returns>
        public bool WritePara(string strPath)
        {
            try
            {
                if (File.Exists(strPath) == false)
                {
                    File.Create(strPath).Dispose();
                }
                IniOperate.Write(Section, "GetMatPosY", GetMatPosY.ToString(), strPath);
                IniOperate.Write(Section, "WaitPosY", WaitPosY.ToString(), strPath);
                IniOperate.Write(Section, "WorkPosY", WorkPosY.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 从INI文件读取参数
        /// </summary>
        /// <param name="strPath">INI文件完整路径</param>
        /// <returns>读取成功返回true，失败返回false</returns>
        public bool ReadPara(string strPath)
        {
            try
            {
                GetMatPosY = IniOperate.Read_double(Section, "GetMatPosY", strPath);
                WaitPosY = IniOperate.Read_double(Section, "WaitPosY", strPath);
                WorkPosY = IniOperate.Read_double(Section, "WorkPosY", strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }
    }





}
