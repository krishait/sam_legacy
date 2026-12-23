using GNET.Common;

namespace GNET
{
	public class GetPlayerBaseInfo : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public LongVector playerlist;

		public const int PROTOCOL_TYPE = 129;

		public GetPlayerBaseInfo()
			: base(129)
		{
			roleid = 0L;
			uclient_sid = 0u;
			playerlist = new LongVector();
		}

		public override object Clone()
		{
			GetPlayerBaseInfo getPlayerBaseInfo = new GetPlayerBaseInfo();
			getPlayerBaseInfo.roleid = roleid;
			getPlayerBaseInfo.uclient_sid = uclient_sid;
			getPlayerBaseInfo.playerlist = (LongVector)playerlist.Clone();
			return getPlayerBaseInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(playerlist);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(playerlist);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
