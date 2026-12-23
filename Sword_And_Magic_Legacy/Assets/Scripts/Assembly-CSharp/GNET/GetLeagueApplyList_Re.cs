using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetLeagueApplyList_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public uint page_num;

		public uint page_total;

		public RpcDataVector<LeagueApplyInfo> applyinfos;

		public const int PROTOCOL_TYPE = 940;

		public GetLeagueApplyList_Re()
			: base(940)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			page_num = 0u;
			page_total = 0u;
			applyinfos = new RpcDataVector<LeagueApplyInfo>();
		}

		public override object Clone()
		{
			GetLeagueApplyList_Re getLeagueApplyList_Re = new GetLeagueApplyList_Re();
			getLeagueApplyList_Re.retcode = retcode;
			getLeagueApplyList_Re.roleid = roleid;
			getLeagueApplyList_Re.uclient_sid = uclient_sid;
			getLeagueApplyList_Re.page_num = page_num;
			getLeagueApplyList_Re.page_total = page_total;
			getLeagueApplyList_Re.applyinfos = (RpcDataVector<LeagueApplyInfo>)applyinfos.Clone();
			return getLeagueApplyList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(page_num);
			os.marshal(page_total);
			os.marshal(applyinfos);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref page_num);
			os.unmarshal(ref page_total);
			os.unmarshal(applyinfos);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
