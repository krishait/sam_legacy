using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetLeagueBriefInfo_Re : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public LeagueBriefInfo league_info;

		public const int PROTOCOL_TYPE = 958;

		public GetLeagueBriefInfo_Re()
			: base(958)
		{
			roleid = 0L;
			uclient_sid = 0u;
			league_info = new LeagueBriefInfo();
		}

		public override object Clone()
		{
			GetLeagueBriefInfo_Re getLeagueBriefInfo_Re = new GetLeagueBriefInfo_Re();
			getLeagueBriefInfo_Re.roleid = roleid;
			getLeagueBriefInfo_Re.uclient_sid = uclient_sid;
			getLeagueBriefInfo_Re.league_info = (LeagueBriefInfo)league_info.Clone();
			return getLeagueBriefInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(league_info);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(league_info);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
