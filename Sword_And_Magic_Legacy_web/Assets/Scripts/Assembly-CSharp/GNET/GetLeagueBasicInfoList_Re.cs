using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetLeagueBasicInfoList_Re : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint page_num;

		public uint page_total;

		public RpcDataVector<LeagueBasicInfo> leagues;

		public const int PROTOCOL_TYPE = 938;

		public GetLeagueBasicInfoList_Re()
			: base(938)
		{
			roleid = 0L;
			uclient_sid = 0u;
			page_num = 0u;
			page_total = 0u;
			leagues = new RpcDataVector<LeagueBasicInfo>();
		}

		public override object Clone()
		{
			GetLeagueBasicInfoList_Re getLeagueBasicInfoList_Re = new GetLeagueBasicInfoList_Re();
			getLeagueBasicInfoList_Re.roleid = roleid;
			getLeagueBasicInfoList_Re.uclient_sid = uclient_sid;
			getLeagueBasicInfoList_Re.page_num = page_num;
			getLeagueBasicInfoList_Re.page_total = page_total;
			getLeagueBasicInfoList_Re.leagues = (RpcDataVector<LeagueBasicInfo>)leagues.Clone();
			return getLeagueBasicInfoList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(page_num);
			os.marshal(page_total);
			os.marshal(leagues);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref page_num);
			os.unmarshal(ref page_total);
			os.unmarshal(leagues);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
