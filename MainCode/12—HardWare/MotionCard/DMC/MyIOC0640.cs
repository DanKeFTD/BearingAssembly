using MotionCardDll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using csLTDMC;

namespace MotionCard.IOC
{
    public class MyIOC0640
    {
        public int m_CardNo = -1;

        public MyIOC0640()
        {

        }

        public MyIOC0640(int CardNo)
        {
            m_CardNo = CardNo;
        }

        public bool Initial()
        {
            try
            {
                int CardNum = -1;
                CardNum = IOC0640.ioc_board_init();
                if (CardNum == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public void Close()
        {
            try
            {
                IOC0640.ioc_board_close();
            }
            catch
            {

            }
        }

        /// <summary>
        /// 读取全部输入信号    TemValue 0:有输出信号  1：无输出信号     Value：0:无输出信号  1：有输出信号
        /// </summary>
        /// <param name="Value"></param>
        /// <returns></returns>
        public bool ReadAllInput(ref int Value)
        {
            try
            {
                ushort m_PortNo = 0;
                int TemValue;
                TemValue = IOC0640.ioc_read_inport((ushort)m_CardNo, m_PortNo);
                Value = ~TemValue;
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 读取全部输输出信号  TemValue 0:有输出信号  1：无输出信号     Value：0:无输出信号  1：有输出信号
        /// </summary>
        /// <param name="Value"></param>
        /// <returns></returns>
        public bool ReadAllOutput(ref int Value)
        {

            try
            {
                ushort m_PortNo = 0;
                int TemValue = IOC0640.ioc_read_outport((ushort)m_CardNo, m_PortNo);
                Value = ~TemValue;
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 写 全部输输出信号   TemValue 0:有输出信号  1：无输出信号     Value：0:无输出信号  1：有输出信号
        /// </summary>
        /// <param name="Value"></param>
        /// <returns></returns>
        public uint WriteAllOutput(uint Value)
        {
            ushort m_PortNo = 0;
            try
            {
                uint TemValue = ~(uint)Value;
                return IOC0640.ioc_write_outport((ushort)m_CardNo, m_PortNo, TemValue);
            }
            catch
            {
                return 0;
            }
        } 
    }

    public class IOCInput : IInput
    {
        private static MyIOC0640 m_MotionCard = new MyIOC0640();
        public int m_nIOBit = 0;
        public IOCInput()
            : base()
        {

        }

        public IOCInput(MyIOC0640 MotionCard, int chanel)
        {
            m_MotionCard = MotionCard;
            m_nIOBit = chanel;
        }

        /// <summary>
        /// 读取单通道参数
        /// </summary>
        /// <returns></returns>
        public override int ReadInput()
        {
            int ret = -1;
            try
            {
                ret = IOC0640.ioc_read_inbit((ushort)m_MotionCard.m_CardNo, (UInt16)m_nIOBit);

                if (ret == 1)
                {
                    ret = 0;
                }
                else if (ret == 0)
                {
                    ret = 1;
                }

                return ret;
            }
            catch
            {
                return -1;
            }
        }

    }

    public class IOCOutput : IOutput
    {
        private MyIOC0640 m_MotionCard = new MyIOC0640();

        private int m_nIOBit = 0;
        public IOCOutput()
            : base()
        {

        }

        public IOCOutput(MyIOC0640 MotionCard, int chanel)
        {
            m_MotionCard = MotionCard;
            m_nIOBit = chanel;
        }

        /// <summary>
        /// 打开 单通道输出（使得“输出”有信号）
        /// </summary>
        /// <returns></returns>
        public override bool WriteOutputOn()
        {
            uint ret = 0;
            try
            {
                int OuputOn = 0;
                ret = IOC0640.ioc_write_outbit((ushort)m_MotionCard.m_CardNo, (ushort)m_nIOBit, OuputOn);
                return ret == 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        ///  关闭 单通道输出（使得“输出”无信号）
        /// </summary>
        /// <returns></returns>
        public override bool WriteOutputOff()
        {
            uint ret = 0;
            try
            {
                ushort OuputOff = 1;
                ret = IOC0640.ioc_write_outbit((ushort)m_MotionCard.m_CardNo, (ushort)m_nIOBit, OuputOff);
                return ret == 0;
            }
            catch { return false; }
        }

        /// <summary>
        /// 读取 单通道输出状态
        /// </summary>
        /// <returns></returns>
        public override int ReadOutput()
        {
            int ret = -1;
            try
            {
                ret = IOC0640.ioc_read_outbit((ushort)m_MotionCard.m_CardNo, (ushort)m_nIOBit);
                if (ret == 1)
                {
                    ret = 0;
                }
                else if (ret == 0)
                {
                    ret = 1;
                }
                return ret;
            }
            catch { return -1; }
        }


    }
}
