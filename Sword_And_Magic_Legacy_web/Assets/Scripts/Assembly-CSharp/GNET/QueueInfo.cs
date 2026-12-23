using GNET.Common;

namespace GNET
{
	public class QueueInfo : Protocol
	{
		public Octets account_id;

		public uint uclient_sid;

		public ushort index;

		public byte vip_queue;

		public const int PROTOCOL_TYPE = 2002;

		public QueueInfo()
			: base(2002)
		{
			account_id = new Octets();
			uclient_sid = 0u;
			index = 0;
			vip_queue = 0;
		}

		public override object Clone()
		{
			QueueInfo queueInfo = new QueueInfo();
			queueInfo.account_id = (Octets)account_id.Clone();
			queueInfo.uclient_sid = uclient_sid;
			queueInfo.index = index;
			queueInfo.vip_queue = vip_queue;
			return queueInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(account_id);
			os.marshal(uclient_sid);
			os.marshal(index);
			os.marshal(vip_queue);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(account_id);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref index);
			os.unmarshal(ref vip_queue);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
