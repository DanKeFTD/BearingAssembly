using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainData
    {  //事件委托
        public static Action<int> SetPutSelectIndex;     //因为这个委托不仅仅是跨窗体，而且还有可能跨程序集
        public static Action<double, double> UpdateTrayPhotoPos1;
        public static Action<int, double> UpdateSYTrayPhotoPos;
        public static Action<int> UserLogSetForm;        //根据用户权限设置UI显示设置权限
        public static Action<int> UpdateTrayStatue;      //更新显示界面的Tray盘设置状态

       
    }
}

