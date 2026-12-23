using System;
using System.Net;
using System.Net.Sockets;
using UEEngine;

namespace GNET.IO
{
	public class PassiveIO : PollIO
	{
		private enum Type
		{
			STREAM = 0,
			DGRAM = 1
		}

		private NetSession assoc_session;

		private Type type;

		private PassiveIO(Socket ssc, NetSession session, Type t)
			: base(ssc)
		{
			type = t;
			(assoc_session = session).InitSession();
		}

		protected override uint UpdateEvent()
		{
			uint mask = 0u;
			if (assoc_session.closing)
			{
				try
				{
					channel.Close();
					assoc_session.closed = true;
				}
				catch (Exception)
				{
				}
				PollEvent.AddEvent(ref mask, 4u);
			}
			else
			{
				PollEvent.AddEvent(ref mask, 1u);
			}
			return mask;
		}

		internal override void PollIn()
		{
			if (type == Type.STREAM)
			{
				try
				{
					Socket socket = channel.Accept();
					NetSession netSession = (NetSession)assoc_session.Clone();
					netSession.setPeerAddress((IPEndPoint)socket.RemoteEndPoint);
					PollIO.register(new StreamIO(socket, netSession));
				}
				catch (Exception ex)
				{
					UELogMan.LogError(ex.StackTrace);
					UELogMan.LogError(ex.Message);
				}
			}
		}

		public static PassiveIO Open(NetSession assoc_session)
		{
			return null;
		}
	}
}
