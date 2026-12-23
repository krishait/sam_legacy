using GNET.Common;

namespace GNET
{
	public class Divorce_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 889;

		public Divorce_Re()
			: base(889)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			Divorce_Re divorce_Re = new Divorce_Re();
			divorce_Re.retcode = retcode;
			divorce_Re.roleid = roleid;
			divorce_Re.uclient_sid = uclient_sid;
			return divorce_Re;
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
			return size < 0 || size <= 512;
		}
	}
}
