using GNET.Common;

namespace GNET
{
	public class GetMailAttach_Re : Protocol
	{
		public int retcode;

		public ushort mail_id;

		public long new_receiver;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 407;

		public GetMailAttach_Re()
			: base(407)
		{
			retcode = 0;
			mail_id = 0;
			new_receiver = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetMailAttach_Re getMailAttach_Re = new GetMailAttach_Re();
			getMailAttach_Re.retcode = retcode;
			getMailAttach_Re.mail_id = mail_id;
			getMailAttach_Re.new_receiver = new_receiver;
			getMailAttach_Re.uclient_sid = uclient_sid;
			return getMailAttach_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(mail_id);
			os.marshal(new_receiver);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref mail_id);
			os.unmarshal(ref new_receiver);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
