using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{

    //=======================================问题1：DonetBar组件如何加入工具箱===========================

    //原因：安装程序的工具箱注册没跟上你的 VS 版本，donetBar支持最高vs2015
    //解决方法：
    //先双击任意窗体打开设计视图（否则菜单是灰的）
    //工具箱空白处右键 → 添加选项卡，命名 DotNetBar
    //在新选项卡上右键 → 选择项…
    //切到.NET Framework 组件 页 → 右下角 浏览… → 选
    //DevComponents.DotNetBar2.dll
    //拓展：AntdUI  后续用这个免费库      //如果以后升级到 net4.8（成本很低，改一下 csproj 目标框架即可），可以再评估 Krypton——它的 Ribbon + Docking 更贴合工业上位机的多文档布局需求，而且 BSD-3 完全免费。

    //==========================================问题2：区域ROI像素调整，手动调整太麻烦====================
    //重写了HWindow_Tool里面的工具代码(具体看文档)，实现了通过方向建调整ROI，  shift+方向键   每次移动10个像素     方向键每次移动一个像素
    //==========================================问题3：掩膜功能优化==========================================
    //重新优化之后（具体看文档），使用更加顺畅方便
    



}
