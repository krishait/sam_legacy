using System;
using System.Net.Sockets;
using UEEngine;

namespace GNET.IO
{
	internal class StreamIO : NetIO
	{
		private const int INPUT_BUFFER_MAX = 131072;

		private byte[] Buffer = new byte[131072];

		public StreamIO(Socket sc, NetSession s)
			: base(sc, s)
		{
			s.assoc_io = this;
			s.OnOpen();
		}

		internal override void PollIn()
		{
			try
			{
				int size = session.ibuffer.capacity() - session.ibuffer.size();
				int num = channel.Receive(Buffer, size, SocketFlags.None);
				if (num > 0)
				{
					session.ibuffer.insert(session.ibuffer.size(), Buffer, 0, num);
					return;
				}
				UELogMan.LogMsg("pollin, recvcount < 0");
			}
			catch (Exception ex)
			{
				UELogMan.LogError("ReceiveDataException! +ibuffer.size=" + session.ibuffer.size() + " capacity=" + session.ibuffer.capacity());
				UELogMan.LogError(ex.StackTrace);
				UELogMan.LogError(ex.Message);
			}
			session.obuffer.clear();
			session.closing = true;
			UELogMan.LogError("PollIn Closing!");
		}

		internal override void PollOut()
		{
			try
			{
				int num = channel.Send(session.obuffer.array(), session.obuffer.size(), SocketFlags.None);
				if (num > 0)
				{
					session.obuffer.erase(0, num);
					return;
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogError("SendDataException!");
				UELogMan.LogError(ex.StackTrace);
				UELogMan.LogError(ex.Message);
			}
			session.obuffer.clear();
			session.closing = true;
			UELogMan.LogError("PollOut Closing!");
		}

		protected override uint UpdateEvent()
		{
			uint mask = 0u;
			lock (session.ilock)
			{
				if (session.ibuffer.size() > 0)
				{
					session.OnRecv();
				}
				if (!session.closing)
				{
					session.OnSend();
				}
				if (session.obuffer.size() > 0)
				{
					PollEvent.AddEvent(ref mask, 2u);
				}
				if (session.closing)
				{
					try
					{
						channel.Close();
					}
					catch (Exception)
					{
					}
					session.closed = true;
					PollEvent.AddEvent(ref mask, 4u);
				}
				if (session.ibuffer.size() < session.ibuffer.capacity())
				{
					PollEvent.AddEvent(ref mask, 1u);
				}
			}
			return mask;
		}
	}
}
