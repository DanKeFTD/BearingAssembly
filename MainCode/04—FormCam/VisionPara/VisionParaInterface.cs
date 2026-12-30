using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public class VisionParaInterface
    {
        public static bool Initial()
        {
           // VisionPara.InitUpCamAlgoPara();
            //VisionPara.InitDownCamAlgoPara();
            return true;
        }
        
        public static bool ReadVisionPara(string ProPath)
        {
            bool bRet = true;
            try
            {
                //1、老模板目录迁移:仅历史 Up/Down 相机需要,已有自己参数目录的会跳过
                MainData.MigrateLegacyVisionPara(ProPath);

                //2、统一读取:逐台相机遍历自己的 CamImageDeal.ToolList,
                //   参数目录由各实例自身的 StrFuncName\CheckName 决定,与具体算法类型无关,
                //   以后新增/更换算法集合,本方法无需修改。
                if (!VisionPara.ReadAllVisionPara(ProPath))
                {
                    Logger.GetInstance().Error("图像视觉参数读取失败！");
                    bRet = false;
                }
                return bRet;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("图像视觉参数读取异常;" + ex.Message);
                return false;
            }
        }

    }
}
