using GNET.Common;

namespace GNET
{
	public class NotifyNewMessage : Protocol
	{
		public long roleid;

		public long opposite_roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 439;

		public NotifyNewMessage()
			: base(439)
		{
			roleid = 0L;
			opposite_roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			NotifyNewMessage notifyNewMessage = new NotifyNewMessage();
			notifyNewMessage.roleid = roleid;
			notifyNewMessage.opposite_roleid = opposite_roleid;
			notifyNewMessage.uclient_sid = uclient_sid;
			return notifyNewMessage;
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
