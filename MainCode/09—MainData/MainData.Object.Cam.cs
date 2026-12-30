using AttachMachine.HardWare;
using ChoiceTech.Halcon.Control;
using MotionCardDll;
using MvCamCtrl.NET;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using VisionTool;

namespace AttachMachine
{
    /// <summary>
    /// 项目海康相机对象集合类
    /// </summary>
    public static partial class MainData
    {
        public static CameraHK ATrayUpCam = new CameraHK("ATrayUpCam");
        public static CameraHK ATrayDonwnCam = new CameraHK("ATrayDownCam",true,-90);
        public static CameraHK AEndCapDispenCam = new CameraHK("AEndCapDispenCam",true,-90);
        public static CameraHK ABallFeedCheckCam = new CameraHK("ABallFeedCheckCam");
        public static CameraHK ABallPutCheckCam = new CameraHK("ABallPutCheckCam");
        public static CameraHK AG2PutUpCam = new CameraHK("AG2PutUpCam");
        public static CameraHK AG2PutDownCam = new CameraHK("AG2PutDownCam", true, -90);
        public static CameraHK AG2DispenseCam = new CameraHK("AG2DispenseCam", true, -90);

        public static CameraHK BBallFeedCheckCam = new CameraHK("BBallFeedCheckCam");
        public static CameraHK BBallPutCheckCam = new CameraHK("BBallPutCheckCam");
        public static CameraHK BTopCapUpCam = new CameraHK("BTopCapUpCam");
        public static CameraHK BTopCapDownCam = new CameraHK("BTopCapDownCam", true, -90);
        public static CameraHK BDispenseCam = new CameraHK("BDispenseCam", true, -90);
        public static CameraHK BCrueInspectCam = new CameraHK("BCrueInspectCam");
        public static CameraHK BTrayUpCam = new CameraHK("BTrayUpCam");
        public static CameraHK BTrayDownCam = new CameraHK("BTrayDownCam", true, -90);

        //================每台相机持有自己独立的算法实例(算法类相同,参数互不共享)================
        //新架构: 一台相机 = 一个 CamImageDeal = 一套算法实例, 参数目录 = {产品参数目录}\{相机名}_VisionPara\{检测项目}
        //写法: 只传"相机 + 工厂方法", 相机名与算法实例由 CamImageDeal 自己按相机名(CamDBName)生成, 名字不会写错
        //注意: 目录名已从旧的 {Up|Down}VisionPara\{相机名}_检测项目N 变为 {相机名}_VisionPara\{检测名},
        //      老参数由 MigrateLegacyVisionPara 按序号继承, 或在 UI 里重新示教保存一遍
        public static CamImageDeal ATrayUpCamDeal          = new CamImageDeal(ATrayUpCam,         VisionPara.CreateATrayUpToolList);        //外壳检测/G2镜头检测/G3镜头检测
        public static CamImageDeal ATrayDonwCamDeal        = new CamImageDeal(ATrayDonwnCam,      VisionPara.CreateATrayDownToolList);      //外壳检测/G2镜头检测/G3镜头检测
       
        public static CamImageDeal BTrayUpCamDeal          = new CamImageDeal(BTrayUpCam,         VisionPara.CreateBTrayUpToolList);        //底盖检测/成品穴位检测/G3镜头检测
        public static CamImageDeal BTrayDonwCamDeal        = new CamImageDeal(BTrayDownCam,       VisionPara.CreateBTrayDownToolList);      //底盖检测/成品穴位检测/G3镜头检测
        //TODO 语义待确认: A端盖点胶暂无专用名称数组, 暂用"点胶上引导"
        public static CamImageDeal AEndCapDispenCamCamDeal = new CamImageDeal(AEndCapDispenCam,   VisionPara.CreateAGlueToolList);

        public static CamImageDeal ABallFeedCheckCamDeal   = new CamImageDeal(ABallFeedCheckCam,  VisionPara.CreateABallFeedToolList);      //珠子取料前检测/珠子取料后检测
        public static CamImageDeal ABallPutCheckCamDeal    = new CamImageDeal(ABallPutCheckCam,   VisionPara.CreateABallInspectToolList);   //装珠后检测
      
        public static CamImageDeal AG2PutUpCamDeal         = new CamImageDeal(AG2PutUpCam,        VisionPara.CreateAG2UpToolList);          //G2组装上检测
        public static CamImageDeal AG2PutDownCamDeal       = new CamImageDeal(AG2PutDownCam,      VisionPara.CreateAG2DownToolList);        //G2组装下检测
        //TODO 语义待确认: A2涂油G2上相机, 暂用"涂脂上引导 + 涂脂上检测"
        public static CamImageDeal AG2DispnesCamDeal       = new CamImageDeal(AG2DispenseCam,     VisionPara.CreateAGlueG2ToolList);
        public static CamImageDeal BBallFeedCheckCamDeal   = new CamImageDeal(BBallFeedCheckCam,  VisionPara.CreateBBallFeedToolList);      //珠子取料前检测/珠子取料后检测
        public static CamImageDeal BBallPutCheckCamDeal    = new CamImageDeal(BBallPutCheckCam,   VisionPara.CreateBBallInspectToolList);   //装珠子检引导/装珠后检测
        //TODO 语义待确认: "盖子下引导"对应上相机还是下相机, 与 BTopCapUp/Down 的命名方向相反
        public static CamImageDeal BTopCapUpCamDeal        = new CamImageDeal(BTopCapUpCam,       VisionPara.CreateBCapUpToolList);
        public static CamImageDeal BTopCapDownCamDeal      = new CamImageDeal(BTopCapDownCam,     VisionPara.CreateBCapDownToolList);
        public static CamImageDeal BDispenseCamDeal        = new CamImageDeal(BDispenseCam,       VisionPara.CreateBDispensCheckToolList);  //点胶上引导
        //TODO 语义待确认: Crue 按 Cure(固化)理解, 暂用"固化检测上相机"
        public static CamImageDeal BCrueInspectCamDeal     = new CamImageDeal(BCrueInspectCam,    VisionPara.CreateBDispensInspectToolList);

        //全部16台相机（顺序与 AllCamArry 一致，OpenCam 的相机ID = 下标+1，两数组下标一一对应）
        public static CamImageDeal[] AllCamArryDela = new CamImageDeal[] { ATrayUpCamDeal, ATrayDonwCamDeal, AEndCapDispenCamCamDeal, ABallFeedCheckCamDeal, ABallPutCheckCamDeal,
                                                                          AG2PutUpCamDeal, AG2PutDownCamDeal, AG2DispnesCamDeal,
                                                                          BBallFeedCheckCamDeal, BBallPutCheckCamDeal, BTopCapUpCamDeal, BTopCapDownCamDeal, BDispenseCamDeal, BCrueInspectCamDeal,
                                                                          BTrayUpCamDeal, BTrayDonwCamDeal };

        public static CameraHK[] AllCamArry = new CameraHK[] { ATrayUpCam, ATrayDonwnCam, AEndCapDispenCam, ABallFeedCheckCam, ABallPutCheckCam, AG2PutUpCam, AG2PutDownCam, AG2DispenseCam,
                                                               BBallFeedCheckCam,BBallPutCheckCam,BTopCapUpCam,BTopCapDownCam,BDispenseCam,BCrueInspectCam,BTrayUpCam,BTrayDownCam};

      

        //=======================相机数组================================================
        public static CameraHK[] UPCamArry = new CameraHK[] { ATrayUpCam };
        public static CameraHK[] DownCamArry = new CameraHK[] { ATrayDonwnCam };

        public static CameraHK[] CamArry = new CameraHK[] { ATrayUpCam, ATrayDonwnCam }; 
        public static CameraHK[] NPointCamArry = new CameraHK[] { ATrayUpCam, ATrayDonwnCam };



        public delegate void CalbackDelegate(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pUser);

 
        public static bool InitialAllCamera()
        {
            try
            {
                for (int i =0; i < AllCamArryDela.Length; i++)
                {
                    CameraHK TempCam = AllCamArryDela[i].Cam;
                    if (!OpenCam(TempCam, i+1, AllCamArryDela[i].CamCalBackFun))
                    {
                        Logger.GetInstance().Error($"相机{i+1}：{TempCam.m_camRemarks}- 连接失败！");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("相机初始化初始化失败catch！");
                return false;
            }

        }

        public static bool OpenCam(CameraHK Cam, int CamID, CalbackDelegate CalBackFunc)
        {
            try
            {
                if (Cam == null) return false;
                int ret = -1;
                Cam.m_nCamID = -1;
                if (Cam.OpenCamera(Cam.m_sSerNum))
                {
                    Cam.m_nCamID = CamID;
                    //设置固定参数
                    ret = Cam.SetReverseX(Cam.m_XMirrow);                                                                         //仰拍相机需要镜像处理(X方向镜像)
                    ret = Cam.SetReverseY(Cam.m_YMirrow);
                    bool bRet0 = Cam.SetStrobePara(1, 8, (uint)Cam.DurationValue, (uint)Cam.DelayValue, (uint)Cam.PreDelayValue);  //设置闪光灯信号（光源点亮200us的时间）,,设置预延迟为20us,，保证光源能提前点亮
                    bool bRet1 = Cam.SetFrameRate(Cam.FramRate);
                    //设置回调函数
                    Cam.CamCalback = new MyCamera.cbOutputExdelegate(CalBackFunc);
                    bool bRet2 = Cam.RegisterImgCallBackEx(Cam.CamCalback);
                    //设置为“软触发模式”
                    ret = Cam.StopGrab();
                    ret = Cam.SetTrigerMode(1);
                    ret = Cam.StartGrab();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Cam.m_nCamID = -1;
                return false;
            }
            finally
            {


            }
        }


        /// <summary>
        /// 设置所有的相机曝光增益参数
        /// </summary>
        /// <returns></returns>
        public static bool SetAllCameraPara()
        {
            try
            {
                for (int i = 0; i < AllCamArryDela.Length; i++)
                {
                    CameraHK TempCam = AllCamArryDela[i].Cam;
                    TempCam.StopGrab();
                    TempCam.SetTrigerMode(1);
                    TempCam.StartGrab();
                    //注意：每台相机取自己工具列表的第0个算法设置曝光增益(原写法ToolList[i]把相机下标当算法下标用)
                    //CamPara 已上提到基类 VisionAbstract，任意算法集合都能直接取，无需按具体类型分支
                    VisionAbstract l_Inspect = AllCamArryDela[i].ToolList[0];
                    CamPara m_CamPara = l_Inspect.CamPara;
                    if (m_CamPara != null)
                    {
                        TempCam.SetExpourseTime(m_CamPara.ExpourseTime);
                        TempCam.SetGain(m_CamPara.Gain);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                //===== 2026-12-27 修改：日志统一改走 Logger.GetInstance()，旧 UpdateProductLog 调用改为 Logger.GetInstance().Error（旧代码保留在下面注释里）=====
                //Form_Main.Instance().UpdateProductLog($"设置相机参数失败catch：{ex.ToString()}");
                Logger.GetInstance().Error($"设置相机参数失败catch：{ex.ToString()}");
                return false;
            }
        }
        //设置单相机参数
        public static void SsetSingleCamPara(CameraHK cam, CamPara m_CamPara)
        {
            cam.StopGrab();
            cam.SetTrigerMode(1);
            cam.StartGrab();
            cam.SetExpourseTime(m_CamPara.ExpourseTime);
            cam.SetGain(m_CamPara.Gain);
        }
        /// <summary>
        /// 检查机台的所有相机是否都连接成功
        /// </summary>
        /// <returns></returns>
        public static bool CheckAllCamIsOpen()
        {
            try
            {
                bool AllCamIsOpen = true;
                for (int i = 0; i < AllCamArry.Length; i++)
                {
                    if (!AllCamArry[i].m_IsOpen)
                    {
                        AllCamIsOpen = false;
                        break;
                    }
                }
                return AllCamIsOpen;
            }
            catch (Exception ex)
            {

                return false;
            }

        }

        /// <summary>
        /// 首次运行迁移:某台相机的参数目录不存在时,按"序号"从老的共享目录
        /// ({Up|Down}VisionPara\{相机名}_检测项目N)复制一份,继承已调好的参数
        /// 本方法只做目录迁移,不做参数读取;读取统一走 VisionPara.ReadAllVisionPara
        /// </summary>
        /// <param name="Path">产品参数根目录(CPath.ProductFolderPath)</param>
        public static void MigrateLegacyVisionPara(string Path)
        {
            try
            {
                for (int i = 0; i < AllCamArryDela.Length; i++)
                {
                    CamImageDeal Deal = AllCamArryDela[i];
                    if (Deal == null || Deal.ToolList == null || Deal.ToolList.Count == 0) continue;

                    for (int j = 0; j < Deal.ToolList.Count; j++)
                    {
                        VisionAbstract tool = Deal.ToolList[j];
                        if (tool == null || string.IsNullOrEmpty(tool.StrFuncName)) continue;

                        //目标目录取算法实例自己的 StrFuncName(工厂生成={相机名}_VisionPara),不按算法类型猜
                        string strDst = $"{Path}\\{tool.StrFuncName}\\{tool.CheckName}";
                        if (Directory.Exists(strDst)) continue;          //已有自己目录,无需迁移

                        //老目录名统一是 {相机名}_检测项目{序号},上/下相机分别在 UpVisionPara / DownVisionPara 下
                        string strLegacyName = $"{Deal.CamName}_检测项目{j + 1}";
                        string strSrc = null;
                        foreach (string strLegacyFunc in new string[] { "DownVisionPara", "UpVisionPara" })
                        {
                            string strTry = $"{Path}\\{strLegacyFunc}\\{strLegacyName}";
                            if (Directory.Exists(strTry)) { strSrc = strTry; break; }
                        }
                        if (strSrc == null) continue;

                        CopyDirectory(strSrc, strDst);
                        Logger.GetInstance().Error($"{Deal.CamName}【{tool.CheckName}】参数目录不存在,已按序号从【{strSrc}】复制初始化");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("视觉参数目录迁移catch:" + ex.Message);
            }
        }

        /// <summary>
        /// 读取每台相机各自独立的算法参数(兼容入口)
        /// 实际读取由 VisionPara.ReadAllVisionPara 逐台相机调用 CamImageDeal.ReadAllPara 完成
        /// </summary>
        /// <param name="Path">产品参数根目录(CPath.ProductFolderPath)</param>
        public static bool ReadAllCamDealPara(string Path)
        {
            return VisionPara.ReadAllVisionPara(Path);
        }

        /// <summary>
        /// 递归复制参数文件夹
        /// </summary>
        private static void CopyDirectory(string strSrcDir, string strDstDir)
        {
            Directory.CreateDirectory(strDstDir);
            foreach (string strFile in Directory.GetFiles(strSrcDir))
            {
                File.Copy(strFile, System.IO.Path.Combine(strDstDir, System.IO.Path.GetFileName(strFile)), true);
            }
            foreach (string strDir in Directory.GetDirectories(strSrcDir))
            {
                CopyDirectory(strDir, System.IO.Path.Combine(strDstDir, System.IO.Path.GetFileName(strDir)));
            }
        }

        /// <summary>
        /// 读取相机相关参数
        /// </summary>
        public static bool ReadCameraParameters()
        {
            // 读取相机信息
            if (!ReadCamInforFromDB())
            {
                Form_Main.Instance().ShowMessage("相机信息 读取失败！");
                return false;
            }
            // 读取像素比例
            if (!CheckFileExists(Machine.PixScalePath, "像素比例配置文件"))
                return false;

            if (!ReadCamScale(Machine.PixScalePath))
            {
                Form_Main.Instance().ShowMessage("像素比例 读取失败！");
                return false;
            }
            return true;
        }

        private static bool CheckFileExists(object pixScalePath, string v)
        {
            // 先转字符串路径
            string filePath = pixScalePath?.ToString();
            if (string.IsNullOrWhiteSpace(filePath))
            {
                Form_Main.Instance().ShowMessage($"{v} 路径为空！");
                return false;
            }

            if (!File.Exists(filePath))
            {
                Form_Main.Instance().ShowMessage($"{v} 不存在：{filePath}");
                return false;
            }
            return true;

        }

        /// <summary>
        /// 读取像素比例参数
        /// </summary>
        /// <param name="Path"></param>
        /// <returns></returns>
        public static bool ReadCamScale(string Path)
        {
            try
            {
                bool ret = true;
                for (int i = 0; i < MainData.AllCamArry.Length; i++)
                {
                    MainData.AllCamArry[i].dScale = IniOperate.Read_double($"{MainData.AllCamArry[i].m_camRemarks}", "CamScale", Path);
                }
                return ret;
            }
            catch (Exception ex)
            {

                return false;
            }

        }

        /// <summary>
        /// 读取“相机信息”(固定信息，不会修改)
        /// </summary>
        /// <returns></returns>
        public static bool ReadCamInforFromDB()
        {
            try
            {
                bool ret = true;
                for (int i = 0; i < MainData.AllCamArry.Length; i++)
                {
                    if (!UseCamNameGetDB($"{MainData.AllCamArry[i].CamDBName}", MainData.AllCamArry[i]))
                    {
                        Logger.GetInstance().Error($"相机[{i}]{MainData.AllCamArry[i].CamDBName}参数 数据库读取失败!");
                        ret = false;
                    } 
                }
                return ret;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        /// <summary>
        /// 通过Access数据库去加载相机参数
        /// </summary>
        /// <param name="Name"></param>
        /// <param name="Cam"></param>
        /// <returns></returns>
        public static bool UseCamNameGetDB(string Name, CameraHK Cam)
        {
            try
            {
                bool bRet = false;
                string StrSQL = $"Select * from CamInformaion where CamName='{Name}'";
                MainData.dt = MainData.AccessDB.GetDataTable(StrSQL, out bRet);
                if (MainData.dt.Rows.Count != 1) return false;
                if (!bRet) return false;
                foreach (DataRow row in MainData.dt.Rows)
                {
                    // 提取每一列的数据
                    Cam.m_camRemarks = row["Remarks"].ToString();
                    Cam.m_sSerNum = row["SerilNum"].ToString();
                    Cam.ImgWidth = (int)row["CamWidth"];
                    Cam.ImgHeight = (int)row["CamHight"];
                    Cam.FramRate = (int)row["FramRate"];
                    Cam.m_XMirrow = (bool)row["XMirror"];
                    Cam.m_YMirrow = (bool)row["YMirror"]; ;
                    Cam.m_nRowDir = (int)row["RowDir"];
                    Cam.m_nColDir = (int)row["ColDir"];
                    Cam.DurationValue = (int)row["LightTime"];
                    Cam.DelayValue = (int)row["LightDelayTime"];
                    Cam.PreDelayValue = (int)row["LightPreTime"];
                    Cam.m_CamPara.SectionName = row["Remarks"].ToString();
                }
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

      




    }
}
