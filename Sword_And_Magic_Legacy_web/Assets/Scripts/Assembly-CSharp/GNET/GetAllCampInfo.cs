using GNET.Common;

namespace GNET
{
	public class GetAllCampInfo : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1107;

		public GetAllCampInfo()
			: base(1107)
		{
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetAllCampInfo getAllCampInfo = new GetAllCampInfo();
			getAllCampInfo.roleid = roleid;
			getAllCampInfo.uclient_sid = uclient_sid;
			return getAllCampInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
