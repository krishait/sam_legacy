using GNET.Common;

namespace GNET
{
	public class GetLeagueWarMapList_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public IntVector maps_tid;

		public const int PROTOCOL_TYPE = 987;

		public GetLeagueWarMapList_Re()
			: base(987)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			maps_tid = new IntVector();
		}

		public override object Clone()
		{
			GetLeagueWarMapList_Re getLeagueWarMapList_Re = new GetLeagueWarMapList_Re();
			getLeagueWarMapList_Re.retcode = retcode;
			getLeagueWarMapList_Re.roleid = roleid;
			getLeagueWarMapList_Re.uclient_sid = uclient_sid;
			getLeagueWarMapList_Re.maps_tid = (IntVector)maps_tid.Clone();
			return getLeagueWarMapList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(maps_tid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(maps_tid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
