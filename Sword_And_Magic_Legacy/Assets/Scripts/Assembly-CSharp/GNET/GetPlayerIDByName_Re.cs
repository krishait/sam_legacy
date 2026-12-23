using GNET.Common;

namespace GNET
{
	public class GetPlayerIDByName_Re : Protocol
	{
		public int retcode;

		public uint uclient_sid;

		public Octets rolename;

		public long roleid;

		public int reason;

		public const int PROTOCOL_TYPE = 137;

		public GetPlayerIDByName_Re()
			: base(137)
		{
			retcode = 0;
			uclient_sid = 0u;
			rolename = new Octets();
			roleid = 0L;
			reason = 0;
		}

		public override object Clone()
		{
			GetPlayerIDByName_Re getPlayerIDByName_Re = new GetPlayerIDByName_Re();
			getPlayerIDByName_Re.retcode = retcode;
			getPlayerIDByName_Re.uclient_sid = uclient_sid;
			getPlayerIDByName_Re.rolename = (Octets)rolename.Clone();
			getPlayerIDByName_Re.roleid = roleid;
			getPlayerIDByName_Re.reason = reason;
			return getPlayerIDByName_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(uclient_sid);
			os.marshal(rolename);
			os.marshal(roleid);
			os.marshal(reason);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(rolename);
			os.unmarshal(ref roleid);
			os.unmarshal(ref reason);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
