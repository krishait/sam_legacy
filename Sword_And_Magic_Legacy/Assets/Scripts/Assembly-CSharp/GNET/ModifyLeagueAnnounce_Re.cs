using GNET.Common;

namespace GNET
{
	public class ModifyLeagueAnnounce_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 961;

		public ModifyLeagueAnnounce_Re()
			: base(961)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			ModifyLeagueAnnounce_Re modifyLeagueAnnounce_Re = new ModifyLeagueAnnounce_Re();
			modifyLeagueAnnounce_Re.retcode = retcode;
			modifyLeagueAnnounce_Re.roleid = roleid;
			modifyLeagueAnnounce_Re.uclient_sid = uclient_sid;
			return modifyLeagueAnnounce_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
