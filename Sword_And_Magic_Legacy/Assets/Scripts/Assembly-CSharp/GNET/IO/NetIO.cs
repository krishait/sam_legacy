using System.Net.Sockets;

namespace GNET.IO
{
	public abstract class NetIO : PollIO
	{
		internal NetSession session;

		internal NetIO(Socket sc, NetSession s)
			: base(sc)
		{
			session = s;
		}

		internal override bool Close()
		{
			session.OnClose();
			return true;
		}
	}
}
