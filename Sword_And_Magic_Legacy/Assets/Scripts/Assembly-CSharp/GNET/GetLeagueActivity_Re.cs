using GNET.Common;

namespace GNET
{
	public class GetLeagueActivity_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public byte activity_type;

		public uint line_id;

		public uint map_id;

		public float pos_x;

		public float pos_y;

		public float pos_z;

		public byte open_state;

		public const int PROTOCOL_TYPE = 981;

		public GetLeagueActivity_Re()
			: base(981)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			activity_type = 0;
			line_id = 0u;
			map_id = 0u;
			pos_x = 0f;
			pos_y = 0f;
			pos_z = 0f;
			open_state = 0;
		}

		public override object Clone()
		{
			GetLeagueActivity_Re getLeagueActivity_Re = new GetLeagueActivity_Re();
			getLeagueActivity_Re.retcode = retcode;
			getLeagueActivity_Re.roleid = roleid;
			getLeagueActivity_Re.uclient_sid = uclient_sid;
			getLeagueActivity_Re.activity_type = activity_type;
			getLeagueActivity_Re.line_id = line_id;
			getLeagueActivity_Re.map_id = map_id;
			getLeagueActivity_Re.pos_x = pos_x;
			getLeagueActivity_Re.pos_y = pos_y;
			getLeagueActivity_Re.pos_z = pos_z;
			getLeagueActivity_Re.open_state = open_state;
			return getLeagueActivity_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(activity_type);
			os.marshal(line_id);
			os.marshal(map_id);
			os.marshal(pos_x);
			os.marshal(pos_y);
			os.marshal(pos_z);
			os.marshal(open_state);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref activity_type);
			os.unmarshal(ref line_id);
			os.unmarshal(ref map_id);
			os.unmarshal(ref pos_x);
			os.unmarshal(ref pos_y);
			os.unmarshal(ref pos_z);
			os.unmarshal(ref open_state);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
