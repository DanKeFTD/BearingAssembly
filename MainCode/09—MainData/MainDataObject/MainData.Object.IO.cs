using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainData
    {
        //输入点（远程IO0-32入：板卡0~3）
        public static YKInput Input_左外壳载板上下原点 = new YKInput(0, 0, "左外壳载板上下原点");
        public static YKInput Input_左外壳载板上下动点 = new YKInput(0, 1, "左外壳载板上下动点");
        public static YKInput Input_左镜头载板上下原点 = new YKInput(0, 2, "左镜头载板上下原点");
        public static YKInput Input_左镜头载板上下动点 = new YKInput(0, 3, "左镜头载板上下动点");
        public static YKInput Input_G1前搬运原点 = new YKInput(0, 4, "G1前搬运原点");
        public static YKInput Input_G1前搬运动点 = new YKInput(0, 5, "G1前搬运动点");
        public static YKInput Input_G1后搬运原点 = new YKInput(0, 6, "G1后搬运原点");
        public static YKInput Input_G1后搬运动点 = new YKInput(0, 7, "G1后搬运动点");

        public static YKInput Input_NG搬运原点 = new YKInput(1, 0, "NG搬运原点");
        public static YKInput Input_NG搬运动点 = new YKInput(1, 1, "NG搬运动点");
        public static YKInput Input_右半成品载板上下原点 = new YKInput(1, 2, "右半成品载板上下原点");
        public static YKInput Input_右半成品载板上下动点 = new YKInput(1, 3, "右半成品载板上下动点");
        public static YKInput Input_右后盖载板上下原点 = new YKInput(1, 4, "右后盖载板上下原点");
        public static YKInput Input_右后盖载板上下动点 = new YKInput(1, 5, "右后盖载板上下动点");
        public static YKInput Input_左上料松夹原点 = new YKInput(1, 6, "左上料松夹原点");
        public static YKInput Input_左上料松夹动点 = new YKInput(1, 7, "左上料松夹动点");

        public static YKInput Input_左下层擦脂原点 = new YKInput(2, 0, "左下层擦脂原点");
        public static YKInput Input_左下层擦脂动点 = new YKInput(2, 1, "左下层擦脂动点");
        public static YKInput Input_左供珠上下原点 = new YKInput(2, 2, "左供珠上下原点");
        public static YKInput Input_左供珠上下动点 = new YKInput(2, 3, "左供珠上下动点");
        public static YKInput Input_左组装松夹原点 = new YKInput(2, 4, "左组装松夹原点");
        public static YKInput Input_左组装松夹动点 = new YKInput(2, 5, "左组装松夹动点");
        public static YKInput Input_左组装旋转原点 = new YKInput(2, 6, "左组装旋转原点");
        public static YKInput Input_左组装旋转动点 = new YKInput(2, 7, "左组装旋转动点");

        public static YKInput Input_左上层擦脂原点 = new YKInput(3, 0, "左上层擦脂原点");
        public static YKInput Input_左上层擦脂动点 = new YKInput(3, 1, "左上层擦脂动点");
        public static YKInput Input_左搬右上下原点 = new YKInput(3, 2, "左搬右上下原点");
        public static YKInput Input_左搬右上下动点 = new YKInput(3, 3, "左搬右上下动点");
        public static YKInput Input_左搬右松夹原点 = new YKInput(3, 4, "左搬右松夹原点");
        public static YKInput Input_左搬右松夹动点 = new YKInput(3, 5, "左搬右松夹动点");
        public static YKInput Input_右上下料松夹原点 = new YKInput(3, 6, "右上下料松夹原点");
        public static YKInput Input_右上下料松夹动点 = new YKInput(3, 7, "右上下料松夹动点");

        //输入点（远程IO1-32入：板卡4~7）
        public static YKInput Input_右后盖翻转松夹原点 = new YKInput(4, 0, "右后盖翻转松夹原点");
        public static YKInput Input_右后盖翻转松夹动点 = new YKInput(4, 1, "右后盖翻转松夹动点");
        public static YKInput Input_右后盖翻转进退原点 = new YKInput(4, 2, "右后盖翻转进退原点");
        public static YKInput Input_右后盖翻转进退动点 = new YKInput(4, 3, "右后盖翻转进退动点");
        public static YKInput Input_右后盖翻转上下原点 = new YKInput(4, 4, "右后盖翻转上下原点");
        public static YKInput Input_右后盖翻转上下动点 = new YKInput(4, 5, "右后盖翻转上下动点");
        public static YKInput Input_右后盖翻转旋转原点 = new YKInput(4, 6, "右后盖翻转旋转原点");
        public static YKInput Input_右后盖翻转旋转动点 = new YKInput(4, 7, "右后盖翻转旋转动点");

        public static YKInput Input_右接左松夹原点 = new YKInput(5, 0, "右接左松夹原点");
        public static YKInput Input_右接左松夹动点 = new YKInput(5, 1, "右接左松夹动点");
        public static YKInput Input_右供珠上下原点 = new YKInput(5, 2, "右供珠上下原点");
        public static YKInput Input_右供珠上下动点 = new YKInput(5, 3, "右供珠上下动点");
        public static YKInput Input_右组装后盖松夹原点 = new YKInput(5, 4, "右组装后盖松夹原点");
        public static YKInput Input_右组装后盖松夹动点 = new YKInput(5, 5, "右组装后盖松夹动点");
        public static YKInput Input_右组装松夹原点 = new YKInput(5, 6, "右组装松夹原点");
        public static YKInput Input_右组装松夹动点 = new YKInput(5, 7, "右组装松夹动点");

        public static YKInput Input_右组装顶升原点 = new YKInput(6, 0, "右组装顶升原点");
        public static YKInput Input_右组装顶升动点 = new YKInput(6, 1, "右组装顶升动点");
        public static YKInput Input_右擦胶原点 = new YKInput(6, 2, "右擦胶原点");
        public static YKInput Input_右擦胶动点 = new YKInput(6, 3, "右擦胶动点");
        public static YKInput Input_右固化松夹原点 = new YKInput(6, 4, "右固化松夹原点");
        public static YKInput Input_右固化松夹动点 = new YKInput(6, 5, "右固化松夹动点");
        public static YKInput Input_右固化顶升原点 = new YKInput(6, 6, "右固化顶升原点");
        public static YKInput Input_右固化顶升动点 = new YKInput(6, 7, "右固化顶升动点");

        public static YKInput Input_右固化检验进退原点 = new YKInput(7, 0, "右固化检验进退原点");
        public static YKInput Input_右固化检验进退动点 = new YKInput(7, 1, "右固化检验进退动点");
        public static YKInput Input_右半成品翻转松夹原点 = new YKInput(7, 2, "右半成品翻转松夹原点");
        public static YKInput Input_右半成品翻转松夹动点 = new YKInput(7, 3, "右半成品翻转松夹动点");
        public static YKInput Input_预留_7_4 = new YKInput(7, 4, "预留");
        public static YKInput Input_预留_7_5 = new YKInput(7, 5, "预留");
        public static YKInput Input_预留_7_6 = new YKInput(7, 6, "预留");
        public static YKInput Input_预留_7_7 = new YKInput(7, 7, "预留");

        //输入点（远程IO2-32入：板卡8~11）
        public static YKInput Input_左搬运R3真空检知 = new YKInput(8, 0, "左搬运R3真空检知");
        public static YKInput Input_预留_8_1 = new YKInput(8, 1, "预留");
        public static YKInput Input_左搬运R4真空检知 = new YKInput(8, 2, "左搬运R4真空检知");
        public static YKInput Input_预留_8_3 = new YKInput(8, 3, "预留");
        public static YKInput Input_右搬运R1真空检知 = new YKInput(8, 4, "右搬运R1真空检知");
        public static YKInput Input_预留_8_5 = new YKInput(8, 5, "预留");
        public static YKInput Input_右搬运R3真空检知 = new YKInput(8, 6, "右搬运R3真空检知");
        public static YKInput Input_预留_8_7 = new YKInput(8, 7, "预留");

        public static YKInput Input_左装珠下真空检知 = new YKInput(9, 0, "左装珠下真空检知");
        public static YKInput Input_预留_9_1 = new YKInput(9, 1, "预留");
        public static YKInput Input_左装珠上真空检知 = new YKInput(9, 2, "左装珠上真空检知");
        public static YKInput Input_预留_9_3 = new YKInput(9, 3, "预留");
        public static YKInput Input_左组装真空检知 = new YKInput(9, 4, "左组装真空检知");
        public static YKInput Input_左下层涂脂报警 = new YKInput(9, 5, "左下层涂脂报警");
        public static YKInput Input_左上层涂脂报警 = new YKInput(9, 6, "左上层涂脂报警");
        public static YKInput Input_右点胶报警 = new YKInput(9, 7, "右点胶报警");

        public static YKInput Input_右后盖翻转下真空检知 = new YKInput(10, 0, "右后盖翻转下真空检知");
        public static YKInput Input_预留_10_1 = new YKInput(10, 1, "预留");
        public static YKInput Input_右后盖翻转上真空检知 = new YKInput(10, 2, "右后盖翻转上真空检知");
        public static YKInput Input_预留_10_3 = new YKInput(10, 3, "预留");
        public static YKInput Input_右装珠下真空检知 = new YKInput(10, 4, "右装珠下真空检知");
        public static YKInput Input_预留_10_5 = new YKInput(10, 5, "预留");
        public static YKInput Input_右装珠上真空检知 = new YKInput(10, 6, "右装珠上真空检知");
        public static YKInput Input_预留_10_7 = new YKInput(10, 7, "预留");

        public static YKInput Input_右组装真空检知 = new YKInput(11, 0, "右组装真空检知");
        public static YKInput Input_预留_11_1 = new YKInput(11, 1, "预留");
        public static YKInput Input_左下层擦脂X对针 = new YKInput(11, 2, "左下层擦脂X对针");
        public static YKInput Input_左下层擦脂Y对针 = new YKInput(11, 3, "左下层擦脂Y对针");
        public static YKInput Input_左上层擦脂X对针 = new YKInput(11, 4, "左上层擦脂X对针");
        public static YKInput Input_左上层擦脂Y对针 = new YKInput(11, 5, "左上层擦脂Y对针");
        public static YKInput Input_右点胶X对针 = new YKInput(11, 6, "右点胶X对针");
        public static YKInput Input_右点胶Y对针 = new YKInput(11, 7, "右点胶Y对针");

        //输入点（远程IO3-32入：板卡12~15）
        public static YKInput Input_外壳仓检测1 = new YKInput(12, 0, "外壳仓检测1");
        public static YKInput Input_外壳仓检测2 = new YKInput(12, 1, "外壳仓检测2");
        public static YKInput Input_外壳仓检层 = new YKInput(12, 2, "外壳仓检层");

        public static YKInput Input_镜头仓检测1 = new YKInput(12, 3, "镜头仓检测1");
        public static YKInput Input_镜头仓检测2 = new YKInput(12, 4, "镜头仓检测2");
        public static YKInput Input_镜头仓检层 = new YKInput(12, 5, "镜头仓检层");

        public static YKInput Input_半成品仓检测1 = new YKInput(12, 6, "半成品仓检测1");
        public static YKInput Input_半成品仓检测2 = new YKInput(12, 7, "半成品仓检测2");
        public static YKInput Input_半成品仓检层 = new YKInput(13, 0, "半成品仓检层");

        public static YKInput Input_后盖仓检测1 = new YKInput(13, 1, "后盖仓检测1");
        public static YKInput Input_后盖仓检测2 = new YKInput(13, 2, "后盖仓检测2");
        public static YKInput Input_后盖仓检层 = new YKInput(13, 3, "后盖仓检层");


        public static YKInput Input_预留_13_4 = new YKInput(13, 4, "预留");
        public static YKInput Input_左下层擦脂计长 = new YKInput(13, 5, "左下层擦脂计长");
        public static YKInput Input_左上层擦脂计长 = new YKInput(13, 6, "左上层擦脂计长");
        public static YKInput Input_右擦胶计长 = new YKInput(13, 7, "右擦胶计长");

        public static YKInput Input_启动按钮 = new YKInput(14, 0, "启动");
        public static YKInput Input_复位按钮 = new YKInput(14, 1, "复位");
        public static YKInput Input_暂停按钮 = new YKInput(14, 2, "停止");
        public static YKInput Input_急停按钮 = new YKInput(14, 3, "急停");

        public static YKInput Input_不良下料 = new YKInput(14, 4, "不良下料");
        public static YKInput Input_左上料 = new YKInput(14, 5, "左上料");
        public static YKInput Input_右上料 = new YKInput(14, 6, "右上料");

        public static YKInput Input_主压力OK检知 = new YKInput(14, 7, "主压力OK检知");

        public static YKInput Input_前安全门1 = new YKInput(15, 0, "前安全门1");
        public static YKInput Input_前安全门2 = new YKInput(15, 1, "前安全门2");
        public static YKInput Input_前安全门3 = new YKInput(15, 2, "前安全门3");
        public static YKInput Input_左安全门 = new YKInput(15, 3, "左安全门");
        public static YKInput Input_右安全门 = new YKInput(15, 4, "右安全门");
        public static YKInput Input_后安全门 = new YKInput(15, 5, "后安全门");
        public static YKInput Input_预留_15_6 = new YKInput(15, 6, "预留");
        public static YKInput Input_UV灯ERR = new YKInput(15, 7, "UV灯ERR");


        //信号无代表有料
        public static YKInput[] Input_料仓有无检测1 = new YKInput[] { Input_外壳仓检测1, Input_镜头仓检测1, Input_半成品仓检测1, Input_后盖仓检测1 };

        public static YKInput[] Input_料仓有无检测2 = new YKInput[] { Input_外壳仓检测2, Input_镜头仓检测2, Input_半成品仓检测2, Input_后盖仓检测2 };

        public static YKInput[] Input_料仓检层 = new YKInput[] { Input_外壳仓检层, Input_镜头仓检层, Input_半成品仓检层, Input_后盖仓检层 };


        public static YKInput[] Input_载板顶升原位 = new YKInput[]
        {
            MainData.Input_左外壳载板上下原点, MainData.Input_左镜头载板上下原点,
            MainData.Input_右半成品载板上下原点, MainData.Input_右后盖载板上下原点,
        };

        public static YKInput[] Input_载板顶升动点 = new YKInput[]
        {
            MainData.Input_左外壳载板上下动点, MainData.Input_左镜头载板上下动点,
            MainData.Input_右半成品载板上下动点, MainData.Input_右后盖载板上下动点,
        };

  

        
        //输出点（远程IO4-32出：板卡0~3）
        public static YKOutput Output_左外壳载板上下原点阀 = new YKOutput(0, 0, "左外壳载板上下原点阀");
        public static YKOutput Output_左外壳载板上下动点阀 = new YKOutput(0, 1, "左外壳载板上下动点阀");
        public static YKOutput Output_左镜头载板上下原点阀 = new YKOutput(0, 2, "左镜头载板上下原点阀");
        public static YKOutput Output_左镜头载板上下动点阀 = new YKOutput(0, 3, "左镜头载板上下动点阀");

        public static YKOutput Output_G1前搬运原点阀 = new YKOutput(0, 4, "G1前搬运原点阀");
        public static YKOutput Output_G1前搬运动点阀 = new YKOutput(0, 5, "G1前搬运动点阀");
        public static YKOutput Output_G1后搬运原点阀 = new YKOutput(0, 6, "G1后搬运原点阀");
        public static YKOutput Output_G1后搬运动点阀 = new YKOutput(0, 7, "G1后搬运动点阀");

        public static YKOutput Output_NG搬运原点阀 = new YKOutput(1, 0, "NG搬运原点阀");
        public static YKOutput Output_NG搬运动点阀 = new YKOutput(1, 1, "NG搬运动点阀");
        public static YKOutput Output_右半成品载板上下原点阀 = new YKOutput(1, 2, "右半成品载板上下原点阀");
        public static YKOutput Output_右半成品载板上下动点阀 = new YKOutput(1, 3, "右半成品载板上下动点阀");
        public static YKOutput Output_右后盖载板上下原点阀 = new YKOutput(1, 4, "右后盖载板上下原点阀");
        public static YKOutput Output_右后盖载板上下动点阀 = new YKOutput(1, 5, "右后盖载板上下动点阀");
        public static YKOutput Output_左上料松夹原点阀 = new YKOutput(1, 6, "左上料松夹原点阀");
        public static YKOutput Output_左上料松夹动点阀 = new YKOutput(1, 7, "左上料松夹动点阀");

        public static YKOutput Output_左下层擦脂原点阀 = new YKOutput(2, 0, "左下层擦脂原点阀");
        public static YKOutput Output_左下层擦脂动点阀 = new YKOutput(2, 1, "左下层擦脂动点阀");
        public static YKOutput Output_左供珠上下原点阀 = new YKOutput(2, 2, "左供珠上下原点阀");
        public static YKOutput Output_左供珠上下动点阀 = new YKOutput(2, 3, "左供珠上下动点阀");
        public static YKOutput Output_左组装松夹原点阀 = new YKOutput(2, 4, "左组装松夹原点阀");
        public static YKOutput Output_左组装松夹动点阀 = new YKOutput(2, 5, "左组装松夹动点阀");
        public static YKOutput Output_左组装旋转原点阀 = new YKOutput(2, 6, "左组装旋转原点阀");
        public static YKOutput Output_左组装旋转动点阀 = new YKOutput(2, 7, "左组装旋转动点阀");

        public static YKOutput Output_左上层擦脂原点阀 = new YKOutput(3, 0, "左上层擦脂原点阀");
        public static YKOutput Output_左上层擦脂动点阀 = new YKOutput(3, 1, "左上层擦脂动点阀");
        public static YKOutput Output_左搬右上下原点阀 = new YKOutput(3, 2, "左搬右上下原点阀");
        public static YKOutput Output_左搬右上下动点阀 = new YKOutput(3, 3, "左搬右上下动点阀");
        public static YKOutput Output_左搬右松夹原点阀 = new YKOutput(3, 4, "左搬右松夹原点阀");
        public static YKOutput Output_左搬右松夹动点阀 = new YKOutput(3, 5, "左搬右松夹动点阀");

        public static YKOutput Output_右上下料松夹原点阀 = new YKOutput(3, 6, "右上下料松夹原点阀");
        public static YKOutput Output_右上下料松夹动点阀 = new YKOutput(3, 7, "右上下料松夹动点阀");

        //输出点（远程IO5-32出：板卡4~7）
        public static YKOutput Output_右后盖翻转松夹原点阀 = new YKOutput(4, 0, "右后盖翻转松夹原点阀");
        public static YKOutput Output_右后盖翻转松夹动点阀 = new YKOutput(4, 1, "右后盖翻转松夹动点阀");
        public static YKOutput Output_右后盖翻转进退原点阀 = new YKOutput(4, 2, "右后盖翻转进退原点阀");
        public static YKOutput Output_右后盖翻转进退动点阀 = new YKOutput(4, 3, "右后盖翻转进退动点阀");
        public static YKOutput Output_右后盖翻转上下原点阀 = new YKOutput(4, 4, "右后盖翻转上下原点阀");
        public static YKOutput Output_右后盖翻转上下动点阀 = new YKOutput(4, 5, "右后盖翻转上下动点阀");
        public static YKOutput Output_右后盖翻转旋转原点阀 = new YKOutput(4, 6, "右后盖翻转旋转原点阀");
        public static YKOutput Output_右后盖翻转旋转动点阀 = new YKOutput(4, 7, "右后盖翻转旋转动点阀");

        public static YKOutput Output_右接左松夹原点阀 = new YKOutput(5, 0, "右接左松夹原点阀");
        public static YKOutput Output_右接左松夹动点阀 = new YKOutput(5, 1, "右接左松夹动点阀");
        public static YKOutput Output_右供珠上下原点阀 = new YKOutput(5, 2, "右供珠上下原点阀");
        public static YKOutput Output_右供珠上下动点阀 = new YKOutput(5, 3, "右供珠上下动点阀");
        public static YKOutput Output_右组装后盖松夹原点阀 = new YKOutput(5, 4, "右组装后盖松夹原点阀");
        public static YKOutput Output_右组装后盖松夹动点阀 = new YKOutput(5, 5, "右组装后盖松夹动点阀");
        public static YKOutput Output_右组装松夹原点阀 = new YKOutput(5, 6, "右组装松夹原点阀");
        public static YKOutput Output_右组装松夹动点阀 = new YKOutput(5, 7, "右组装松夹动点阀");

        public static YKOutput Output_右组装顶升原点阀 = new YKOutput(6, 0, "右组装顶升原点阀");
        public static YKOutput Output_右组装顶升动点阀 = new YKOutput(6, 1, "右组装顶升动点阀");
        public static YKOutput Output_右擦胶原点阀 = new YKOutput(6, 2, "右擦胶原点阀");
        public static YKOutput Output_右擦胶动点阀 = new YKOutput(6, 3, "右擦胶动点阀");
        public static YKOutput Output_右固化松夹原点阀 = new YKOutput(6, 4, "右固化松夹原点阀");
        public static YKOutput Output_右固化松夹动点阀 = new YKOutput(6, 5, "右固化松夹动点阀");
        public static YKOutput Output_右固化顶升原点阀 = new YKOutput(6, 6, "右固化顶升原点阀");
        public static YKOutput Output_右固化顶升动点阀 = new YKOutput(6, 7, "右固化顶升动点阀");

        public static YKOutput Output_右固化检验进退原点阀 = new YKOutput(7, 0, "右固化检验进退原点阀");
        public static YKOutput Output_右固化检验进退动点阀 = new YKOutput(7, 1, "右固化检验进退动点阀");
        public static YKOutput Output_右半成品翻转松夹原点阀 = new YKOutput(7, 2, "右半成品翻转松夹原点阀");
        public static YKOutput Output_右半成品翻转松夹动点阀 = new YKOutput(7, 3, "右半成品翻转松夹动点阀");
        public static YKOutput Output_预留_7_4 = new YKOutput(7, 4, "预留");
        public static YKOutput Output_预留_7_5 = new YKOutput(7, 5, "预留");
        public static YKOutput Output_预留_7_6 = new YKOutput(7, 6, "预留");
        public static YKOutput Output_预留_7_7 = new YKOutput(7, 7, "预留");

        //输出点（远程IO6-32出：板卡8~11）
        public static YKOutput Output_左搬运R3吸真空 = new YKOutput(8, 0, "左搬运R3吸真空");
        public static YKOutput Output_左搬运R3破真空 = new YKOutput(8, 1, "左搬运R3破真空");
        public static YKOutput Output_左搬运R4吸真空 = new YKOutput(8, 2, "左搬运R4吸真空");
        public static YKOutput Output_左搬运R4破真空 = new YKOutput(8, 3, "左搬运R4破真空");
        public static YKOutput Output_右搬运R1吸真空 = new YKOutput(8, 4, "右搬运R1吸真空");
        public static YKOutput Output_右搬运R1破真空 = new YKOutput(8, 5, "右搬运R1破真空");
        public static YKOutput Output_右搬运R3吸真空 = new YKOutput(8, 6, "右搬运R3吸真空");
        public static YKOutput Output_右搬运R3破真空 = new YKOutput(8, 7, "右搬运R3破真空");

        public static YKOutput Output_左装珠下吸真空 = new YKOutput(9, 0, "左装珠下吸真空");
        public static YKOutput Output_左装珠下破真空 = new YKOutput(9, 1, "左装珠下破真空");
        public static YKOutput Output_左装珠上吸真空 = new YKOutput(9, 2, "左装珠上吸真空");
        public static YKOutput Output_左装珠上破真空 = new YKOutput(9, 3, "左装珠上破真空");
        public static YKOutput Output_左组装吸真空 = new YKOutput(9, 4, "左组装吸真空");
        public static YKOutput Output_左组装破真空 = new YKOutput(9, 5, "左组装破真空");
        public static YKOutput Output_预留_9_6 = new YKOutput(9, 6, "预留");
        public static YKOutput Output_预留_9_7 = new YKOutput(9, 7, "预留");

        public static YKOutput Output_右后盖翻转下吸真空 = new YKOutput(10, 0, "右后盖翻转下吸真空");
        public static YKOutput Output_右后盖翻转下破真空 = new YKOutput(10, 1, "右后盖翻转下破真空");
        public static YKOutput Output_右后盖翻转上吸真空 = new YKOutput(10, 2, "右后盖翻转上吸真空");
        public static YKOutput Output_右后盖翻转上破真空 = new YKOutput(10, 3, "右后盖翻转上破真空");
        public static YKOutput Output_右装珠下吸真空 = new YKOutput(10, 4, "右装珠下吸真空");
        public static YKOutput Output_右装珠下破真空 = new YKOutput(10, 5, "右装珠下破真空");
        public static YKOutput Output_右装珠上吸真空 = new YKOutput(10, 6, "右装珠上吸真空");
        public static YKOutput Output_右装珠上破真空 = new YKOutput(10, 7, "右装珠上破真空");

        public static YKOutput Output_右组装吸真空 = new YKOutput(11, 0, "右组装吸真空");
        public static YKOutput Output_右组装破真空 = new YKOutput(11, 1, "右组装破真空");
        public static YKOutput Output_预留_11_2 = new YKOutput(11, 2, "预留");
        public static YKOutput Output_预留_11_3 = new YKOutput(11, 3, "预留");
        public static YKOutput Output_预留_11_4 = new YKOutput(11, 4, "预留");
        public static YKOutput Output_预留_11_5 = new YKOutput(11, 5, "预留");
        public static YKOutput Output_预留_11_6 = new YKOutput(11, 6, "预留");
        public static YKOutput Output_预留_11_7 = new YKOutput(11, 7, "预留");

        //输出点（远程IO7-32出：板卡12~15）
        public static YKOutput Output_左供珠吹气 = new YKOutput(12, 0, "左供珠吹气");
        public static YKOutput Output_右供珠吹气 = new YKOutput(12, 1, "右供珠吹气");

        public static YKOutput Output_预留_12_2 = new YKOutput(12, 2, "预留");
        public static YKOutput Output_预留_12_3 = new YKOutput(12, 3, "预留");
        public static YKOutput Output_预留_12_4 = new YKOutput(12, 4, "预留");
        public static YKOutput Output_预留_12_5 = new YKOutput(12, 5, "预留");
        public static YKOutput Output_预留_12_6 = new YKOutput(12, 6, "预留");
        public static YKOutput Output_预留_12_7 = new YKOutput(12, 7, "预留");

        public static YKOutput Output_预留_13_0 = new YKOutput(13, 0, "预留");
        public static YKOutput Output_预留_13_1 = new YKOutput(13, 1, "预留");
        public static YKOutput Output_预留_13_2 = new YKOutput(13, 2, "预留");
        public static YKOutput Output_预留_13_3 = new YKOutput(13, 3, "预留");
        public static YKOutput Output_预留_13_4 = new YKOutput(13, 4, "预留");
        public static YKOutput Output_左下层涂脂开始 = new YKOutput(13, 5, "左下层涂脂开始",true);
        public static YKOutput Output_左上层涂脂开始 = new YKOutput(13, 6, "左上层涂脂开始",true);
        public static YKOutput Output_右点胶开始 = new YKOutput(13, 7, "右点胶开始",true);

        public static YKOutput Output_红灯 = new YKOutput(14, 0, "红灯");
        public static YKOutput Output_黄灯 = new YKOutput(14, 1, "黄灯");
        public static YKOutput Output_绿灯 = new YKOutput(14, 2, "绿灯");
        public static YKOutput Output_蜂鸣器 = new YKOutput(14, 3, "蜂鸣器");
        public static YKOutput Output_日光灯 = new YKOutput(14, 4, "日光灯");
        public static YKOutput Output_预留_14_5 = new YKOutput(14, 5, "预留");
        public static YKOutput Output_预留_14_6 = new YKOutput(14, 6, "预留");
        public static YKOutput Output_预留_14_7 = new YKOutput(14, 7, "预留");

        public static YKOutput Output_预留_15_0 = new YKOutput(15, 0, "预留");
        public static YKOutput Output_预留_15_1 = new YKOutput(15, 1, "预留");
        public static YKOutput Output_预留_15_2 = new YKOutput(15, 2, "预留");
        public static YKOutput Output_预留_15_3 = new YKOutput(15, 3, "预留");
        public static YKOutput Output_预留_15_4 = new YKOutput(15, 4, "预留");
        public static YKOutput Output_预留_15_5 = new YKOutput(15, 5, "预留");
        public static YKOutput Output_预留_15_6 = new YKOutput(15, 6, "预留");
        public static YKOutput Output_UV灯开关 = new YKOutput(15, 7, "UV灯开关");
        public static YKOutput[] Output_载板顶升原位阀 = new YKOutput[]
        {
            MainData.Output_左外壳载板上下原点阀, MainData.Output_左镜头载板上下原点阀,
            MainData.Output_右半成品载板上下原点阀, MainData.Output_右后盖载板上下原点阀,
       };

        public static YKOutput[] Output_载板顶升动点阀 = new YKOutput[]
        {
            MainData.Output_左外壳载板上下动点阀, MainData.Output_左镜头载板上下动点阀,
            MainData.Output_右半成品载板上下动点阀, MainData.Output_右后盖载板上下动点阀,
        };

        #region 双作用气缸操作对象
        public static DoubleOutPutCylOpe DCyl_左外壳载板上下 = new DoubleOutPutCylOpe(Output_左外壳载板上下原点阀, Output_左外壳载板上下动点阀, Input_左外壳载板上下原点, Input_左外壳载板上下动点, "下降", "上升");
        public static DoubleOutPutCylOpe DCyl_左镜头载板上下 = new DoubleOutPutCylOpe(Output_左镜头载板上下原点阀, Output_左镜头载板上下动点阀, Input_左镜头载板上下原点, Input_左镜头载板上下动点, "下降", "上升");
        public static DoubleOutPutCylOpe DCyl_G1前搬运 = new DoubleOutPutCylOpe(Output_G1前搬运原点阀, Output_G1前搬运动点阀, Input_G1前搬运原点, Input_G1前搬运动点, "缩回", "伸出");
        public static DoubleOutPutCylOpe DCyl_G1后搬运 = new DoubleOutPutCylOpe(Output_G1后搬运原点阀, Output_G1后搬运动点阀, Input_G1后搬运原点, Input_G1后搬运动点, "缩回", "伸出");
        public static DoubleOutPutCylOpe DCyl_NG搬运 = new DoubleOutPutCylOpe(Output_NG搬运原点阀, Output_NG搬运动点阀, Input_NG搬运原点, Input_NG搬运动点, "缩回", "伸出");
        public static DoubleOutPutCylOpe DCyl_右半成品载板上下 = new DoubleOutPutCylOpe(Output_右半成品载板上下原点阀, Output_右半成品载板上下动点阀, Input_右半成品载板上下原点, Input_右半成品载板上下动点, "下降", "上升");
        public static DoubleOutPutCylOpe DCyl_右后盖载板上下 = new DoubleOutPutCylOpe(Output_右后盖载板上下原点阀, Output_右后盖载板上下动点阀, Input_右后盖载板上下原点, Input_右后盖载板上下动点, "下降", "上升");
        public static DoubleOutPutCylOpe DCyl_左上料松夹 = new DoubleOutPutCylOpe(Output_左上料松夹原点阀, Output_左上料松夹动点阀, Input_左上料松夹原点, Input_左上料松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_左下层擦脂 = new DoubleOutPutCylOpe(Output_左下层擦脂原点阀, Output_左下层擦脂动点阀, Input_左下层擦脂原点, Input_左下层擦脂动点, "缩回", "伸出");
        public static DoubleOutPutCylOpe DCyl_左供珠上下 = new DoubleOutPutCylOpe(Output_左供珠上下原点阀, Output_左供珠上下动点阀, Input_左供珠上下原点, Input_左供珠上下动点, "下降", "上升");
        public static DoubleOutPutCylOpe DCyl_左组装松夹 = new DoubleOutPutCylOpe(Output_左组装松夹原点阀, Output_左组装松夹动点阀, Input_左组装松夹原点, Input_左组装松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_左组装旋转 = new DoubleOutPutCylOpe(Output_左组装旋转原点阀, Output_左组装旋转动点阀, Input_左组装旋转原点, Input_左组装旋转动点, "正转", "反转");
        public static DoubleOutPutCylOpe DCyl_左上层擦脂 = new DoubleOutPutCylOpe(Output_左上层擦脂原点阀, Output_左上层擦脂动点阀, Input_左上层擦脂原点, Input_左上层擦脂动点, "缩回", "伸出");
        public static DoubleOutPutCylOpe DCyl_左搬右上下 = new DoubleOutPutCylOpe(Output_左搬右上下原点阀, Output_左搬右上下动点阀, Input_左搬右上下原点, Input_左搬右上下动点, "上升", "下降");
        public static DoubleOutPutCylOpe DCyl_左搬右松夹 = new DoubleOutPutCylOpe(Output_左搬右松夹原点阀, Output_左搬右松夹动点阀, Input_左搬右松夹原点, Input_左搬右松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_右上下料松夹 = new DoubleOutPutCylOpe(Output_右上下料松夹原点阀, Output_右上下料松夹动点阀, Input_右上下料松夹原点, Input_右上下料松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_右后盖翻转松夹 = new DoubleOutPutCylOpe(Output_右后盖翻转松夹原点阀, Output_右后盖翻转松夹动点阀, Input_右后盖翻转松夹原点, Input_右后盖翻转松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_右后盖翻转进退 = new DoubleOutPutCylOpe(Output_右后盖翻转进退原点阀, Output_右后盖翻转进退动点阀, Input_右后盖翻转进退原点, Input_右后盖翻转进退动点, "缩回", "伸出");
        public static DoubleOutPutCylOpe DCyl_右后盖翻转上下 = new DoubleOutPutCylOpe(Output_右后盖翻转上下原点阀, Output_右后盖翻转上下动点阀, Input_右后盖翻转上下原点, Input_右后盖翻转上下动点, "上升", "下降");
        public static DoubleOutPutCylOpe DCyl_右后盖翻转旋转 = new DoubleOutPutCylOpe(Output_右后盖翻转旋转原点阀, Output_右后盖翻转旋转动点阀, Input_右后盖翻转旋转原点, Input_右后盖翻转旋转动点, "正转", "反转");
        public static DoubleOutPutCylOpe DCyl_右接左松夹 = new DoubleOutPutCylOpe(Output_右接左松夹原点阀, Output_右接左松夹动点阀, Input_右接左松夹原点, Input_右接左松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_右供珠上下 = new DoubleOutPutCylOpe(Output_右供珠上下原点阀, Output_右供珠上下动点阀, Input_右供珠上下原点, Input_右供珠上下动点, "下降", "上升");
        public static DoubleOutPutCylOpe DCyl_右组装后盖松夹 = new DoubleOutPutCylOpe(Output_右组装后盖松夹原点阀, Output_右组装后盖松夹动点阀, Input_右组装后盖松夹原点, Input_右组装后盖松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_右组装松夹 = new DoubleOutPutCylOpe(Output_右组装松夹原点阀, Output_右组装松夹动点阀, Input_右组装松夹原点, Input_右组装松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_右组装顶升 = new DoubleOutPutCylOpe(Output_右组装顶升原点阀, Output_右组装顶升动点阀, Input_右组装顶升原点, Input_右组装顶升动点, "下降", "上升");
        public static DoubleOutPutCylOpe DCyl_右擦胶 = new DoubleOutPutCylOpe(Output_右擦胶原点阀, Output_右擦胶动点阀, Input_右擦胶原点, Input_右擦胶动点, "缩回", "伸出");
        public static DoubleOutPutCylOpe DCyl_右固化松夹 = new DoubleOutPutCylOpe(Output_右固化松夹原点阀, Output_右固化松夹动点阀, Input_右固化松夹原点, Input_右固化松夹动点, "松开", "夹紧");
        public static DoubleOutPutCylOpe DCyl_右固化顶升 = new DoubleOutPutCylOpe(Output_右固化顶升原点阀, Output_右固化顶升动点阀, Input_右固化顶升原点, Input_右固化顶升动点, "下降", "上升");
        public static DoubleOutPutCylOpe DCyl_右固化检验进退 = new DoubleOutPutCylOpe(Output_右固化检验进退原点阀, Output_右固化检验进退动点阀, Input_右固化检验进退原点, Input_右固化检验进退动点, "缩回", "伸出");
        public static DoubleOutPutCylOpe DCyl_右半成品翻转松夹 = new DoubleOutPutCylOpe(Output_右半成品翻转松夹原点阀, Output_右半成品翻转松夹动点阀, Input_右半成品翻转松夹原点, Input_右半成品翻转松夹动点, "松开", "夹紧");
        #endregion

        // IO模块 输出
        public static void WriteAllOutput()
        {
            //先清零
            for (int port = 0; port <= Logic.nOutputPort.Length - 1; port++)
            {
                Logic.nOutputPort[port] = 0;
            }
            //再赋值
            for (int port = 0; port <= Logic.nOutputPort.Length - 1; port++)
            {
                for (int iobit = 0; iobit <= 7; iobit++)
                {
                    Logic.nOutputPort[port] += Logic.OutputBit[port, iobit] << iobit;
                }
            }
            //再比较，有数据更新，就重新写入数据
            for (int port = 0; port <= Logic.nOutputPort.Length - 1; port++)
            {
                if (Logic.nOutputPort[port] != Logic.nOldOutputPort[port])
                {
                    if (port == 13)
                    {
                        //00011111（屏蔽第6、7、8位：左下层涂脂开始/左上层涂脂开始/右点胶开始由运动卡插补缓冲按位写）转化成10进制数，为 31
                        MainData.MotionCard0.YkWriteDOMask((uint)port, 31, (byte)Logic.nOutputPort[port]);
                        Logic.nOldOutputPort[port] = Logic.nOutputPort[port];
                    }
                    else
                    {
                        MainData.MotionCard0.YkWriteDO((uint)port, (byte)Logic.nOutputPort[port]);
                        Logic.nOldOutputPort[port] = Logic.nOutputPort[port];
                    }



                }
            }
        }
    }
}
