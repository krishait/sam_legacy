using GNET.Common;

namespace GNET
{
	public class GetRandomRoleName : Protocol
	{
		public long roleid;

		public byte gender;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1568;

		public GetRandomRoleName()
			: base(1568)
		{
			roleid = 0L;
			gender = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetRandomRoleName getRandomRoleName = new GetRandomRoleName();
			getRandomRoleName.roleid = roleid;
			getRandomRoleName.gender = gender;
			getRandomRoleName.uclient_sid = uclient_sid;
			return getRandomRoleName;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(gender);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref gender);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
