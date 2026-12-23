using GNET.Common;

namespace GNET
{
	public class GetMessage : Protocol
	{
		public long roleid;

		public long opposite_roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 435;

		public GetMessage()
			: base(435)
		{
			roleid = 0L;
			opposite_roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetMessage getMessage = new GetMessage();
			getMessage.roleid = roleid;
			getMessage.opposite_roleid = opposite_roleid;
			getMessage.uclient_sid = uclient_sid;
			return getMessage;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(opposite_roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref opposite_roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
