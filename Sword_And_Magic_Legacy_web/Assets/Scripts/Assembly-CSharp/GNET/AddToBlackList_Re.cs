using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AddToBlackList_Re : Protocol
	{
		public int retcode;

		public uint uclient_sid;

		public BlackInfo blackinfo;

		public const int PROTOCOL_TYPE = 815;

		public AddToBlackList_Re()
			: base(815)
		{
			retcode = 0;
			uclient_sid = 0u;
			blackinfo = new BlackInfo();
		}

		public override object Clone()
		{
			AddToBlackList_Re addToBlackList_Re = new AddToBlackList_Re();
			addToBlackList_Re.retcode = retcode;
			addToBlackList_Re.uclient_sid = uclient_sid;
			addToBlackList_Re.blackinfo = (BlackInfo)blackinfo.Clone();
			return addToBlackList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(uclient_sid);
			os.marshal(blackinfo);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(blackinfo);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
