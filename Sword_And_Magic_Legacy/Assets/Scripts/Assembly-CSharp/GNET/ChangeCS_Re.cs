using GNET.Common;

namespace GNET
{
	public class ChangeCS_Re : Protocol
	{
		public int retcode;

		public Octets accountid;

		public long roleid;

		public byte flag;

		public int platform_type;

		public Octets random;

		public int dst_cluster_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 755;

		public ChangeCS_Re()
			: base(755)
		{
			retcode = 0;
			accountid = new Octets();
			roleid = 0L;
			flag = 0;
			platform_type = 0;
			random = new Octets();
			dst_cluster_id = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			ChangeCS_Re changeCS_Re = new ChangeCS_Re();
			changeCS_Re.retcode = retcode;
			changeCS_Re.accountid = (Octets)accountid.Clone();
			changeCS_Re.roleid = roleid;
			changeCS_Re.flag = flag;
			changeCS_Re.platform_type = platform_type;
			changeCS_Re.random = (Octets)random.Clone();
			changeCS_Re.dst_cluster_id = dst_cluster_id;
			changeCS_Re.uclient_sid = uclient_sid;
			return changeCS_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(flag);
			os.marshal(platform_type);
			os.marshal(random);
			os.marshal(dst_cluster_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(ref flag);
			os.unmarshal(ref platform_type);
			os.unmarshal(random);
			os.unmarshal(ref dst_cluster_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
