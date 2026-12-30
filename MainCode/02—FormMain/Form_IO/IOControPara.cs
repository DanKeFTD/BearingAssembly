using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{

    /// <summary>
    /// 该类为自动生成IO界面参数类
    /// </summary>
    class IOControPara
    {
        public const int ColRowCount = 8;  //一列几行根据是IO是8位还是16位置

        public int ControlWidth = 180;   //控件宽度
        public int ControlHeight = 23;   //控件高度

        public int DisUPDowRowDis = 100;  //两大行之间的间距

        public int RowGap = 5;      //相临左右控件行距
        public int ColCap = 10;     //相临上下控件列距

        public int PanelWidth = 0;  //Panel宽度

        //排列方式 一行几列
        public int Col = 5;          //一行有几个列数
        
        public int indexCol = 0;     //位置序号，根据IO获取
        public int indexRow = 0;

        public int startX = 30;      //控件起始位置
        public int startY = 30;

        public int NewStartX = 0;    //计算得到为控件的locate位置
        public int NewStartY = 0;

        public int PortNo = 0;       //位置序号

        public void  GetLocatePos(ref int X,ref int Y)
        {
            GetStartX(PanelWidth);

            int CurRow = indexCol / Col;

            if (PortNo >= Col)
            {

                NewStartY = startY + CurRow * ((ColRowCount - 1) * (ControlHeight + RowGap) + DisUPDowRowDis);
                indexCol = indexCol - Col * CurRow;
            }
            else
            {
                NewStartY = startY;
            }

            X = indexCol * (ControlWidth + ColCap) + NewStartX;
            Y = indexRow * (ControlHeight + RowGap) + NewStartY;

        }

        public void GetStartX(int PanelWidth)
        {

            int controALlWidth = ControlWidth * Col + (Col - 1) * ColCap;

            NewStartX = (PanelWidth - controALlWidth) / 2 < 0 ? 20 : (PanelWidth - controALlWidth) / 2;
        }


        public void GetAxisLocatePos(ref int X, ref int Y)
        {
            GetStartX(PanelWidth);

            int CurRow = indexCol / Col;
            int CurCol=  indexCol % Col;

            NewStartY = startY + CurRow * (ControlHeight + RowGap + DisUPDowRowDis);

            X = CurCol * (ControlWidth + ColCap) + NewStartX;
            Y = indexRow * (ControlHeight + RowGap) + NewStartY;

        }

        public IOControPara()
        { 
        }

    }
}
