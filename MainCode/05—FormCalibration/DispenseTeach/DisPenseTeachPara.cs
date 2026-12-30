using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//===== 2026-11-27 修改：示教数据要落盘，补 System.IO（建目录）和 Tool（IniOperate）两个引用 =====
using System.IO;
using Tool;
using HalconDotNet;
using MotionCardDll.YK;
using YKCat2;

namespace AttachMachine
{
    public enum DispenStyle
    {
        None = 0,
        OpenDispense = 1,
        ClosDispense = 2,
    }
    /// <summary>
    /// 该类输出的是相机中心和点胶针头的固定偏差
    /// </summary>
    public class DispenseCalb
    {
        //基准示教图像坐标
        public double TeachImageX { get; set; } = 0;
        public double TeachImageY { get; set; } = 0;

        //基准点胶位置
        public double TeachDispensX { get; set; } = 0;
        public double TeachDispensY { get; set; } = 0;

        public double TeachDispensZ { get; set; } = 0;

        //示教育拍照位置
        public double TeachPhotoX { get; set; } = 0;
        public double TeachPhotoY { get; set; } = 0;

        private string SecHead = "DispenseCalb";

        public DispenseCalb()
        {
        }

        public DispenseCalb(string _SecHead)
        {
            if (!string.IsNullOrWhiteSpace(_SecHead))
            {
                SecHead = _SecHead;
            }
        }

        /// <summary>
        /// 读标定值。文件/节点/键不存在时 IniOperate 一律返回 0，属性保持 0，
        /// 调用方可用 IsTaught() 判断到底示教过没有。
        /// </summary>
        public bool ReadFromFile(string strPath)
        {
            if (string.IsNullOrWhiteSpace(strPath)) return false;

            try
            {
                TeachImageX = IniOperate.Read_double(SecHead, "TeachImageX", strPath);
                TeachImageY = IniOperate.Read_double(SecHead, "TeachImageY", strPath);

                TeachDispensX = IniOperate.Read_double(SecHead, "TeachDispensX", strPath);
                TeachDispensY = IniOperate.Read_double(SecHead, "TeachDispensY", strPath);

                TeachPhotoX = IniOperate.Read_double(SecHead, "TeachPhotoX", strPath);
                TeachPhotoY = IniOperate.Read_double(SecHead, "TeachPhotoY", strPath);

                //===== 2026-12-06 新增：点胶 Z。老 ini 里没有这个键，IniOperate 读不到返回 0，
                //      正好等于"没示教过"，不会把已有参数改脏 =====
                TeachDispensZ = IniOperate.Read_double(SecHead, "TeachDispensZ", strPath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 写标定值。用 WriteEx 而不是 Write —— Write 恒返回空串，保存失败了界面也不知道。
        /// 目录不存在时先建，避免第一次保存就失败。
        /// </summary>
        public bool WriteToFile(string strPath)
        {
            if (string.IsNullOrWhiteSpace(strPath)) return false;

            try
            {
                string strFolder = Path.GetDirectoryName(strPath);
                if (!string.IsNullOrWhiteSpace(strFolder) && !Directory.Exists(strFolder))
                {
                    Directory.CreateDirectory(strFolder);
                }

                bool ok = IniOperate.WriteEx(SecHead, "TeachImageX", TeachImageX.ToString("0.0000"), strPath);
                ok &= IniOperate.WriteEx(SecHead, "TeachImageY", TeachImageY.ToString("0.0000"), strPath);

                ok &= IniOperate.WriteEx(SecHead, "TeachDispensX", TeachDispensX.ToString("0.0000"), strPath);
                ok &= IniOperate.WriteEx(SecHead, "TeachDispensY", TeachDispensY.ToString("0.0000"), strPath);

                ok &= IniOperate.WriteEx(SecHead, "TeachPhotoX", TeachPhotoX.ToString("0.0000"), strPath);
                ok &= IniOperate.WriteEx(SecHead, "TeachPhotoY", TeachPhotoY.ToString("0.0000"), strPath);

                //===== 2026-12-06 新增：点胶 Z 落盘（和上面 6 个值同一个 ini 节点）=====
                ok &= IniOperate.WriteEx(SecHead, "TeachDispensZ", TeachDispensZ.ToString("0.0000"), strPath);
                return ok;
            }
            catch
            {
                return false;
            }
        }

        //===== 2026-12-06 修改：多了点胶 Z，判断口径由「6 个值」改为「7 个值」=====
        //【日期 2026-12-06 修改前原文】/// <summary>6 个值是否都还是 0（= 这套标定根本没做过）</summary>
        /// <summary>7 个值是否都还是 0（= 这套标定根本没做过）</summary>
        public bool IsTaught()
        {
      
            return Math.Abs(TeachImageX) > 1e-6 || Math.Abs(TeachImageY) > 1e-6
                || Math.Abs(TeachDispensX) > 1e-6 || Math.Abs(TeachDispensY) > 1e-6
                || Math.Abs(TeachPhotoX) > 1e-6 || Math.Abs(TeachPhotoY) > 1e-6
                || Math.Abs(TeachDispensZ) > 1e-6;
        }

        /// <summary>相机中心与点胶针头的固定偏差（针头 - 拍照位置），视觉定位后补偿用</summary>
        public void GetOffset(out double offsetX, out double offsetY)
        {
            offsetX = TeachDispensX - TeachPhotoX;
            offsetY = TeachDispensY - TeachPhotoY;
        }

        /// <summary>深拷贝一份（界面点"取消"时用它回滚，避免把内存里的值改脏了）</summary>
        public DispenseCalb Clone()
        {
            DispenseCalb c = new DispenseCalb(SecHead);
            c.TeachImageX = TeachImageX;
            c.TeachImageY = TeachImageY;
            c.TeachDispensX = TeachDispensX;
            c.TeachDispensY = TeachDispensY;
            c.TeachPhotoX = TeachPhotoX;
            c.TeachPhotoY = TeachPhotoY;
            //===== 2026-12-06 新增：点胶 Z 一起深拷贝（取消时才能回滚）=====
            c.TeachDispensZ = TeachDispensZ;
            return c;
        }

    }

    public class DisPenseTeachPara
    {
        public int IndexNum = 6;                                  //轨迹个数
        public const int MaxLine = 20;


        public DispenseCalb TeachPar;

        public string SecHead = "DispenseTrail";
        //Mark图像坐标
        public double MarkImageX { get; set; } = 0;
        public double MarkImageY { get; set; } = 0;

        public DisPenseTeachPara(string _SecHead)
        {
            SecHead = _SecHead;
            TeachPar = new DispenseCalb(SecHead + "_Calb");
        }


        public Dictionary<int, LinePara> DispenMovePara = new Dictionary<int, LinePara>();  //示意教育参数(序号+图像坐标)

        public Dictionary<int, LinePara> NewDispenMovePara = new Dictionary<int, LinePara>();  //根据图像坐标转变为新的图像坐标


        /// <summary>
        /// 获取新的图像坐标
        /// </summary>
        /// <param name="hHomMat2D"></param>
        public void GetNewDispensPos(HHomMat2D hHomMat2D)
        {
            NewDispenMovePara.Clear();
            for (int j = 0; j < DispenMovePara.Count; j++)
            {
                int i = j + 1;
                LinePara TempPara = new LinePara();
                double startX, startY, endX, endY;

                hHomMat2D.AffineTransPixel(DispenMovePara[i].StartImgeY, DispenMovePara[i].StartImgeX, out startY, out startX);
                hHomMat2D.AffineTransPixel(DispenMovePara[i].EndImgeY, DispenMovePara[i].EndImgex, out endY, out endX);
                TempPara.StartImgeX = startX;
                TempPara.StartImgeY = startY;
                TempPara.EndImgex = endX;
                TempPara.EndImgeY = endY;

                TempPara.StartStation = DispenMovePara[i].StartStation;
                TempPara.EndStation = DispenMovePara[i].EndStation;
                //===== 2026-12-18 新增：4 个轨迹参数（速度/高度/过渡速度/过渡高度）也要带到运行期用的 NewDispenMovePara，
                //                      否则 SetDispensePos 取到的是 LinePara 默认值，示教里填的速度和 Z 全白填 =====
                TempPara.Speed = DispenMovePara[i].Speed;
                TempPara.Zpos = DispenMovePara[i].Zpos;
                TempPara.TempSpeed = DispenMovePara[i].TempSpeed;
                TempPara.TempZpos = DispenMovePara[i].TempZpos;
                TempPara.TempEndZpos = DispenMovePara[i].TempEndZpos;
                //===== 2026-12-19 新增：开胶/关胶距离也要带到运行期用的 NewDispenMovePara =====
                TempPara.DispensOpenDis = DispenMovePara[i].DispensOpenDis;
                TempPara.DispensCloseDis = DispenMovePara[i].DispensCloseDis;
                //===== 2026-12-21 新增：X/Y 补偿也要带到运行期用的 NewDispenMovePara；
                //                      否则 GetWorldPos 里读到的 XOffset/YOffset 还是 LinePara 的默认 0，
                //                      表格里填的补偿在自动运行/手动示教里都不生效 =====
                TempPara.XOffset = DispenMovePara[i].XOffset;
                TempPara.YOffset = DispenMovePara[i].YOffset;
                NewDispenMovePara.Add(i, TempPara);
            }

        }

        /// <summary>
        /// 计算点胶位置
        /// </summary>

        public void GetNewWroldPos(double ImageScale)
        {
            for (int j = 0; j < NewDispenMovePara.Count; j++)
            {
                int i = j + 1;
                LinePara LinePara = NewDispenMovePara[i];
                LinePara.GetWorldPos(TeachPar, TeachPar.TeachPhotoX, TeachPar.TeachPhotoY, ImageScale);
            }
        }

        //===== 2026-12-20 修改：新增 bSimulaiton 参数（默认 false）。空跑自动流程传 Para_System.bSimulaiton，
        //                       让点胶轨迹按 Z=0 动作且不下发开/关胶输出（不喷胶）；示教参数本身不改（旧代码保留在下面注释里）=====
        //public void SetGlobalPos(YKGroup ykGroup, YKOutput yKOutput)
        public void SetGlobalPos(YKGroup ykGroup, YKOutput yKOutput, bool bSimulaiton = false)
        {

            for (int j = 0; j < DispenMovePara.Count; j++)
            {
                int i = j + 1;
                LinePara LinePara = NewDispenMovePara[i];
                //SetDispensePos(ykGroup, yKOutput, LinePara, i);
                SetDispensePos(ykGroup, yKOutput, LinePara, i, bSimulaiton);
            }

        }

        //===== 2026-12-20 修改：新增 bSimulaiton 参数（默认 false）；空跑时 PosZ 一律按 0（最高位）下发，
        //                       只改运行期 PosZ，不改 line.Zpos / line.TempZpos（旧代码保留在下面注释里）=====
        /// <summary>
        /// 设置轨迹的起始点
        /// </summary>
        /// <param name="ykGroup"></param>
        /// <param name="line"></param>
        /// <param name="index">轨迹之间需要抬升Z轴就需要设置 过渡点，过渡速度</param>
        /// <returns></returns>
        //public bool SetStartPos(YKGroup ykGroup, LinePara line, int index = 0)
        public bool SetStartPos(YKGroup ykGroup, LinePara line, int index = 0, bool bSimulaiton = false)
        {
            try
            {
                if (ykGroup == null ) return false;

                YKGroup GroupPara = ykGroup;
                bool ok = true;
                if (index != 1) 
                {
                    GroupPara.Velocity = line.TempSpeed;
                    GroupPara.transMode = 0;
                    GroupPara.transParaX = 0.01;
                    GroupPara.transParaY = 0.01;
                    GroupPara.transParaZ = 0.01;
                    GroupPara.bufferMode = 0;
                    GroupPara.PosX = line.OutStartX;
                    GroupPara.PosY = line.OutStartY;
                    //GroupPara.PosZ = line.TempZpos;
                    GroupPara.PosZ = bSimulaiton ? 0 : line.TempZpos;   //===== 2026-12-20 修改：空跑中转高度按 0 位 =====
                    ok &= GroupPara.SetAbsMoveBase3轴();

                    GroupPara.Velocity = line.TempSpeed;
                    GroupPara.transMode = 0;
                    GroupPara.transParaX = 0.01;
                    GroupPara.transParaY = 0.01;
                    GroupPara.transParaZ = 0.01;
                    GroupPara.bufferMode = 0;
                    GroupPara.PosX = line.OutStartX;
                    GroupPara.PosY = line.OutStartY;
                    //GroupPara.PosZ = line.Zpos;
                    GroupPara.PosZ = bSimulaiton ? 0 : line.Zpos;       //===== 2026-12-20 修改：空跑点胶高度按 0 位 =====
                    ok &= GroupPara.SetAbsMoveBase3轴();
                }
                if (index == 1)
                {
                    GroupPara.Velocity = line.TempSpeed;
                    GroupPara.transMode = 0;
                    GroupPara.transParaX = 0.01;
                    GroupPara.transParaY = 0.01;
                    GroupPara.transParaZ = 0.01;
                    GroupPara.bufferMode = 0;
                    GroupPara.PosX = line.OutStartX;
                    GroupPara.PosY = line.OutStartY;
                    //GroupPara.PosZ = line.Zpos;
                    GroupPara.PosZ = bSimulaiton ? 0 : line.Zpos;       //===== 2026-12-20 修改：空跑点胶高度按 0 位 =====
                    ok &= GroupPara.SetAbsMoveBase3轴();
                }
                return ok;
            }
            catch (Exception ex)
            {

                return false;
            }
      
        }

        //===== 2026-12-20 修改：新增 bSimulaiton 参数（默认 false）；空跑时 PosZ 一律按 0（最高位）下发（旧代码保留在下面注释里）=====
        /// <summary>
        /// 设置轨迹的结束点
        /// </summary>
        /// <param name="ykGroup"></param>
        /// <param name="line"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        //public bool SetEndPos(YKGroup ykGroup, LinePara line, int index = 0)
        public bool SetEndPos(YKGroup ykGroup, LinePara line, int index = 0, bool bSimulaiton = false)
        {
            try
            {
                if (ykGroup == null) return false;

                YKGroup GroupPara = ykGroup;
                bool ok = true;
                GroupPara.Velocity = line.Speed;     //结束点
                GroupPara.transMode = 0;
                GroupPara.transParaX = 0.01;
                GroupPara.transParaY = 0.01;
                GroupPara.transParaZ = 0.01;
                GroupPara.bufferMode = 0;
                GroupPara.PosX = line.OutEndX;
                GroupPara.PosY = line.OutEndY;
                GroupPara.PosZ = bSimulaiton ? 0 : line.Zpos;           //===== 2026-12-20 修改：空跑点胶高度按 0 位 =====
                ok &= GroupPara.SetAbsMoveBase3轴();

                GroupPara.Velocity = line.TempSpeed;  //终止过渡点
                GroupPara.transMode = 0;
                GroupPara.transParaX = 0.01;
                GroupPara.transParaY = 0.01;
                GroupPara.transParaZ = 0.01;
                GroupPara.bufferMode = 0;
                GroupPara.PosX = line.OutEndX;
                GroupPara.PosY = line.OutEndY;
                GroupPara.PosZ = bSimulaiton ? 0 : line.TempEndZpos;       //===== 2026-12-20 修改：空跑中转高度按 0 位 =====
                ok &= GroupPara.SetAbsMoveBase3轴();
                return ok;
            }
            catch (Exception ex)
            {

                return false;
            }

        }







        //===== 2026-12-20 修改：新增 bSimulaiton 参数（默认 false）；空跑时 PosZ 按 0 下发、且跳过开胶/关胶的 SetOutPut 输出，
        //                       避免空跑运动中去触发点胶 IO（旧代码保留在下面注释里）=====
        //public bool SetDispensePos(YKGroup ykGroup, YKOutput yKOutput, LinePara line,int index=0)
        public bool SetDispensePos(YKGroup ykGroup, YKOutput yKOutput, LinePara line, int index = 0, bool bSimulaiton = false)
        {
            if (ykGroup == null || yKOutput == null) return false;

            YKGroup GroupPara = ykGroup;
            YKOutput OutCyl = yKOutput;

            bool ok = true;

            SetStartPos(GroupPara, line, index, bSimulaiton);  //启始点设置
            //==========================开胶点设置==================================
            if (!bSimulaiton && line.StartStation == (int)DispenStyle.OpenDispense)   //===== 2026-12-20 修改：空跑不下发开胶输出 =====
            {
                GroupPara.byte_index = OutCyl.m_byteIndex;
                GroupPara.bit_offset = OutCyl.m_bitOffset;
                GroupPara.cmp_mode = YKM_CrdCmpareMode.YKM_CRD_END_IMMEDIATELY;
                GroupPara.nOnOff = (line.StartStation == (int)DispenStyle.OpenDispense) ? (uint)1 : 0;
                ok &= GroupPara.SetOutPut();
            }
            GroupPara.Velocity = line.Speed;
            GroupPara.transMode = 0;
            GroupPara.transParaX = 0.01;
            GroupPara.transParaY = 0.01;
            GroupPara.transParaZ = 0.01;
            GroupPara.bufferMode = 0;
            GroupPara.PosX = line.OpenX;
            GroupPara.PosY = line.OpenY;
            GroupPara.PosZ = bSimulaiton ? 0 : line.Zpos;       //===== 2026-12-20 修改：空跑点胶高度按 0 位 =====
            ok &= GroupPara.SetAbsMoveBase3轴();

            //==========================关胶点设置==================================
            if (!bSimulaiton && line.EndStation != (int)DispenStyle.None)      //===== 2026-12-20 修改：空跑不下发关胶输出 =====
            {
                GroupPara.byte_index = OutCyl.m_byteIndex;
                GroupPara.bit_offset = OutCyl.m_bitOffset;
                GroupPara.cmp_mode = YKM_CrdCmpareMode.YKM_CRD_END_IMMEDIATELY;
                GroupPara.nOnOff = (line.EndStation==(int)DispenStyle.OpenDispense)?(uint)1:0;  
                ok &= GroupPara.SetOutPut();
            }

            GroupPara.Velocity = line.Speed;
            GroupPara.transMode = 0;
            GroupPara.transParaX = 0.01;
            GroupPara.transParaY = 0.01;
            GroupPara.transParaZ = 0.01;
            GroupPara.bufferMode = 0;
            GroupPara.PosX = line.CloseX;
            GroupPara.PosY = line.CloseY;
            GroupPara.PosZ = bSimulaiton ? 0 : line.Zpos;       //===== 2026-12-20 修改：空跑点胶高度按 0 位 =====
            ok &= GroupPara.SetAbsMoveBase3轴();
            SetEndPos(GroupPara, line, index, bSimulaiton);  //结束点设置


            return ok;
        }





        /// <summary>单条轨迹的节名：Line1 / Line2 …（与 DispenMovePara 的 key 一一对应）</summary>
        public static string LineSection(int no)
        {
            return "Line" + no;
        }

        //===== 2026-12-18 新增：读 double，键不存在/空串/不是数字时返回 defaultValue =====
        //  说明：IniOperate.Read_double 对缺失键返回 0，分不清「没写过」和「写的就是 0」，
        //  轨迹参数里 Speed/TempSpeed 默认是 2，用默认值兜底才不会被老 ini 读成 0。
        private static double ReadDoubleOrDefault(string section, string key, string path, double defaultValue)
        {
            string str = IniOperate.Read_string(section, key, path);
            if (string.IsNullOrWhiteSpace(str)) return defaultValue;

            double d;
            if (double.TryParse(str.Trim(), out d)) return d;
            return defaultValue;
        }

        /// <summary>
        /// 读示教数据。文件不存在 / 读不到 IndexNum 时，按类里的默认 IndexNum（6）生成空轨迹，
        /// 这样第一次打开页面就是 6 行空表，不用手工点 6 次"增加轨迹"。
        /// </summary>
        public bool ReadFromFile(string _strPath)
        {

            string strPath = Path.Combine(_strPath, $"{SecHead}.ini");
            if (string.IsNullOrWhiteSpace(strPath)) return false;

            try
            {
                int n = IniOperate.Read_int(SecHead, "IndexNum", strPath);
                MarkImageX = IniOperate.Read_double(SecHead, "MarkImageX", strPath);  //基准图像坐标
                MarkImageY = IniOperate.Read_double(SecHead, "MarkImageY", strPath);

                //===== 2026-12-03 修改：相机/针头标定值跟轨迹共用一个 ini 一起读（节点 <SecHead>_Calb） =====
                if (TeachPar != null)
                {
                    TeachPar.ReadFromFile(strPath);
                }

                if (n <= 0) n = IndexNum;           // 文件不存在或没写过：用类里的默认值

                if (n > MaxLine) n = MaxLine;
                IndexNum = n;
                DispenMovePara.Clear();

                for (int i = 1; i <= IndexNum; i++)
                {
                    LinePara lp = new LinePara();
                    string sec = LineSection(i);

                    lp.StartImgeX = IniOperate.Read_double(sec, "StartImgex", strPath);
                    lp.StartImgeY = IniOperate.Read_double(sec, "StartImgeY", strPath);
                    lp.StartStation = IniOperate.Read_int(sec, "StartStation", strPath);

                    lp.EndImgex = IniOperate.Read_double(sec, "EndImgex", strPath);
                    lp.EndImgeY = IniOperate.Read_double(sec, "EndImgeY", strPath);
                    lp.EndStation = IniOperate.Read_int(sec, "EndStation", strPath);

                    //===== 2026-12-18 新增：4 个轨迹参数。老 ini 没有这 4 个键，Read_string 返回空串，
                    //                      这时保留 LinePara 的默认值（速度2 / 高度0 / 过渡速度2 / 过渡高度0），
                    //                      不能直接用 Read_double（缺键返回 0，会把速度 2 读成 0）=====
                    lp.Speed = ReadDoubleOrDefault(sec, "Speed", strPath, lp.Speed);
                    lp.Zpos = ReadDoubleOrDefault(sec, "Zpos", strPath, lp.Zpos);
                    lp.TempSpeed = ReadDoubleOrDefault(sec, "TempSpeed", strPath, lp.TempSpeed);
                    lp.TempZpos = ReadDoubleOrDefault(sec, "TempZpos", strPath, lp.TempZpos);
                    //===== 2026-12-19 新增：开胶距离/关胶距离一起读；老 ini 没这键时保留默认 0（= 仍在起点/终点动作）=====
                    lp.DispensOpenDis = ReadDoubleOrDefault(sec, "DispensOpenDis", strPath, lp.DispensOpenDis);
                    lp.DispensCloseDis = ReadDoubleOrDefault(sec, "DispensCloseDis", strPath, lp.DispensCloseDis);
                    //===== 2026-12-21 新增：X/Y 补偿一起读；老 ini 没这键时保留默认 0 =====
                    lp.XOffset = ReadDoubleOrDefault(sec, "XOffset", strPath, lp.XOffset);
                    lp.YOffset = ReadDoubleOrDefault(sec, "YOffset", strPath, lp.YOffset);
                    lp.TempEndZpos = ReadDoubleOrDefault(sec, "TempEndZpos", strPath, lp.TempEndZpos);
                    

                    DispenMovePara.Add(i, lp);

                    //DispenMovePara[i] = lp;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 写示教数据：先写轨迹个数，再一条一条写。
        /// 用 WriteEx 而不是 Write —— Write 恒返回空串，保存失败了界面也不知道。
        /// </summary>
        public bool WriteToFile(string _strPath)
        {
            string strPath = Path.Combine(_strPath, $"{SecHead}.ini");

            if (File.Exists(strPath) == false)
            {
                File.Create(strPath).Dispose();
            }

            try
            {
                string strFolder = Path.GetDirectoryName(strPath);
                if (!string.IsNullOrWhiteSpace(strFolder) && !Directory.Exists(strFolder))
                {
                    Directory.CreateDirectory(strFolder);
                }

                //轨迹示教基准图像保存
                bool ok = IniOperate.WriteEx(SecHead, "IndexNum", IndexNum.ToString(), strPath);
                ok &= IniOperate.WriteEx(SecHead, "MarkImageX", MarkImageX.ToString(), strPath);
                ok &= IniOperate.WriteEx(SecHead, "MarkImageY", MarkImageY.ToString(), strPath);

                //示教轨迹参数保存
                for (int i = 1; i <= IndexNum; i++)
                {
                    LinePara lp;
                    if (!DispenMovePara.TryGetValue(i, out lp) || lp == null) continue;

                    string sec = LineSection(i);
                    ok &= IniOperate.WriteEx(sec, "StartImgex", lp.StartImgeX.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "StartImgeY", lp.StartImgeY.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "StartStation", lp.StartStation.ToString(), strPath);

                    ok &= IniOperate.WriteEx(sec, "EndImgex", lp.EndImgex.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "EndImgeY", lp.EndImgeY.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "EndStation", lp.EndStation.ToString(), strPath);

                    //===== 2026-12-18 新增：4 个轨迹参数一起落盘（键名 = LinePara 属性名）=====
                    ok &= IniOperate.WriteEx(sec, "Speed", lp.Speed.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "Zpos", lp.Zpos.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "TempSpeed", lp.TempSpeed.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "TempZpos", lp.TempZpos.ToString("0.0000"), strPath);
                    //===== 2026-12-19 新增：开胶距离/关胶距离一起落盘（键名 = LinePara 属性名）=====
                    ok &= IniOperate.WriteEx(sec, "DispensOpenDis", lp.DispensOpenDis.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "DispensCloseDis", lp.DispensCloseDis.ToString("0.0000"), strPath);
                    //===== 2026-12-21 新增：X/Y 补偿一起落盘（键名 = LinePara 属性名）=====
                    ok &= IniOperate.WriteEx(sec, "XOffset", lp.XOffset.ToString("0.0000"), strPath);
                    ok &= IniOperate.WriteEx(sec, "YOffset", lp.YOffset.ToString("0.0000"), strPath);

                    ok &= IniOperate.WriteEx(sec, "TempEndZpos", lp.TempEndZpos.ToString("0.0000"), strPath);
                }

                //针头示教参数保存
                if (TeachPar != null)
                {
                    ok &= TeachPar.WriteToFile(strPath);
                }

                return ok;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>按当前 IndexNum 补齐空轨迹（只补缺的，不覆盖已有数据）</summary>
        public void EnsureLines()
        {
            for (int i = 1; i <= IndexNum; i++)
            {
                if (!DispenMovePara.ContainsKey(i) || DispenMovePara[i] == null)
                {
                    DispenMovePara[i] = new LinePara();
                }
            }
        }

    }

    public class LinePara
    {

        //示教图像坐标(保存)
        public double StartImgeX { get; set; } = 0;
        public double StartImgeY { get; set; } = 0;

        public int StartStation { get; set; } = 0;   //起点动作(0，无动作 1，开胶   2，关胶)

        public double EndImgex { get; set; } = 0;
        public double EndImgeY { get; set; } = 0;

        public int EndStation { get; set; } = 0;   //结束点动作(0，无动作 1，开胶   2，关胶)

        public double Speed { get; set; } = 2;   //点胶速度
        public double Zpos { get; set; } = 0;   //点胶高度


        public double TempSpeed { get; set; } = 2;   //轨迹过渡速度
        public double TempZpos { get; set; } = 0;   //轨迹过渡高度
        public double TempEndZpos { get; set; } = 0;   //轨迹结束过渡高度


        public double DispensOpenDis { get; set; } = 0;    //开胶距离
        public double DispensCloseDis { get; set; } = 0;   //关胶距离

        public double XOffset { get; set; } = 0;    //X补偿
        public double YOffset { get; set; } = 0;    //Y补偿

        //输出结果机械坐标  X Y(不保存)
        public double OutStartX { get; set; } = 0;
        public double OutStartY { get; set; } = 0;

        public double OutEndX { get; set; } = 0;
        public double OutEndY { get; set; } = 0;

        public double OpenX { get; set; } = 0;   // 开胶点 X
        public double OpenY { get; set; } = 0;   // 开胶点 Y
        public double CloseX { get; set; } = 0;   // 关胶点 X
        public double CloseY { get; set; } = 0;   // 关胶点 Y

        /// <summary>
        /// 沿 起点→终点 算开胶点、关胶点，结果写入 OpenX/OpenY/CloseX/CloseY。
        /// 开胶距离从起点量，关胶距离从终点往回量；默认 0 时 = 起点/终点。
        /// </summary>
        public void CalcSwitchPos()
        {
            double dx = OutEndX - OutStartX;
            double dy = OutEndY - OutStartY;
            double len = Math.Sqrt(dx * dx + dy * dy);

            // 起点=终点：没有方向，四点重合在起点
            if (len < 1e-6)
            {
                OpenX = CloseX = OutStartX;
                OpenY = CloseY = OutStartY;
                return;
            }
            // t: 0=起点, 1=终点；Math.Min/Max 同时处理负数与越界
            double tOpen = Math.Min(Math.Max(DispensOpenDis / len, 0), 1);
            double tClose = 1 - Math.Min(Math.Max(DispensCloseDis / len, 0), 1);
            if (tClose < tOpen) tClose = tOpen;   // 两点交叉时夹到开胶点，不允许先关后开

            OpenX = OutStartX + dx * tOpen;
            OpenY = OutStartY + dy * tOpen;
            CloseX = OutStartX + dx * tClose;
            CloseY = OutStartY + dy * tClose;
        }


        public void GetWorldPos(DispenseCalb TeachPara,double PhotoX,double PhotoY,double ImageScale)
        {
            double DX1, DY1, DX2, DY2;
            double PhotoDX, PhotoDY;
            DX1 = (TeachPara.TeachImageX - StartImgeX) * ImageScale;
            DY1 = (TeachPara.TeachImageY - StartImgeY) * ImageScale;

            DX2 = (TeachPara.TeachImageX - EndImgex) * ImageScale;
            DY2 = (TeachPara.TeachImageY - EndImgeY) * ImageScale;

            PhotoDX = PhotoX - TeachPara.TeachPhotoX;
            PhotoDY = PhotoY - TeachPara.TeachPhotoY;

            OutStartX = TeachPara.TeachDispensX + PhotoDX-DX1+XOffset;
            OutStartY = TeachPara.TeachDispensY + PhotoDY-DY1+YOffset;

            OutEndX = TeachPara.TeachDispensX + PhotoDX - DX2 + XOffset;
            OutEndY = TeachPara.TeachDispensY + PhotoDY - DY2 + YOffset;

            CalcSwitchPos();  //计算开关胶点

        }





    }











}
