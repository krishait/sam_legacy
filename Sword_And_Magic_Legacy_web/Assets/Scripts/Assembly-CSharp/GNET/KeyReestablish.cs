using GNET.Common;

namespace GNET
{
	public class KeyReestablish : Protocol
	{
		public Octets accountid;

		public long roleid;

		public byte flag;

		public int platform_type;

		public int src_cluster_id;

		public Octets random;

		public const int PROTOCOL_TYPE = 756;

		public KeyReestablish()
			: base(756)
		{
			accountid = new Octets();
			roleid = 0L;
			flag = 0;
			platform_type = 0;
			src_cluster_id = 0;
			random = new Octets();
		}

		public override object Clone()
		{
			KeyReestablish keyReestablish = new KeyReestablish();
			keyReestablish.accountid = (Octets)accountid.Clone();
			keyReestablish.roleid = roleid;
			keyReestablish.flag = flag;
			keyReestablish.platform_type = platform_type;
			keyReestablish.src_cluster_id = src_cluster_id;
			keyReestablish.random = (Octets)random.Clone();
			return keyReestablish;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(flag);
			os.marshal(platform_type);
			os.marshal(src_cluster_id);
			os.marshal(random);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(ref flag);
			os.unmarshal(ref platform_type);
			os.unmarshal(ref src_cluster_id);
			os.unmarshal(random);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
