using GNET.Common;

namespace GNET
{
	public class GetLeagueActivity : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public byte activity_type;

		public const int PROTOCOL_TYPE = 980;

		public GetLeagueActivity()
			: base(980)
		{
			roleid = 0L;
			uclient_sid = 0u;
			activity_type = 0;
		}

		public override object Clone()
		{
			GetLeagueActivity getLeagueActivity = new GetLeagueActivity();
			getLeagueActivity.roleid = roleid;
			getLeagueActivity.uclient_sid = uclient_sid;
			getLeagueActivity.activity_type = activity_type;
			return getLeagueActivity;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(activity_type);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref activity_type);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
