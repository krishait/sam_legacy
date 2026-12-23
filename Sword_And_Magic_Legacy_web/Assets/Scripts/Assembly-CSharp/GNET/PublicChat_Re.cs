using GNET.Common;

namespace GNET
{
	public class PublicChat_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public byte channel;

		public const int PROTOCOL_TYPE = 117;

		public PublicChat_Re()
			: base(117)
		{
			retcode = 0;
			roleid = 0L;
			channel = 0;
		}

		public override object Clone()
		{
			PublicChat_Re publicChat_Re = new PublicChat_Re();
			publicChat_Re.retcode = retcode;
			publicChat_Re.roleid = roleid;
			publicChat_Re.channel = channel;
			return publicChat_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(channel);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref channel);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
