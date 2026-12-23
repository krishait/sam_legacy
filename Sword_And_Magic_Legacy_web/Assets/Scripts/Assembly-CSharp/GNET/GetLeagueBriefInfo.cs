using GNET.Common;

namespace GNET
{
	public class GetLeagueBriefInfo : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long league_id;

		public const int PROTOCOL_TYPE = 957;

		public GetLeagueBriefInfo()
			: base(957)
		{
			roleid = 0L;
			uclient_sid = 0u;
			league_id = 0L;
		}

		public override object Clone()
		{
			GetLeagueBriefInfo getLeagueBriefInfo = new GetLeagueBriefInfo();
			getLeagueBriefInfo.roleid = roleid;
			getLeagueBriefInfo.uclient_sid = uclient_sid;
			getLeagueBriefInfo.league_id = league_id;
			return getLeagueBriefInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(league_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref league_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
