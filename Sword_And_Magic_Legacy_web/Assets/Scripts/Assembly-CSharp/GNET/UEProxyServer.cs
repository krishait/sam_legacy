using System;
using System.Net;
using System.Net.Sockets;
using UEEngine;
using UnityEngine;
using YunvaDirFlow;

namespace GNET
{
	public class UEProxyServer : MonoBehaviour
	{
		public static string proxyAddress;

		public static int proxyPort;

		private void Awake()
		{
			try
			{
				SDKMan.GetInstance().GetJavaObject().CallStatic("YvDirFlowInitWithAppId", "1000060", "SDKMan");
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.Message);
			}
			YvEventListenerManager.AddListener(YvListenerEven.onYvDirFlowStatus, (object obj) =>
			{
				string text = "流量状态：" + obj.ToString();
				UELogMan.LogError("流量状态:" + text);
			});
			YvEventListenerManager.AddListener(YvListenerEven.onYvDidStopServiceResp, (object obj) =>
			{
				string error = "结束代理：" + obj.ToString();
				UELogMan.LogError(error);
			});
			YvEventListenerManager.AddListener(YvListenerEven.onYvDidStartServiceResp, (object obj) =>
			{
				string error = "开启代理：" + obj.ToString();
				UELogMan.LogError(error);
			});
		}

		public static bool TryProxyConnect(string dstAddress, int dstPort, out TcpClient clientSocket)
		{
			proxyAddress = DirFlowData.AgentIP;
			proxyPort = DirFlowData.AGENT_SOCKS_PORT;
			bool result = true;
			clientSocket = null;
			try
			{
				IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(proxyAddress), proxyPort);
				clientSocket = new TcpClient();
				clientSocket.Client.ReceiveTimeout = 10000;
				clientSocket.Client.SendTimeout = 10000;
				clientSocket.Client.Connect(remoteEP);
				Shake_hands(clientSocket.Client);
				IPEndPoint destIp = new IPEndPoint(Dns.GetHostEntry(dstAddress).AddressList[0], dstPort);
				Protocol_Request(clientSocket.Client, destIp);
				UELogMan.LogError("UEProxyServer::代理服务器Socket连接成功");
			}
			catch (Exception ex)
			{
				result = false;
				UELogMan.LogError(ex.Message);
				UELogMan.LogError(string.Format("UEProxyServer::代理服务器Socket连接失败：{0}", ex.Message));
			}
			return result;
		}

		private static void Shake_hands(Socket socket)
		{
			socket.Send(new byte[3] { 5, 1, 0 });
			byte[] array = Receive(socket);
			switch (array[1])
			{
			default:
				throw new Exception("握手时异常");
			case 0:
				UELogMan.LogError("握手通过");
				break;
			case 2:
				throw new Exception("需要验证的代理服务器");
			}
		}

		private static byte[] Receive(Socket socket)
		{
			byte[] array = new byte[10];
			socket.Receive(array);
			return array;
		}

		private static void Protocol_Request(Socket socket, IPEndPoint destIp)
		{
			byte[] array = new byte[10] { 5, 1, 0, 1, 0, 0, 0, 0, 0, 0 };
			Array.Copy(destIp.Address.GetAddressBytes(), 0, array, 4, 4);
			Array.Copy(BitConverter.GetBytes(IPAddress.HostToNetworkOrder(destIp.Port)), 2, array, 8, 2);
			socket.Send(array);
			array = Receive(socket);
			if (array[1] == 0)
			{
				UELogMan.LogError("协议请求通过！");
				return;
			}
			throw new Exception("协议请求不通过");
		}
	}
}
