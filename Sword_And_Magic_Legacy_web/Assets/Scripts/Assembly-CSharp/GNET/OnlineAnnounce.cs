using GNET.Common;

namespace GNET
{
	public class OnlineAnnounce : Protocol
	{
		public Octets accountid;

		public uint uclient_sid;

		public int cluster_id;

		public const int PROTOCOL_TYPE = 4;

		public OnlineAnnounce()
			: base(4)
		{
			accountid = new Octets();
			uclient_sid = 0u;
			cluster_id = 0;
		}

		public override object Clone()
		{
			OnlineAnnounce onlineAnnounce = new OnlineAnnounce();
			onlineAnnounce.accountid = (Octets)accountid.Clone();
			onlineAnnounce.uclient_sid = uclient_sid;
			onlineAnnounce.cluster_id = cluster_id;
			return onlineAnnounce;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(uclient_sid);
			os.marshal(cluster_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref cluster_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
