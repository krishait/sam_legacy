using GNET.Common;

namespace GNET
{
	public class GetPlayerBriefInfo : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public LongVector playerlist;

		public int reason;

		public const int PROTOCOL_TYPE = 133;

		public GetPlayerBriefInfo()
			: base(133)
		{
			roleid = 0L;
			uclient_sid = 0u;
			playerlist = new LongVector();
			reason = 0;
		}

		public override object Clone()
		{
			GetPlayerBriefInfo getPlayerBriefInfo = new GetPlayerBriefInfo();
			getPlayerBriefInfo.roleid = roleid;
			getPlayerBriefInfo.uclient_sid = uclient_sid;
			getPlayerBriefInfo.playerlist = (LongVector)playerlist.Clone();
			getPlayerBriefInfo.reason = reason;
			return getPlayerBriefInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(playerlist);
			os.marshal(reason);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(playerlist);
			os.unmarshal(ref reason);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
