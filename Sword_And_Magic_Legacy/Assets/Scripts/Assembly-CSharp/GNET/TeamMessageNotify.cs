using GNET.Common;

namespace GNET
{
	public class TeamMessageNotify : Protocol
	{
		public byte channel;

		public byte message_type;

		public Octets data;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 626;

		public TeamMessageNotify()
			: base(626)
		{
			channel = 0;
			message_type = 0;
			data = new Octets();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamMessageNotify teamMessageNotify = new TeamMessageNotify();
			teamMessageNotify.channel = channel;
			teamMessageNotify.message_type = message_type;
			teamMessageNotify.data = (Octets)data.Clone();
			teamMessageNotify.uclient_sid = uclient_sid;
			return teamMessageNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(channel);
			os.marshal(message_type);
			os.marshal(data);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref channel);
			os.unmarshal(ref message_type);
			os.unmarshal(data);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
