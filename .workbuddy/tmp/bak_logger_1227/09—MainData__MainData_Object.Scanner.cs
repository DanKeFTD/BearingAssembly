using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using MvCodeReaderSDKNet;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using MvCodeReaderSDKNet;
using Tool;
using System.Data;

namespace AttachMachine 
{
    /// <summary>
    ///  项目海康扫码枪对象集合类
    /// </summary>
    public static partial class MainData 
    {

        public delegate void ScanCalbackDelegate(IntPtr pData, IntPtr pstFrameInfoEx2, IntPtr pUser);

        public static HKScanner FeedScanner = new HKScanner();      // 上料扫码枪
        public static HKScanner UnFeedScanner = new HKScanner();    // 下料扫码枪
        public static HKScanner[] ScannerArray = new HKScanner[] { FeedScanner, UnFeedScanner };

        public static void FeedScanCallBack(IntPtr pData, IntPtr pstFrameInfoEx2, IntPtr pUser) 
        {
            HKScanner Scanner = FeedScanner;
            if (null == pstFrameInfoEx2 || null == pData)
            {
                return;
            }

            if (Para_System.bSimulaiton)
            {
                Scanner.ScannerDone = true;
                Scanner.ScannerOK = true;
                Scanner.OutCodeStr[0] = "SimuCodeMessage";
                return;
            }
            if (!Scanner.ScannerOK)
            {
                Scanner.stFrameInfo = (MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2)Marshal.PtrToStructure(pstFrameInfoEx2, typeof(MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2));

                if (0 >= Scanner.stFrameInfo.nFrameLen)
                {
                    return;
                }
                Array.Clear(Scanner.OutCodeStr, 0, Scanner.OutCodeStr.Length);
                Scanner.OutCodeNum = 0;
                if (Scanner.bGrapImage)
                {
                    // 绘制图像
                    Marshal.Copy(pData, Scanner.m_BufForDriver, 0, (int)Scanner.stFrameInfo.nFrameLen);
                    if (Scanner.stFrameInfo.enPixelType == MvCodeReader.MvCodeReaderGvspPixelType.PixelType_CodeReader_Gvsp_Mono8)
                    {
                        IntPtr pImage = Marshal.UnsafeAddrOfPinnedArrayElement(Scanner.m_BufForDriver, 0);
                        Scanner.m_BitMap = new Bitmap(Scanner.stFrameInfo.nWidth, Scanner.stFrameInfo.nHeight, Scanner.stFrameInfo.nWidth, PixelFormat.Format8bppIndexed, pImage);

                        ColorPalette cp = Scanner.m_BitMap.Palette;
                        for (int i = 0; i < 256; i++)
                        {
                            cp.Entries[i] = Color.FromArgb(i, i, i);
                        }
                        Scanner.m_BitMap.Palette = cp;
                        Scanner.HImageConvertFromBitmap32(Scanner.m_BitMap, ref Scanner.m_CamImg);
                        Scanner.m_CamImg = Scanner.m_CamImg.Rgb1ToGray();
                    }
                    else if (Scanner.stFrameInfo.enPixelType == MvCodeReader.MvCodeReaderGvspPixelType.PixelType_CodeReader_Gvsp_Jpeg)
                    {
                        GC.Collect();
                        MemoryStream ms = new MemoryStream();
                        ms.Write(Scanner.m_BufForDriver, 0, (int)Scanner.stFrameInfo.nFrameLen);

                        //pictureBox1.Image = Image.FromStream(ms);
                        Image SrcImg = Image.FromStream(ms);
                        Scanner.m_BitMap = new Bitmap(SrcImg);
                        Scanner.HImageConvertFromBitmap32(Scanner.m_BitMap, ref Scanner.m_CamImg);
                        Scanner.m_CamImg = Scanner.m_CamImg.Rgb1ToGray();
                    }
                }
                MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2 stBcrResult = (MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2)Marshal.PtrToStructure(Scanner.stFrameInfo.UnparsedBcrList.pstCodeListEx2, typeof(MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2));
                for (int i = 0; i < stBcrResult.nCodeNum; i++)
                {
                    String strCode = System.Text.Encoding.Default.GetString(stBcrResult.stBcrInfoEx2[i].chCode);
                    Scanner.OutCodeStr[i] = String.IsNullOrEmpty(strCode) ? "NoRead" : strCode;
                    if (Scanner.OutCodeStr[i] != "NoRead")
                    {
                        Scanner.ScannerOK = true;
                    }
                }
            }

            Scanner.ScannerDone = true;
        }
        public static void UnFeedScanCallBack(IntPtr pData, IntPtr pstFrameInfoEx2, IntPtr pUser)
        {
            HKScanner Scanner = UnFeedScanner;
            if (null == pstFrameInfoEx2 || null == pData)
            {
                return;
            }

            if (Para_System.bSimulaiton)
            {
                Scanner.ScannerDone = true;
                Scanner.ScannerOK = true;
                Scanner.OutCodeStr[0] = "SimuCodeMessage";
                return;
            }
            if (!Scanner.ScannerOK)
            {
                Scanner.stFrameInfo = (MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2)Marshal.PtrToStructure(pstFrameInfoEx2, typeof(MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2));

                if (0 >= Scanner.stFrameInfo.nFrameLen)
                {
                    return;
                }
                Array.Clear(Scanner.OutCodeStr, 0, Scanner.OutCodeStr.Length);
                Scanner.OutCodeNum = 0;
                if (Scanner.bGrapImage)
                {
                    // 绘制图像
                    Marshal.Copy(pData, Scanner.m_BufForDriver, 0, (int)Scanner.stFrameInfo.nFrameLen);
                    if (Scanner.stFrameInfo.enPixelType == MvCodeReader.MvCodeReaderGvspPixelType.PixelType_CodeReader_Gvsp_Mono8)
                    {
                        IntPtr pImage = Marshal.UnsafeAddrOfPinnedArrayElement(Scanner.m_BufForDriver, 0);
                        Scanner.m_BitMap = new Bitmap(Scanner.stFrameInfo.nWidth, Scanner.stFrameInfo.nHeight, Scanner.stFrameInfo.nWidth, PixelFormat.Format8bppIndexed, pImage);

                        ColorPalette cp = Scanner.m_BitMap.Palette;
                        for (int i = 0; i < 256; i++)
                        {
                            cp.Entries[i] = Color.FromArgb(i, i, i);
                        }
                        Scanner.m_BitMap.Palette = cp;
                        Scanner.HImageConvertFromBitmap32(Scanner.m_BitMap, ref Scanner.m_CamImg);
                        Scanner.m_CamImg = Scanner.m_CamImg.Rgb1ToGray();
                    }
                    else if (Scanner.stFrameInfo.enPixelType == MvCodeReader.MvCodeReaderGvspPixelType.PixelType_CodeReader_Gvsp_Jpeg)
                    {
                        GC.Collect();
                        MemoryStream ms = new MemoryStream();
                        ms.Write(Scanner.m_BufForDriver, 0, (int)Scanner.stFrameInfo.nFrameLen);

                        //pictureBox1.Image = Image.FromStream(ms);
                        Image SrcImg = Image.FromStream(ms);
                        Scanner.m_BitMap = new Bitmap(SrcImg);
                        Scanner.HImageConvertFromBitmap32(Scanner.m_BitMap, ref Scanner.m_CamImg);
                        Scanner.m_CamImg = Scanner.m_CamImg.Rgb1ToGray();
                    }
                }
                MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2 stBcrResult = (MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2)Marshal.PtrToStructure(Scanner.stFrameInfo.UnparsedBcrList.pstCodeListEx2, typeof(MvCodeReader.MV_CODEREADER_RESULT_BCR_EX2));
                for (int i = 0; i < stBcrResult.nCodeNum; i++)
                {
                    String strCode = System.Text.Encoding.Default.GetString(stBcrResult.stBcrInfoEx2[i].chCode);
                    Scanner.OutCodeStr[i] = String.IsNullOrEmpty(strCode) ? "NoRead" : strCode;
                    if (Scanner.OutCodeStr[i] != "NoRead")
                    {
                        Scanner.ScannerOK = true;
                    }
                }
            }

            Scanner.ScannerDone = true;
        }

        /// <summary>
        /// 初始化扫码枪
        /// </summary>
        /// <returns></returns>
        public static bool InitialScanner()
        {
            try
            {
                if (!OpenScanner(FeedScanner, 1, FeedScanCallBack))
                {
                    Form_Main.Instance().UpdateProductLog($"A侧上料扫码枪 - 连接失败！");
                    Logger.GetInstance().Error($"A侧上料扫码枪 - 连接失败！");
                }

                if (!OpenScanner(UnFeedScanner, 1, UnFeedScanCallBack))
                {
                    Form_Main.Instance().UpdateProductLog($"B侧下料扫码枪 - 连接失败！");
                    Logger.GetInstance().Error($"B侧下料扫码枪 - 连接失败！");
                }
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
                Form_Main.Instance().UpdateProductLog("扫码枪初始化初始化失败catch！");
                Logger.GetInstance().Error($"LensS扫码枪 - 连接失败catch！");
                return false;
            }
            return true;
        }

        /// <summary>
        /// 打开扫码枪
        /// </summary>
        /// <param name="Scanner"></param>
        /// <param name="CamID"></param>
        /// <param name="CalBackFunc"></param>
        /// <returns></returns>
        public static bool OpenScanner(HKScanner Scanner, int CamID, ScanCalbackDelegate CalBackFunc)
        {
            try
            {
                if (Scanner == null) return false;
                int ret = -1;
                Scanner.m_nCamID = -1;
                if (Scanner.OpenScannerDevice(Scanner.m_sSerNum))
                {
                    Scanner.m_IsOpen = true;
                    Scanner.m_nCamID = CamID;
                    //设置固定参数
                    //设置回调函数
                    Scanner.CamCalback = new MvCodeReader.cbOutputEx2delegate(CalBackFunc);
                    bool bRet2 = Scanner.RegisterImgCallBackEx(Scanner.CamCalback);
                    //设置为“软触发模式”
                    ret = Scanner.StopGrab();
                    ret = Scanner.SetTrigerMode(1);
                    ret = Scanner.StartGrab();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
                Scanner.m_nCamID = -1;
                return false;
            }
            finally
            {


            }
        }

        /// <summary>
        /// 读取“扫码枪相机信息”(固定信息，不会修改)
        /// </summary>
        /// <returns></returns>
        public static bool ReadScanInfroFromDB()
        {
            try
            {
                bool ret = true;
                if (!UseScanNameGetDB("AScanner", MainData.FeedScanner)) ret = false;
                if (!UseScanNameGetDB("BScanner", MainData.UnFeedScanner)) ret = false;
                return ret;
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
                return false;
            }
        }

        /// <summary>
        /// 从数据库读取扫码枪信息
        /// </summary>
        /// <param name="Name"></param>
        /// <param name="Scanner"></param>
        /// <returns></returns>
        public static bool UseScanNameGetDB(string Name, HKScanner Scanner)
        {
            try
            {

                AccessData AccessDB = new AccessData();
                DataTable dt = new DataTable();

                bool bRet = false;
                string StrSQL = $"Select * from ScanInforMation where CamName='{Name}'";
                dt = AccessDB.GetDataTable(StrSQL, out bRet);
                if (dt.Rows.Count != 1) return false;
                if (!bRet) return false;
                foreach (DataRow row in dt.Rows)
                {
                    // 提取每一列的数据
                    Scanner.m_camRemarks = row["Remarks"].ToString();
                    Scanner.m_sSerNum = row["SerilNum"].ToString();
                }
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
