using GNET.Common;

namespace GNET
{
	public class PlayerEnterCamp_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public int cluster_id;

		public int uclient_sid;

		public const int PROTOCOL_TYPE = 1130;

		public PlayerEnterCamp_Re()
			: base(1130)
		{
			retcode = 0;
			roleid = 0L;
			cluster_id = 0;
			uclient_sid = 0;
		}

		public override object Clone()
		{
			PlayerEnterCamp_Re playerEnterCamp_Re = new PlayerEnterCamp_Re();
			playerEnterCamp_Re.retcode = retcode;
			playerEnterCamp_Re.roleid = roleid;
			playerEnterCamp_Re.cluster_id = cluster_id;
			playerEnterCamp_Re.uclient_sid = uclient_sid;
			return playerEnterCamp_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(cluster_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref cluster_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
