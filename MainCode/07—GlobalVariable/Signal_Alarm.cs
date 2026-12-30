namespace AttachMachine
{
    public class Alarm
    {
        public static bool 仓储门未关好报警 = false;
        public static bool  [] 轴未到位报警 = new bool[100];
        public static string []  轴未到位报警内容 = new string[100];

        //=================轴报警信号==================
        public static bool[] Axis报警 = new bool[100];  
        public static bool[] Axis正限位报警 = new bool[100];
        public static bool[] Axis负限位报警 = new bool[100];
        public static bool[] Axis使能报警 = new bool[100];

    }
}
