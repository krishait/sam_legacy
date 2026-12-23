using GNET.Common;

namespace GNET
{
	public class NotifyLeagueKickout : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 959;

		public NotifyLeagueKickout()
			: base(959)
		{
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			NotifyLeagueKickout notifyLeagueKickout = new NotifyLeagueKickout();
			notifyLeagueKickout.roleid = roleid;
			notifyLeagueKickout.uclient_sid = uclient_sid;
			return notifyLeagueKickout;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
