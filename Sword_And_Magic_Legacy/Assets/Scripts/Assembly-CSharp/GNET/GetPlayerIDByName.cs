using GNET.Common;

namespace GNET
{
	public class GetPlayerIDByName : Protocol
	{
		public Octets rolename;

		public uint uclient_sid;

		public int reason;

		public const int PROTOCOL_TYPE = 136;

		public GetPlayerIDByName()
			: base(136)
		{
			rolename = new Octets();
			uclient_sid = 0u;
			reason = 0;
		}

		public override object Clone()
		{
			GetPlayerIDByName getPlayerIDByName = new GetPlayerIDByName();
			getPlayerIDByName.rolename = (Octets)rolename.Clone();
			getPlayerIDByName.uclient_sid = uclient_sid;
			getPlayerIDByName.reason = reason;
			return getPlayerIDByName;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(rolename);
			os.marshal(uclient_sid);
			os.marshal(reason);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(rolename);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref reason);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
