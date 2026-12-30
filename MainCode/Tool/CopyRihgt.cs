using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
namespace AttachMachine
{
    class CopyRihgt
    {
        [DllImport(@"CopyRight.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl, EntryPoint = "ReadLevelStu")]
        public static extern int ReadLevelStu(ref int levelEnaArr, ref int DateSpanArr, ref int Sn);

        [DllImport(@"CopyRight.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl, EntryPoint = "WritePw")]
        public static extern int WritePw(int level, byte[] Pw);

        public static int[] LevelEna = new int[10];
        public static int[] DateSpan = new int[10];
        public static int Sn = 0;
        public static int UseLevelNum=-1;

    }
}
