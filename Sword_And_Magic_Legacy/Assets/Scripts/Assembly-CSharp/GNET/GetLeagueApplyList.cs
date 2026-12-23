using GNET.Common;

namespace GNET
{
	public class GetLeagueApplyList : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint page_num;

		public const int PROTOCOL_TYPE = 939;

		public GetLeagueApplyList()
			: base(939)
		{
			roleid = 0L;
			uclient_sid = 0u;
			page_num = 0u;
		}

		public override object Clone()
		{
			GetLeagueApplyList getLeagueApplyList = new GetLeagueApplyList();
			getLeagueApplyList.roleid = roleid;
			getLeagueApplyList.uclient_sid = uclient_sid;
			getLeagueApplyList.page_num = page_num;
			return getLeagueApplyList;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(page_num);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref page_num);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
