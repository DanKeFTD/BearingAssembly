using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cognex.DataMan.SDK;
using System.Threading;
using Cognex.DataMan.SDK.Discovery;
using Cognex.DataMan.SDK.Utils;
using System.IO;
using System.Xml;
using HalconDotNet;
using System.Runtime.InteropServices;




namespace AttachMachine.HardWare
{
    public class CognexScanner
    {
		//结果
		private ResultCollector _results =null;
		//上下文同步(在指定的线程上同步数据)
		private SynchronizationContext _syncContext = null;
		//网口设备发现
		private EthSystemDiscoverer _ethSystemDiscoverer = null;
		//串口设备发现
		private SerSystemDiscoverer _serSystemDiscoverer = null;
		//系统连接器
		private ISystemConnector _connector = null;
		//读码器 系统(根据 _connector 生成 _system)
		private DataManSystem _system = null;
		//设备列表
		private ListBox list_SystemInfo = null;
		//日志
		private GuiLogger _logger;
		//system 连接OK
		public bool _systemConnected = false;

		//读码器的 Ip地址 和 端口号
		public string m_IpAddress = "";
		public int m_Port = 0;
		//读码器的 串口号 和 波特率
		public string m_SerialPort = "";
		public int m_Baudrate = 0;

		//标志位
		public bool m_Connected = false;  //连接OK
		public bool m_WorkDone = false;   //扫码完成
		public bool m_GetImageDone = false;   //获取图像完成
		//自动运行标志位
		public bool m_AutoRun = false;    //自动流程中工作标志

		public int ImgWidth = 690;
		public int ImgHeight = 896;

		//图像
		public Image m_image = null;
		public Bitmap m_bitmap32wei = null;
		public HImage m_hImg = new HImage();  //halcon图像

		public List<Image> listImages = new List<Image>();      //查找框，二维码外部轮廓线
		public List<string> listImage_graphics = new List<string>();      //查找框，二维码外部轮廓线
		public List<string> listRunLog = new List<string>();              //运行日志
		public string strReadresult = "";                               //读取的字符串结果，包括“码号”、“等级”等信息
		public int result_id = -1;                                        //结果ID，依次按顺序排列
		public ResultTypes collected_results = ResultTypes.None;

	

		public CognexScanner()
        {
			_syncContext = WindowsFormsSynchronizationContext.Current;

			list_SystemInfo = new ListBox();

			//日志
			//_logger = new GuiLogger(tbLog, cbLoggingEnabled.Checked, ref _closing);

			// Create discoverers to discover ethernet and serial port systems.
			_ethSystemDiscoverer = new EthSystemDiscoverer();  //EtherCat
			_serSystemDiscoverer = new SerSystemDiscoverer();  //串口


			// Subscribe to the system discoved event.
			_ethSystemDiscoverer.SystemDiscovered += new EthSystemDiscoverer.SystemDiscoveredHandler(OnEthSystemDiscovered);
			_serSystemDiscoverer.SystemDiscovered += new SerSystemDiscoverer.SystemDiscoveredHandler(OnSerSystemDiscovered);
		}


		//释放所有资源
		public void  Close()
        {
			m_Connected = false;

			if (_system != null && _system.State == Cognex.DataMan.SDK.ConnectionState.Connected)
				_system.Disconnect();

			_ethSystemDiscoverer.Dispose();
			_ethSystemDiscoverer = null;

			_serSystemDiscoverer.Dispose();
			_serSystemDiscoverer = null;

			CleanupConnection();

			if ( _results != null )
			{
				_results.ClearCachedResults();
				_results = null;
			}
		}


		/// <summary>
		/// 连接读码器  Ip地址
		/// </summary>
		/// <param name="timeOutMs"> 超时时间 </param>
		/// <returns></returns>
		public bool Connect(int DisCoverTimeOutMs,int ConnectTimeOutMs)
        {
			//先清空列表
			list_SystemInfo.Items.Clear();
			m_Connected = false;
			try
			{
				// Ask the discoverers to start discovering systems.  遍历 读码器
				if (_ethSystemDiscoverer.IsDiscoveryInProgress || _serSystemDiscoverer.IsDiscoveryInProgress)
					return false;
				_ethSystemDiscoverer.Discover();
				_serSystemDiscoverer.Discover();
				//直接在这里延时，作为 超时判断   会不会阻塞？？？
				System.Threading.Thread.Sleep(DisCoverTimeOutMs);
				if (list_SystemInfo.Items.Count == 0)
                {
					return false;
				}
                for (int i = 0; i < list_SystemInfo.Items.Count; i++)
                {
                    var system_info = list_SystemInfo.Items[i];
                    if (system_info is EthSystemDiscoverer.SystemInfo)
                    {
                        EthSystemDiscoverer.SystemInfo eth_system_info = system_info as EthSystemDiscoverer.SystemInfo;
                        byte[] byteIp = eth_system_info.IPAddress.GetAddressBytes();
                        string strIpAddress = byteIp[0].ToString() + "." + byteIp[1].ToString() + "." + byteIp[2].ToString() + "." + byteIp[3].ToString();
                        int port = eth_system_info.Port;
                        if (strIpAddress == m_IpAddress && port == m_Port)   // Ip地址相同 ,端口号地址相同
                        {
                            EthSystemConnector conn = new EthSystemConnector(eth_system_info.IPAddress, eth_system_info.Port);
                            conn.UserName = "admin";
                            conn.Password = "";   //密码为空
                            _connector = conn;   //生成  系统连接器
                            break;
                        }
                    }
                    else if (system_info is SerSystemDiscoverer.SystemInfo)
                    {
                        SerSystemDiscoverer.SystemInfo ser_system_info = system_info as SerSystemDiscoverer.SystemInfo;
                        if (ser_system_info.PortName == m_SerialPort && ser_system_info.Baudrate == m_Baudrate)
                        {
                            SerSystemConnector conn = new SerSystemConnector(ser_system_info.PortName, ser_system_info.Baudrate);
                            _connector = conn;
                            break;
                        }
                    }

                }
                //没找到
                if (_connector == null)
				{
					return false;
				}

				//_logger.Enabled = cbLoggingEnabled.Checked;
				_connector.Logger = _logger;

				_system = new DataManSystem(_connector);    //生成  读码器系统
				_system.DefaultTimeout = 5000;

				// Subscribe to events that are signalled when the system is connected / disconnected.
				//系统连接完成事件
				_system.SystemConnected += new SystemConnectedHandler(OnSystemConnected);
				//系统断开完成事件
				_system.SystemDisconnected += new SystemDisconnectedHandler(OnSystemDisconnected);
				//系统在线事件
				_system.SystemWentOnline += new SystemWentOnlineHandler(OnSystemWentOnline);
				//系统离线事件
				_system.SystemWentOffline += new SystemWentOfflineHandler(OnSystemWentOffline);
				//保持在线回答丢失
				_system.KeepAliveResponseMissed += new KeepAliveResponseMissedHandler(OnKeepAliveResponseMissed);
				//数据转换事件
				_system.BinaryDataTransferProgress += new BinaryDataTransferProgressHandler(OnBinaryDataTransferProgress);
				//
				_system.OffProtocolByteReceived += new OffProtocolByteReceivedHandler(OffProtocolByteReceived);
				//自动响应事件
				_system.AutomaticResponseArrived += new AutomaticResponseArrivedHandler(AutomaticResponseArrived);

				//玉晶体：需要返回图像，（观察是否可以提升 数据返回的速度）
				// Subscribe to events that are signalled when the device sends auto-responses.  订阅当设备发送自动响应时发出信号的事件。
				ResultTypes requested_result_types = ResultTypes.ReadXml | ResultTypes.Image | ResultTypes.ImageGraphics;
				//ResultTypes requested_result_types = ResultTypes.ReadXml;
				//结果
				_results = new ResultCollector(_system, requested_result_types);
                //类似相机，外部注册“结果返回”
                //综合结果事件
                _results.ComplexResultCompleted += new ComplexResultCompletedEventHandler(Results_ComplexResultCompleted);
                //单个结果事件
                _results.SimpleResultDropped += new SimpleResultDroppedEventHandler(Results_SimpleResultDropped);

                //保持在线(如果用true, 会不会影响速度？)
                _system.SetKeepAliveOptions(true, 3000, 1000);
				//_system.SetKeepAliveOptions(cbEnableKeepAlive.Checked, 3000, 1000);
				_system.Connect();

				//直接在这里延时，作为 超时判断   会不会阻塞？？？
				System.Threading.Thread.Sleep(ConnectTimeOutMs);
				if (_system.State != Cognex.DataMan.SDK.ConnectionState.Connected)
                {
					return false;
                }

				try
				{
					_system.SetResultTypes(requested_result_types);
				}
				catch
				{ }
			}
			catch (Exception ex)
			{
				CleanupConnection();
				return false;
			}
			m_Connected = true;
			return true;
		}


		public void DisConnect()
        {
			try
			{
				m_Connected = false;

				if (_system == null || _system.State != Cognex.DataMan.SDK.ConnectionState.Connected)
					return;

				_system.Disconnect();

				CleanupConnection();

				_results.ClearCachedResults();
				_results = null;
			}
			finally
			{
				m_Connected = false;
			}
		}

		//触发扫码
		public bool TriggerON()
        {
			try
			{
				if(_system == null)
                {
					return false;
                }
				_system.SendCommand("TRIGGER ON");
				return true ;
			}
			catch (Exception ex)
			{
				return false;
			}
		}

		public bool TriggerOFF()
		{
			try
			{
				if (_system == null)
				{
					return false;
				}
				_system.SendCommand("TRIGGER OFF");
				return true;
			}
			catch (Exception ex)
			{
				return false;
			}
		}


		public ResultCollector GetResultCollector()
        {
			if(_results !=null)
			{
				return _results;
		    }
			return null;
        }

		public DataManSystem GetDataManSystem()
        {
			if (_system != null)
			{
				return _system;
			}
			return null;
		}



		/// <summary>
		/// 结果响应事件方法
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Results_ComplexResultCompleted(object sender, ComplexResult e)
		{
			//清空全部数据
			listImages.Clear();
			listImage_graphics.Clear();
			strReadresult = null;
		    result_id = -1;
			collected_results = ResultTypes.None;
			m_image = null;  //清空

			foreach (var simple_result in e.SimpleResults)
			{
				collected_results |= simple_result.Id.Type;    //按位或运算 ，然后赋值

				//玉晶 ：需要接收图像
				switch (simple_result.Id.Type)
				{
					case ResultTypes.Image:
                        m_image = ImageArrivedEventArgs.GetImageFromImageBytes(simple_result.Data);
						if (m_image != null)
						{
							listImages.Add(m_image);
							m_bitmap32wei = Gui.ResizeImageToBitmap(m_image, m_image.Size);

							m_hImg.Dispose();
						    HImageConvertFromBitmap32(m_bitmap32wei,ref m_hImg);
							m_hImg = m_hImg.Rgb1ToGray();
						}
                        break;
					case ResultTypes.ImageGraphics:
						listImage_graphics.Add(simple_result.GetDataAsString());
						break;

					case ResultTypes.ReadXml:
						strReadresult = GetReadStringFromResultXml(simple_result.GetDataAsString());
						result_id = simple_result.Id.Id;
						break;

					case ResultTypes.ReadString:
						strReadresult = simple_result.GetDataAsString();
						result_id = simple_result.Id.Id;
						break;
				}
			}
			if(m_AutoRun)
            {
				m_AutoRun = false;
				m_WorkDone = true;   //扫码完成
				m_GetImageDone = true;   //获取图像完成
			}
        }

		/// <summary>
		/// 单个结果 响应事件（使用了外部注册）
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Results_SimpleResultDropped(object sender, SimpleResult e)
		{
			ReportDroppedResult(e);
		}

		private void ReportDroppedResult(SimpleResult result)
		{
			AddListItem(string.Format("Partial result dropped: {0}, id={1}", result.Id.Type.ToString(), result.Id.Id));
		}



		#region Device Discovery Events

		private void OnEthSystemDiscovered(EthSystemDiscoverer.SystemInfo systemInfo)
		{
			list_SystemInfo.Items.Add(systemInfo);

			//_syncContext.Post(new SendOrPostCallback(delegate
			//		{
			//			listBoxDetectedSystems.Items.Add(systemInfo);
			//		}), 
			//		null);
		}

		private void OnSerSystemDiscovered(SerSystemDiscoverer.SystemInfo systemInfo)
		{
			list_SystemInfo.Items.Add(systemInfo);

           // _syncContext.Post(new SendOrPostCallback(delegate(object state)
			        //{
           //             //listBoxDetectedSystems.Items.Add(systemInfo);

           //         }),
           //         null);
        }

		#endregion

		#region Device Events  

		private void OnSystemConnected(object sender, EventArgs args)
		{
			_systemConnected = true;

			AddListItem("System connected");
		}

		private void OnSystemDisconnected(object sender, EventArgs args)
		{
			_systemConnected = false;
			AddListItem("System Disconnected");
		}

		private void OnKeepAliveResponseMissed(object sender, EventArgs args)
		{
			AddListItem("Keep-alive response missed");
			//_syncContext.Post(
			//	delegate
			//	{
			//		AddListItem("Keep-alive response missed");
			//	},
			//	null);
		}

		private void OnSystemWentOnline(object sender, EventArgs args)
		{
			AddListItem("System went online");
			//_syncContext.Post(
			//	delegate
			//	{
			//		AddListItem("System went online");
			//	},
			//	null);
		}

		private void OnSystemWentOffline(object sender, EventArgs args)
		{
			AddListItem("System went online");
			//_syncContext.Post(
			//	delegate
			//	{
			//		AddListItem("System went offline");
			//	},
			//	null);
		}

		private void OnBinaryDataTransferProgress(object sender, BinaryDataTransferProgressEventArgs args)
		{
			Log("OnBinaryDataTransferProgress", string.Format("{0}: {1}% of {2} bytes (Type={3}, Id={4})", args.Direction == TransferDirection.Incoming ? "Receiving" : "Sending", args.TotalDataSize > 0 ? (int)(100 * (args.BytesTransferred / (double)args.TotalDataSize)) : -1, args.TotalDataSize, args.ResultType.ToString(), args.ResponseId));
		}

		private void Log(string function, string message)
		{
			if (_logger != null)
				_logger.Log(function, message);
		}

		private void OffProtocolByteReceived(object sender, OffProtocolByteReceivedEventArgs args)
		{
			Log("OffProtocolByteReceived", string.Format("{0}", (char)args.Byte));
		}

		private void AutomaticResponseArrived(object sender, AutomaticResponseArrivedEventArgs args)
		{
			Log("AutomaticResponseArrived", string.Format("Type={0}, Id={1}, Data={2} bytes", args.DataType.ToString(), args.ResponseId, args.Data != null ? args.Data.Length : 0));
		}

		#endregion

		#region Auxiliary Methods  辅助方法

		private void CleanupConnection()
		{
			if (null != _system)
			{
				_system.SystemConnected -= OnSystemConnected;
				_system.SystemDisconnected -= OnSystemDisconnected;
				_system.SystemWentOnline -= OnSystemWentOnline;
				_system.SystemWentOffline -= OnSystemWentOffline;
				_system.KeepAliveResponseMissed -= OnKeepAliveResponseMissed;
				_system.BinaryDataTransferProgress -= OnBinaryDataTransferProgress;
				_system.OffProtocolByteReceived -= OffProtocolByteReceived;
				_system.AutomaticResponseArrived -= AutomaticResponseArrived;
			}

			_connector = null;
			_system = null;
		}

		private string GetReadStringFromResultXml(string resultXml)
		{
			try
			{
				XmlDocument doc = new XmlDocument();

				doc.LoadXml(resultXml);

				XmlNode full_string_node = doc.SelectSingleNode("result/general/full_string");

				if (full_string_node != null && _system != null && _system.State == Cognex.DataMan.SDK.ConnectionState.Connected)
				{
					XmlAttribute encoding = full_string_node.Attributes["encoding"];
					if (encoding != null && encoding.InnerText == "base64")
					{
						if (!string.IsNullOrEmpty(full_string_node.InnerText))
						{
							byte[] code = Convert.FromBase64String(full_string_node.InnerText);
							return _system.Encoding.GetString(code, 0, code.Length);
						}
						else
						{
							return "";
						}
					}

					return full_string_node.InnerText;
				}
			}
			catch
			{
			}

			return "";
		}

		private void AddListItem(string item)
		{
			listRunLog.Add(item);
			if (listRunLog.Count > 500)
			{
				listRunLog.RemoveAt(0);
			}

            //lock (_listAddItemLock)
            //{
            //    listBox1.Items.Add(item);

            //    if (listBox1.Items.Count > 500)
            //        listBox1.Items.RemoveAt(0);

            //    if (listBox1.Items.Count > 0)
            //        listBox1.SelectedIndex = listBox1.Items.Count - 1;
            //}
        }

		#endregion


		//把Image转化为byte[]：
		private static byte[] ImageToByte(Image image)
		{
			MemoryStream ms = new MemoryStream();
			if (image == null)
				return new byte[ms.Length];
			image.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
			byte[] BPicture = new byte[ms.Length];
			BPicture = ms.GetBuffer();
			return BPicture;
		}



		//IntPtr转byte[]
		//byte[] ys = new byte[yLength];
		//Marshal.Copy(y, ys, 0, yLength);

		//byte[]转换为Intptr (方法一)
		public static IntPtr BytesToIntptr(byte[] bytes)
		{
			int size = bytes.Length;
			IntPtr buffer = Marshal.AllocHGlobal(size);
			try
			{
				Marshal.Copy(bytes, 0, buffer, size);
				return buffer;
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}
		}


		private void HImageConvertFromBitmap32(Bitmap bmp,ref HImage ho_Image)
		{
			ho_Image.GenEmptyObj();
			try
			{
				unsafe
				{
					//锁定内存
					System.Drawing.Imaging.BitmapData bmpData = bmp.LockBits(new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
					//图像转化
					ho_Image.GenImageInterleaved(bmpData.Scan0, "bgrx", bmp.Width, bmp.Height, -1, "byte", bmp.Width, bmp.Height, 0, 0, -1, 0);
					//解锁内存（此处如果不解锁，会导致内存溢出）
					bmp.UnlockBits(bmpData);
				}
			}
            catch
            {

            }
			finally
            {

            }
		}


	}
}
