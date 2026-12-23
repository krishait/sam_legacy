using GNET.Common;

namespace GNET.Rpcdata
{
	public class Mail : MarshalData
	{
		public MailHeader header;

		public Octets context;

		public RpcDataVector<RoleItem> attach_objs;

		public long attach_money;

		public long attach_bind_cash;

		public long attach_exp;

		public long attach_cash;

		public Mail()
		{
			header = new MailHeader();
			context = new Octets();
			attach_objs = new RpcDataVector<RoleItem>();
			attach_money = 0L;
			attach_bind_cash = 0L;
			attach_exp = 0L;
			attach_cash = 0L;
		}

		public override object Clone()
		{
			Mail mail = new Mail();
			mail.header = (MailHeader)header.Clone();
			mail.context = (Octets)context.Clone();
			mail.attach_objs = (RpcDataVector<RoleItem>)attach_objs.Clone();
			mail.attach_money = attach_money;
			mail.attach_bind_cash = attach_bind_cash;
			mail.attach_exp = attach_exp;
			mail.attach_cash = attach_cash;
			return mail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(header);
			os.marshal(context);
			os.marshal(attach_objs);
			os.marshal(attach_money);
			os.marshal(attach_bind_cash);
			os.marshal(attach_exp);
			os.marshal(attach_cash);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(header);
			os.unmarshal(context);
			os.unmarshal(attach_objs);
			os.unmarshal(ref attach_money);
			os.unmarshal(ref attach_bind_cash);
			os.unmarshal(ref attach_exp);
			os.unmarshal(ref attach_cash);
			return os;
		}
	}
}
