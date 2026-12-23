using GNET.Common;

namespace GNET
{
	public class GetLeagueBasicInfoList : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint page_num;

		public const int PROTOCOL_TYPE = 937;

		public GetLeagueBasicInfoList()
			: base(937)
		{
			roleid = 0L;
			uclient_sid = 0u;
			page_num = 0u;
		}

		public override object Clone()
		{
			GetLeagueBasicInfoList getLeagueBasicInfoList = new GetLeagueBasicInfoList();
			getLeagueBasicInfoList.roleid = roleid;
			getLeagueBasicInfoList.uclient_sid = uclient_sid;
			getLeagueBasicInfoList.page_num = page_num;
			return getLeagueBasicInfoList;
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
