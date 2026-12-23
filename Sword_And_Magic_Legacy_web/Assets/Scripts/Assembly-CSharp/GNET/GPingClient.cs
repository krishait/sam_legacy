using System;
using GNET.IO;
using UEEngine;

namespace GNET
{
	public class GPingClient : Manager
	{
		public delegate int IOCallback(Session session, int evt);

		private static readonly GPingClient mInstance = new GPingClient();

		private IOCallback mCallback;

		private object mLocker = new object();

		public static GPingClient GetInstance()
		{
			return mInstance;
		}

		public void Attach(IOCallback callback)
		{
			mCallback = callback;
		}

		public void Detach()
		{
			mCallback = null;
		}

		protected internal override void OnAddSession(Session session)
		{
			lock (mLocker)
			{
			}
		}

		protected internal override void OnDelSession(Session session)
		{
			lock (mLocker)
			{
			}
		}

		protected internal override void OnAbortSession(Session session)
		{
			lock (mLocker)
			{
			}
		}

		public override string Identification()
		{
			return "GLinkClient";
		}

		public override void Update()
		{
		}

		public void Disconnect()
		{
		}

		public bool Connect(string host, ushort port)
		{
			lock (mLocker)
			{
			}
			return false;
		}

		public bool ConnectTo(string host, ushort port)
		{
			try
			{
				base.HostName = host;
				base.Port = port;
				if (Protocol.Client(GLinkClient.GetInstance()) == null)
				{
					return false;
				}
				PollIO.Init();
			}
			catch (Exception ex)
			{
				UELogMan.LogMsg(ex.Message.ToString());
				return false;
			}
			return true;
		}

		public override void OnRecvProtocol(Session session, Protocol protocol)
		{
			if (protocol != null)
			{
			}
		}
	}
}
