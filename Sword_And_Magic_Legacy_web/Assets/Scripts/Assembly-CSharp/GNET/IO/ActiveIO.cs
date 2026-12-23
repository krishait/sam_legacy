using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UEEngine;

namespace GNET.IO
{
	public class ActiveIO
	{
		private enum Type
		{
			STREAM = 0,
			DGRAM = 1
		}

		private const int SO_SENDBUF = 65535;

		private const int SO_RECVBUF = 65535;

		private NetSession assoc_session;

		private static bool _UseProxyServer;

		private ActiveIO(Socket ssc, IPEndPoint sa, NetSession session)
		{
			(assoc_session = session).InitSession();
			try
			{
				NetSession netSession = (NetSession)assoc_session.Clone();
				netSession.setPeerAddress(sa);
				PollIO.register(new StreamIO(ssc, netSession));
			}
			catch (SocketException ex)
			{
				UELogMan.LogError(string.Format("Connect failed, error code {0}", ex.ErrorCode));
				UELogMan.LogError(ex.StackTrace);
				UELogMan.LogError(ex.Message);
				if (ssc != null)
				{
					ssc.Close();
				}
				assoc_session.OnClose();
				assoc_session = null;
			}
			catch (Exception ex2)
			{
				UELogMan.LogError(ex2.StackTrace);
				UELogMan.LogError(ex2.Message);
				if (ssc != null)
				{
					ssc.Close();
				}
				assoc_session.OnClose();
				assoc_session = null;
			}
		}

		private ActiveIO(Socket ssc, NetSession session, string hostName, int port)
		{
			(assoc_session = session).InitSession();
			try
			{
				NetSession netSession = (NetSession)assoc_session.Clone();
				netSession.setPeerAddress((IPEndPoint)ssc.RemoteEndPoint);
				PollIO.register(new StreamIO(ssc, netSession));
			}
			catch (SocketException ex)
			{
				UELogMan.LogError(string.Format("Connect failed, error code {0}", ex.ErrorCode));
				UELogMan.LogError(ex.StackTrace);
				UELogMan.LogError(ex.Message);
				if (ssc != null)
				{
					ssc.Close();
				}
				assoc_session.OnClose();
				assoc_session = null;
			}
			catch (Exception ex2)
			{
				UELogMan.LogError(ex2.StackTrace);
				UELogMan.LogError(ex2.Message);
				if (ssc != null)
				{
					ssc.Close();
				}
				assoc_session.OnClose();
				assoc_session = null;
			}
		}

		public bool IsNetSessionValid()
		{
			return assoc_session != null;
		}

		private ActiveIO(NetSession session, string hostName, int port)
		{
			(assoc_session = session).InitSession();
#if UNITY_WEBGL && !UNITY_EDITOR
			try
			{
				NetSession netSession = (NetSession)assoc_session.Clone();
				netSession.setPeerAddress(new IPEndPoint(IPAddress.Loopback, port));
				PollIO.register(new WebSocketStreamIO(hostName, port, netSession));
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.Message);
				assoc_session.OnClose();
				assoc_session = null;
			}
#endif
		}

		public static ActiveIO Open(NetSession assoc_session, Manager manager)
		{
			UELogMan.LogMsg("ActiveIO::Open");
			if (assoc_session == null || manager == null)
			{
				return null;
			}
#if UNITY_WEBGL && !UNITY_EDITOR
			return new ActiveIO(assoc_session, manager.HostName, manager.Port);
#else
			Socket ssc = null;
			IPAddress[] hostAddresses = Dns.GetHostAddresses(manager.HostName);
			Exception ex = null;
			Socket socket = null;
			Socket socket2 = null;
			bool flag = false;
			if (_UseProxyServer)
			{
				TcpClient clientSocket;
				if (!UEProxyServer.TryProxyConnect(manager.HostName, manager.Port, out clientSocket))
				{
					return null;
				}
				IPEndPoint sa = new IPEndPoint(IPAddress.Parse(manager.HostName), manager.Port);
				return new ActiveIO(clientSocket.Client, sa, assoc_session);
			}
			try
			{
				if (Socket.OSSupportsIPv4)
				{
					socket2 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, System.Net.Sockets.ProtocolType.Tcp);
				}
			}
			catch (Exception ex2)
			{
				UELogMan.LogMsg("Create Scoket,AddressFamily.InterNetwork e:" + ex2.ToString());
			}
			try
			{
				if (Socket.OSSupportsIPv6)
				{
					socket = new Socket(AddressFamily.InterNetworkV6, SocketType.Stream, System.Net.Sockets.ProtocolType.Tcp);
				}
			}
			catch (Exception ex3)
			{
				UELogMan.LogMsg("Create Scoket,AddressFamily.InterNetworkV6 e:" + ex3.ToString());
			}
			IPAddress[] array = hostAddresses;
			foreach (IPAddress iPAddress in array)
			{
				try
				{
					if (iPAddress.AddressFamily == AddressFamily.InterNetwork && socket2 != null)
					{
						socket2.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
						socket2.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 65535);
						socket2.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 65535);
						socket2.Connect(iPAddress, manager.Port);
						ssc = socket2;
						if (socket != null)
						{
							socket.Close();
						}
					}
					else if (socket != null)
					{
						socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
						socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, 65535);
						socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, 65535);
						socket.Connect(iPAddress, manager.Port);
						ssc = socket;
						if (socket2 != null)
						{
							socket2.Close();
						}
					}
					UELogMan.LogMsg("ipaddress =" + iPAddress.ToString() + " manager.Port =" + manager.Port + " AddressFamily=" + iPAddress.AddressFamily);
					flag = true;
					IPEndPoint sa2 = new IPEndPoint(iPAddress, manager.Port);
					return new ActiveIO(ssc, sa2, assoc_session);
				}
				catch (Exception ex4)
				{
					if (ex4 is ThreadAbortException || ex4 is StackOverflowException || ex4 is OutOfMemoryException)
					{
						throw;
					}
					ex = ex4;
				}
			}
			if (!flag)
			{
				if (socket != null)
				{
					socket.Close();
				}
				if (socket2 != null)
				{
					socket2.Close();
				}
				if (ex != null)
				{
					throw ex;
				}
			}
			return null;
#endif
		}
	}
}
