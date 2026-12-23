using GNET.Common;

namespace GNET
{
	public class SetLeagueActivity_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public byte activity_type;

		public const int PROTOCOL_TYPE = 979;

		public SetLeagueActivity_Re()
			: base(979)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			activity_type = 0;
		}

		public override object Clone()
		{
			SetLeagueActivity_Re setLeagueActivity_Re = new SetLeagueActivity_Re();
			setLeagueActivity_Re.retcode = retcode;
			setLeagueActivity_Re.roleid = roleid;
			setLeagueActivity_Re.uclient_sid = uclient_sid;
			setLeagueActivity_Re.activity_type = activity_type;
			return setLeagueActivity_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(activity_type);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
