using GNET.Common;

namespace GNET
{
	public class SetLeagueActivity : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public byte activity_type;

		public uint line_id;

		public uint map_id;

		public const int PROTOCOL_TYPE = 978;

		public SetLeagueActivity()
			: base(978)
		{
			roleid = 0L;
			uclient_sid = 0u;
			activity_type = 0;
			line_id = 0u;
			map_id = 0u;
		}

		public override object Clone()
		{
			SetLeagueActivity setLeagueActivity = new SetLeagueActivity();
			setLeagueActivity.roleid = roleid;
			setLeagueActivity.uclient_sid = uclient_sid;
			setLeagueActivity.activity_type = activity_type;
			setLeagueActivity.line_id = line_id;
			setLeagueActivity.map_id = map_id;
			return setLeagueActivity;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(activity_type);
			os.marshal(line_id);
			os.marshal(map_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref activity_type);
			os.unmarshal(ref line_id);
			os.unmarshal(ref map_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
