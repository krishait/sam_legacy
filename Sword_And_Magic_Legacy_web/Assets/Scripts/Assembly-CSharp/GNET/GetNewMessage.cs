using GNET.Common;

namespace GNET
{
	public class GetNewMessage : Protocol
	{
		public long roleid;

		public long opposite_roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 437;

		public GetNewMessage()
			: base(437)
		{
			roleid = 0L;
			opposite_roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetNewMessage getNewMessage = new GetNewMessage();
			getNewMessage.roleid = roleid;
			getNewMessage.opposite_roleid = opposite_roleid;
			getNewMessage.uclient_sid = uclient_sid;
			return getNewMessage;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(opposite_roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref opposite_roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
