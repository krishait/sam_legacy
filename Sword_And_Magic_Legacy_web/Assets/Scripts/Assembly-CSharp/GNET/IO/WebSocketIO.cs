using System;
using System.Net;
using System.Runtime.InteropServices;
using UnityEngine;
using UEEngine;

namespace GNET.IO
{
#if UNITY_WEBGL && !UNITY_EDITOR
	internal static class SamWebSocketNative
	{
		[DllImport("__Internal")]
		public static extern int SamWS_Create(string url);

		[DllImport("__Internal")]
		public static extern int SamWS_GetState(int id);

		[DllImport("__Internal")]
		public static extern int SamWS_Send(int id, byte[] data, int len);

		[DllImport("__Internal")]
		public static extern int SamWS_PeekMessageLength(int id);

		[DllImport("__Internal")]
		public static extern int SamWS_Recv(int id, byte[] buf, int maxLen);

		[DllImport("__Internal")]
		public static extern void SamWS_Close(int id);
	}

	internal class WebSocketStreamIO : NetIO
	{
		private const int INPUT_BUFFER_MAX = 131072;

		private byte[] Buffer = new byte[INPUT_BUFFER_MAX];
		private int mWsId;
		private bool mOpenedNotified;

		public WebSocketStreamIO(string hostName, int port, NetSession s)
			: base(null, s)
		{
			s.assoc_io = this;
			string url = BuildWebSocketUrl(hostName, port);
			UELogMan.LogMsg("WebSocketStreamIO connecting: " + url);
			mWsId = SamWebSocketNative.SamWS_Create(url);
		}

		private static string BuildWebSocketUrl(string hostName, int port)
		{
			string host = (hostName ?? string.Empty).Trim();
			if (host.StartsWith("ws://", StringComparison.OrdinalIgnoreCase) || host.StartsWith("wss://", StringComparison.OrdinalIgnoreCase))
			{
				return host;
			}
			string abs = Application.absoluteURL ?? string.Empty;
			if (abs.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
			{
				string proxyHost = "snmo.fun";
				try
				{
					Uri pageUri = new Uri(abs);
					if (!string.IsNullOrEmpty(pageUri.Authority))
					{
						proxyHost = pageUri.Authority;
					}
				}
				catch {}
				return "wss://" + proxyHost + "/ws/?host=" + Uri.EscapeDataString(host) + "&port=" + port;
			}
			return "ws://" + host + ":" + port + "/";
		}

		internal void PollWebGL()
		{
			if (session == null)
			{
				return;
			}
			int state = SamWebSocketNative.SamWS_GetState(mWsId);
			if (!mOpenedNotified)
			{
				if (state == 1)
				{
					mOpenedNotified = true;
					session.OnOpen();
				}
				else if (state == 2 || state == 3)
				{
					UELogMan.LogError("WebSocketStreamIO connect failed/closed, state=" + state);
					session.obuffer.clear();
					session.closing = true;
				}
			}

			if (mOpenedNotified && state == 1)
			{
				// Receive all queued incoming messages up to ibuffer capacity
				while (SamWebSocketNative.SamWS_PeekMessageLength(mWsId) > 0)
				{
					int avail = session.ibuffer.capacity() - session.ibuffer.size();
					if (avail <= 0)
					{
						break;
					}
					int maxRead = Math.Min(avail, Buffer.Length);
					int read = SamWebSocketNative.SamWS_Recv(mWsId, Buffer, maxRead);
					if (read > 0)
					{
						session.ibuffer.insert(session.ibuffer.size(), Buffer, 0, read);
					}
					else
					{
						break;
					}
				}
			}
			else if (mOpenedNotified && (state == 2 || state == 3))
			{
				UELogMan.LogError("WebSocketStreamIO closed after open, state=" + state + " ibuf=" + session.ibuffer.size() + " obuf=" + session.obuffer.size());
				session.obuffer.clear();
				session.closing = true;
			}

			if (session.ibuffer.size() > 0)
			{
				session.OnRecv();
			}
			if (!session.closing)
			{
				session.OnSend();
			}
			if (mOpenedNotified && state == 1 && session.obuffer.size() > 0)
			{
				int outLen = session.obuffer.size();
				int sent = SamWebSocketNative.SamWS_Send(mWsId, session.obuffer.array(), outLen);
				if (sent > 0)
				{
					session.obuffer.erase(0, sent);
				}
				else if (sent < 0)
				{
					UELogMan.LogError("WebSocketStreamIO send failed, state=" + state + " outLen=" + outLen);
					session.obuffer.clear();
					session.closing = true;
				}
			}
		}

		protected override uint UpdateEvent()
		{
			if (session == null)
			{
				return 4u;
			}
			PollWebGL();
			if (session.closing)
			{
				session.closed = true;
				return 4u;
			}
			return 0u;
		}

		internal override bool Close()
		{
			if (mWsId > 0)
			{
				SamWebSocketNative.SamWS_Close(mWsId);
				mWsId = 0;
			}
			return base.Close();
		}
	}
#endif
}
