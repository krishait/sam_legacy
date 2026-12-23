using GNET.Common;

namespace GNET
{
	public class Divorce : Protocol
	{
		public long roleid;

		public int flag;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 888;

		public Divorce()
			: base(888)
		{
			roleid = 0L;
			flag = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			Divorce divorce = new Divorce();
			divorce.roleid = roleid;
			divorce.flag = flag;
			divorce.uclient_sid = uclient_sid;
			return divorce;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(flag);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref flag);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
