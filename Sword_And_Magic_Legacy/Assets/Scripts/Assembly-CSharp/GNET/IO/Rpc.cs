using System.Collections.Generic;
using GNET.Common;

namespace GNET.IO
{
	public abstract class Rpc : Protocol
	{
		private class XID : Marshal
		{
			private uint id;

			public XID()
			{
				id = 0u;
			}

			public XID(XID rhs)
			{
				id = rhs.id;
			}

			public OctetsStream marshal(OctetsStream os)
			{
				os.marshal(id);
				return os;
			}

			public OctetsStream unmarshal(OctetsStream os)
			{
				os.unmarshal(ref id);
				return os;
			}

			public bool IsRequest()
			{
				return (int)id < 0;
			}

			public void ClrRequest()
			{
				id &= 2147483647u;
			}
		}

		internal static object ilock = new object();

		private static Dictionary<int, Rpc> map = new Dictionary<int, Rpc>();

		private XID xid;

		protected MarshalData argument;

		protected MarshalData result;

		public Rpc()
		{
			xid = new XID();
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(xid);
			os.marshal((!xid.IsRequest()) ? result : argument);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(xid);
			if (xid.IsRequest())
			{
				return os.unmarshal(argument);
			}
			return os;
		}

		public override void Process(Manager manager, Session session)
		{
			if (xid.IsRequest())
			{
				xid.ClrRequest();
				manager.OnRecvProtocol(session, this);
			}
		}

		public MarshalData GetArgument()
		{
			return argument;
		}

		public MarshalData GetResult()
		{
			return result;
		}
	}
}
