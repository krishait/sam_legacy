using GNET.Common;

namespace GNET
{
	public class DelFromBlackList_Re : Protocol
	{
		public int retcode;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 818;

		public DelFromBlackList_Re()
			: base(818)
		{
			retcode = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			DelFromBlackList_Re delFromBlackList_Re = new DelFromBlackList_Re();
			delFromBlackList_Re.retcode = retcode;
			delFromBlackList_Re.uclient_sid = uclient_sid;
			return delFromBlackList_Re;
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
