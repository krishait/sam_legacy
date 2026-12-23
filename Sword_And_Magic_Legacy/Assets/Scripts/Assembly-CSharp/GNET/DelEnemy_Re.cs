using GNET.Common;

namespace GNET
{
	public class DelEnemy_Re : Protocol
	{
		public int retcode;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 821;

		public DelEnemy_Re()
			: base(821)
		{
			retcode = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			DelEnemy_Re delEnemy_Re = new DelEnemy_Re();
			delEnemy_Re.retcode = retcode;
			delEnemy_Re.uclient_sid = uclient_sid;
			return delEnemy_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
