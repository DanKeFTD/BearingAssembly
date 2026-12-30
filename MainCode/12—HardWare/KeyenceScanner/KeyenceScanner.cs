using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Keyence.AutoID.SDK;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.Net.NetworkInformation;


namespace AttachMachine.HardWare
{
    public class KeyenceScanner
    {
        //读码器 访问器
        private ReaderAccessor m_reader;
        //读码器 搜索器
        private ReaderSearcher m_searcher;
        //遍历/访问结果
        List<NicSearchResult> m_nicList;

        [Description("扫码枪连接网口的IP地址")]
        public string m_PCIpAddress = "";
        [Description("扫码枪的IP地址")]
        public string m_IpAddress = "";
        [Description("扫码枪的端口号")]
        public int m_Port = 0;

        [Description("PC网口的索引号")]
        public int m_nIndex = -1;

        private Ping m_Ping = null;

        public LiveviewForm m_LiveviewForm = null;
        public bool m_Connected = false;
        public string m_ReceivedData = "";

        private List<string> m_ListReaderIP = new List<string>();

        //delegateUserControl is for controlling UserControl from other threads.
        private delegate void delegateUserControl(string str);

        public KeyenceScanner()
        {
            m_Ping = new Ping();
            m_Connected = false;
            //m_reader = new ReaderAccessor();
            //m_searcher = new ReaderSearcher();
            m_nicList = new List<NicSearchResult>();
        }


        /// <summary>
        /// 根据IP地址 搜索扫码枪
        /// </summary>
        /// <param name="IpAddress"></param>
        /// <returns></returns>
        public bool Connect(Control cont,int TimeoutMs)
        {
            m_nicList.Clear();
            m_Connected = false;

            m_reader = new ReaderAccessor();
            m_searcher = new ReaderSearcher();

            try
            {
                //遍历 电脑网口
                m_nicList = m_searcher.ListUpNic();
                if(m_nicList.Count == 0)
                {
                    m_Connected = false;
                    return false;
                }
                //（1）判断PC的本地IP地址是否设置正确
                for (int i = 0; i < m_nicList.Count; i++)
                {
                    if (m_nicList[i].NicIpAddr == m_PCIpAddress)  //与指定电脑IP地址比较
                    {
                        m_nIndex = i;
                        break;
                    }
                }
                //没有遍历到 设定的电脑网口IP(几乎不可能)
                if (m_nIndex == -1)
                {
                    m_Connected = false;
                    return false;
                }

                //（2）根据 电脑端IP地址 搜索读码器
                //m_searcher.IsSearching is true while searching readers.
                if (m_searcher.IsSearching)
                {
                    m_Connected = false;
                    return false;
                }
                //(3) 先Ping一次，Ping通以后进行连接
                PingReply reply = m_Ping.Send(m_IpAddress, 1000);
                if (reply.Status == IPStatus.Success)
                {
                    //直接选定PC网口，不去search
                    m_searcher.SelectedNicSearchResult = m_nicList[m_nIndex];  //PC网口IP地址

                    //不去(4)search
                    //Start searching readers.开始搜索读码器。.耗时操作，异步执行指定委托
                    //m_searcher.Start((res) =>
                    //{
                    //    //Define searched actions here.Defined actions work asynchronously(异步).
                    //    //"SearchListUp" works when a reader was searched.
                    //    cont.BeginInvoke(new delegateUserControl(SearchListUp), res.IpAddress);
                    //});

                    //超时判断
                    //System.Threading.Thread.Sleep(TimeoutMs); 
                    //if (m_ListReaderIP.Count == 0)
                    //{
                    //    return false;
                    //}
                    //(5)比较IP地址
                    //bool bCompare = false;
                    //for (int i = 0; i < m_ListReaderIP.Count; i++)
                    //{
                    //    if (m_ListReaderIP[i] == m_IpAddress)   //
                    //    {
                    m_reader.IpAddress = m_IpAddress;    //将reader的属性IpAddress赋值，reader才能正常使用
                    m_reader.Connect((data) =>
                    {
                            //Define received data actions here.Defined actions work asynchronously.
                            //"ReceivedDataWrite" works when reading data was received.
                            cont.BeginInvoke(new delegateUserControl(ReceivedDataWrite), Encoding.ASCII.GetString(data));
                    });
                    //        bCompare = true;
                    //        break;
                    //    }
                    //}
                    //if (bCompare == false)
                    //{
                    //    m_Connected = false;
                    //    return false;
                    //}
                    m_Connected = true;
                    return true;
                }
                else
                {
                    m_Connected = false;
                    return false;
                }
            }
            catch
            {
                m_Connected = false;
                return false;
            }
        }

        /// <summary>
        /// 断开连接的时候，要彻底释放读码器
        /// </summary>
        public void Close()
        {
            m_Connected = false;
            if (m_reader != null)
            {
                m_reader.Dispose();
            }
            if (m_searcher != null)
            {
                m_searcher.Dispose();
            }
            if (m_LiveviewForm != null)
            {
                m_LiveviewForm.Dispose();
            }
        }

        /// <summary>
        /// 实时显示扫码窗口图像
        /// </summary>
        /// <param name="lvForm"></param>
        /// <returns></returns>
        public bool LiveView(LiveviewForm lvForm)
        {
            try
            {
                //Stop liveview.
                lvForm.EndReceive();
                //Set ip address of liveview.
                lvForm.IpAddress = m_IpAddress;
                //Start liveview.
                lvForm.BeginReceive();            
                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 停止图像显示
        /// </summary>
        /// <param name="lvForm"></param>
        /// <returns></returns>
        public bool StopLiveView(LiveviewForm lvForm)
        {
            try
            {
                //Stop liveview.
                lvForm.EndReceive();
                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 触发扫码（触发以后，如果没有识别到结果，会一直重复扫码）
        /// </summary>
        public void Trigger(out string Code,int TimeOutMs)
        {
            //ExecCommand("command")is for sending a command and getting a command response.
            //ReceivedData =("[" + m_reader.IpAddress + "][" + DateTime.Now + "]" + receivedData);
            string ReceivedData = m_reader.ExecCommand("LON",TimeOutMs);

            if (ReceivedData.Length > 2)   //有可能 识别不出码号
            {
                //去除尾部的换行符
                string strDecCode = ReceivedData.Substring(0, ReceivedData.Length - 1);
                Code = strDecCode;

                ////将“十进制的字符串码号”转化为“十进制的整数”
                //int nDecCode = Convert.ToInt32(strDecCode);
                ////将“十进制的整数”转化为“十六进制的字符串码号”
                //string strHexCode = Convert.ToString(nDecCode, 16);
                //if (strHexCode.Length == 8)
                //{
                //    Code = "0" + strHexCode;
                //}
                //else if (strHexCode.Length == 7)
                //{
                //    Code = "00" + strHexCode;
                //}
                //else if (strHexCode.Length == 6)
                //{
                //    Code = "000" + strHexCode;
                //}
                //else
                //{
                //    Code = "0000";
                //}
            }
            else
            {
                Code = "0000";
            }
        }

        /// <summary>
        /// 停止扫码
        /// </summary>
        public void StopTrigger()
        {
            //ExecCommand("command")is for sending a command and getting a command response.
            string ReceivedData = m_reader.ExecCommand("LOFF");
        }


        /// <summary>
        /// 扫码识别到结果，响应事件(可以放在外部)
        /// </summary>
        /// <param name="receivedData"></param>
        private void ReceivedDataWrite(string receivedData)
        {
            string str = ("[" + m_reader.IpAddress + "][" + DateTime.Now + "]" + receivedData);
            m_ReceivedData = receivedData;
        }

        /// <summary>
        /// 获取最近一次的反馈结果
        /// </summary>
        /// <returns></returns>
        public string GetReceivedData()
        {
            return m_ReceivedData;
        }


        private void SearchListUp(string ip)
        {
            int a = 0;
            if (ip != "")
            {
                a++;
                m_ListReaderIP.Add(ip);
           
                return;
            }
            else
            {
              
            }
        }



        private string DecStringToHexString(string str)
        {
            //去掉空格
            str = str.Replace(" ", "");
            //将字符串转换成字节数组。
            byte[] buffer = Encoding.ASCII.GetBytes(str);
            //定义一个string类型的变量，用于存储转换后的值。
            string result = string.Empty;
            for (int i = 0; i < buffer.Length; i++)
            {
                //将每一个字节数组转换成16进制的字符串。
                result += Convert.ToString(buffer[i], 16);
            }
            return result;
        }

    }
}
